using DevExpress.DataAccess.Sql;
using DevExpress.DataProcessing.InMemoryDataProcessor;
using DevExpress.XtraRichEdit.Import.Html;
using DocumentFormat.OpenXml.Math;
using Microsoft.SqlServer.Management.Smo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace McREAD.Utilities.Database
{
    public static partial class CFunctions
    {
        public static string GetInsertNewScript(string tableName, string columnName, int startingSeed, string whereClause, string sourceDataSource, string sourceDatabase, string destinationDataSource, string destinationDatabase, string sqlConnectionString, string destinationSchema = "dbo", string sourceSchema = "dbo")
        {
            try
            {
                // SqlCommand alterCommand = null;                

                // int identitySeed = GetCurrentIdentitySeed(sqlConnectionString, tableName);

                string sqlUpdate = $"DECLARE @CURRENT_IDENTITY_SEED INT; SET @CURRENT_IDENTITY_SEED = (SELECT IDENT_CURRENT('{tableName}'));\r\n\r\n";

                sqlUpdate += $"SET IDENTITY_INSERT [{destinationDatabase}].[{destinationSchema}].[{tableName}] ON;\r\n";

                using (SqlConnection connection = new SqlConnection(sqlConnectionString))
                {
                    if (connection.State == ConnectionState.Closed)
                        connection.Open();

                    using (var tran = connection.BeginTransaction())
                    {
                        // SetIdentityInsert(databaseName: destinationDatabase, parentTableName: parentTableName, status: true, sqlConn: sqlConnectionString, trans: tran);

                        string sql = $"Select {columnName} FROM {tableName} WHERE {whereClause} ORDER BY {columnName};";

                        using (var command = new SqlCommand(sql, new SqlConnection(sqlConnectionString)))
                        {
                            if (command.Connection.State == ConnectionState.Closed)
                                command.Connection.Open();

                            try
                            {
                                if (command.Connection.State == ConnectionState.Closed)
                                    command.Connection.Open();

                                command.CommandTimeout = 500;

                                SqlDataReader reader = command.ExecuteReader();

                                //loop thru each rows
                                while (reader.Read())
                                {
                                    string currentTransId = reader[columnName].ToString();
                                    //sqlUpdate += $"UPDATE {parentTableName} SET {parentColumnName}={startingSeed} WHERE {parentColumnName}={currentTransId};\r\n";

                                    string insertWhereClause = $"{columnName}={currentTransId}";
                                    string[] tableNames = { $"{tableName}" };


                                    sqlUpdate += CreateInsertScript(sourceDataSource: $"{sourceDataSource}", sourceDatabase: $"{sourceDatabase}", destinationDataSource: $"{destinationDataSource}", destinationDatabase: $"{destinationDatabase}", tableNames: tableNames, sqlScript: "", sqlConnectionString: sqlConnectionString, whereClause: insertWhereClause, primaryKey: startingSeed);


                                    startingSeed += 1;

                                }

                                sqlUpdate += $"SET IDENTITY_INSERT [{destinationDatabase}].[{destinationSchema}].[{tableName}] OFF;\r\n";

                                sqlUpdate += $"DBCC CHECKIDENT ('{tableName}', RESEED, @CURRENT_IDENTITY_SEED);";


                                // insertTrans.Commit();
                                command.Connection.Close();
                                // tran.Commit();

                            }
                            catch (Exception err)
                            {
                                tran.Rollback();

                                SetIdentityInsert(databaseName: destinationDatabase, tableName: tableName, status: false, sqlConn: new SqlConnection(sqlConnectionString), trans: tran);

                                throw err;
                            }
                        }




                        //using (alterCommand = new SqlCommand(sqlUpdate, sqlConnectionString, tran))
                        //{
                        //    try
                        //    {
                        //        if (alterCommand.Connection.State == ConnectionState.Closed)
                        //            alterCommand.Connection.Open();

                        //     //   alterCommand.ExecuteNonQuery();
                        //        alterCommand.Connection.Close();

                        //    }
                        //    catch (Exception err)
                        //    {
                        //        tran.Rollback();

                        //        SetIdentityInsert(databaseName: destinationDatabase, parentTableName: parentTableName, status: false, sqlConn: sqlConnectionString, trans: tran);

                        //        throw err;
                        //    }


                        //}


                        // tran.Commit();
                    }
                    // command.Connection.Close();
                    // tran.Commit();
                }
                return sqlUpdate;

            }
            catch (Exception ex)
            {
                //tran.Rollback();

                Console.WriteLine("Error: " + ex.Message);
                throw ex;
            }
        }

        public static string GetUpdateScript(string parentTableName, string parentColumnName, string childTableName, string childColumnName, int startingSeed, string whereClause, string sourceDataSource, string sourceDatabase, string destinationDataSource, string destinationDatabase, string sqlConnectionString, string destinationSchema = "dbo", string sourceSchema = "dbo")
        {
            try
            {

                SqlCommand alterCommand = null;

                string sqlUpdate = ""; // $"SET IDENTITY_INSERT [{destinationDatabase}].[{destinationSchema}].[{parentTableName}] ON;\r\n";

                using (SqlConnection connection = new SqlConnection(sqlConnectionString))
                {
                    if (connection.State == ConnectionState.Closed)
                        connection.Open();

                    using (var tran = connection.BeginTransaction())
                    {
                        // SetIdentityInsert(databaseName: destinationDatabase, parentTableName: parentTableName, status: true, sqlConn: sqlConnectionString, trans: tran);

                        string sql = $"Select {parentColumnName} FROM {parentTableName} WHERE {whereClause} ORDER BY {parentColumnName};";

                        using (var command = new SqlCommand(sql, new SqlConnection(sqlConnectionString)))
                        {
                            if (command.Connection.State == ConnectionState.Closed)
                                command.Connection.Open();

                            try
                            {
                                if (command.Connection.State == ConnectionState.Closed)
                                    command.Connection.Open();

                                command.CommandTimeout = 500;

                                SqlDataReader reader = command.ExecuteReader();

                                //loop thru each rows
                                while (reader.Read())
                                {
                                    string currentTransId = reader[parentColumnName].ToString();
                                    //sqlUpdate += $"UPDATE {parentTableName} SET {parentColumnName}={startingSeed} WHERE {parentColumnName}={currentTransId};\r\n";

                                    string insertWhereClause = $"{parentColumnName}={currentTransId}";
                                    string[] tableNames = { $"{parentTableName}" };


                                    sqlUpdate += ScanTablesForColumnName(sqlConnectionString: sqlConnectionString, parentTableName: parentTableName, parentColumnName: parentColumnName, childColumnName: childColumnName, primaryKey: Convert.ToInt32(reader[$"{parentColumnName}"]), newPrimaryKey: startingSeed);
                                    // var sqlConn1 = McREAD.Utilities.Database.CFunctions.GetSqlconnection(Program.ServerName, Program.DatabaseName, Program.DBUserName, Program.DBPassword, Timeout: DatabaseConnectionTimeout);
                                    sqlUpdate += "\r\n";

                                    // sqlUpdate += ScanTablesForColumnName(sqlConnectionString: sqlConnectionString, parentTableName: "TransactionLog", parentColumnName: "TransactionId", childColumnName: "TransactionLogId", primaryKey: Convert.ToInt32(reader["TransactionId"]), newPrimaryKey: startingSeed);

                                    startingSeed += 1;

                                }

                                //   sqlUpdate += $"SET IDENTITY_INSERT [{destinationDatabase}].[{destinationSchema}].[{parentTableName}] OFF;\r\n";
                                reader.Close();

                                // insertTrans.Commit();
                                command.Connection.Close();
                                // tran.Commit();

                            }
                            catch (Exception err)
                            {
                                tran.Rollback();

                                SetIdentityInsert(databaseName: destinationDatabase, tableName: parentTableName, status: false, sqlConn: new SqlConnection(sqlConnectionString), trans: tran);

                                throw err;
                            }
                        }




                        //using (alterCommand = new SqlCommand(sqlUpdate, sqlConnectionString, tran))
                        //{
                        //    try
                        //    {
                        //        if (alterCommand.Connection.State == ConnectionState.Closed)
                        //            alterCommand.Connection.Open();

                        //     //   alterCommand.ExecuteNonQuery();
                        //        alterCommand.Connection.Close();

                        //    }
                        //    catch (Exception err)
                        //    {
                        //        tran.Rollback();

                        //        SetIdentityInsert(databaseName: destinationDatabase, parentTableName: parentTableName, status: false, sqlConn: sqlConnectionString, trans: tran);

                        //        throw err;
                        //    }


                        //}


                        // tran.Commit();
                    }
                    // command.Connection.Close();
                    // tran.Commit();
                }
                return sqlUpdate;

            }
            catch (Exception ex)
            {
                //tran.Rollback();

                Console.WriteLine("Error: " + ex.Message);
                throw ex;
            }
        }

        public static int GetCurrentIdentitySeed(string sqlConnectionString, string tableName)
        {
            int currentIdentitySeed = 0;

            using (SqlConnection connection = new SqlConnection(sqlConnectionString))
            {
                connection.Open();

                string identityColumn = "";

                bool tableHasIdentity = TableHasIdentityColumn(connection: connection, tableName: tableName, out identityColumn);

                if (tableHasIdentity)
                {
                    // Query the current identity seed
                    string query = $"SELECT IDENT_CURRENT('{tableName}')";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        object result = command.ExecuteScalar();

                        if (result != DBNull.Value)
                        {
                            // The result is the current identity seed
                            currentIdentitySeed = Convert.ToInt32(result);
                        }
                    }
                }
            }

            return currentIdentitySeed;
        }

        public static int GetCurrentIdentitySeed(SqlConnection sqlConnection, string tableName)
        {
            int currentIdentitySeed = 0;

            using (SqlConnection connection = sqlConnection)
            {
                connection.Open();

                string identityColumn = "";

                bool tableHasIdentity = TableHasIdentityColumn(connection: connection, tableName: tableName, out identityColumn);

                if (tableHasIdentity)
                {
                    // Query the current identity seed
                    string query = $"SELECT IDENT_CURRENT('{tableName}')";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        object result = command.ExecuteScalar();

                        if (result != DBNull.Value)
                        {
                            // The result is the current identity seed
                            currentIdentitySeed = Convert.ToInt32(result);
                        }
                    }
                }
            }

            return currentIdentitySeed;
        }

        public static bool IsTimeoutException(SqlException ex)
        {
            // Check if the exception is a timeout exception
            foreach (SqlError error in ex.Errors)
            {
                if (error.Number == -2) // SQL Server timeout error code
                    return true;
            }
            return false;
        }

        public static bool IsSqlSyntaxValid(string sqlQuery, SqlConnection sqlConnection)
        {
            try
            {
                // Wrap the SQL query with SET PARSEONLY to only check the syntax
                string syntaxCheckQuery = $"SET PARSEONLY ON; {sqlQuery}; SET PARSEONLY OFF;";


                if (sqlConnection.State == ConnectionState.Closed || sqlConnection.State == ConnectionState.Broken)
                    sqlConnection.Open();

                // Execute the syntax check query
                using (SqlCommand command = new SqlCommand(syntaxCheckQuery, sqlConnection))
                {
                    command.ExecuteNonQuery();
                }


                return true; // No syntax errors
            }
            catch (SqlException ex)
            {
                throw;
                // Handle SQL syntax errors
                //MessageBox.Show($"Syntax error in SQL: {ex.Message}");
               // return false;
            }
        }

        public static string GetViewDefinition(SqlConnection sqlConnection, string viewName)
        {
            string viewScript = string.Empty;

            if (sqlConnection.State == ConnectionState.Closed || sqlConnection.State == ConnectionState.Broken)
                sqlConnection.Open();

            // Use sp_helptext stored procedure to retrieve the view definition
            using (SqlCommand command = new SqlCommand("sp_helptext @viewname", sqlConnection))
            {
                command.Parameters.AddWithValue("@viewname", viewName);
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        viewScript += reader.GetString(0) + "\n";
                    }
                }
            }
            return viewScript;
        }


    }
}
