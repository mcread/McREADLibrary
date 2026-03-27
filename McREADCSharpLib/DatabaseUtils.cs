using DevExpress.CodeParser;
using DevExpress.DataAccess.Native.EntityFramework;
using DevExpress.DataAccess.Sql;
using DevExpress.DataProcessing;
using DevExpress.Xpo;
using DevExpress.Xpo.DB;
using DevExpress.Xpo.DB.Helpers;
using DevExpress.Xpo.Metadata;
using DevExpress.XtraCharts.Native;
using DevExpress.XtraPivotGrid;
using DevExpress.XtraPrinting;
using DevExpress.XtraRichEdit.Commands;
using Microsoft.SqlServer.Management.Common;
using Microsoft.SqlServer.Management.Smo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Linq.Mapping;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows.Forms;
using static DevExpress.Xpo.Helpers.CommandChannelHelper;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using Table = Microsoft.SqlServer.Management.Smo.Table;
//using Column = Microsoft.SqlServer.Management.Smo.Column;

namespace McREAD.Utilities.Database
{
    public static partial class CFunctions
    {
        public static DataTable GetTableSchema(string tableName, SqlConnection sqlConn)
        {
            if (sqlConn == null)
            {
                var session = new Session();
                sqlConn = new SqlConnection(session.ConnectionString.ToString());
            }
            if (sqlConn.State == ConnectionState.Closed)
                sqlConn.Open();

            // You can specify the Catalog, Schema, Table Name, Table Type to get 
            // the specified table(s).
            // You can use four restrictions for Table, so you should create a 4 members array.
            String[] tableRestrictions = new String[4];

            // For the array, 0-member represents Catalog; 1-member represents Schema; 
            // 2-member represents Table Name; 3-member represents Table Type. 
            // Now we specify the Table Name of the table what we want to get schema information.

            tableRestrictions[2] = tableName;

            DataTable TableSchemaTable = sqlConn.GetSchema("Columns", tableRestrictions);

            // var test = GetColumnProperties(childTableName, sourceSqlConnection);

            return TableSchemaTable;
        }

        public static object GetDatabaseObjects(SqlConnection sqlConn, string objectType = "V")
        {
            if (sqlConn == null)
            {
                var session = new Session();
                sqlConn = new SqlConnection(session.ConnectionString.ToString());
            }
            if (sqlConn.State == ConnectionState.Closed)
                sqlConn.Open();

            string strSQL = "SELECT OBJECT_SCHEMA_NAME(o.object_id) schema_name, o.name , o.object_id FROM sys.objects as o where o.type='" + objectType + "'";

            SqlCommand cmd = new SqlCommand();
            cmd.Connection = sqlConn;
            cmd.CommandText = strSQL;
            cmd.CommandType = CommandType.Text;
            var tbl = cmd.ExecuteReader();
            return tbl;
        }


        public static object GetDatabaseObjects(string objectType = "V")
        {
            var session = new Session();

            string strSQL = "SELECT OBJECT_SCHEMA_NAME(o.object_id) schema_name, o.name , o.object_id FROM sys.objects as o where o.type='" + objectType + "'";

            return session.ExecuteQuery(strSQL);
        }

