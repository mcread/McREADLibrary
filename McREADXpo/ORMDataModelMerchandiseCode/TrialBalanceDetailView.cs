using System;
using DevExpress.Xpo;
using DevExpress.Xpo.Metadata;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
namespace Enterprise.Types.Generated.XPO.Database
{

    public partial class TrialBalanceDetailView
    {

        public System.Collections.Generic.ICollection<TrialBalanceDetailView> Execsp_GetTrialBalanceDetailIntoObjects(Session session, int trialBalanceId)
        {
            ICollection<TrialBalanceDetailView> result = null;
            try
            {
                result = session.GetObjectsFromSproc<TrialBalanceDetailView>("sp_GetTrialBalanceDetail", new OperandValue(trialBalanceId));
            }
            catch (Exception err)
            {

                throw;
            }


            return result;
        }



        public TrialBalanceDetailView(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
