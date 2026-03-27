using System;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
namespace Enterprise.Types.Generated.XPO.Enterprise
{

    public partial class Office
    {

        public static XPCollection GetAllOffices(Session session = null)
        {
            try

            {

                if (session == null)
                     { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}


                //BinaryOperator filter = new BinaryOperator("OfficeCode", officeCode, BinaryOperatorType.Equal);
                //CriteriaOperator filter = GroupOperator.Combine(GroupOperatorType.And, new BinaryOperator("OfficeCode", officeCode, BinaryOperatorType.Equal), new BinaryOperator("IsActive", true, BinaryOperatorType.Equal));

                var obj = new XPCollection(session, typeof(Office));

                return obj;
            }
            catch (Exception err)
            {
                System.Console.Write(err.Message);
            }
            return null;
        }
        public Office(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
