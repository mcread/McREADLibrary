using System;
using System.Collections;
using System.Linq;
using System.Text;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class TrialBalanceHeader
    {
        public TrialBalanceHeader GetByStartEndDate(DateTime startDate, DateTime endDate)
        {
            TrialBalanceHeader tbHeader=null;
           ICollection obj= this.Session.GetObjectsByKeyFromQuery(this.ClassInfo,true, "Select * from TrialBalanceHeader where (TrialBalanceHeader.StartDate = '" + startDate.ToShortDateString() + "' AND TrialBalanceHeader.EndDate = '" + endDate.ToShortDateString() + "')");
           foreach (TrialBalanceHeader  item in obj)
           {
               tbHeader = item;
           }

           return tbHeader;
        }


    }
}