        /// <summary>
        /// Scans the table for the existence of the column name and set it is a foreign key if not yet set
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="childColumnName"></param>
        /// <param name="parentTableName"></param>
        /// <param name="parentColumnName"></param>
        public static void ScanForeignKeys(SqlConnection sqlConnection, string childColumnName, string parentTableName, string parentColumnName)
        {
            try
            {
                using (sqlConnection)
                {
                    if (sqlConnection.State == ConnectionState.Closed)
                        sqlConnection.Open();

                    // Step 1: Get a list of all tables in the database
                    DataTable tablesSchema = sqlConnection.GetSchema("Tables");

                    foreach (DataRow row in tablesSchema.Rows)
                    {

                        if (row["TABLE_TYPE"].ToString().Trim() == "BASE TABLE")
                        {

                            string tableName = row["TABLE_NAME"].ToString();

                            if (tableName != parentTableName)
                                if (ColumnExistsInTable(sqlConnection, tableName, childColumnName))
                                {
                                    // Step 4: Check if the column is linked as a foreign key
                                    bool isForeignKey = IsColumnForeignKey(sqlConnection, tableName, childColumnName);

                                    if (isForeignKey)
                                    {
                                        MessageBox.Show($"{childColumnName} in {tableName} is a foreign key.");
                                    }
                                    else
                                    {
                                        var result = MessageBox.Show($"{childColumnName} in {tableName} exists but is not a foreign key. Set Foreign Key?", "Set Foreign Key", MessageBoxButtons.YesNo);
                                        if (result == DialogResult.Yes)
                                        {
                                            var trans = sqlConnection.BeginTransaction();

                                            try
                                            {
                                                SetColumnAsForeignKey(sqlConnection, trans, tableName, childColumnName: childColumnName, parentTableName: parentTableName, parentColumnName: parentColumnName, onUpdate: "CASCADE");
                                                trans.Commit();
                                            }
                                            catch (Exception ex)
                                            {
                                                trans.Rollback();
                                                MessageBox.Show(ex.Message);
                                            }
                                        }
                                    }
                                }

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public static void ChangeIdentitySeed(SqlConnection sqlConnection, int identitySeed, SqlTransaction trans, string defaultSchema = "dbo")
        {
            try
            {
                using (sqlConnection)
                {
                    if (sqlConnection.State == ConnectionState.Closed)
                        sqlConnection.Open();


                    // Get the list of tables with identity columns.
                    SqlCommand command = new SqlCommand("SELECT TABLE_NAME, IDENT_SEED(TABLE_NAME) AS SEED FROM INFORMATION_SCHEMA.TABLES WHERE OBJECTPROPERTY(OBJECT_ID(TABLE_SCHEMA + '.' + TABLE_NAME), 'TableHasIdentity') = 1 AND TABLE_TYPE = 'BASE TABLE'", sqlConnection, trans);
                    SqlDataReader reader = command.ExecuteReader();

                    // Iterate through the results and print the table name, identity seed, and identity column name.
                    string sql = "";
                    while (reader.Read())
                    {
                        //Console.WriteLine("{0} {1} {2}", reader["TABLE_NAME"], reader["Identity_Seed"], reader["COLUMN_NAME"]);
                        if (Convert.ToInt32(reader["SEED"]) - identitySeed < 0)
                            sql += $"DBCC CHECKIDENT ('{reader["TABLE_NAME"]}', RESEED, {identitySeed});\r\n";

                    }
                    reader.Close();

                    using (SqlCommand changeSeedCommand = new SqlCommand(sql, sqlConnection, trans))
                    {
                        changeSeedCommand.ExecuteNonQuery();
                    }

                    // Close the connection.
                    sqlConnection.Close();

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static string ScanTablesForColumnName(SqlConnection sqlConnection, string childColumnName, string parentTableName, string parentColumnName, int primaryKey, int newPrimaryKey)
        {
            try
            {

                string sqlScript = "";
                using (sqlConnection)
                {
                    if (sqlConnection.State == ConnectionState.Closed)
                        sqlConnection.Open();

                    // Step 1: Get a list of all tables in the database
                    DataTable tablesSchema = sqlConnection.GetSchema("Tables");

                    foreach (DataRow row in tablesSchema.Rows)
                    {

                        if (row["TABLE_TYPE"].ToString().Trim() == "BASE TABLE")
                        {

                            string tableName = row["TABLE_NAME"].ToString();
                            if (tableName != parentTableName)
                            {
                                if (ColumnExistsInTable(sqlConnection, tableName, childColumnName))
                                {
                                    sqlScript += $"UPDATE {tableName} SET {childColumnName}={newPrimaryKey} where {childColumnName}={primaryKey};\r\n";
                                }
                            }

                            //// Check if the table has an identity column
                            //if (TableHasIdentityColumn(sqlConnectionString, tableName))
                            //{
                            //    // Step 2: Change the identity seed for the table
                            //    string sql = $"DBCC CHECKIDENT ('{tableName}', RESEED, NewSeedValue)";

                            //    using (SqlCommand command = new SqlCommand(sql, sqlConnectionString))
                            //    {
                            //        command.ExecuteNonQuery();
                            //    }

                            //    MessageBox.Show($"Identity seed changed for table: {tableName}");
                            //}
                        }
                    }

                }

                return sqlScript;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
                throw ex;
            }

        }

        public static string ScanTablesForColumnName(string sqlConnectionString, string childColumnName, string parentTableName, string parentColumnName, int primaryKey, int newPrimaryKey)
        {
            try
            {

                string sqlScript = "";
                using (SqlConnection sqlConnection = new SqlConnection(sqlConnectionString))
                {
                    if (sqlConnection.State == ConnectionState.Closed)
                        sqlConnection.Open();

                    // Step 1: Get a list of all tables in the database
                    DataTable tablesSchema = sqlConnection.GetSchema("Tables");

                    foreach (DataRow row in tablesSchema.Rows)
                    {

                        if (row["TABLE_TYPE"].ToString().Trim() == "BASE TABLE")
                        {

                            string tableName = row["TABLE_NAME"].ToString();

                            if (tableName != parentTableName)
                            {
                                if (ColumnExistsInTable(sqlConnection, tableName, childColumnName))
                                {
                                    sqlScript += $"UPDATE {tableName} SET {childColumnName}={newPrimaryKey} where {childColumnName}={primaryKey};\r\n";
                                }
                            }


                        }
                    }

                }

                return sqlScript;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
                throw ex;
            }

        }



        public static DataTable GetViewSchema(string viewName, SqlConnection sqlConn)
        {
            //  // if (new Session().ConnectionString.ToString() == "")
            //   //    return null;

            //   if (sourceSqlConnection == null)
            //   {
            //     //  var session = new Session();
            //       Session session = new Session();
            //       var sqlConnectionString = session.ConnectionString;
            //       sourceSqlConnection =   new System.Data.SqlClient.SqlConnection(sqlConnectionString);
            //   }

            ////   if (sourceSqlConnection == null)     
            // //      sourceSqlConnection = new SqlConnection(new Session().ConnectionString.ToString());
            if (sqlConn.State == ConnectionState.Closed)
                sqlConn.Open();
            // You can specify the Catalog, Schema, Table Name, Table Type to get 
            // the specified table(s).
            // You can use four restrictions for Table, so you should create a 4 members array.
            String[] tableRestrictions = new String[4];

            // For the array, 0-member represents Catalog; 1-member represents Schema; 
            // 2-member represents Table Name; 3-member represents Table Type. 
            // Now we specify the Table Name of the table what we want to get schema information.
            tableRestrictions[2] = viewName;

            DataTable TableSchemaTable = sqlConn.GetSchema("Columns", tableRestrictions);
            // DataTable TableSchemaTable = sourceSqlConnection.Get.GetSchema("Columns", tableRestrictions);

            sqlConn.Close();


            return TableSchemaTable;
        }

        public static async Task<DataTable> GetViewSchemaAsync(string viewName, SqlConnection sqlConn)
        {
            if (sqlConn.State == ConnectionState.Closed)
                await sqlConn.OpenAsync();

            // Clear any pending operations
            while (sqlConn.State == ConnectionState.Executing || sqlConn.State == ConnectionState.Fetching)
            {
                await Task.Delay(100); // Small delay to avoid tight loop
            }

            String[] tableRestrictions = new String[4];
            tableRestrictions[2] = viewName;

            DataTable schemaTable;
            try
            {
                // Run GetSchema synchronously but on a background thread
                schemaTable = await Task.Run(() => sqlConn.GetSchema("Columns", tableRestrictions));
            }
            finally
            {
                // Ensure connection is closed (optional, depending on your use case)
                if (sqlConn.State == ConnectionState.Open)
                    sqlConn.Close();
            }

            return schemaTable;
        }

        public static async Task<DataTable> GetViewSchemaAsync(string viewName, string connectionString)
        {
            SqlConnection sqlConn = new SqlConnection(connectionString); // Dedicated connection
            await sqlConn.OpenAsync();

            String[] tableRestrictions = new String[4];
            tableRestrictions[2] = viewName;

            // No need for Task.Run if we're not sharing the connection
            DataTable schemaTable = sqlConn.GetSchema("Columns", tableRestrictions);

            return schemaTable; // Connection auto-closes due to 'await using'
        }
        public static Object GetColumnProperties(string tableName, SqlConnection sqlConn = null)
        {
            //if (new Session().ConnectionString.ToString() == "")
            //    return null;

            if (sqlConn == null)
                sqlConn = new SqlConnection(new Session().ConnectionString.ToString());
            if (sqlConn.State == ConnectionState.Closed)
                sqlConn.Open();

            //string strSQL = "select schema_name(tab.schema_id) as schema_name,";
            //strSQL += " tab.name as table_name, col.column_id, col.name as column_name, t.name as data_type, col.max_length, col.precision";
            //strSQL += " from sys.tables as tab inner join sys.columns as col on tab.object_id = col.object_id left join sys.types as t on col.user_type_id = t.user_type_id";
            //strSQL += " where tab.name='" + childTableName + "'";
            //strSQL += " order by schema_name, table_name, column_id";

            string strSQL = "SELECT TABLE_CATALOG, TABLE_SCHEMA, TABLE_NAME, COLUMN_NAME, ORDINAL_POSITION, DATA_TYPE,";
            strSQL += " CHARACTER_MAXIMUM_LENGTH FROM INFORMATION_SCHEMA.COLUMNS";
            strSQL += " WHERE TABLE_NAME='" + tableName + "'";

            SqlCommand cmd = new SqlCommand();
            cmd.Connection = sqlConn;
            cmd.CommandText = strSQL;
            cmd.CommandType = CommandType.Text;
            var tbl = cmd.ExecuteReader();
            return tbl;

        }

        public static bool IsLinkServer(string serverAlias = "MAINSERVER", SqlConnection sqlConn = null)
        {
            if (sqlConn == null)
                sqlConn = new SqlConnection(new Session().ConnectionString.ToString());
            if (sqlConn.State == ConnectionState.Closed)
                sqlConn.Open();

            //string strSQL = "select schema_name(tab.schema_id) as schema_name,";
            //strSQL += " tab.name as table_name, col.column_id, col.name as column_name, t.name as data_type, col.max_length, col.precision";
            //strSQL += " from sys.tables as tab inner join sys.columns as col on tab.object_id = col.object_id left join sys.types as t on col.user_type_id = t.user_type_id";
            //strSQL += " where tab.name='" + childTableName + "'";
            //strSQL += " order by schema_name, table_name, column_id";

            string strSQL = "SELECT name FROM sys.servers WHERE is_linked = 1 and name='" + serverAlias + "'";

            using (SqlCommand command = new SqlCommand(strSQL, sqlConn))
            {
                bool isLinkServer = false;
                object result = command.ExecuteScalar();
                // object result = updateCommand.ExecuteScalar();

                isLinkServer = result != null;
                return isLinkServer;
            }
        }

        // Function to check if a column exists in a table
        static bool ColumnExistsInTable(SqlConnection connection, string tableName, string columnName)
        {
            string sql = $"SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = '{tableName}' AND COLUMN_NAME = '{columnName}'";

            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                int count = Convert.ToInt32(command.ExecuteScalar());
                return count > 0;
            }
        }

        // Function to check if a column is a foreign key
        static bool IsColumnForeignKey(SqlConnection connection, string tableName, string columnName)
        {
            string sql = $"SELECT COUNT(*) FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS rc JOIN INFORMATION_SCHEMA.KEY_COLUMN_USAGE ku ON rc.CONSTRAINT_NAME = ku.CONSTRAINT_NAME WHERE ku.TABLE_NAME = '{tableName}' AND ku.COLUMN_NAME = '{columnName}'";

            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                int count = Convert.ToInt32(command.ExecuteScalar());
                return count > 0;
            }
        }

        // Function to check if a column is a foreign key
        static bool IsColumnForeignKey(SqlConnection connection, SqlTransaction transaction, string tableName, string columnName)
        {
            string sql = $"SELECT COUNT(*) FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE WHERE TABLE_NAME = @TableName AND COLUMN_NAME = @ColumnName";

            using (SqlCommand command = new SqlCommand(sql, connection, transaction))
            {
                command.Parameters.AddWithValue("@TableName", tableName);
                command.Parameters.AddWithValue("@ColumnName", columnName);
                int count = Convert.ToInt32(command.ExecuteScalar());
                return count > 0;
            }
        }

        // Function to make a column a foreign key
        static void SetColumnAsForeignKey(SqlConnection connection, SqlTransaction transaction, string childTableName, string childColumnName, string parentTableName, string parentColumnName, string onDelete = "NO ACTION", string onUpdate = "NO ACTION")
        {
            // string sql = $" ALTER TABLE {childTableName} DROP CONSTRAINT FK_{childTableName}_{parentTableName}; ";
            string sql = $"ALTER TABLE {childTableName} ADD CONSTRAINT FK_{childTableName}_{parentTableName} FOREIGN KEY ({childColumnName}) REFERENCES {parentTableName} ({parentColumnName}) ON DELETE {onDelete} ON UPDATE {onUpdate}";

            using (SqlCommand command = new SqlCommand(sql, connection, transaction))
            {
                command.ExecuteNonQuery();
            }
        }

        // Function to check if a table has an identity column
        static bool TableHasIdentityColumn(SqlConnection connection, string tableName, out string identityColumnName)
        {
            identityColumnName = null;
            string sql = $"SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = '{tableName}' AND COLUMNPROPERTY(OBJECT_ID(TABLE_NAME), COLUMN_NAME, 'IsIdentity') = 1";

            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                        identityColumnName = reader["COLUMN_NAME"].ToString().Trim();

                    return reader.HasRows;
                }
            }
        }



        //   static void SetForeignKey(SqlConnection sqlConnectionString, string serverName,string databaseName, string parentTableName, string parentColumnName,string childTableName, string childColumnName)
        //   {             
        //       try
        //       {
        //           Server server = new Server(new ServerConnection(sqlConnectionString));
        //           Microsoft.SqlServer.Management.Smo.Database database = server.Databases[databaseName];
        //           Table parentTable = database.Tables[parentTableName];
        //           Table childTable = database.Tables[childTableName];

        //           // Check if the column exists in the table
        //           if (childTable.Columns.Contains(childColumnName))
        //           {
        //               string foreignKeyName = "FK_" + parentTableName + "_" + childTableName;
        //               ForeignKey foreignKey = new ForeignKey(childTable, foreignKeyName);
        //);
        //               foreignKey.ReferencedTable = parentTableName;
        //               foreignKey.Columns.Add(new ForeignKeyColumn(childColumnName, parentColumnName));
        //               foreignKey.DeleteAction = ForeignKeyAction.Cascade; // Specify the delete action if needed
        //               foreignKey.UpdateAction = ForeignKeyAction.Cascade; // Specify the update action if needed

        //               childTable.ForeignKeys.Add(foreignKey);
        //               database.Alter();


        //               // If the column is not already a foreign key, make it one
        //               if (foreignKey == null)
        //               {
        //                   // Create a foreign key constraint
        //                   ForeignKey newForeignKey = new ForeignKey(table, "FK_" + childColumnName);
        //                   newForeignKey.ReferencedTable = childTableName;
        //                   newForeignKey.Columns.Add(column);
        //                //   newForeignKey.ReferencedColumns.Add(childColumnName);
        //                   newForeignKey.DeleteAction = ForeignKeyAction.Cascade;
        //                   newForeignKey.UpdateAction = ForeignKeyAction.Cascade;

        //                   foreignKey.ReferencedTable = table;
        //                   foreignKey.Columns.Add(new ForeignKeyColumn(childTable.Columns[childColumnName], parentTable.Columns[parentColumnName]));
        //                   foreignKey.DeleteAction = ForeignKeyAction.Cascade; // Specify the delete action if needed
        //                   foreignKey.UpdateAction = ForeignKeyAction.Cascade; // Specify the update action if needed


        //                   // Add the foreign key constraint to the table
        //                   table.ForeignKeys.Add(newForeignKey);

        //                   database.Alter();
        //                   Console.WriteLine($"Added a foreign key for column '{childColumnName}' in table '{childTableName}'");
        //               }
        //               else
        //               {
        //                   Console.WriteLine($"Column '{childColumnName}' in table '{childTableName}' is already a foreign key.");
        //               }
        //           }
        //           else
        //           {
        //               Console.WriteLine($"Column '{childColumnName}' does not exist in table '{childTableName}'.");
        //           }
        //       }
        //       catch (Exception ex)
        //       {
        //           Console.WriteLine("Error: " + ex.Message);
        //       }
        //   }

        public static bool SetIdentityInsert(string databaseName, string tableName, bool status, SqlConnection sqlConn, SqlTransaction trans, string defaultSchema = "dbo")
        {
            bool hasIdentity = false;

            if (sqlConn == null)
                sqlConn = new SqlConnection(new Session().ConnectionString.ToString());
            if (sqlConn.State == ConnectionState.Closed)
                sqlConn.Open();


            string strIdentityCheck = "SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('" + tableName + "') AND is_identity = 1;";

            using (SqlCommand command = new SqlCommand(strIdentityCheck, sqlConn, trans))
            {
                command.Parameters.AddWithValue("@TableName", tableName);
                //updateCommand.Parameters.AddWithValue("@ColumnName", childColumnName);

                object result = command.ExecuteScalar();
                // object result = updateCommand.ExecuteScalar();

                hasIdentity = result != null;
            }

            if (hasIdentity)
            {
                string sqlIdenityInsertScript = "SET IDENTITY_INSERT [" + databaseName + "].[" + defaultSchema + "].[" + tableName + "] " + (status ? "ON" : "OFF");
                bool isLinkServer = false;

                using (SqlCommand command = new SqlCommand(sqlIdenityInsertScript, sqlConn, trans))
                {
                    object result = command.ExecuteNonQuery();
                    // object result = updateCommand.ExecuteScalar();

                    isLinkServer = result != null;
                }
                return isLinkServer;

            }
            else
                return false;
        }

        public static bool SetIdentitySeed(string tableName, int identitySeed, SqlConnection sqlConn, SqlTransaction trans, string defaultSchema = "dbo")
        {
            if (sqlConn == null)
                sqlConn = new SqlConnection(new Session().ConnectionString.ToString());
            if (sqlConn.State == ConnectionState.Closed)
                sqlConn.Open();


            string strIdentityCheck = "SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('" + tableName + "') AND is_identity = 1;";
            string identityColumn = "";
            if (TableHasIdentityColumn(connection: sqlConn, tableName: tableName, out identityColumn))
            {
                string sql = $"DBCC CHECKIDENT ('{tableName}', RESEED, {identitySeed})";

                using (SqlCommand command = new SqlCommand(sql, sqlConn, trans))
                {
                    object result = command.ExecuteNonQuery();
                    return result != null;
                }
            }
            else
                return false;
        }



        public static int GetMaxColumnLength(string tableName, string columnName, SqlConnection sqlConn = null)
        {
            if (sqlConn == null)
            {
                var session = new Session();

                if (!session.IsConnected)
                    session.Connect();

                sqlConn = new SqlConnection(session.ConnectionString.ToString());
            }

            if (sqlConn.ConnectionString.ToString() == "")
                return 0;

            if (sqlConn.State == ConnectionState.Closed)
                sqlConn.Open();

            string strSQL = "SELECT distinct col.max_length FROM sys.tables AS tab INNER JOIN sys.columns AS col ON tab.object_id = col.object_id";
            strSQL += " LEFT OUTER JOIN sys.types AS t ON col.user_type_id = t.user_type_id ";
            strSQL += " WHERE(tab.name = '" + tableName + "') AND(col.name = '" + columnName + "')";


            SqlCommand cmd = new SqlCommand();
            cmd.Connection = sqlConn;
            cmd.CommandText = strSQL;
            cmd.CommandType = CommandType.Text;
            var retval = cmd.ExecuteScalar();

            return Convert.ToInt32(retval);
        }

        public static DataViewPropertiesCollection PopulateProperties(XPDataView xpdv, DataTable tableDefs)
        {
            xpdv.Properties.Clear();
            if (tableDefs == null)
                return null;

            var selectedRows = from info in tableDefs.AsEnumerable()
                               select new
                               {
                                   TableCatalog = info["TABLE_CATALOG"],
                                   TableSchema = info["TABLE_SCHEMA"],
                                   TableName = info["TABLE_NAME"],
                                   ColumnName = info["COLUMN_NAME"],
                                   DataType = info["DATA_TYPE"]
                               };

            foreach (var row in selectedRows)
            {

                DataViewProperty dvp = new DataViewProperty(row.ColumnName.ToString());
                PutDataType(ref dvp, row.DataType.ToString());
                // dvp.ValueType= 
                xpdv.Properties.Add(dvp);
                //Console.WriteLine("{0,-15}{1,-15}{2,-15}{3,-15}{4,-15}", row.TableCatalog,
                //    row.TableSchema, row.TableName, row.ColumnName, row.DataType);
            }

            return xpdv.Properties;

        }



        public static async Task<DataViewPropertiesCollection> PopulatePropertiesAsync(XPDataView xpdv, DataTable tableDefs)
        {
            xpdv.Properties.Clear();
            if (tableDefs == null)
                return null;

            var selectedRows = from info in tableDefs.AsEnumerable()
                               select new
                               {
                                   TableCatalog = info["TABLE_CATALOG"],
                                   TableSchema = info["TABLE_SCHEMA"],
                                   TableName = info["TABLE_NAME"],
                                   ColumnName = info["COLUMN_NAME"],
                                   DataType = info["DATA_TYPE"]
                               };

            foreach (var row in selectedRows)
            {

                DataViewProperty dvp = new DataViewProperty(row.ColumnName.ToString());
                PutDataType(ref dvp, row.DataType.ToString());
                // dvp.ValueType= 
                xpdv.Properties.Add(dvp);
                //Console.WriteLine("{0,-15}{1,-15}{2,-15}{3,-15}{4,-15}", row.TableCatalog,
                //    row.TableSchema, row.TableName, row.ColumnName, row.DataType);
            }

            return xpdv.Properties;

        }



        public static string CreateUpdateScript(string sourceDataSource, string sourceDatabase, string destinationDataSource, string destinationDatabase, string destinationSchema = "dbo", string sourceSchema = "dbo", SqlConnection sqlConn = null)
        {
            if (sqlConn == null)
            {
                var session = new Session();

                if (!session.IsConnected)
                    session.Connect();

                sqlConn = new SqlConnection(session.ConnectionString.ToString());
            }

            if (sqlConn.ConnectionString.ToString() == "")
                return "";

            if (sqlConn.State == ConnectionState.Closed)
                sqlConn.Open();

            string sqlScript = "";
            string queryToGetTableNames = "SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE = 'BASE TABLE' AND TABLE_SCHEMA = '" + sourceSchema + "' ORDER BY TABLE_NAME";
            using (SqlCommand commandToGetTableNames = new SqlCommand(queryToGetTableNames, sqlConn))
            {
                // Execute the queryToGetTableNames and retrieve the table names
                List<string> tableNames = new List<string>();
                using (SqlDataReader reader = commandToGetTableNames.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string tableName = reader.GetString(0);
                        tableNames.Add(tableName);
                    }
                }

                // Output the table names
                foreach (string tableName in tableNames)
                {
                    string selectCommand = "SELECT Count(*) FROM " + tableName;
                    using (SqlCommand commandToGetNumberOfRows = new SqlCommand(selectCommand, sqlConn))
                    {
                        // Execute the queryToGetTableNames and retrieve the table names
                        int numRows = Convert.ToInt32(commandToGetNumberOfRows.ExecuteScalar());
                        if (numRows > 0)
                        {
                            sqlScript += GetUpdateScript(tableName: tableName, sourceDataSource: sourceDataSource, sourceDatabase: sourceDatabase, destinationDataSource: destinationDataSource, destinationDatabase: destinationDatabase, destinationSchema, sourceSchema: sourceSchema, sqlConn: sqlConn);
                        }
                        else
                        {

                        }


                    }

                }
            }

            return sqlScript;
        }

        public static string CreateUpdateScript(string sourceDataSource, string sourceDatabase, string destinationDataSource, string destinationDatabase, string[] tableNames, string sqlScript = null, string destinationSchema = "dbo", string sourceSchema = "dbo", SqlConnection sqlConn = null)
        {
            if (sqlConn == null)
            {
                var session = new Session();

                if (!session.IsConnected)
                    session.Connect();

                sqlConn = new SqlConnection(session.ConnectionString.ToString());
            }

            if (sqlConn.ConnectionString.ToString() == "")
                return "";

            if (sqlConn.State == ConnectionState.Closed)
                sqlConn.Open();

            if (sqlScript == null)
                sqlScript = "";
            else
                sqlScript += "/r/n/r/n";


            // Output the table names
            foreach (string tableName in tableNames)
            {
                string selectCommand = "SELECT Count(*) FROM " + tableName;
                using (SqlCommand commandToGetNumberOfRows = new SqlCommand(selectCommand, sqlConn))
                {
                    // Execute the queryToGetTableNames and retrieve the table names
                    int numRows = Convert.ToInt32(commandToGetNumberOfRows.ExecuteScalar());
                    if (numRows > 0)
                    {
                        sqlScript += GetUpdateScript(tableName: tableName, sourceDataSource: sourceDataSource, sourceDatabase: sourceDatabase, destinationDataSource: destinationDataSource, destinationDatabase: destinationDatabase, destinationSchema, sourceSchema: sourceSchema, sqlConn: sqlConn);
                    }
                    else
                    {

                    }

                }

            }


            return sqlScript;
        }



        /// <summary>
        /// 
        /// </summary>
        /// <param name="tableName"></param>
        /// <param name="whereClause"></param>
        /// <param name="sourceDataSource"></param>
        /// <param name="sourceDatabase"></param>
        /// <param name="destinationDataSource"></param>
        /// <param name="destinationDatabase"></param>
        /// <param name="destinationSchema"></param>
        /// <param name="sourceSchema"></param>
        /// <param name="sourceSqlConnection"></param>
        /// Comment: this method still have issues with regards to identity insert ON/OFF
        public static async void SyncTable(string tableName, string whereClause, string sourceDataSource, string sourceDatabase, string destinationDataSource, string destinationDatabase, SqlConnection sourceSqlConnection, SqlConnection destinationSqlConnection, bool isNoUpdate = false, string destinationSchema = "dbo", string sourceSchema = "dbo")
        {
            try
            {



                string sqlScript = string.Empty;
                string sqlUpdateScript = "";

                //  sqlScript+= " USE [" + destinationDataSource.Trim() + "].[" + destinationDatabase + "] \r\n";

                SqlCommand insertSqlCommand = null;

                sqlScript += GetInsertParameters(tableName: tableName, sourceDataSource: sourceDataSource, sourceDatabase: sourceDatabase, destinationDataSource: destinationDataSource, destinationDatabase: destinationDatabase, destinationSchema: destinationSchema, insertCommand: out insertSqlCommand, sourceSchema: sourceSchema, sqlConn: sourceSqlConnection, whereClause: whereClause);

                /*

                                //string selectCommand = "SELECT Count(*) FROM " + childTableName;

                                //using (SqlCommand commandToGetNumberOfRows = new SqlCommand(selectCommand, sourceSqlConnection))
                                //{
                                //    // Execute the queryToGetTableNames and retrieve the table names
                                //    int numRows = Convert.ToInt32(commandToGetNumberOfRows.ExecuteScalar());
                                //    if (numRows > 0)
                                //    {

                                */

                if (!isNoUpdate)
                    sqlUpdateScript += GetUpdateScript(tableName: tableName, sourceDataSource: sourceDataSource, sourceDatabase: sourceDatabase, destinationDataSource: destinationDataSource, destinationDatabase: destinationDatabase, destinationSchema, sourceSchema: sourceSchema, sqlConn: sourceSqlConnection);
                /*
                          //    }
                          //    else
                          //    {

                          //    }
                          //}



                          //using (var tran = sourceSqlConnection.BeginTransaction())
                          //{
                          //    using (var updateCommand = new SqlCommand(sqlScript, sourceSqlConnection, tran))
                          //    {
                          //        try
                          //        {

                          //            SetIdentityInsert(databaseName:destinationDatabase,childTableName: childTableName,status:true ,sqlConnectionString:destinationSqlConnection);
                          //            updateCommand.CommandTimeout = 500;
                          //            await updateCommand.ExecuteNonQueryAsync();
                          //            SetIdentityInsert(databaseName: destinationDatabase, childTableName: childTableName, status: false, sqlConnectionString: destinationSqlConnection);

                          //        }
                          //        catch (Exception err)
                          //        {
                          //            tran.Rollback();
                          //            SetIdentityInsert(databaseName: destinationDatabase, childTableName: childTableName, status: false, sqlConnectionString: destinationSqlConnection);

                          //            throw;
                          //        }



                          //    }
                          //}
                          */

                //var insertTrans = destinationSqlConnection.BeginTransaction();
                sourceSqlConnection.Close();
                sourceSqlConnection.Open();

                using (var tran = sourceSqlConnection.BeginTransaction())
                {
                    using (var command = new SqlCommand(sqlScript, sourceSqlConnection, tran))
                    {
                        SqlTransaction insertTrans = destinationSqlConnection.BeginTransaction();

                        try
                        {

                            command.CommandTimeout = 500;

                            SqlDataReader reader = command.ExecuteReader();

                            insertSqlCommand.Connection = destinationSqlConnection;
                            insertSqlCommand.Transaction = insertTrans;

                            SetIdentityInsert(databaseName: destinationDatabase, tableName: tableName, status: true, sqlConn: destinationSqlConnection, trans: insertTrans);

                            while (reader.Read())
                            {
                                foreach (SqlParameter param in insertSqlCommand.Parameters)
                                {
                                    /*
                                  //  if (param.DbType == DbType.Int32)
                                  //  {

                                  //      if (!reader.IsDBNull(reader.GetOrdinal(param.ParameterName.Substring(1))))
                                  //      {
                                  //       param.Value = reader.GetInt32(reader.GetOrdinal(param.ParameterName.Substring(1)));
                                  //      }
                                  //      else
                                  //      {
                                  //          // Handle the case where the column is NULL
                                  //      }
                                  //     // var value = reader[param.ParameterName];
                                  //  }
                                  //  else if (param.DbType == DbType.String)
                                  //  {

                                  //      if (!reader.IsDBNull(reader.GetOrdinal(param.ParameterName.Substring(1))))
                                  //      {
                                  //          param.Value = reader.GetString(reader.GetOrdinal(param.ParameterName.Substring(1)));
                                  //      }
                                  //      else
                                  //      {
                                  //          param.Value = DBNull.Value;

                                  //      }
                                  //      // var value = reader[param.ParameterName];
                                  //  }
                                  // else if (param.DbType == DbType.Boolean)
                                  //  {

                                  //      if (!reader.IsDBNull(reader.GetOrdinal(param.ParameterName.Substring(1))))
                                  //      {
                                  //          param.Value = reader.GetBoolean(reader.GetOrdinal(param.ParameterName.Substring(1)));
                                  //      }
                                  //      else
                                  //      {
                                  //          param.Value = DBNull.Value;
                                  //      }
                                  //     // var value = reader[param.ParameterName];
                                  //  }
                                  //else  if (param.DbType == DbType.DateTime)
                                  //  {

                                  //      if (!reader.IsDBNull(reader.GetOrdinal(param.ParameterName.Substring(1))))
                                  //      {
                                  //          param.Value = reader.GetDateTime(reader.GetOrdinal(param.ParameterName.Substring(1)));
                                  //      }
                                  //      else
                                  //      {
                                  //          param.Value = DBNull.Value;
                                  //      }
                                  //      // var value = reader[param.ParameterName];
                                  //  }
                                  //else  if (param.DbType == DbType.Currency || param.DbType == DbType.Decimal)
                                  //  {

                                  //      if (!reader.IsDBNull(reader.GetOrdinal(param.ParameterName.Substring(1))))
                                  //      {
                                  //          param.Value = reader.GetDecimal(reader.GetOrdinal(param.ParameterName.Substring(1)));
                                  //      }
                                  //      else
                                  //      {
                                  //          param.Value = DBNull.Value;
                                  //      }
                                  //      // var value = reader[param.ParameterName];
                                  //  }
                                  //  else
                                  */
                                    param.Value = reader[param.ParameterName.Substring(1)];
                                }
                              
                                insertSqlCommand.ExecuteNonQuery();
                            }

                            SetIdentityInsert(databaseName: destinationDatabase, tableName: tableName, status: false, sqlConn: destinationSqlConnection, trans: insertTrans);
                            reader.Close();
                            insertTrans.Commit();
                            command.Connection.Close();
                            // tran.Commit();

                        }
                        catch (Exception err)
                        {
                            //tran.Rollback();
                            insertTrans.Rollback();
                            tran.Rollback();
                            SetIdentityInsert(databaseName: destinationDatabase, tableName: tableName, status: false, sqlConn: destinationSqlConnection, trans: insertTrans);

                            throw err;
                        }

                    }

                    if (!isNoUpdate)

                        if (!sqlUpdateScript.Equals(string.Empty))
                            using (var updateCommand = new SqlCommand(sqlUpdateScript, sourceSqlConnection, tran))
                            {
                                try
                                {
                                    updateCommand.Connection.Close();
                                    //  SetIdentityInsert(databaseName: destinationDatabase, childTableName: childTableName, status: true, sqlConnectionString: destinationSqlConnection);
                                    updateCommand.CommandTimeout = 500;

                                    if (updateCommand.Connection.State == ConnectionState.Closed)
                                        updateCommand.Connection.Open();

                                    //await updateCommand.ExecuteNonQueryAsync();
                                    updateCommand.ExecuteNonQuery();

                                    // SetIdentityInsert(databaseName: destinationDatabase, childTableName: childTableName, status: false, sqlConnectionString: destinationSqlConnection);
                                   // tran.Commit();
                                }
                                catch (Exception err)
                                {
                                    updateCommand.Dispose();
                                    tran.Rollback();
                                    //  SetIdentityInsert(databaseName: destinationDatabase, childTableName: childTableName, status: false, sqlConnectionString: destinationSqlConnection);

                                    throw err;
                                }
                            }
              

                
                }


            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public static object GetNewRows(string tableName, string whereClause, string filterClause, string sourceDataSource, string sourceDatabase, string destinationDataSource, string destinationDatabase, string destinationSchema = "dbo", string sourceSchema = "dbo", SqlConnection sqlConn = null)
        {

            return null;
        }

        public static object ExecuteSqlScript(string sqlScript, string sqlConnectionString,string databaseName=null, int timeOut = 500)
        {

            object res = null;
            try
            {                
                sqlScript = (databaseName!=null?$"use {databaseName}":"")+ $"\r\n\r\nBEGIN TRANSACTION;\r\n\r\nBEGIN TRY\r\n{sqlScript}\r\n\r\nCOMMIT;\r\n\r\nEND TRY\r\nBEGIN CATCH\r\n\r\n  ROLLBACK;\r\nEND CATCH;\r\n\"";

                using (SqlConnection sqlConnection = new SqlConnection(sqlConnectionString))
                {
                    sqlConnection.Open();
                    using (SqlCommand command = new SqlCommand(sqlScript, sqlConnection))
                    {
                        command.CommandTimeout = timeOut;
                        res = command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return res;
        }

    

        public static string CreateInsertScript(string sourceDataSource, string sourceDatabase, string destinationDataSource, string destinationDatabase, string destinationSchema = "dbo", string sourceSchema = "dbo", SqlConnection sqlConn = null, bool isAppend = true, int primaryKey = 0)
        {
            if (sqlConn == null)
            {
                var session = new Session();

                if (!session.IsConnected)
                    session.Connect();

                sqlConn = new SqlConnection(session.ConnectionString.ToString());
            }

            if (sqlConn.ConnectionString.ToString() == "")
                return "";

            if (sqlConn.State == ConnectionState.Closed)
                sqlConn.Open();

            string sqlScript = "";

            string queryToGetTableNames = "SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE = 'BASE TABLE' AND TABLE_SCHEMA = '" + sourceSchema + "'";
            using (SqlCommand commandToGetTableNames = new SqlCommand(queryToGetTableNames, sqlConn))
            {
                // Execute the queryToGetTableNames and retrieve the table names
                List<string> tableNames = new List<string>();
                using (SqlDataReader reader = commandToGetTableNames.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string tableName = reader.GetString(0);
                        tableNames.Add(tableName);
                    }
                }

                // Output the table names
                foreach (string tableName in tableNames)
                {

                    sqlScript += GetInsertScript(tableName: tableName, sourceDataSource: sourceDataSource, sourceDatabase: sourceDatabase, destinationDataSource: destinationDataSource, destinationDatabase: destinationDatabase, destinationSchema, sourceSchema: sourceSchema, sqlConn: sqlConn, primaryKeyNumber: primaryKey, isAppend: isAppend);

                }
            }


            return sqlScript;
        }



        public static string CreateInsertScript(string sourceDataSource, string sourceDatabase, string destinationDataSource, string destinationDatabase, string[] tableNames, string sqlConnectionString, string sqlScript = null, string destinationSchema = "dbo", string sourceSchema = "dbo", string whereClause = null, int primaryKey=0)
        {
            using (SqlConnection sqlConn = new SqlConnection(sqlConnectionString))
            {
                if (sqlConn.State == ConnectionState.Closed)
                    sqlConn.Open();

                if (sqlScript == null)
                    sqlScript = "";
                else
                    sqlScript += "\r\n\r\n";


                // Output the table names
                foreach (string tableName in tableNames)
                {

                    sqlScript += GetInsertScript(tableName: tableName, sourceDataSource: sourceDataSource, sourceDatabase: sourceDatabase, destinationDataSource: destinationDataSource, destinationDatabase: destinationDatabase, destinationSchema, sourceSchema: sourceSchema, sqlConn: sqlConn, whereClause: whereClause, isAppend: false, primaryKeyNumber: primaryKey);

                }
            }

            return sqlScript;


        }

        public static string GetInsertScript(string tableName, string sourceDataSource, string sourceDatabase, string destinationDataSource, string destinationDatabase, string destinationSchema = "dbo", string sourceSchema = "dbo", SqlConnection sqlConn = null, string whereClause=null, bool isAppend=true, int primaryKeyNumber=0)
        {
            string sqlScript = "";

            DataTable tableSchema = McREAD.Utilities.Database.CFunctions.GetTableSchema(tableName, sqlConn: sqlConn);
            
            string identityColumn="";

            bool tableHasIdentity =  TableHasIdentityColumn(connection: sqlConn, tableName: tableName, out identityColumn);
            
            string sqlScriptToCheckIfTableHasPrimaryKey = "SELECT COUNT(*) AS NumberOfPrimaryKeys FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS WHERE TABLE_NAME = '" + tableName + "' AND CONSTRAINT_TYPE = 'PRIMARY KEY'";

            using (SqlCommand commandToCheckIfTableHasPrimaryKeys = new SqlCommand(sqlScriptToCheckIfTableHasPrimaryKey, sqlConn))
            {
                object res = commandToCheckIfTableHasPrimaryKeys.ExecuteScalar();
                if (res != null)
                {
                    if (res is int)
                        if ((int)res > 0)
                        {
                            #region "update"
                            //  string sqlIdenityInsertScript = "SET IDENTITY_INSERT [" + destinationDatabase + "].[" + destinationSchema + "].[" + childTableName + "] ON \r\n";

                            string SQLscript = "INSERT INTO [" + destinationDataSource.Trim() + "].[" + destinationDatabase + "].[" + destinationSchema + "].[" + tableName + "] ";


                            var selectedRows = from info in tableSchema.AsEnumerable()
                                               select new
                                               {
                                                   TableCatalog = info["TABLE_CATALOG"],
                                                   TableSchema = info["TABLE_SCHEMA"],
                                                   TableName = info["TABLE_NAME"],
                                                   ColumnName = info["COLUMN_NAME"],
                                                   DataType = info["DATA_TYPE"],
                                                  };

                            string SQLupdateScript = "";
                            string SQLupdateScript1 = "";

                            string columnName = "";
                            string primaryKey = "";
                            //  bool hasIdentity = false;


                            foreach (var row in selectedRows)
                            {
                                if (row.ColumnName.ToString() == identityColumn && primaryKeyNumber > 0)
                                {
                                    SQLupdateScript += (SQLupdateScript == string.Empty ? "" : ",") + "[" + row.ColumnName.ToString() + "]";
                                    SQLupdateScript1 += (SQLupdateScript1 == string.Empty ? "" : ",") + $"{primaryKeyNumber}";

                                }
                                else
                                {
                                    columnName = row.ColumnName.ToString();
                                    // Check if the column is a primary key
                                    string query = $"SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE WHERE OBJECTPROPERTY(OBJECT_ID(CONSTRAINT_SCHEMA + '.' + CONSTRAINT_NAME), 'IsPrimaryKey') = 1 AND TABLE_NAME ='" + tableName + "' AND COLUMN_NAME = '" + columnName + "'";

                                    using (SqlCommand command = new SqlCommand(query, sqlConn))
                                    {
                                        command.Parameters.AddWithValue("@TableName", tableName);
                                        command.Parameters.AddWithValue("@ColumnName", columnName);

                                        object result = command.ExecuteScalar();

                                        bool isPrimaryKey = result != null && result.ToString() == columnName;

                                        //  if (!isPrimaryKey)
                                        SQLupdateScript += (SQLupdateScript == string.Empty ? "" : ",") + "[" + columnName + "]";
                                        SQLupdateScript1 += (SQLupdateScript1 == string.Empty ? "" : ",") + "[" + columnName + "]";

                                        if (isPrimaryKey)
                                            primaryKey += (primaryKey == string.Empty ? "" : ",") + "[" + columnName + "]";

                                    }
                                }
                            }

                            // if (hasIdentity)
                            //   sqlScript += sqlIdenityInsertScript;
                            if (primaryKeyNumber == 0)
                            {
                               // sqlScript += SQLscript + $"({SQLupdateScript}) \r\nSELECT {SQLupdateScript} \r\nFROM [{sourceDataSource.Trim()}].[{sourceDatabase}].[{sourceSchema}].[{tableName}];";
                                sqlScript += SQLscript + $"({SQLupdateScript}) \r\nSELECT {SQLupdateScript} \r\n FROM [{tableName}]";
                            }
                            else
                            {
                              //  sqlScript += SQLscript + $"( { SQLupdateScript}) \r\n SELECT {SQLupdateScript1}\r\n FROM [{sourceDataSource.Trim()}].[{sourceDatabase}].[{sourceSchema}].[{tableName}];";
                                sqlScript += SQLscript + $"({SQLupdateScript}) \r\n SELECT {SQLupdateScript1} \r\n FROM [{tableName}]";

                            }
                            if (primaryKeyNumber == 0)
                                if (!string.IsNullOrEmpty(primaryKey) && isAppend)
                                    sqlScript += "\r\n WHERE (" + primaryKey + ") NOT IN (SELECT " + primaryKey + " FROM [" + destinationDataSource.Trim() + "].[" + destinationDatabase + "].[" + destinationSchema + "].[" + tableName + "])";

                            if (!string.IsNullOrEmpty(whereClause))
                            {
                                if (!string.IsNullOrEmpty(primaryKey) && isAppend)
                                    sqlScript += " AND " + whereClause;
                                else
                                    sqlScript += " WHERE " + whereClause;
                            }

                            sqlScript += ";\r\n";

                            //  if (hasIdentity)
                            //      sqlScript += "SET IDENTITY_INSERT [" + destinationDatabase + "].[" + destinationSchema + "].[" + childTableName + "] OFF ";

                            sqlScript += " \r\n\r\n";

                            #endregion "update"
                        }
                        else
                        {

                        }
                }
            }

            return sqlScript;
        }

        public static string GetInsertParameters(string tableName, string sourceDataSource, string sourceDatabase, string destinationDataSource, string destinationDatabase, out SqlCommand insertCommand, string destinationSchema = "dbo", string sourceSchema = "dbo", SqlConnection sqlConn = null, string whereClause = null)
        {
            string sqlScript = "";
            string insertScript = "";

            insertCommand = new SqlCommand();

            insertCommand.Connection = sqlConn;

            DataTable tableSchema = McREAD.Utilities.Database.CFunctions.GetTableSchema(tableName, sqlConn: sqlConn);

            string sqlScriptToCheckIfTableHasPrimaryKey = "SELECT COUNT(*) AS NumberOfPrimaryKeys FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS WHERE TABLE_NAME = '" + tableName + "' AND CONSTRAINT_TYPE = 'PRIMARY KEY'";

            using (SqlCommand commandToCheckIfTableHasPrimaryKeys = new SqlCommand(sqlScriptToCheckIfTableHasPrimaryKey, sqlConn))
            {
                object res = commandToCheckIfTableHasPrimaryKeys.ExecuteScalar();
                if (res != null)
                {
                    if (res is int)
                        if ((int)res > 0)
                        {
                            #region "update"

                            string SQLscript = $"INSERT INTO [{destinationDatabase}].[{destinationSchema}].[{tableName}] ";

                            var selectedRows = from info in tableSchema.AsEnumerable()
                                               select new
                                               {
                                                   TableCatalog = info["TABLE_CATALOG"],
                                                   TableSchema = info["TABLE_SCHEMA"],
                                                   TableName = info["TABLE_NAME"],
                                                   ColumnName = info["COLUMN_NAME"],
                                                   DataType = info["DATA_TYPE"]
                                               };

                            string columnNames = "";
                            string parameterNames = "";
                            string columnName = "";
                            string primaryKey = "";

                            foreach (var row in selectedRows)
                            {
                                columnName = row.ColumnName.ToString();

                                // Check if the column is a primary key
                                string query = $"SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE WHERE OBJECTPROPERTY(OBJECT_ID(CONSTRAINT_SCHEMA + '.' + CONSTRAINT_NAME), 'IsPrimaryKey') = 1 AND TABLE_NAME ='" + tableName + "' AND COLUMN_NAME = '" + columnName + "'";

                                using (SqlCommand command = new SqlCommand(query, sqlConn))
                                {
                                    SqlParameter param = new SqlParameter();
                                    param.ParameterName = "@"+columnName;
                                    PutDataType(ref param, row.DataType.ToString());


                                    insertCommand.Parameters.Add(param);

                                    command.Parameters.AddWithValue("@TableName", tableName);
                                    command.Parameters.AddWithValue("@ColumnName", columnName);

                                    object result = command.ExecuteScalar();

                                    bool isPrimaryKey = result != null && result.ToString() == columnName;

                                    //  if (!isPrimaryKey)
                                    columnNames += (columnNames == string.Empty ? "" : ",") + "[" + columnName + "]";

                                    parameterNames += (parameterNames == string.Empty ? "" : ",") + "@" + columnName;


                                    if (isPrimaryKey)
                                        primaryKey += (primaryKey == string.Empty ? "" : ",") + "[" + columnName + "]";

                                }
                            }

                            // if (hasIdentity)
                            //   sqlScript += sqlIdenityInsertScript;

                            insertScript += SQLscript + "(" + columnNames + ") VALUES (" + parameterNames + ")";

                            insertCommand.CommandText = insertScript;
                            insertCommand.CommandType = CommandType.Text;

                            sqlScript = $"SELECT {columnNames}" + $"\r\nFROM [{sourceDatabase}].[{sourceSchema}].[{tableName}]";

                            if (!string.IsNullOrEmpty(primaryKey))
                                sqlScript += $"\r\n WHERE ({primaryKey}) NOT IN (SELECT {primaryKey} FROM [{destinationDataSource.Trim()}].[{destinationDatabase}].[{destinationSchema}].[{tableName}])";

                            if (!string.IsNullOrEmpty(whereClause))
                            {
                                if (!string.IsNullOrEmpty(primaryKey))
                                    sqlScript += " AND " + whereClause;
                                else
                                    sqlScript += " WHERE " + whereClause;
                            }

                            sqlScript += " \r\n";

                            //  if (hasIdentity)
                            //      sqlScript += "SET IDENTITY_INSERT [" + destinationDatabase + "].[" + destinationSchema + "].[" + childTableName + "] OFF ";

                            sqlScript += " \r\n\r\n";

                            #endregion "update"
                        }
                        else
                        {

                        }
                }
            }

            return sqlScript;
        }


        public static string GetUpdateScript(string tableName, string sourceDataSource, string sourceDatabase, string destinationDataSource, string destinationDatabase, string destinationSchema = "dbo", string sourceSchema = "dbo", SqlConnection sqlConn = null)
        {
            string sqlScript = "";

            DataTable tableSchema = McREAD.Utilities.Database.CFunctions.GetTableSchema(tableName, sqlConn: sqlConn);

            string sqlScriptToCheckIfTableHasPrimaryKey = "SELECT COUNT(*) AS NumberOfPrimaryKeys FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS WHERE TABLE_NAME = '" + tableName + "' AND CONSTRAINT_TYPE = 'PRIMARY KEY'";

            using (SqlCommand commandToCheckIfTableHasPrimaryKeys = new SqlCommand(sqlScriptToCheckIfTableHasPrimaryKey, sqlConn))
            {
                object res = commandToCheckIfTableHasPrimaryKeys.ExecuteScalar();

                if (res != null)
                {
                    if (res is int)
                        if ((int)res > 0)
                        {
                            #region "update"

                            string SQLscript = "UPDATE dest SET ";
                            string sqlScriptToCountIfChangedRows = " SELECT TOP 10 Count(*)  ";

                            var selectedRows = from info in tableSchema.AsEnumerable()
                                               select new
                                               {
                                                   TableCatalog = info["TABLE_CATALOG"],
                                                   TableSchema = info["TABLE_SCHEMA"],
                                                   TableName = info["TABLE_NAME"],
                                                   ColumnName = info["COLUMN_NAME"],
                                                   DataType = info["DATA_TYPE"]
                                               };

                            string SQLupdateScript = "";
                            string SQLupdateScriptPrimary = "";

                            string columnName = "";
                            string primaryKey = "";
                            string whereColumnDataDiffer = "";
                            string whereColumnDataDifferPrimary = "";
                            string innerJoin = "";

                            foreach (var row in selectedRows)
                            {
                                if (!row.DataType.Equals("varbinary"))
                                {
                                    columnName = row.ColumnName.ToString();
                                    // Check if the column is a primary key
                                    string query = $"SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE WHERE OBJECTPROPERTY(OBJECT_ID(CONSTRAINT_SCHEMA + '.' + CONSTRAINT_NAME), 'IsPrimaryKey') = 1 AND TABLE_NAME ='" + tableName + "' AND COLUMN_NAME = '" + columnName + "'";
                                    using (SqlCommand command = new SqlCommand(query, sqlConn))
                                    {
                                        command.Parameters.AddWithValue("@TableName", tableName);
                                        command.Parameters.AddWithValue("@ColumnName", columnName);

                                        object result = command.ExecuteScalar();

                                        bool isPrimaryKey = result != null && result.ToString() == columnName;
                                        if (!isPrimaryKey)
                                        {

                                            SQLupdateScript += (SQLupdateScript == string.Empty ? "" : ",") + " dest.[" + columnName + "]= source.[" + columnName + "]";
                                            whereColumnDataDiffer += (whereColumnDataDiffer == string.Empty ? "" : " OR ") + $" source.[{columnName}] " + (!row.DataType.ToString().Contains("money") && !row.DataType.ToString().Contains("int") && !row.DataType.ToString().Contains("datetime") && !row.DataType.ToString().Contains("bit") && !row.DataType.ToString().Contains("decimal") ? " COLLATE Latin1_General_CI_AS " : "") + " <> dest.[" + columnName + "]" + (!row.DataType.ToString().Contains("money") && !row.DataType.ToString().Contains("int") && !row.DataType.ToString().Contains("int") && !row.DataType.ToString().Contains("datetime") && !row.DataType.ToString().Contains("bit") && !row.DataType.ToString().Contains("decimal") ? " COLLATE Latin1_General_CI_AS " : "");

                                        }
                                        else
                                        {
                                            var primKey = primaryKey;
                                            primaryKey += (primaryKey == string.Empty ? "" : " AND ") + " dest.[" + columnName + "] " + (!row.DataType.ToString().Contains("money") && !row.DataType.ToString().Contains("int") && !row.DataType.ToString().Contains("datetime") && !row.DataType.ToString().Contains("bit") && !row.DataType.ToString().Contains("decimal") ? " COLLATE Latin1_General_CI_AS " : "") + "= dest.[" + columnName + "]" + (!row.DataType.ToString().Contains("money") && !row.DataType.ToString().Contains("int") && !row.DataType.ToString().Contains("datetime") && !row.DataType.ToString().Contains("bit") && !row.DataType.ToString().Contains("decimal") ? " COLLATE Latin1_General_CI_AS " : "");
                                            innerJoin += (primKey == string.Empty ? "" : " AND ") + " dest.[" + columnName + "] " + (!row.DataType.ToString().Contains("money") && !row.DataType.ToString().Contains("int") && !row.DataType.ToString().Contains("int") && !row.DataType.ToString().Contains("datetime") && !row.DataType.ToString().Contains("bit") && !row.DataType.ToString().Contains("decimal") ? " COLLATE Latin1_General_CI_AS " : "") + " = source.[" + columnName + "]" + (!row.DataType.ToString().Contains("money") && !row.DataType.ToString().Contains("int") && !row.DataType.ToString().Contains("datetime") && !row.DataType.ToString().Contains("bit") && !row.DataType.ToString().Contains("decimal") ? " COLLATE Latin1_General_CI_AS " : "");
                                            SQLupdateScriptPrimary += (SQLupdateScriptPrimary == string.Empty ? "" : ",") + " dest.[" + columnName + "]= source.[" + columnName + "]";
                                            whereColumnDataDifferPrimary += (whereColumnDataDifferPrimary == string.Empty ? "" : " AND ") + " source.[" + columnName + "] " + (!row.DataType.ToString().Contains("money") && !row.DataType.ToString().Contains("int") && !row.DataType.ToString().Contains("int") && !row.DataType.ToString().Contains("datetime") && !row.DataType.ToString().Contains("bit") && !row.DataType.ToString().Contains("decimal") ? " COLLATE Latin1_General_CI_AS " : "") + " <> dest.[" + columnName + "]" + (!row.DataType.ToString().Contains("money") && !row.DataType.ToString().Contains("int") && !row.DataType.ToString().Contains("datetime") && !row.DataType.ToString().Contains("bit") && !row.DataType.ToString().Contains("decimal") ? " COLLATE Latin1_General_CI_AS " : "");

                                        }

                                    }

                                }
                            }


                            if (SQLupdateScript != string.Empty)
                            {
                                 if (!string.IsNullOrEmpty(innerJoin))
                                {
                                    sqlScriptToCountIfChangedRows +=    "\r\n FROM [" + destinationDataSource.Trim() + "].[" + destinationDatabase + "].[" + destinationSchema + "].[" + tableName + "] as dest ";

                                    sqlScriptToCountIfChangedRows +=   $"\r\n INNER JOIN [{sourceDatabase}].[{sourceSchema}].[{tableName}] AS source ON {innerJoin}";
                                }

                                if (!string.IsNullOrEmpty(whereColumnDataDiffer))
                                    sqlScriptToCountIfChangedRows +=   "\r\n WHERE " + whereColumnDataDiffer;


                                using (SqlCommand commandToCountChangeRows = new SqlCommand(sqlScriptToCountIfChangedRows, sqlConn))
                                {
                                    commandToCountChangeRows.CommandTimeout = 60;
                                    try
                                    {
                                        int affectedRows = Convert.ToInt32(commandToCountChangeRows.ExecuteScalar());
                                        if (affectedRows > 0)
                                        {
                                            sqlScript += SQLscript + SQLupdateScript;

                                            if (!string.IsNullOrEmpty(innerJoin))
                                            {
                                                sqlScript += "\r\n FROM [" + destinationDataSource.Trim() + "].[" + destinationDatabase + "].[" + destinationSchema + "].[" + tableName + "] as dest ";

                                                sqlScript += $"\r\n INNER JOIN [{sourceDatabase}].[{sourceSchema}].[{tableName}] AS source ON {innerJoin}";
                                            }

                                            if (!string.IsNullOrEmpty(whereColumnDataDiffer))
                                                sqlScript += "\r\n WHERE " + whereColumnDataDiffer;

                                            sqlScript += " \r\n\r\n";

                                        }
                                    }
                                    catch (SqlException ex) when (ex.Number == -2)
                                    {
                                        throw ex; // Re-throw the timeout exception to catch it in the outer catch block
                                    }
                                  
                                }
                            }
                            else
                            {


                            }

               
                            #endregion "update"
                        }
                        else
                        {

                        }
                }
            }



            return sqlScript;
        }


        public static void PopulateXPDataViewProperties(this XPDataView xpdv, DataTable tableDefs)
        {
            if (tableDefs == null)
                return;

            var selectedRows = from info in tableDefs.AsEnumerable()
                               select new
                               {
                                   TableCatalog = info["TABLE_CATALOG"],
                                   TableSchema = info["TABLE_SCHEMA"],
                                   TableName = info["TABLE_NAME"],
                                   ColumnName = info["COLUMN_NAME"],
                                   DataType = info["DATA_TYPE"]
                               };

            foreach (var row in selectedRows)
            {

                DataViewProperty dvp = new DataViewProperty(row.ColumnName.ToString());
                PutDataType(ref dvp, row.DataType.ToString());
                xpdv.Properties.Add(dvp);
            }

            return;

        }



        public static DevExpress.XtraPivotGrid.PivotGridFieldCollection PopulatePivotGridFields(this DevExpress.XtraPivotGrid.PivotGridControl xpdv, DataTable tableDefs)
        {
            if (tableDefs == null)
                return null;

            var selectedRows = from info in tableDefs.AsEnumerable()
                               select new
                               {
                                   TableCatalog = info["TABLE_CATALOG"],
                                   TableSchema = info["TABLE_SCHEMA"],
                                   TableName = info["TABLE_NAME"],
                                   ColumnName = info["COLUMN_NAME"],
                                   DataType = info["DATA_TYPE"]
                               };

            int fieldCounter = 0;
            foreach (var row in selectedRows)
            {
                DevExpress.XtraPivotGrid.DataSourceColumnBinding dataSourceColumnBinding = new DevExpress.XtraPivotGrid.DataSourceColumnBinding();
                dataSourceColumnBinding.ColumnName = row.ColumnName.ToString();

                DevExpress.XtraPivotGrid.PivotGridField dvp = new DevExpress.XtraPivotGrid.PivotGridField();
                dvp.Name = "field" + row.ColumnName.ToString();
                dvp.AreaIndex = fieldCounter;
                dvp.Caption = row.ColumnName.ToString().SplitCamelCase();
                dvp.DataBinding = dataSourceColumnBinding;
                dvp.Options.ShowUnboundExpressionMenu = true;
                dvp.FieldName = row.ColumnName.ToString();
                xpdv.Fields.Add(dvp);
                fieldCounter++;
            }
            foreach (PivotGridField field in xpdv.Fields)
            {
                if (field.FieldName == "Value")
                {
                    field.CellFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
                    field.CellFormat.FormatString = "n2";
                   
                }
            }

            return xpdv.Fields;


        }

        public static DevExpress.XtraPivotGrid.PivotGridFieldCollection PopulatePivotGridFields(this DevExpress.XtraPivotGrid.PivotGridControl xpdv, XPDataView xpDataView)
        {
            if (xpDataView == null)
                return null;

            int fieldCounter = 0;
            foreach (DataViewProperty row in xpDataView.Properties)
            {
                DevExpress.XtraPivotGrid.DataSourceColumnBinding dataSourceColumnBinding = new DevExpress.XtraPivotGrid.DataSourceColumnBinding();
                dataSourceColumnBinding.ColumnName = row.Name.ToString();

                DevExpress.XtraPivotGrid.PivotGridField dvp = new DevExpress.XtraPivotGrid.PivotGridField();
                dvp.Name = "field" + row.Name.ToString();
                dvp.AreaIndex = fieldCounter;
                dvp.Caption = row.Name.ToString().SplitCamelCase();
                dvp.DataBinding = dataSourceColumnBinding;
                dvp.Options.ShowUnboundExpressionMenu = true;
                dvp.FieldName = row.Name.ToString();
                xpdv.Fields.Add(dvp);
                fieldCounter++;
            }
            foreach (PivotGridField field in xpdv.Fields)
            {
                if (field.FieldName == "Value")
                {
                    field.CellFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
                    field.CellFormat.FormatString = "n2";
                }
            }

            return xpdv.Fields;


        }


        //public static DataViewPropertiesCollection PopulateProperties(XPDataView xpdv, SqlDataReader tableDefs)
        //          {
        //              if (tableDefs == null)
        //                  return null;

        //              var selectedRows = from info in tableDefs.AsEnumerable()
        //                                 select new
        //                                 {
        //                                     TableCatalog = info["TABLE_CATALOG"],
        //                                     TableSchema = info["TABLE_SCHEMA"],
        //                                     TableName = info["TABLE_NAME"],
        //                                     ColumnName = info["COLUMN_NAME"],
        //                                     DataType = info["DATA_TYPE"]
        //                                 };

        //              foreach (var row in selectedRows)
        //              {

        //                  DataViewProperty dvp = new DataViewProperty(row.ColumnName.ToString());
        //                  PutDataType(ref dvp, row.DataType.ToString());
        //                  // dvp.ValueType= 
        //                  xpdv.Properties.Add(dvp);
        //                  //Console.WriteLine("{0,-15}{1,-15}{2,-15}{3,-15}{4,-15}", row.TableCatalog,
        //                  //    row.TableSchema, row.TableName, row.ColumnName, row.DataType);
        //              }

        //              return xpdv.Properties;

        //          }
        public static DataViewPropertiesCollection PopulatePropertiesFromStoredProcedure(this XPDataView xpdv, MetaFunction metaFunction)
        {
            foreach (var resultTypes in metaFunction.ResultRowTypes)
            {
                foreach (var column in resultTypes.DataMembers)
                {
                    DataViewProperty dvp = new DataViewProperty(column.Name.ToString());
                    PutDataType(ref dvp, column.Type.ToString());
                    xpdv.Properties.Add(dvp);
                }
            }

            return xpdv.Properties;

        }

        public static string GetFields(XPDataView xpDataView)
        {
            string strFields = "";
            foreach (DataViewProperty item in xpDataView.Properties)
            {
                if (strFields == "")
                    strFields += item.Name.ToString();
                else
                    strFields += ", " + item.Name.ToString();
            }
            return strFields;

        }

        public static void PutDataType(ref DataViewProperty dvp, string dataType)
        {
            if (dataType == "varchar" || dataType == "nvarchar" || dataType == "char" || dataType == "nchar")
                dvp.ValueType = typeof(System.String);
            else if (dataType == "int")
                dvp.ValueType = typeof(System.Int32);
            else if (dataType == "bit")
                dvp.ValueType = typeof(bool);
            else if (dataType == "decimal")
                dvp.ValueType = typeof(Decimal);
            else if (dataType == "money")
                dvp.ValueType = typeof(Decimal);
            else if (dataType == "datetime")
                dvp.ValueType = typeof(System.DateTime);
            else if (dataType == "smalldatetime")
                dvp.ValueType = typeof(System.DateTime);
            else
                dvp.ValueType = typeof(Object);
        }

        public static void PutDataType(ref SqlParameter dvp, string dataType)
        {
            if (dataType == "varchar" || dataType == "nvarchar" || dataType == "char" || dataType == "nchar")
                dvp.DbType = DbType.String;
            else if (dataType == "int")
                dvp.DbType = DbType.Int32;
            else if (dataType == "bit")
                dvp.DbType = DbType.Boolean;
            else if (dataType == "decimal")
                dvp.DbType = DbType.Decimal;
            else if (dataType == "money")
                dvp.DbType = DbType.Currency;
            else if (dataType == "datetime")
                dvp.DbType = DbType.DateTime;
            else if (dataType == "smalldatetime")
                dvp.DbType = DbType.DateTime2;
            else
                dvp.DbType = DbType.Byte;
        }



        public static Session SetDefaultDataLayer(string serverName, string dbName, string dbUserName, string dbPassword, out ConnectionProviderSql DatabaseConnectionProvider, string DB_Engine = "MSSQL", bool IsDefault = true, int Timeout = 0, bool IsSafeThreadLayer = false, XPDictionary xpDictionary = null, bool IsTrustServerCertificate=false, bool IsEncrypt = false)
        {
            DatabaseConnectionProvider = null;
            try
            {
                Session session;


                if (!IsDefault)
                    session = new Session();
                if (Timeout > 0)
                    DevExpress.Xpo.DB.ConnectionProviderSql.GlobalDefaultCommandTimeout = (int)TimeSpan.FromMinutes(Timeout).TotalSeconds;
                IDbConnection dbConnection = null;
                string sqlConn = ""; //essageBox.Show(global::Enterprise.UI.Properties.Settings.Default.EnterpriseConnectionString.ToString());
                //object sqlConnectionString = null;
                switch (DB_Engine.ToUpper())
                {
                    case "MSSQL":
                        sqlConn = DevExpress.Xpo.DB.MSSqlConnectionProvider.GetConnectionString(@serverName, @dbUserName, @dbPassword, @dbName);
                        //MessageBox.Show(sqlConn);
                        if (IsTrustServerCertificate)
                           sqlConn += ";TrustServerCertificate=true";
                        if (IsEncrypt)
                            sqlConn += ";Encrypt=true";
                        sqlConn += ";MultipleActiveResultSets = True;";

                        break;
                    case "ACCESS":
                        sqlConn = DevExpress.Xpo.DB.AccessConnectionProvider.GetConnectionString(@dbName, @dbUserName, @dbPassword);
                        dbConnection = new System.Data.OleDb.OleDbConnection(sqlConn);
                        break;
                    case "MYSQL":
                        sqlConn = DevExpress.Xpo.DB.MySqlConnectionProvider.GetConnectionString(@serverName, @dbUserName, @dbPassword, @dbName);
                        break;
                    case "ORACLE":
                        sqlConn = DevExpress.Xpo.DB.OracleConnectionProvider.GetConnectionString(@serverName, @dbUserName, @dbPassword);
                        break;
                    case "ASA":
                        sqlConn = DevExpress.Xpo.DB.AsaConnectionProvider.GetConnectionString(serverName, @dbName, @dbUserName, @dbPassword);
                        break;
                    case "ASE":
                        sqlConn = DevExpress.Xpo.DB.AseConnectionProvider.GetConnectionString(serverName, @dbName, @dbUserName, @dbPassword);
                        break;
                    case "ADVANTAGE":
                        sqlConn = DevExpress.Xpo.DB.AdvantageConnectionProvider.GetConnectionString(@dbName, @dbUserName, @dbPassword);
                        break;
                    case "FIREBIRD":
                        sqlConn = DevExpress.Xpo.DB.FirebirdConnectionProvider.GetConnectionString(@serverName, @dbUserName, @dbPassword, @dbName);
                        break;
                    case "DB2":
                        sqlConn = DevExpress.Xpo.DB.DB2ConnectionProvider.GetConnectionString(@serverName, @dbName, @dbUserName, @dbPassword);
                        break;
                    case "POSTGRESQL":
                        sqlConn = DevExpress.Xpo.DB.PostgreSqlConnectionProvider.GetConnectionString(@serverName, @dbUserName, @dbPassword, @dbName);
                        break;
                    case "VISTADB":
                        sqlConn = DevExpress.Xpo.DB.VistaDBConnectionProvider.GetConnectionString(@dbName, @dbPassword);
                        break;
                    case "SQLITE":
                        sqlConn = DevExpress.Xpo.DB.SQLiteConnectionProvider.GetConnectionString(@dbName, @dbPassword);
                        break;

                }
                if (sqlConn != "")
                {
                    if (!IsDefault)
                    {
                        session = new Session();
                        if (dbConnection != null)
                        {
                            var SqlConnOrig = new Session().ConnectionString;
                            var dataLayer = XpoDefault.GetDataLayer(sqlConn, AutoCreateOption.SchemaOnly);
                            session.Connection = dataLayer.Connection;
                            XpoDefault.DataLayer = XpoDefault.GetDataLayer(SqlConnOrig, AutoCreateOption.DatabaseAndSchema);
                            //XpoDefault.DataLayer = GetDataLayer(SqlConnOrig); // AutoCreateOption.DatabaseAndSchema);
                        }
                        else
                        {
                            session.Connection = new SqlConnection();
                            SqlConnectionStringBuilder sConnectionString = new SqlConnectionStringBuilder();
                            sConnectionString.Password = dbPassword;
                            sConnectionString.UserID = dbUserName;
                            if (serverName != null)
                                sConnectionString.DataSource = serverName;
                            sConnectionString.InitialCatalog = dbName;
                            sConnectionString.ConnectTimeout = 1000;
                            if (IsTrustServerCertificate)
                                sConnectionString.TrustServerCertificate = true;
                            if (IsEncrypt)
                                sConnectionString.Encrypt = true;

                            session.Connection = new SqlConnection(sConnectionString.ConnectionString);
                        }

                        //if (DatabaseConnectionProvider != null)
                        //{
                        switch (DB_Engine.ToUpper())
                        {
                            case "MSSQL":
                                DatabaseConnectionProvider = (XpoDefault.DataLayer as ThreadSafeDataLayer).ConnectionProvider as MSSqlConnectionProvider;
                                break;
                            case "ACCESS":
                                DatabaseConnectionProvider = (XpoDefault.DataLayer as SimpleDataLayer).ConnectionProvider as DevExpress.Xpo.DB.AccessConnectionProvider;

                                break;
                            case "MYSQL":
                                DatabaseConnectionProvider = (XpoDefault.DataLayer as SimpleDataLayer).ConnectionProvider as DevExpress.Xpo.DB.MySqlConnectionProvider;

                                break;
                            case "ORACLE":
                                DatabaseConnectionProvider = (XpoDefault.DataLayer as SimpleDataLayer).ConnectionProvider as DevExpress.Xpo.DB.OracleConnectionProvider;

                                break;
                            case "ASA":
                                DatabaseConnectionProvider = (XpoDefault.DataLayer as SimpleDataLayer).ConnectionProvider as DevExpress.Xpo.DB.AsaConnectionProvider;
                                break;
                            case "ASE":
                                DatabaseConnectionProvider = (XpoDefault.DataLayer as SimpleDataLayer).ConnectionProvider as DevExpress.Xpo.DB.AseConnectionProvider;
                                break;
                            case "ADVANTAGE":
                                DatabaseConnectionProvider = (XpoDefault.DataLayer as SimpleDataLayer).ConnectionProvider as DevExpress.Xpo.DB.AdvantageConnectionProvider;
                                break;
                            case "FIREBIRD":
                                DatabaseConnectionProvider = (XpoDefault.DataLayer as SimpleDataLayer).ConnectionProvider as DevExpress.Xpo.DB.FirebirdConnectionProvider;
                                break;
                            case "DB2":
                                DatabaseConnectionProvider = (XpoDefault.DataLayer as SimpleDataLayer).ConnectionProvider as DevExpress.Xpo.DB.DB2ConnectionProvider;
                                break;
                            case "POSTGRESQL":
                                DatabaseConnectionProvider = (XpoDefault.DataLayer as SimpleDataLayer).ConnectionProvider as DevExpress.Xpo.DB.PostgreSqlConnectionProvider;
                                break;
                            case "VISTADB":
                                DatabaseConnectionProvider = (XpoDefault.DataLayer as SimpleDataLayer).ConnectionProvider as DevExpress.Xpo.DB.VistaDBConnectionProvider;
                                break;
                            case "SQLITE":
                                DatabaseConnectionProvider = (XpoDefault.DataLayer as SimpleDataLayer).ConnectionProvider as DevExpress.Xpo.DB.SQLiteConnectionProvider;
                                break;

                        }
                        //}


                        if (session.Connection.State == ConnectionState.Closed)
                            session.Connection.Open();
                        return session;
                    }
                    else
                    {
                        XpoDefault.DataLayer = null;
                        if (!IsSafeThreadLayer)
                        {
                            if (XpoDefault.DataLayer == null)
                                XpoDefault.DataLayer = XpoDefault.GetDataLayer(sqlConn, AutoCreateOption.DatabaseAndSchema);
                        }
                        else
                        {
                            //MessageBox.Show(sqlConn);
                            XpoDefault.DataLayer = SetDataLayer(sqlConn, dict: xpDictionary);
                            XpoDefault.Session = null;
                        }
                        //if (DatabaseConnectionProvider != null)
                        //{
                        switch (DB_Engine.ToUpper())
                        {
                            case "MSSQL":
                                {
                                    var test = (XpoDefault.DataLayer as ThreadSafeDataLayer);
                                    if (test != null)
                                        DatabaseConnectionProvider = (XpoDefault.DataLayer as ThreadSafeDataLayer).ConnectionProvider as MSSqlConnectionProvider;
                                    else
                                    {
                                        IDataLayer dl = XpoDefault.DataLayer;

                                       // DatabaseConnectionProvider = (XpoDefault.DataLayer as SimpleDataLayer).ConnectionProvider;// = new MSSqlConnectionProvider;
                                       // DatabaseConnectionProvider = dl as IDataStore;
                                       //DatabaseConnectionProvider = (XpoDefault.DataLayer as SimpleDataLayer).ConnectionProvider as MSSqlConnectionProvider;
                                    }
                                    break;
                                }
                            case "ACCESS":
                                DatabaseConnectionProvider = (XpoDefault.DataLayer as SimpleDataLayer).ConnectionProvider as DevExpress.Xpo.DB.AccessConnectionProvider;

                                break;
                            case "MYSQL":
                                DatabaseConnectionProvider = (XpoDefault.DataLayer as SimpleDataLayer).ConnectionProvider as DevExpress.Xpo.DB.MySqlConnectionProvider;

                                break;
                            case "ORACLE":
                                DatabaseConnectionProvider = (XpoDefault.DataLayer as SimpleDataLayer).ConnectionProvider as DevExpress.Xpo.DB.OracleConnectionProvider;

                                break;
                            case "ASA":
                                DatabaseConnectionProvider = (XpoDefault.DataLayer as SimpleDataLayer).ConnectionProvider as DevExpress.Xpo.DB.AsaConnectionProvider;
                                break;
                            case "ASE":
                                DatabaseConnectionProvider = (XpoDefault.DataLayer as SimpleDataLayer).ConnectionProvider as DevExpress.Xpo.DB.AseConnectionProvider;
                                break;
                            case "ADVANTAGE":
                                DatabaseConnectionProvider = (XpoDefault.DataLayer as SimpleDataLayer).ConnectionProvider as DevExpress.Xpo.DB.AdvantageConnectionProvider;
                                break;
                            case "FIREBIRD":
                                DatabaseConnectionProvider = (XpoDefault.DataLayer as SimpleDataLayer).ConnectionProvider as DevExpress.Xpo.DB.FirebirdConnectionProvider;
                                break;
                            case "DB2":
                                DatabaseConnectionProvider = (XpoDefault.DataLayer as SimpleDataLayer).ConnectionProvider as DevExpress.Xpo.DB.DB2ConnectionProvider;
                                break;
                            case "POSTGRESQL":
                                DatabaseConnectionProvider = (XpoDefault.DataLayer as SimpleDataLayer).ConnectionProvider as DevExpress.Xpo.DB.PostgreSqlConnectionProvider;
                                break;
                            case "VISTADB":
                                DatabaseConnectionProvider = (XpoDefault.DataLayer as SimpleDataLayer).ConnectionProvider as DevExpress.Xpo.DB.VistaDBConnectionProvider;
                                break;
                            case "SQLITE":
                                DatabaseConnectionProvider = (XpoDefault.DataLayer as SimpleDataLayer).ConnectionProvider as DevExpress.Xpo.DB.SQLiteConnectionProvider;
                                break;

                        }
                        // }

                        return new Session();
                    }


                }

            }
            catch (SqlException err)
            {
                System.Windows.Forms.MessageBox.Show(err.Message);
            }

            return null;
        }

        public static IDataLayer GetDataLayer(string serverName, string dbName, string dbUserName, string dbPassword, out ConnectionProviderSql DatabaseConnectionProvider, string DB_Engine = "MSSQL", bool IsDefault = true, int Timeout = 0, bool IsSafeThreadLayer = false, XPDictionary xpDictionary = null, bool IsTrustServerCertificate = false, bool IsEncrypt = false)
        {
            DatabaseConnectionProvider = null;
            try
            {
                IDataLayer dataLayer = null;
                //Session session;


                //if (!IsDefault)
                //    session = new Session();
                if (Timeout > 0)
                    DevExpress.Xpo.DB.ConnectionProviderSql.GlobalDefaultCommandTimeout = (int)TimeSpan.FromMinutes(Timeout).TotalSeconds;
                IDbConnection dbConnection = null;
                string sqlConn = ""; //essageBox.Show(global::Enterprise.UI.Properties.Settings.Default.EnterpriseConnectionString.ToString());
                //object sqlConnectionString = null;
                switch (DB_Engine.ToUpper())
                {
                    case "MSSQL":
                        sqlConn = DevExpress.Xpo.DB.MSSqlConnectionProvider.GetConnectionString(@serverName, @dbUserName, @dbPassword, @dbName);
                        //MessageBox.Show(sqlConn);
                        if (IsTrustServerCertificate)
                            sqlConn += ";TrustServerCertificate=true";
                        if (IsEncrypt)
                            sqlConn += ";Encrypt=true";
                        break;
                    case "ACCESS":
                        sqlConn = DevExpress.Xpo.DB.AccessConnectionProvider.GetConnectionString(@dbName, @dbUserName, @dbPassword);
                        dbConnection = new System.Data.OleDb.OleDbConnection(sqlConn);
                        break;
                    case "MYSQL":
                        sqlConn = DevExpress.Xpo.DB.MySqlConnectionProvider.GetConnectionString(@serverName, @dbUserName, @dbPassword, @dbName);
                        break;
                    case "ORACLE":
                        sqlConn = DevExpress.Xpo.DB.OracleConnectionProvider.GetConnectionString(@serverName, @dbUserName, @dbPassword);
                        break;
                    case "ASA":
                        sqlConn = DevExpress.Xpo.DB.AsaConnectionProvider.GetConnectionString(serverName, @dbName, @dbUserName, @dbPassword);
                        break;
                    case "ASE":
                        sqlConn = DevExpress.Xpo.DB.AseConnectionProvider.GetConnectionString(serverName, @dbName, @dbUserName, @dbPassword);
                        break;
                    case "ADVANTAGE":
                        sqlConn = DevExpress.Xpo.DB.AdvantageConnectionProvider.GetConnectionString(@dbName, @dbUserName, @dbPassword);
                        break;
                    case "FIREBIRD":
                        sqlConn = DevExpress.Xpo.DB.FirebirdConnectionProvider.GetConnectionString(@serverName, @dbUserName, @dbPassword, @dbName);
                        break;
                    case "DB2":
                        sqlConn = DevExpress.Xpo.DB.DB2ConnectionProvider.GetConnectionString(@serverName, @dbName, @dbUserName, @dbPassword);
                        break;
                    case "POSTGRESQL":
                        sqlConn = DevExpress.Xpo.DB.PostgreSqlConnectionProvider.GetConnectionString(@serverName, @dbUserName, @dbPassword, @dbName);
                        break;
                    case "VISTADB":
                        sqlConn = DevExpress.Xpo.DB.VistaDBConnectionProvider.GetConnectionString(@dbName, @dbPassword);
                        break;
                    case "SQLITE":
                        sqlConn = DevExpress.Xpo.DB.SQLiteConnectionProvider.GetConnectionString(@dbName, @dbPassword);
                        break;

                }
                if (sqlConn != "")
                {
                    if (!IsDefault)
                    {
                        //session = new Session();
                        if (dbConnection != null)
                        {
                            var SqlConnOrig = new Session().ConnectionString;
                            //dataLayer = XpoDefault.GetDataLayer(sqlConn, AutoCreateOption.SchemaOnly);
                            //session.Connection = dataLayer.Connection;
                            //dataLayer = XpoDefault.GetDataLayer(SqlConnOrig, AutoCreateOption.DatabaseAndSchema);
                            dataLayer = XpoDefault.GetDataLayer(sqlConn, AutoCreateOption.DatabaseAndSchema);
                            //XpoDefault.DataLayer = GetDataLayer(SqlConnOrig); // AutoCreateOption.DatabaseAndSchema);
                        }
                        else
                        {
                            //session.Connection = new SqlConnection();
                            SqlConnectionStringBuilder sConnectionString = new SqlConnectionStringBuilder();
                            sConnectionString.Password = dbPassword;
                            sConnectionString.UserID = dbUserName;
                            if (serverName != null)
                                sConnectionString.DataSource = serverName;
                            sConnectionString.InitialCatalog = dbName;
                            sConnectionString.ConnectTimeout = 1000;
                            var Connection = new SqlConnection(sConnectionString.ConnectionString);
                        }

                        //if (DatabaseConnectionProvider != null)
                        //{
                        switch (DB_Engine.ToUpper())
                        {
                            case "MSSQL":
                                DatabaseConnectionProvider = (dataLayer as ThreadSafeDataLayer).ConnectionProvider as MSSqlConnectionProvider;
                                break;
                            case "ACCESS":
                                DatabaseConnectionProvider = (dataLayer as SimpleDataLayer).ConnectionProvider as DevExpress.Xpo.DB.AccessConnectionProvider;

                                break;
                            case "MYSQL":
                                DatabaseConnectionProvider = (dataLayer as SimpleDataLayer).ConnectionProvider as DevExpress.Xpo.DB.MySqlConnectionProvider;

                                break;
                            case "ORACLE":
                                DatabaseConnectionProvider = (dataLayer as SimpleDataLayer).ConnectionProvider as DevExpress.Xpo.DB.OracleConnectionProvider;

                                break;
                            case "ASA":
                                DatabaseConnectionProvider = (dataLayer as SimpleDataLayer).ConnectionProvider as DevExpress.Xpo.DB.AsaConnectionProvider;
                                break;
                            case "ASE":
                                DatabaseConnectionProvider = (dataLayer as SimpleDataLayer).ConnectionProvider as DevExpress.Xpo.DB.AseConnectionProvider;
                                break;
                            case "ADVANTAGE":
                                DatabaseConnectionProvider = (dataLayer as SimpleDataLayer).ConnectionProvider as DevExpress.Xpo.DB.AdvantageConnectionProvider;
                                break;
                            case "FIREBIRD":
                                DatabaseConnectionProvider = (dataLayer as SimpleDataLayer).ConnectionProvider as DevExpress.Xpo.DB.FirebirdConnectionProvider;
                                break;
                            case "DB2":
                                DatabaseConnectionProvider = (dataLayer as SimpleDataLayer).ConnectionProvider as DevExpress.Xpo.DB.DB2ConnectionProvider;
                                break;
                            case "POSTGRESQL":
                                DatabaseConnectionProvider = (dataLayer as SimpleDataLayer).ConnectionProvider as DevExpress.Xpo.DB.PostgreSqlConnectionProvider;
                                break;
                            case "VISTADB":
                                DatabaseConnectionProvider = (dataLayer as SimpleDataLayer).ConnectionProvider as DevExpress.Xpo.DB.VistaDBConnectionProvider;
                                break;
                            case "SQLITE":
                                DatabaseConnectionProvider = (dataLayer as SimpleDataLayer).ConnectionProvider as DevExpress.Xpo.DB.SQLiteConnectionProvider;
                                break;

                        }
                        //}


                        // if (session.Connection.State == ConnectionState.Closed)
                        //   session.Connection.Open();
                        return dataLayer; // session;
                    }
                    else
                    {
                        XpoDefault.DataLayer = null;
                        if (!IsSafeThreadLayer)
                        {
                            //if (XpoDefault.DataLayer == null)
                                dataLayer = XpoDefault.GetDataLayer(sqlConn, AutoCreateOption.DatabaseAndSchema);
                        }
                        else
                        {
                            //MessageBox.Show(sqlConn);
                            dataLayer = SetDataLayer(sqlConn, dict: xpDictionary);
                            //XpoDefault.Session = null;
                        }
                        //if (DatabaseConnectionProvider != null)
                        //{
                        switch (DB_Engine.ToUpper())
                        {
                            case "MSSQL":
                                {
                                    var test = (dataLayer as ThreadSafeDataLayer);
                                    if (test != null)
                                        DatabaseConnectionProvider = (dataLayer as ThreadSafeDataLayer).ConnectionProvider as MSSqlConnectionProvider;
                                    else
                                    {
                                        var dl = dataLayer;

                                        // DatabaseConnectionProvider = (XpoDefault.DataLayer as SimpleDataLayer).ConnectionProvider;// = new MSSqlConnectionProvider;
                                       // DatabaseConnectionProvider = dl as IDataStore;
                                         DatabaseConnectionProvider = (XpoDefault.DataLayer as SimpleDataLayer).ConnectionProvider as MSSqlConnectionProvider;
                                    }
                                    break;
                                }
                            case "ACCESS":
                                DatabaseConnectionProvider = (dataLayer as SimpleDataLayer).ConnectionProvider as DevExpress.Xpo.DB.AccessConnectionProvider;

                                break;
                            case "MYSQL":
                                DatabaseConnectionProvider = (dataLayer as SimpleDataLayer).ConnectionProvider as DevExpress.Xpo.DB.MySqlConnectionProvider;

                                break;
                            case "ORACLE":
                                DatabaseConnectionProvider = (dataLayer as SimpleDataLayer).ConnectionProvider as DevExpress.Xpo.DB.OracleConnectionProvider;

                                break;
                            case "ASA":
                                DatabaseConnectionProvider = (dataLayer as SimpleDataLayer).ConnectionProvider as DevExpress.Xpo.DB.AsaConnectionProvider;
                                break;
                            case "ASE":
                                DatabaseConnectionProvider = (dataLayer as SimpleDataLayer).ConnectionProvider as DevExpress.Xpo.DB.AseConnectionProvider;
                                break;
                            case "ADVANTAGE":
                                DatabaseConnectionProvider = (dataLayer as SimpleDataLayer).ConnectionProvider as DevExpress.Xpo.DB.AdvantageConnectionProvider;
                                break;
                            case "FIREBIRD":
                                DatabaseConnectionProvider = (dataLayer as SimpleDataLayer).ConnectionProvider as DevExpress.Xpo.DB.FirebirdConnectionProvider;
                                break;
                            case "DB2":
                                DatabaseConnectionProvider = (dataLayer as SimpleDataLayer).ConnectionProvider as DevExpress.Xpo.DB.DB2ConnectionProvider;
                                break;
                            case "POSTGRESQL":
                                DatabaseConnectionProvider = (dataLayer as SimpleDataLayer).ConnectionProvider as DevExpress.Xpo.DB.PostgreSqlConnectionProvider;
                                break;
                            case "VISTADB":
                                DatabaseConnectionProvider = (dataLayer as SimpleDataLayer).ConnectionProvider as DevExpress.Xpo.DB.VistaDBConnectionProvider;
                                break;
                            case "SQLITE":
                                DatabaseConnectionProvider = (dataLayer as SimpleDataLayer).ConnectionProvider as DevExpress.Xpo.DB.SQLiteConnectionProvider;
                                break;

                        }
                        // }

                        return dataLayer;
                    }


                }

            }
            catch (SqlException err)
            {
                throw err;
            }

            return null;
        }


        public static SqlConnection GetSqlConnection(string serverName, string dbName, string dbUserName, string dbPassword, string DB_Engine = "MSSQL", bool IsDefault = true, int Timeout = 1000, bool IsTrustServerCertificate=false, bool IsEncrypt=false)
        {
            var SQLServerConnection = new SqlConnection();
            SqlConnectionStringBuilder sConnectionString = new SqlConnectionStringBuilder();
            sConnectionString.Password = dbPassword;
            sConnectionString.UserID = dbUserName;
            if (serverName != null)
                sConnectionString.DataSource = serverName;
            sConnectionString.InitialCatalog = dbName;
            sConnectionString.ConnectTimeout = Timeout;
            sConnectionString.TrustServerCertificate = IsTrustServerCertificate;
            sConnectionString.Encrypt = IsEncrypt;
            SQLServerConnection = new SqlConnection(sConnectionString.ConnectionString);

            return SQLServerConnection;
        }


        public static string GetSqlConnectionString(string serverName, string dbName, string dbUserName, string dbPassword, string DB_Engine = "MSSQL", bool IsDefault = true, int Timeout = 1000, bool IsTrustServerCertificate = false, bool IsEncrypt = false)
        {
            var SQLServerConnection = new SqlConnection();
            SqlConnectionStringBuilder sConnectionString = new SqlConnectionStringBuilder();
            sConnectionString.Password = dbPassword;
            sConnectionString.UserID = dbUserName;
            if (serverName != null)
                sConnectionString.DataSource = serverName;
            sConnectionString.InitialCatalog = dbName;
            sConnectionString.ConnectTimeout = Timeout;
            sConnectionString.TrustServerCertificate = IsTrustServerCertificate;
            sConnectionString.Encrypt = IsEncrypt;

            return sConnectionString.ConnectionString;
        }



        /*
        public static IDataLayer GetDataLayer(string serverName, string dbName, string dbUserName, string dbPassword, out object DatabaseConnectionProvider, string DB_Engine = "MSSQL", bool IsDefault = true, int Timeout = 0, XPDictionary xpDictionary = null)
        {
            DatabaseConnectionProvider = null;
            try
            {
                Session session;
                if (!IsDefault)
                    session = new Session();
                if (Timeout > 0)
                    DevExpress.Xpo.DB.ConnectionProviderSql.GlobalDefaultCommandTimeout = (int)TimeSpan.FromMinutes(Timeout).TotalSeconds;
                IDbConnection dbConnection = null;
                string sqlConn = ""; //essageBox.Show(global::Enterprise.UI.Properties.Settings.Default.EnterpriseConnectionString.ToString());
                //object sqlConnectionString = null;
                switch (DB_Engine.ToUpper())
                {
                    case "MSSQL":
                        sqlConn = DevExpress.Xpo.DB.MSSqlConnectionProvider.GetConnectionString(@serverName, @dbUserName, @dbPassword, @dbName);
                        break;
                    case "ACCESS":
                        sqlConn = DevExpress.Xpo.DB.AccessConnectionProvider.GetConnectionString(@dbName, @dbUserName, @dbPassword);
                        dbConnection = new System.Data.OleDb.OleDbConnection(sqlConn);
                        break;
                    case "MYSQL":
                        sqlConn = DevExpress.Xpo.DB.MySqlConnectionProvider.GetConnectionString(@serverName, @dbUserName, @dbPassword, @dbName);
                        break;
                    case "ORACLE":
                        sqlConn = DevExpress.Xpo.DB.OracleConnectionProvider.GetConnectionString(@serverName, @dbUserName, @dbPassword);
                        break;
                    case "ASA":
                        sqlConn = DevExpress.Xpo.DB.AsaConnectionProvider.GetConnectionString(serverName, @dbName, @dbUserName, @dbPassword);
                        break;
                    case "ASE":
                        sqlConn = DevExpress.Xpo.DB.AseConnectionProvider.GetConnectionString(serverName, @dbName, @dbUserName, @dbPassword);
                        break;
                    case "ADVANTAGE":
                        sqlConn = DevExpress.Xpo.DB.AdvantageConnectionProvider.GetConnectionString(@dbName, @dbUserName, @dbPassword);
                        break;
                    case "FIREBIRD":
                        sqlConn = DevExpress.Xpo.DB.FirebirdConnectionProvider.GetConnectionString(@serverName, @dbUserName, @dbPassword, @dbName);
                        break;
                    case "DB2":
                        sqlConn = DevExpress.Xpo.DB.DB2ConnectionProvider.GetConnectionString(@serverName, @dbName, @dbUserName, @dbPassword);
                        break;
                    case "POSTGRESQL":
                        sqlConn = DevExpress.Xpo.DB.PostgreSqlConnectionProvider.GetConnectionString(@serverName, @dbUserName, @dbPassword, @dbName);
                        break;
                    case "VISTADB":
                        sqlConn = DevExpress.Xpo.DB.VistaDBConnectionProvider.GetConnectionString(@dbName, @dbPassword);
                        break;
                    case "SQLITE":
                        sqlConn = DevExpress.Xpo.DB.SQLiteConnectionProvider.GetConnectionString(@dbName, @dbPassword);
                        break;

                }
                if (sqlConn != "")
                {
                    if (!IsDefault)
                    {
                        session = new Session();
                        if (dbConnection != null)
                        {
                            var SqlConnOrig = new Session().ConnectionString;
                            var dataLayer = XpoDefault.GetDataLayer(sqlConn, AutoCreateOption.SchemaOnly);
                            session.Connection = dataLayer.Connection;
                            XpoDefault.DataLayer = XpoDefault.GetDataLayer(SqlConnOrig, xpDictionary, AutoCreateOption.DatabaseAndSchema);

                            //XpoDefault.DataLayer = GetDataLayer(SqlConnOrig); // AutoCreateOption.DatabaseAndSchema);
                        }
                        else
                        {
                            session.Connection = new SqlConnection();
                            SqlConnectionStringBuilder sConnectionString = new SqlConnectionStringBuilder();
                            sConnectionString.Password = dbPassword;
                            sConnectionString.UserID = dbUserName;
                            if (serverName != null)
                                sConnectionString.DataSource = serverName;
                            sConnectionString.InitialCatalog = dbName;
                            sConnectionString.ConnectTimeout = 1000;
                            session.Connection = new SqlConnection(sConnectionString.ConnectionString);
                        }

                        //if (session.Connection.State == ConnectionState.Closed)
                        //    session.Connection.Open();
                        //return session;
                    }
                    else
                    {
                        //  if (XpoDefault.DataLayer == null)
                        // XpoDefault.DataLayer = XpoDefault.GetDataLayer(sourceSqlConnection, AutoCreateOption.DatabaseAndSchema);
                        return SetDataLayer(sqlConn, xpDictionary);

                    }
                }
                switch (DB_Engine.ToUpper())
                {
                    case "MSSQL":
                        DatabaseConnectionProvider = (XpoDefault.DataLayer as ThreadSafeDataLayer).ConnectionProvider as MSSqlConnectionProvider;

                        break;
                    case "ACCESS":
                        DatabaseConnectionProvider = (XpoDefault.DataLayer as SimpleDataLayer).ConnectionProvider as DevExpress.Xpo.DB.AccessConnectionProvider;

                        break;
                    case "MYSQL":
                        DatabaseConnectionProvider = (XpoDefault.DataLayer as SimpleDataLayer).ConnectionProvider as DevExpress.Xpo.DB.MySqlConnectionProvider;

                        break;
                    case "ORACLE":
                        DatabaseConnectionProvider = (XpoDefault.DataLayer as SimpleDataLayer).ConnectionProvider as DevExpress.Xpo.DB.OracleConnectionProvider;

                        break;
                    case "ASA":
                        DatabaseConnectionProvider = (XpoDefault.DataLayer as SimpleDataLayer).ConnectionProvider as DevExpress.Xpo.DB.AsaConnectionProvider;
                        break;
                    case "ASE":
                        DatabaseConnectionProvider = (XpoDefault.DataLayer as SimpleDataLayer).ConnectionProvider as DevExpress.Xpo.DB.AseConnectionProvider;
                        break;
                    case "ADVANTAGE":
                        DatabaseConnectionProvider = (XpoDefault.DataLayer as SimpleDataLayer).ConnectionProvider as DevExpress.Xpo.DB.AdvantageConnectionProvider;
                        break;
                    case "FIREBIRD":
                        DatabaseConnectionProvider = (XpoDefault.DataLayer as SimpleDataLayer).ConnectionProvider as DevExpress.Xpo.DB.FirebirdConnectionProvider;
                        break;
                    case "DB2":
                        DatabaseConnectionProvider = (XpoDefault.DataLayer as SimpleDataLayer).ConnectionProvider as DevExpress.Xpo.DB.DB2ConnectionProvider;
                        break;
                    case "POSTGRESQL":
                        DatabaseConnectionProvider = (XpoDefault.DataLayer as SimpleDataLayer).ConnectionProvider as DevExpress.Xpo.DB.PostgreSqlConnectionProvider;
                        break;
                    case "VISTADB":
                        DatabaseConnectionProvider = (XpoDefault.DataLayer as SimpleDataLayer).ConnectionProvider as DevExpress.Xpo.DB.VistaDBConnectionProvider;
                        break;
                    case "SQLITE":
                        DatabaseConnectionProvider = (XpoDefault.DataLayer as SimpleDataLayer).ConnectionProvider as DevExpress.Xpo.DB.SQLiteConnectionProvider;
                        break;

                }


            }
            catch (SqlException err)
            {
                System.Windows.Forms.MessageBox.Show(err.Message);
            }

            return null;
        }
        */


        public static IDataLayer SetDataLayer(string conn, XPDictionary dict = null)
        {
            try
            {
                //XpoDefault.Session = null;
                //string conn = ConfigurationManager.ConnectionStrings["ConnectionStringName"].ConnectionString;
                // conn = XpoDefault.GetConnectionPoolString(conn);

                //string[] connPart = conn.Split(';');

                //string conn2 = "";

                //foreach (string part in connPart)
                //{
                //    if ((part.Contains("TrustServerCertificate")) || (part.Contains("Encrypt")))
                //    {

                //    }
                //    else
                //    {
                //        conn2 += $"{(conn2 == string.Empty ? "":";")}{part}";
                //    }
                //}
                IDisposable[] objectsToDisposeOnDisconnect;


                IDataStore store = XpoDefault.GetConnectionProvider(conn, AutoCreateOption.DatabaseAndSchema, out objectsToDisposeOnDisconnect);
                if (dict == null)
                {
                    dict = new ReflectionDictionary();
                    var currentDirectory = Environment.CurrentDirectory;
                    var ass = System.Reflection.Assembly.LoadFrom(@currentDirectory + "\\Enterprise.XPO.v19.1.dll");
                    dict.GetDataStoreSchema(ass);
                }
                IDataLayer dl = new ThreadSafeDataLayer(dict, store);

                // XPDictionary dictionary = MetaDataDictionary.GetMetaDataDictionary();
                // XpoDefault.DataLayer = new ThreadSafeDataLayer(dictionary, XpoDefault.GetConnectionProvider(ConnectionString, AutoCreateOption.DatabaseAndSchema));



                //IDataLayer dl = new ThreadSafeDataLayer(store);
                XpoDefault.Session = null;
                return dl;
            }
            catch (Exception err)
            {
                throw err;
            }
        }


        public static IDataLayer GetDataLayer(string conn, XPDictionary dict = null)
        {
            try
            {              
                IDisposable[] objectsToDisposeOnDisconnect;

                IDataStore store = XpoDefault.GetConnectionProvider(conn, AutoCreateOption.DatabaseAndSchema, out objectsToDisposeOnDisconnect);
                
                if (dict == null)
                {
                    dict = new ReflectionDictionary();
                    var currentDirectory = Environment.CurrentDirectory;
                    var ass = System.Reflection.Assembly.LoadFrom(@currentDirectory + "\\Enterprise.XPO.v19.1.dll");
                    dict.GetDataStoreSchema(ass);
                }

                IDataLayer dataLayer = new ThreadSafeDataLayer(dict, store);

                return dataLayer;

            }
            catch (Exception err)
            {
                throw err;
            }
        }


        public static void BackupSqlDatabase(String databaseName, String userName, String password, String serverName, String destinationPath)
        {
            try
            {
                Backup sqlBackup = new Backup();

                sqlBackup.Action = BackupActionType.Database;
                sqlBackup.BackupSetDescription = "ArchiveDataBase:" +
                                                 DateTime.Now.ToShortDateString();
                sqlBackup.BackupSetName = "Archive";

                sqlBackup.Database = databaseName;

                BackupDeviceItem deviceItem = new BackupDeviceItem(destinationPath, DeviceType.File);
                ServerConnection connection = new ServerConnection(serverName, userName, password);
                Server sqlServer = new Server(connection);

                Microsoft.SqlServer.Management.Smo.Database db = sqlServer.Databases[databaseName];

             

                sqlBackup.Initialize = true;
                sqlBackup.Checksum = true;
                sqlBackup.ContinueAfterError = true;

                sqlBackup.Devices.Add(deviceItem);
                sqlBackup.Incremental = false;

                sqlBackup.ExpirationDate = DateTime.Now.AddDays(3);
                sqlBackup.LogTruncation = BackupTruncateLogType.Truncate;

                sqlBackup.FormatMedia = false;

                sqlBackup.SqlBackup(sqlServer);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                throw ex;
            }
        }

        public static string BackupDB(SqlConnection sqlConn, string backupDestinationFilePath, string databaseName, string serverName, string dbUserName, string dbPassword, bool isTrustServerCetificate =true, string description = "", string backupsetName = "Backup")
        {
            try
            {
                ServerConnection serverConnection = new ServerConnection(sqlConn);
                Server sqlServer = new Server(serverConnection);

                if (string.IsNullOrEmpty(backupDestinationFilePath))
                {
                    string backupLocation = sqlServer.Settings.BackupDirectory;

                    backupDestinationFilePath = $"{backupLocation}\\{databaseName}.bak";
                }
                // Console.WriteLine("Backup operation started");
                Microsoft.SqlServer.Management.Smo.Backup backup = new Microsoft.SqlServer.Management.Smo.Backup();
                //Set type of backup to be performed to database
                backup.Action = Microsoft.SqlServer.Management.Smo.BackupActionType.Database;
                backup.BackupSetDescription = $"Backup-{DateTime.Now.ToShortDateString()}";
                //Set the name used to identify a particular backup set.
                backup.BackupSetName = backupsetName;
                //specify the name of the database to back up
                backup.Database = databaseName;
                //Set up the backup device to use filesystem.
                BackupDeviceItem deviceItem = new BackupDeviceItem(
                                                backupDestinationFilePath,
                                                DeviceType.File);
                backup.Devices.Add(deviceItem);

                // Setup a new connection to the data server

                // Server sqlServer = new Server(serverName); // @"SNEHA-PC\SQLEXPRESS");
                //Initialize devices associated with a backup operation.
                backup.Initialize = true;
                backup.Checksum = true;
                backup.ContinueAfterError = true;
                backup.LogTruncation = BackupTruncateLogType.NoTruncate;
                backup.SqlBackup(sqlServer);

                //MessageBox.Show("Backup operation succeeded");
                return backupDestinationFilePath;
            }
            catch (Exception ex)
            {
                throw ex;
                //Console.WriteLine("Backup operation failed");
                //Console.WriteLine(ex.Message);
                //MessageBox.Show(ex.ToString());
            }
           // return string.Empty;
        }

        public static void RestoreDB(string backUpFilePath, string serverName, string databaseName, string dbUserName, string dbPassword, bool isTrustServerCertificate=true)
        {
            try
            {
                SqlConnection sqlConn = GetSqlConnection(serverName: serverName, dbName: databaseName, dbUserName: dbUserName, dbPassword: dbPassword, IsTrustServerCertificate: true, IsEncrypt: false);

                ServerConnection serverConnection = new ServerConnection(sqlConn);
                Server sqlServer = new Server(serverConnection);

                // Specify the database name for the restore
                Microsoft.SqlServer.Management.Smo.Database db = sqlServer.Databases[databaseName];
                string backupLocation = sqlServer.Settings.BackupDirectory;
           
                string restoreFilePath = $"{backupLocation}\\{backUpFilePath}";

                // Get the current file locations
                string dataFilePath = db.FileGroups[0].Files[0].FileName;
                string logFilePath = db.LogFiles[0].FileName;

                // Disconnect existing connections to the database
                db.DatabaseOptions.UserAccess = DatabaseUserAccess.Single;
                db.Alter(TerminationClause.RollbackTransactionsImmediately);

                Restore restore = new Restore();
                restore.Database = databaseName;

                restore.Action = RestoreActionType.Database;
                restore.Devices.AddDevice(restoreFilePath,DeviceType.File);


                restore.ReplaceDatabase = true;
                restore.NoRecovery = false;

                // Specify the destination file locations
                RelocateFile dataFile = new RelocateFile(databaseName, dataFilePath);
                RelocateFile logFile = new RelocateFile(databaseName + "_log", logFilePath);

                // Add the file relocation information to the restore object
                restore.RelocateFiles.Add(dataFile);
                restore.RelocateFiles.Add(logFile);

                restore.SqlRestore(sqlServer);
                MessageBox.Show("Restore operation succeeded");
            }
            catch (Exception ex)
            {
                throw ex;
                // MessageBox.Show(ex.ToString());
            }
        }


    }
}
