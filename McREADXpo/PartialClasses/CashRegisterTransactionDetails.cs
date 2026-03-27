using System;
using System.Collections;
using System.Linq;
using System.Text;
using Enterprise.Types.GeneratedTypes.XPO;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using DevExpress.Xpo.DB;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class CashRegisterTransactionDetail
    {

        public static CashRegisterTransactionDetail GetByCashRegisterTransactionDetailId(Int32 id, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            return session.GetObjectByKey(typeof(CashRegisterTransactionDetail), id, true) as CashRegisterTransactionDetail;

        }


        public static XPCollection GetByTransactionLogId(Int32 TransactionLogId, Session session=null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}


            string criteria = "TransactionLogId=" + TransactionLogId.ToString();
             
            

            XPCollection CashRegisterDetailList = new XPCollection(session,typeof(CashRegisterTransactionDetail), CriteriaOperator.Parse(criteria));

            return CashRegisterDetailList;

        }

        public void AddCash(int cashierId, Decimal cashInAmount, ref CashRegister cashRegister, VoucherHeader voucherHeader, Session session=null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            CashRegisterTransactionDetail cashTrans = CashRegisterTransactionDetail.GetByCashRegisterTransactionDetailId(Convert.ToInt32(cashRegister.LastCashRegisterTransactionDetailId), session );
            this.CashIN = cashInAmount;
            if (cashTrans != null)
            {
                this.PreviousCashBalance = cashTrans.NewCashBalance;
                this.CommulativeCashIN += this.CashIN;
                this.CommulativeCashOUT = cashTrans.CommulativeCashOUT;
            }
            else
            {
                this.PreviousCashBalance = 0;
                this.CommulativeCashIN += this.CashIN;
            }
            this.NewCashBalance = (decimal)this.PreviousCashBalance + (decimal)this.CashIN;
            this.CashierId = cashierId;
            this.CashRegisterId = cashRegister.CashRegisterId;
            this.CashType = "cash";
            this.DocumentId = voucherHeader.DocumentId;

            this.Save();
            this.Reload();

            voucherHeader.CashRegisterTransactionEntryID = this.CashRegisterTransactionEntryID;
            voucherHeader.Save();
            voucherHeader.Reload();

            cashRegister.CashIN(cashRegister.CashRegisterId, cashInAmount);
            cashRegister.LastCashRegisterTransactionDetailId = this.CashRegisterTransactionEntryID;
            cashRegister.Save();
            cashRegister.Reload();

        }


        public int DeductCash(int cashierId, Decimal cashOutAmount, ref CashRegister cashRegister, VoucherHeader voucherHeader, Session session=null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            CashRegisterTransactionDetail cashTrans = CashRegisterTransactionDetail.GetByCashRegisterTransactionDetailId(Convert.ToInt32(cashRegister.LastCashRegisterTransactionDetailId), session);
            this.CashOUT = cashOutAmount;
            if (cashTrans != null)
            {
                this.PreviousCashBalance = cashTrans.NewCashBalance;
                // if (this.CommulativeCashOUT)
                this.CommulativeCashOUT += this.CashOUT;
                this.CommulativeCashIN = cashTrans.CommulativeCashIN;
            }
            else
            {
                this.PreviousCashBalance = 0;
                this.CommulativeCashOUT += this.CashOUT;
            }
            this.NewCashBalance = (decimal)this.PreviousCashBalance - (decimal)this.CashOUT;
            this.CashRegisterId = cashRegister.CashRegisterId;
            this.CashierId = cashierId;
            this.CashType = "cash";
            this.DocumentId = voucherHeader.DocumentId;
            this.TransactionLogId = cashRegister.TransactionLogId;
            this.Save();
            this.Reload();

            voucherHeader.CashRegisterTransactionEntryID = this.CashRegisterTransactionEntryID;
            voucherHeader.Save();
            voucherHeader.Reload();

            cashRegister.CashOUT(cashRegister.CashRegisterId, cashOutAmount);
            cashRegister.LastCashRegisterTransactionDetailId = this.CashRegisterTransactionEntryID;

            cashRegister.Save();
            cashRegister.Reload();
            cashTrans = null;
            return this.CashRegisterTransactionEntryID;


        }

        public decimal UpdateBalance(decimal PreviousBalance, decimal PreviousCashIN, decimal PreviousCashOUT)
        {
            this.PreviousCashBalance = PreviousBalance;
            this.CommulativeCashIN = PreviousCashIN + this.CashIN;
            this.CommulativeCashOUT = PreviousCashOUT + this.CashOUT;
            this.NewCashBalance = this.PreviousCashBalance + this.CashIN - this.CashOUT;
            this.Save();
            this.Reload();
            return this.NewCashBalance;

        }

        public static void UpdateCashRegisterSessionBalances(int transactionLogId, Session session=null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}


            XPCollection cashTransDetailList = CashRegisterTransactionDetail.GetByTransactionLogId(Convert.ToInt32(transactionLogId), session);
            if (cashTransDetailList.Count > 0)
            {
                int count = 0;
                decimal previousBalance = 0;
                decimal previousCashIN = 0;
                decimal previousCashOUT = 0;
                int previousLastCashRegisterTransactionEntryId = 0;
                CashRegisterTransactionDetail previousCashTrans = null;

                foreach (CashRegisterTransactionDetail cashTran in cashTransDetailList)
                {
                    if (count == 0)
                    {
                        previousBalance = (decimal)cashTran.NewCashBalance;
                        previousCashIN = (decimal)cashTran.CommulativeCashIN;
                        previousCashOUT = (decimal)cashTran.CommulativeCashOUT;
                        cashTran.LastCashRegisterTransactionEntryId = previousLastCashRegisterTransactionEntryId;
                        previousCashTrans = cashTran;
                        cashTran.Save();
                        cashTran.Reload();
                    }
                    else
                    {
                        previousBalance = cashTran.UpdateBalance(previousBalance, previousCashIN, previousCashOUT);
                        previousCashIN = cashTran.CommulativeCashIN;
                        previousCashOUT = cashTran.CommulativeCashOUT;
                        cashTran.LastCashRegisterTransactionEntryId = previousCashTrans.CashRegisterTransactionEntryID;
                        cashTran.Save();
                        cashTran.Reload();
                        previousCashTrans = cashTran;
                    }

                    count++;
                }

                var cashReg = CashRegister.GetByCashRegisterId(previousCashTrans.CashRegisterId);
                if (cashReg != null)
                    if (cashReg.TransactionLogId == previousCashTrans.TransactionLogId)
                    {
                        cashReg.LastCashRegisterTransactionDetailId = previousCashTrans.CashRegisterTransactionEntryID;                       
                        cashReg.TotalCashIN = previousCashTrans.CommulativeCashIN;
                        cashReg.TotalCashOUT = previousCashTrans.CommulativeCashOUT;
                        cashReg.EndingCashBalance = cashReg.OpeningCashBalance + cashReg.TotalCashIN - cashReg.TotalCashOUT;
                        cashReg.Save();
                        cashReg.Reload();
                    }
            }
        }

        //public CashRegisterTransactionDetail GetByDocumentId(Int32 voucherDetailId, Session session = null)
        //{
        //    if (session == null)
        //        session = DevExpress.Xpo.XpoDefault.Session;
        //    ICollection CashRegisterTransactionDetailsList;
        //    CashRegisterTransactionDetail cashRegisterTransactionDetail = null;
        //    string criteria = "DocumentId=" + voucherDetailId.ToString();
        //    SortingCollection sortCollection = new SortingCollection();

        //    sortCollection.Add(new SortProperty("SalesHeaderId", SortingDirection.Ascending));


        //    CashRegisterTransactionDetailsList = session.GetObjects(this.ClassInfo, CriteriaOperator.Parse(criteria), sortCollection, 1, false, true);

        //    foreach (CashRegisterTransactionDetail header in CashRegisterTransactionDetailsList)
        //    {
        //        cashRegisterTransactionDetail = header;
        //    }
        //    return cashRegisterTransactionDetail;
        //}

        public void CancelEntry(VoucherHeader voucherHeader, Session session=null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            CashRegister cashReg = CashRegister.GetByCashRegisterId(this.CashRegisterId, session );
            cashReg.TotalCashIN -= this.CashIN;
            cashReg.TotalCashOUT -= this.CashOUT;
            cashReg.EndingCashBalance = cashReg.OpeningCashBalance + cashReg.TotalCashIN - cashReg.TotalCashOUT;
            cashReg.Save();
            cashReg.Reload();

            this.CashIN = 0;
            this.CashOUT = 0;
            this.NewCashBalance = this.PreviousCashBalance;
            this.Save();
            this.Reload();

            voucherHeader.CashRegisterTransactionEntryID = null;
            voucherHeader.Save();
            voucherHeader.Reload();
        }

    public void UndoEntry(ref VoucherHeader voucherHeader, Session session=null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            CashRegister cashReg = CashRegister.GetByCashRegisterId(this.CashRegisterId, session );
            cashReg.TotalCashIN -= this.CashIN;
            cashReg.TotalCashOUT -= this.CashOUT;
            cashReg.EndingCashBalance = cashReg.OpeningCashBalance + cashReg.TotalCashIN - cashReg.TotalCashOUT;
            cashReg.Save();
            cashReg.Reload();          

            voucherHeader.CashRegisterTransactionEntryID = null;
            voucherHeader.Save();
            voucherHeader.Reload();

            this.Delete();

        }

        public static CashRegisterTransactionDetail GetByDocumentId(Int32 documentId, Session session = null)
        {
            if (session == null)
                session = new Session();

            string criteria = "DocumentId=" + documentId.ToString();
            XPCollection CashList = new XPCollection(session, typeof(CashRegisterTransactionDetail), CriteriaOperator.Parse(criteria));
            if (CashList.Count > 0)
                return CashList[0] as CashRegisterTransactionDetail;
            return null;
        }
        public static CashRegisterTransactionDetail GetByVoucherDetailId(Int32 voucherDetailId, Session session = null)
        {
            if (session == null)
                session = new Session();

            string criteria = "VoucherDetailId=" + voucherDetailId.ToString();
            XPCollection CashList = new XPCollection(session, typeof(CashRegisterTransactionDetail), CriteriaOperator.Parse(criteria));
            if (CashList.Count > 0)
                return CashList[0] as CashRegisterTransactionDetail;
            return null;
        }

        public static CashRegisterTransactionDetail GetBySalesHeaderId(Int32 SalesHeaderId, Session session = null)
        {
            if (session == null)
                session = new Session();

            string criteria = "SalesHeaderId=" + SalesHeaderId.ToString();
            XPCollection CashList = new XPCollection(session, typeof(CashRegisterTransactionDetail), CriteriaOperator.Parse(criteria));
            if (CashList.Count > 0)
                return CashList[0] as CashRegisterTransactionDetail;
            return null;
        }
    }
}
