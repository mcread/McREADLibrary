using System;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
namespace Enterprise.Types.Generated.XPO.Enterprise
{

    public partial class AccessRole
    {
        public static XPCollection GetProgramRoles()
        {
            XPCollection roles = new XPCollection(new Session(), typeof(AccessRole), CriteriaOperator.Parse("Description <> ''"));
            return roles;
        }
        
        public AccessRole() : base(new Session()) { }
        public AccessRole(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
