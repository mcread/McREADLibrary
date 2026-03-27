using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Enterprise.Types.GeneratedTypes.XPO;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class CashRegister 
    {
        public static XPCollection GetAll(Session session = null)
        {

            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            // string criteria = "VoucherId=" + VoucherId.ToString();

            return new XPCollection(session, typeof(CashRegister));
        }
        public CashRegister Load(Int32 Id)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, Id) as CashRegister;

        }

        public static CashRegister GetByCashRegisterId(Int32 id, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            return session.GetObjectByKey(typeof(CashRegister), id,true) as CashRegister;

        }

        public static CashRegister GetByTransactionLogId(Int32 TransactionLogId, Session session = null)
        {
            if (session == null)
                session = DevExpress.Xpo.XpoDefault.Session;
            string criteria = "TransactionLogId=" + TransactionLogId.ToString();
            XPCollection CashList = new XPCollection(new Session(), typeof(CashRegister), CriteriaOperator.Parse(criteria));
            if (CashList.Count > 0)
                return CashList[0] as CashRegister;
            return null;
        }

        public void CashIN(Int32 cashRegisterId, Decimal cashInAmount)
        {
            //this.Load(cashRegisterId);
            this.TotalCashIN += cashInAmount;
            this.EndingCashBalance = this.OpeningCashBalance + this.TotalCashIN - this.TotalCashOUT;
            this.LastTransaction = DateTime.Now;
            this.Save();
            this.Reload(); 

            

        }
        public void CashOUT(Int32 cashRegisterId, Decimal cashOutAmount)
        {
            //this.Load(cashRegisterId);
            this.TotalCashOUT += cashOutAmount;
            this.EndingCashBalance = this.OpeningCashBalance + this.TotalCashIN - this.TotalCashOUT;
            this.LastTransaction = DateTime.Now;
            this.Save();
            this.Reload();

        }


    }
}
