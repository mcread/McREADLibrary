using System;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
namespace Enterprise.Types.Generated.XPO.Enterprise
{

    public partial class ReportConfig
    {
        public static XPCollection GetReportConfigs()
        {
            XPCollection roles = new XPCollection(new Session(), typeof(ReportConfig), CriteriaOperator.Parse("Description <> ''"));
            return roles;
        }


        public static XPCollection GetByParentFormName(string formName, Session session = null)
        {

            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            var criteria = new BinaryOperator("ParentForm", formName, BinaryOperatorType.Equal);

            return new XPCollection(session, typeof(ReportConfig), criteria);           
        }

        public ReportConfig() : base(new Session()) { }
        public ReportConfig(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
