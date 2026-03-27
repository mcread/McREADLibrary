using System;
using System.Collections.Generic;
using System.Windows.Forms;
using DevExpress.Xpo.DB;

namespace Enterprise.Controls
{
    public static class POS_Functions
    {
        //public static int ExecuteNonQuery(string connectionString, string qry)
        //{
        //    var ASASession = new DevExpress.Xpo.Session();
        //    var ASAConnection = new iAnywhere.Data.SQLAnywhere.SAConnection();
        //    var rowsAffected = 0;
        //    try
        //    {
        //        ASAConnection.ConnectionString = connectionString;
        //        ASASession.Connection = ASAConnection;
        //        ASAConnection.Open();
        //        ASASession.Connect();
        //        rowsAffected = ASASession.ExecuteNonQuery(qry);
        //        ASASession.Disconnect();
        //    }
        //    catch (iAnywhere.Data.SQLAnywhere.SAException err)
        //    {
        //        MessageBox.Show(err.Message);
        //    }

        //    ASASession.Disconnect();
        //    ASAConnection.Close();
        //    ASAConnection.Dispose();
        //    ASASession.Dispose();
        //    return rowsAffected;
        //}


        //public static SelectedData ExecuteQuery(string connectionString, string qry)
        //{
        //    var ASAConnection = new iAnywhere.Data.SQLAnywhere.SAConnection();
        //    var ASASession = new DevExpress.Xpo.Session();
        //    SelectedData result = null;
        //    try
        //    {
        //        ASAConnection.ConnectionString = connectionString;
        //        ASASession.Connection = ASAConnection;
        //        ASAConnection.Open();
        //        ASASession.Connect();
        //        result = ASASession.ExecuteQuery(qry);
        //    }
        //    catch (iAnywhere.Data.SQLAnywhere.SAException err)
        //    {
        //        MessageBox.Show(err.Message);
        //    }

        //    ASASession.Disconnect();
        //    ASAConnection.Close();
        //    ASAConnection.Dispose();
        //    ASASession.Dispose();
        //    return result;
        //}
    }
}
