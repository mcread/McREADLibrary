using System;
using DevExpress.Xpo;
using DevExpress.Xpo.Metadata;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
namespace Enterprise.Types.Generated.XPO.Enterprise.Data
{

    public partial class AccountingPeriod
    {
        public AccountingPeriod() : base(Session.DefaultSession) { }
        public AccountingPeriod(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
