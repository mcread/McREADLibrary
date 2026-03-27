using System;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
namespace Enterprise.Types.Generated.XPO.Enterprise.Payroll
{

    public partial class BonusRate
    {


        public static BonusRate GetByLengthOfServiceAndIncomeId(int Years,Decimal  Months, int Days,string incomeId, Session session=null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            if (Years == 0)
            {
                double daysAsDouble = Convert.ToDouble(Days) / 30;
                double MonthsAsDouble = Convert.ToDouble(Months) + daysAsDouble;
                MonthsAsDouble = Math.Round(MonthsAsDouble, 2);
                string strCriteria1 = MonthsAsDouble.ToString() + " BETWEEN MinimumLengthOfService AND MaximumLengthOfService AND Income_Id='" + incomeId + "'";
                string strCriteria = "SELECT Record_Id, Income_Id, MinimumLengthOfService, MaximumLengthOfService, Percentage, Amount FROM dbo.BonusRate WHERE " + MonthsAsDouble.ToString() + " BETWEEN MinimumLengthOfService AND MaximumLengthOfService AND Income_Id='" + incomeId + "'";
                BonusRate bnus = new BonusRate(session);
                var bonusRateList1 = session.GetObjectsByKeyFromQuery(bnus.ClassInfo, true, strCriteria);
                // string gtype = bonusRateList1.GetType().ToString();
                //var bonusRatelist = new XPCollection(session, typeof(BonusRate), CriteriaOperator.Parse(strCriteria));
                if (bonusRateList1.Count == 1)
                {
                    foreach (BonusRate bns in bonusRateList1)
                    {
                        bnus = bns;
                    }
                    return bnus as BonusRate;
                }
                else
                    return null;
            }
            //else
            //{

            //    double daysAsDouble = Convert.ToDouble(Days) / 30;
            //    double MonthsAsDouble = (Convert.ToDouble(Months) + daysAsDouble) / 12;
            //    double YearsAsDouble = Convert.ToDouble(Years) + MonthsAsDouble;
            //    MonthsAsDouble = Math.Round(MonthsAsDouble, 2);
            //    YearsAsDouble = Math.Round(YearsAsDouble, 2);
            //    string strCriteria1 = YearsAsDouble.ToString() + " BETWEEN MinimumLengthOfService AND MaximumLengthOfService AND Income_Id='" + incomeId + "'";
            //    string strCriteria = "SELECT Record_Id, Income_Id, MinimumLengthOfService, MaximumLengthOfService, Percentage, Amount FROM dbo.BonusRate WHERE " + MonthsAsDouble.ToString() + " BETWEEN MinimumLengthOfService AND MaximumLengthOfService AND Income_Id='" + incomeId + "'";
            //    BonusRate bnus = new BonusRate(session);
            //    var bonusRateList1 = session.GetObjectsByKeyFromQuery(bnus.ClassInfo, true, strCriteria);
            //    // string gtype = bonusRateList1.GetType().ToString();
            //    //var bonusRatelist = new XPCollection(session, typeof(BonusRate), CriteriaOperator.Parse(strCriteria));
            //    if (bonusRateList1.Count == 1)
            //    {
            //        foreach (BonusRate bns in bonusRateList1)
            //        {
            //            bnus = bns;
            //        }

            //        return bnus as BonusRate;
            //    }
            //    else
            //        return null;

            //}
            return null;
        }

        //public static BonusRate GetByLengthOfServiceAndIncomeId(int Years, Decimal Months, int Days, string incomeId, Session session = null)
        //{
        //    if (session == null)
        //         { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

        //    if (Years == 0)
        //    {
        //        string strCriteria = "MinimumLengthOfService =" + Months + " AND Income_Id='" + incomeId + "'";
        //        var bonusRatelist = new XPCollection(session, typeof(BonusRate), CriteriaOperator.Parse(strCriteria));
        //        if (bonusRatelist.Count == 1)
        //            return bonusRatelist[0] as BonusRate;
        //        else
        //            return null;
        //    }
        //    return null;
        //}


        public BonusRate(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
