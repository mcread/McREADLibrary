using System;
using DevExpress.Xpo;
using DevExpress.Xpo.Metadata;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using Enterprise.Types.Generated.XPO.Timekeeping;
using DevExpress.Xpo.DB;

namespace Enterprise.Types.GeneratedTypes.XPO
{

    public partial class Section
    {

        public static Section GetBySectionId(Int32 SectionId, Session session = null)

        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            return session.GetObjectByKey(typeof(Section), SectionId) as Section;

        }

        public static XPCollection GetAllSections(int companyId, int? departmentId=null, int? divisionId=null, bool IsActiveOnly = true, bool VisibleOnly = false, Session session = null)
        {
            try

            {

                if (session == null)
                { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }


      
                    BinaryOperator filter1 = new BinaryOperator("IsVisible", VisibleOnly, BinaryOperatorType.Equal);
                BinaryOperator filter0 = new BinaryOperator("IsActive", IsActiveOnly, BinaryOperatorType.Equal);
                BinaryOperator filter2 = new BinaryOperator("CompanyId", companyId, BinaryOperatorType.Equal);
             //   BinaryOperator filter3 = new BinaryOperator("DepartmentId", departmentId, BinaryOperatorType.Equal);
              //  BinaryOperator filter4 = new BinaryOperator("DivisionId", divisionId, BinaryOperatorType.Equal);
                var criteria1 = GroupOperator.Combine( GroupOperatorType.And, filter0, filter2);
             //   var criteria1 = GroupOperator.Combine(GroupOperatorType.And, filter1, filter2, filter3, filter4);
                var obj = new XPCollection(session, typeof(Section), criteria1);
                    return obj;
               
            }
            catch (Exception err)
            {
                System.Console.Write(err.Message);
            }
            return null;
        }


        public static XPDataView GetSectionLookupByCompanyId(int CompanyId, Session session = null)
        {

            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            XPDataView xpd = null;
            if (Section.GetRowCount() > 0)
            {
                SelectedData resultSet = session.ExecuteQuery("SELECT Section.SectionName, Section.SectionId FROM Section  WHERE (Section.IsActive = 1 AND CompanyId=" + CompanyId + ") ORDER BY Section.SectionName");

                xpd = new XPDataView();
                xpd.AddProperty("SectionName", typeof(string));
                xpd.AddProperty("SectionId", typeof(int));
                xpd.LoadData(resultSet);
            }
            return xpd;
        }


        public static int GetRowCount()
        {
            var rows = new Session().ExecuteScalar("Select Count(*) from Section");
            return Convert.ToInt32(rows);
        }

    }

}
