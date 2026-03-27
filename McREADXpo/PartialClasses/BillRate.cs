using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using DevExpress.Xpo.DB;
using DevExpress.Data.Filtering.Exceptions;

namespace Enterprise.Types.GeneratedTypes.XPO.Billing
{
    public partial class BillRate
    {
        public BillRate Load(Int32 billRateId)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, billRateId) as BillRate;

        }

        public static XPCollection GetActiveRates()
        {
            string criteria = "IsActive=1";
            XPCollection billList = new XPCollection(new Session(), typeof(BillRate), CriteriaOperator.Parse(criteria));
            if (billList.Count > 0)
                return billList;
            else
                return null;
        }



        public static double ComputeBill(double consumption, Subscriber subscriber, Session session)
        {
            if (subscriber == null)
                return 0;

            BillRate rate = null;
            string criteria = "IsActive=1";
            // XPCollection billList = new XPCollection(new Session(), typeof(BillRate), CriteriaOperator.Parse(criteria));
            double charge = 0;
            XPCollection billList;
            if (subscriber.SubscriberClassCode != null && subscriber.WaterSourceCode != null && subscriber.PipeSize != null && subscriber.StatusId!=2)
            {
                billList = BillRate.GetByBranchIdAndSubscriberClassAndWaterSourceAndPipeSize(subscriber.BranchId, subscriber.SubscriberClassCode,subscriber.WaterSourceCode, subscriber.PipeSize, session);


                if (billList.Count > 0)
                {
                    rate = billList[0] as BillRate;
                    charge = Convert.ToDouble(rate.MinimumRate);

                    if (consumption > rate.MinimumConsumption)
                    {
                        //charge += Convert.ToDouble((consumption - rate.MinimumConsumption) * rate.Rate);

                        Double a = Convert.ToDouble(consumption - 10) * Convert.ToDouble(rate.ExcessTen);
                        Double b = Convert.ToDouble(consumption - 20) * Convert.ToDouble(rate.ExcessTwenty);
                        Double c = Convert.ToDouble(consumption - 30) * Convert.ToDouble(rate.ExcessThirty);
                        Double d = Convert.ToDouble(consumption - 40) * Convert.ToDouble(rate.ExcessForty);
                        //e := (consumption-50)* axCharge[XCESS_FIFTY]
                        //f := (consumption-60)* axCharge[XCESS_SIXTY]
                        //g := (consumption-70)* axCharge[XCESS_SEVENTY]
                        //h := (consumption-80)* axCharge[XCESS_EIGHTY]
                        //i := (consumption-90)* axCharge[XCESS_NINETY]
                        double excess = 0;

                        if (consumption >= 00 && consumption <= 10.00)
                            charge = rate.MinimumRate;
                        else if (consumption >= rate.MinimumConsumption + .01 && consumption <= 20.00)
                        {
                            excess = (double)consumption - rate.MinimumConsumption;
                            var chargeExcess10 = (double)excess * (double)rate.ExcessTen;
                            charge = (double)rate.MinimumRate + chargeExcess10;
                        }
                        else if (consumption >= 20.01 && consumption <= 30.00)
                        {
                            excess = consumption - 20;
                            var chargeExcess10 = (double)10 * (double)rate.ExcessTen;
                            var chargeExcess20 = (double)excess * (double)rate.ExcessTwenty;

                            charge = (double)rate.MinimumRate + chargeExcess10 + chargeExcess20;

                        }
                        else if (consumption >= 30.01 && consumption <= 40.00)
                        {
                            excess = consumption - 30;
                            var chargeExcess10 = (double)10 * (double)rate.ExcessTen;

                            var chargeExcess20 = (double)10 * (double)rate.ExcessTwenty;
                            var chargeExcess30 = (double)excess * (double)rate.ExcessThirty;

                            charge = (double)rate.MinimumRate + chargeExcess10 + chargeExcess20 + chargeExcess30;

                        }
                        else if (consumption >= 40.01 && consumption <= 50.0)
                        {
                            excess = consumption - 40;
                            var chargeExcess10 = (double)10 * (double)rate.ExcessTen;

                            var chargeExcess20 = (double)10 * (double)rate.ExcessTwenty;
                            var chargeExcess30 = (double)10 * (double)rate.ExcessThirty;
                            var chargeExcess40 = (double)excess * (double)rate.ExcessForty;
                            charge = (double)rate.MinimumRate + chargeExcess10 + chargeExcess20 + chargeExcess30 + chargeExcess40;

                        }
                        else if (consumption >= 50.01 && consumption <= 60.0)
                        {
                            excess = consumption - 50;
                            var chargeExcess10 = (double)10 * (double)rate.ExcessTen;

                            var chargeExcess20 = (double)10 * (double)rate.ExcessTwenty;
                            var chargeExcess30 = (double)10 * (double)rate.ExcessThirty;
                            var chargeExcess40 = (double)10 * (double)rate.ExcessForty;
                            var chargeExcess50 = (double)excess * (double)rate.ExcessFifty;
                            charge = (double)rate.MinimumRate + chargeExcess10 + chargeExcess20 + chargeExcess30 + chargeExcess40 + chargeExcess50;
                        }
                        else if (consumption >= 60.01)
                        {
                            excess = consumption - 60;
                            var chargeExcess10 = (double)10 * (double)rate.ExcessTen;

                            var chargeExcess20 = (double)10 * (double)rate.ExcessTwenty;
                            var chargeExcess30 = (double)10 * (double)rate.ExcessThirty;
                            var chargeExcess40 = (double)10 * (double)rate.fExcessForty;
                            var chargeExcess50 = (double)10 * (double)rate.ExcessFifty;
                            var chargeExcess60 = (double)excess * (double)rate.ExcessSixty;
                            charge = (double)rate.MinimumRate + chargeExcess10 + chargeExcess20 + chargeExcess30 + chargeExcess40 + chargeExcess50 + chargeExcess60;
                        }
                    }

                    rate = null;
                }


                billList = null;
            }
            return charge;
        }

        public static BillRate GetByBranchId(int branchId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            //string criteria = "BranchId=" + branchId.ToString();
            BinaryOperator filter = new BinaryOperator("BranchId", branchId, BinaryOperatorType.Equal);

            XPCollection BillRateList = new XPCollection(session, typeof(BillRate), filter);

            if (BillRateList.Count > 0)
            {
                return BillRateList[0] as BillRate;
            }
            else
                return null;
        }
        public static BillRate GetByBranchIdWaterSourceCodeSubscriberClassCodePipeSize(int branchId, string waterSourceCode, string subscriberClassCode, int pipeSize, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            CriteriaOperator filter = GroupOperator.And(new BinaryOperator("BranchId", branchId, BinaryOperatorType.Equal),
                new BinaryOperator("WaterSourceCode", waterSourceCode, BinaryOperatorType.Equal),
                new BinaryOperator("SubscriberClassCode", subscriberClassCode, BinaryOperatorType.Equal),
                new BinaryOperator("PipeSize", pipeSize, BinaryOperatorType.Equal));


            XPCollection BillRateList = new XPCollection(session, typeof(BillRate), filter);

            if (BillRateList.Count > 0)
            {
                return BillRateList[0] as BillRate;
            }
            else
                return null;
        }


    }
}
