using System;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
using System.Collections;
using System.Linq;
using System.Text;
using DevExpress.Xpo.DB;

namespace Enterprise.Types.Generated.XPO.Timekeeping
{

    public partial class Office_tk
    {

        public static Office_tk GetByOfficeCode(string OfficeId, Session session = null)
        {
            Office_tk Emp = null;
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            try
            {
                Emp = session.GetObjectByKey(typeof(Office_tk), OfficeId) as Office_tk;
            }
            catch (Exception err)
            {
                Console.WriteLine(err.Message);
            }
            return Emp;
        }


        public static Office_tk GetByDeviceDeptId(int deptId, Session session = null)
        {
            Office_tk office = new Office_tk();

            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            try
            {
                ICollection offices;
              
                string criteria = "DeviceDeptId=" + deptId.ToString();
                SortingCollection sortCollection = new SortingCollection();

                
                offices = session.GetObjects(office.ClassInfo, CriteriaOperator.Parse(criteria), sortCollection, 1, false, true);


                foreach (Office_tk header in offices)
                {
                    office = header;
                }
                return office;
                
            }
            catch (Exception err)
            {
                Console.WriteLine(err.Message);
            }
            return null;
        }


        public static XPCollection GetAllOffices(bool? IsActiveOnly = null, bool VisibleOnly = false, Session session = null)
        {
            try
            {

                if (session == null)
                     { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}


                if (IsActiveOnly == null)
                {
                    BinaryOperator filter1 = new BinaryOperator("IsVisible", VisibleOnly, BinaryOperatorType.Equal);
                    var obj = new XPCollection(session, typeof(Office_tk), filter1);
                    return obj;
                }
                else
                {
                    CriteriaOperator filter = GroupOperator.Combine(GroupOperatorType.And, new BinaryOperator("IsActive",(bool) IsActiveOnly, BinaryOperatorType.Equal), new BinaryOperator("IsVisible", VisibleOnly, BinaryOperatorType.Equal));

                    var obj = new XPCollection(session, typeof(Office_tk), filter);
                    return obj;
                }

              
            }
            catch (Exception err)
            {
                throw err;
            }

            return null;
        }


        public static XPDataView GetOfficesLookup(bool? IsActiveOnly = null, bool VisibleOnly = false, Session session = null)
        {

            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }


            if (IsActiveOnly == null)
            {
                BinaryOperator filter1 = new BinaryOperator("IsVisible", VisibleOnly, BinaryOperatorType.Equal);
                 
            }
            else
            {
                CriteriaOperator filter = GroupOperator.Combine(GroupOperatorType.And, new BinaryOperator("IsActive", (bool)IsActiveOnly, BinaryOperatorType.Equal), new BinaryOperator("IsVisible", VisibleOnly, BinaryOperatorType.Equal));
                      
            }

            XPDataView xpd = null;
            if (Office_tk.GetRowCount() > 0)
            {
                SelectedData resultSet = session.ExecuteQuery("SELECT OfficeName, OfficeCode FROM Office  WHERE (IsActive = 1 ) ORDER BY OfficeName");

                xpd = new XPDataView();
                xpd.AddProperty("OfficeName", typeof(string));
                xpd.AddProperty("OfficeCode", typeof(string));
                xpd.LoadData(resultSet);
            }
            return xpd;
        }

        public static int GetRowCount(Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            var rows = session.ExecuteScalar("Select Count(*) from Office");
            return Convert.ToInt32(rows);
        }
        public Office_tk() : base(new Session()) { }
        public Office_tk(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
