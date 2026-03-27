using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Xpo.DB;
using DevExpress.Data.Filtering;


namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class CompanyAccountingSetup
    {

        public CompanyAccountingSetup Load(Int32 CompanyId)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, CompanyId) as CompanyAccountingSetup;

        }
        public static CompanyAccountingSetup GetByCompanyId(Int32 CompanyId, Int32 branchId, Session session = null)
        {
            if (session == null)
            { 
                if (XpoDefault.Session == null) 
                    session = new Session(); 
                else 
                    session = XpoDefault.Session; 
            }
            KeyFieldStruct key = new KeyFieldStruct();
            key.CompanyId = CompanyId;
            key.BranchId = branchId;

            return session.GetObjectByKey(typeof(CompanyAccountingSetup), key, true) as CompanyAccountingSetup;

        }
 public static CompanyAccountingSetup GetByBranchId(Int32 BranchId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else  { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}}

            var branch = Branch.GetByBranchId(BranchId, session);
            KeyFieldStruct key = new KeyFieldStruct();
       
            key.CompanyId = branch.CompanyId;
            key.BranchId = branch.BranchId;
            branch = null;
            return session.GetObjectByKey(typeof(CompanyAccountingSetup), key, true) as CompanyAccountingSetup;

        }

        public static int GetRowCount(Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else  { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}}
            var rows = session.ExecuteScalar("Select Count(*) from CompanyAccountingSetup");
            return Convert.ToInt32(rows);
        }

        // Fields...
        private int _OtherAdjustmentsAccountId;

        public int OtherAdjustmentsAccountId
        {
            get
            {
                return _OtherAdjustmentsAccountId;
            }
            set
            {
                SetPropertyValue("OtherAdjustmentsAccountId", ref _OtherAdjustmentsAccountId, value);
            }

        }
        private int _ReservationFeeAccountId;

        public int ReservationFeeAccountId
        {
            get
            {
                return _ReservationFeeAccountId;
            }
            set
            {
                SetPropertyValue("ReservationFeeAccountId", ref _ReservationFeeAccountId, value);
            }
        }

        bool fIsPurchasesToCV;
        public bool IsPurchasesToCV
        {
            get { return fIsPurchasesToCV; }
            set { SetPropertyValue<bool>("IsPurchasesToCV", ref fIsPurchasesToCV, value); }
        }

        //int? fCashPurchasesId;
        //public int? CashPurchasesId
        //{
        //    get { return fCashPurchasesId; }
        //    set { SetPropertyValue<int?>("CashPurchasesId", ref fCashPurchasesId, value); }
        //}

        public bool IsOkForPurchasing()
        {
            bool retVal = false;

          //  if (this.PurchasesTradeId > 0)
                if (this.CashPurchasesId != null)
                   if (this.AccountsPayableId > 0)
                        retVal = true;

            return retVal;
        }

        public bool IsOKForCashTransaction()
        {
            bool retVal = false;
            if (this.CashRegisterBalanceId > 0)
                if (this.CashOnHandId > 0)
                    retVal = true;
            return retVal;
        }
    }
}
