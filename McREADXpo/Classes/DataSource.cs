using System;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
using DevExpress.Xpo.DB;

namespace Enterprise.Types.GeneratedTypes.XPO
{

    public partial class DataSource
    {

        public Session Session
        { get; set; }

        public ConnectionProviderSql DefaultDatabaseConnectionProvider
        {
            get;
            set;
        }

        public IDataLayer DataLayer
        {
            get;
            set;
        }

        public static DataSource GetByDataSourceId(int dataSourceId, Session session = null)
        {
            DataSource Emp = null;
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else  { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}}
            try
            {
                Emp = session.GetObjectByKey(typeof(DataSource), dataSourceId) as DataSource;
            }
            catch (Exception err)
            {
                Console.WriteLine(err.Message);
            }
            return Emp;
        }
        public static int GetRowCount(Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else  { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}}
            var rows = session.ExecuteScalar("Select Count(*) from DataSource");
            return Convert.ToInt32(rows);
        }

        public static DataSource GetDefaultDatabase(Session session = null)
        {
            XPCollection entries = null;
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else  { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}}
            try
            {
                BinaryOperator filter = new BinaryOperator("IsDefault",true, BinaryOperatorType.Equal);

                entries = new XPCollection(new Session(), typeof(DataSource), filter);  // CriteriaOperator.Parse("CompoundKeyStruct.EnrollNumber=" + enrollNumber));
                if (entries.Count == 1)
                    return entries[0] as DataSource;
            }
            catch (Exception err)
            {
                Console.WriteLine(err.Message);
            }
            return null;
        }
     public static XPCollection GetDataSources(Session session = null)
        {
            XPCollection entries = null;
            if (session == null)
            {
                if (XpoDefault.Session == null)
                    session = new Session();
                else
                     { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            }
            try
            {
                //BinaryOperator filter = new BinaryOperator("IsDefault",true, BinaryOperatorType.Equal);

                entries = new XPCollection(session,typeof(DataSource)); // CriteriaOperator.Parse("CompoundKeyStruct.EnrollNumber=" + enrollNumber));
                
            }
            catch (Exception err)
            {
                Console.WriteLine(err.Message);
            }
            return entries;
        }

     

        public DataSource() : base(new Session()) { }
        public DataSource(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
