using DevExpress.DataAccess.Native.Data;
using DevExpress.DocumentServices.ServiceModel.DataContracts;
using DevExpress.Xpo;
using DevExpress.Xpo.DB;
using McREAD.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms.Design;

namespace Enterprise.Controls.InheritedControls
{ 
     public class XPDataView : DevExpress.Xpo.XPDataView
    {
        public Session session
        {
            get;
            set;
        }
        public string ViewName
        { 
            get;
            set;
        }
        public string WhereClause
        {
            get;
            set;
        }
        public async void PopulateProperties(bool IsLoadData = true)
        {

            if (!this.IsInDesignMode())
            {

                this.Properties.Clear();
                // this.PopulateProperties(new Session().GetClassInfo(typeof(CashRegisterTransactionDetail)));

                System.Data.DataTable viewTable = await McREAD.Utilities.Database.CFunctions.GetViewSchemaAsync(ViewName, connectionString: Enterprise.Controls.Globals.DefaultSqlConnectionString);
                McREAD.Utilities.Database.CFunctions.PopulateProperties(this, viewTable);
                if (IsLoadData)
                    LoadData();
            }
        }

        public async Task PopulatePropertiesAsync(bool IsLoadData = true)  // Changed from `async void` to `async Task`
        {
            if (!this.IsInDesignMode())
            {
                this.Properties.Clear();

                // Wait for GetViewSchemaAsync to complete before proceeding
                System.Data.DataTable viewTable = await McREAD.Utilities.Database.CFunctions.GetViewSchemaAsync(
                    ViewName,
                    connectionString: Enterprise.Controls.Globals.DefaultSqlConnectionString
                ).ConfigureAwait(false); // Optional: Prevents deadlocks in UI apps

                await  McREAD.Utilities.Database.CFunctions.PopulatePropertiesAsync(this, viewTable);

                if (IsLoadData)
                    LoadData(); // Ensure LoadData() is also async if it does I/O
            }
        }


        public DataViewPropertiesCollection RemoveNonExistentProperties(string viewName)
        {
          var viewTable = McREAD.Utilities.Database.CFunctions.GetViewSchema(ViewName, sqlConn: Enterprise.Controls.Globals.DefaultSqlConnection);
            var newPropertiesCollection = new DataViewPropertiesCollection(this);
            bool IsChangesDetected=false;
            foreach (DataViewProperty property in this.Properties)
            {
                var qry = from tableInfo in viewTable.AsEnumerable()
                          select new { columnName = tableInfo["COLUMN_NAME"] };

                foreach (var row in qry)
                {
                    //if (row.columnName.IsExist=property.Name)
                    //{

                    //}

                }
                    //if (qry.Count() > 0)
                    //{
                    if (viewTable.Columns.Contains(property.Name))
                    {
                        newPropertiesCollection.Add(property);
                    }
                //}
                else
                    IsChangesDetected = true;
            }
            if (IsChangesDetected)
            {
                this.Properties.Clear();
                foreach (DataViewProperty property in newPropertiesCollection)
                {

                    this.Properties.Add(property);
                }
            }

            newPropertiesCollection.Clear();
            newPropertiesCollection = null;

            return this.Properties;

        }
        public  string GetFields(string prefix = null)
        {
            string strFields = "";
            foreach (DataViewProperty item in this.Properties)
            {
                if (strFields == "")
                {
                    if (prefix != null)
                        strFields += prefix + item.Name.ToString();
                    else
                        strFields += item.Name.ToString();
                }
                else
                {
                    if (prefix != null && !item.Name.Contains("."))
                        strFields += ", " + prefix + item.Name.ToString();
                    else
                        strFields += ", " + item.Name.ToString();
                }
            }
            return strFields;

        }

     

        public void LoadData()
        {
            if (!this.IsInDesignMode())
            {
                //this.RemoveNonExistentProperties(ViewName);
                string strSQL = "SELECT " + McREAD.Utilities.MoreFunctions.GetFields(this, ViewName) + " FROM " + ViewName;
                // string strSQL = "SELECT " + McREAD.Utilities.MoreFunctions.GetFields2(ref this as XPDataView, sourceTableOrView: McREAD.Utilities.Database.CFunctions.GetTableSchema("VoucherHeaderView", sqlConn: Globals.DefaultSqlConnection)) + " FROM VoucherHeaderView ";

                if (!string.IsNullOrEmpty(WhereClause))
                    strSQL += " WHERE " + WhereClause;

                if (this.session == null)
                    session = new Session();

                var data = session.ExecuteQuery(strSQL);

                this.LoadData(data);

            }
        }


        public async Task<McREAD.GlobalClasses.OperationResult> LoadDataAsync()
        {
            McREAD.GlobalClasses.OperationResult result = new McREAD.GlobalClasses.OperationResult();

            if (!this.IsInDesignMode())
            {
                try
                {
                    //this.RemoveNonExistentProperties(ViewName);
                    string strSQL = "SELECT DISTINCT " + McREAD.Utilities.MoreFunctions.GetFields(this, ViewName) + " FROM " + ViewName;
                    // string strSQL = "SELECT " + McREAD.Utilities.MoreFunctions.GetFields2(ref this as XPDataView, sourceTableOrView: McREAD.Utilities.Database.CFunctions.GetTableSchema("VoucherHeaderView", sqlConn: Globals.DefaultSqlConnection)) + " FROM VoucherHeaderView ";

                    if (!string.IsNullOrEmpty(WhereClause))
                        strSQL += " WHERE " + WhereClause;

                    if (this.session == null)
                        session = new Session();

                    var data = session.ExecuteQuery(strSQL);

                    this.LoadData(data);
                    result.IsSuccess = true;
                }
                catch (Exception ex)
                {
                    result.IsSuccess = false;
                    result.ErrorMessage = ex.Message;
                }
            }

            return result;

        }




    }
}
