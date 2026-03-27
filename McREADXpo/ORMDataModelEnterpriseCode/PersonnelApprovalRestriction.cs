using System;
using DevExpress.Xpo;
using DevExpress.Xpo.Metadata;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
namespace Enterprise.Types.Generated.XPO.Enterprise
{

    public partial class PersonnelApprovalRestriction
    {
        public PersonnelApprovalRestriction() : base(Session.DefaultSession) { }
        public PersonnelApprovalRestriction(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }

        public static PersonnelApprovalRestriction GetByPersonnelIdDocCodeBranchId(int personnelId, string docCode, int v, Session session=null)
        {

            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }


            var c1 = new BinaryOperator("PersonnelId", personnelId, BinaryOperatorType.Equal);
            var c2 = new BinaryOperator("DocCode", docCode, BinaryOperatorType.Equal);
            var c3 = new BinaryOperator("BranchId", v, BinaryOperatorType.Equal);

            var res = new XPCollection(session, typeof(PersonnelApprovalRestriction), GroupOperator.And(c1, c2, c3));
            if (res.Count == 1)
                return res[0] as PersonnelApprovalRestriction;
            else
                return null;
        }
    }

}
