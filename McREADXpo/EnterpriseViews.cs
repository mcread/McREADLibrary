/*

*/

/*
*/

using System;
using System.Collections.Generic;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using DevExpress.Xpo.Metadata;
namespace Enterprise.Types.GeneratedTypes.XPO.Views
{

    [NonPersistent]
    public class TrialBalanceDetailByDateRangeView : PersistentBase
    {
        int fAccountId;
        public int AccountId
        {
            get { return fAccountId; }
            set { SetPropertyValue<int>("AccountId", ref fAccountId, value); }
        }
        decimal fDebitSum;
        public decimal DebitSum
        {
            get { return fDebitSum; }
            set { SetPropertyValue<decimal>("DebitSum", ref fDebitSum, value); }
        }
        decimal fCreditSum;
        public decimal CreditSum
        {
            get { return fCreditSum; }
            set { SetPropertyValue<decimal>("CreditSum", ref fCreditSum, value); }
        }
        string fAccountName;
        public string AccountName
        {
            get { return fAccountName; }
            set { SetPropertyValue<string>("AccountName", ref fAccountName, value); }
        }
        string fAccountClassName;
        public string AccountClassName
        {
            get { return fAccountClassName; }
            set { SetPropertyValue<string>("AccountClassName", ref fAccountClassName, value); }
        }
        short fSortOrder;
        public short SortOrder
        {
            get { return fSortOrder; }
            set { SetPropertyValue<short>("SortOrder", ref fSortOrder, value); }
        }
        public TrialBalanceDetailByDateRangeView(Session session) : base(session) { }
        public TrialBalanceDetailByDateRangeView() : base(new Session()) { }
        public TrialBalanceDetailByDateRangeView(Session session, DevExpress.Xpo.Metadata.XPClassInfo classInfo)
            : base(session, classInfo)
        {
            
        }
                                                                                     
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class TrialBalanceDetailView : PersistentBase
    {
        int fAccountId;
        public int AccountId
        {
            get { return fAccountId; }
            set { SetPropertyValue<int>("AccountId", ref fAccountId, value); }
        }
        string fAccountCode;
        public string AccountCode
        {
            get { return fAccountCode; }
            set { SetPropertyValue<string>("AccountCode", ref fAccountCode, value); }
        }
        string fAccountName;
        public string AccountName
        {
            get { return fAccountName; }
            set { SetPropertyValue<string>("AccountName", ref fAccountName, value); }
        }
        string fAccountClassName;
        public string AccountClassName
        {
            get { return fAccountClassName; }
            set { SetPropertyValue<string>("AccountClassName", ref fAccountClassName, value); }
        }
        string fAccountFamilyName;
        public string AccountFamilyName
        {
            get { return fAccountFamilyName; }
            set { SetPropertyValue<string>("AccountFamilyName", ref fAccountFamilyName, value); }
        }
        int fParentAccountId;
        public int ParentAccountId
        {
            get { return fParentAccountId; }
            set { SetPropertyValue<int>("ParentAccountId", ref fParentAccountId, value); }
        }
        string fReportPart;
        public string ReportPart
        {
            get { return fReportPart; }
            set { SetPropertyValue<string>("ReportPart", ref fReportPart, value); }
        }
        short fSortOrder;
        public short SortOrder
        {
            get { return fSortOrder; }
            set { SetPropertyValue<short>("SortOrder", ref fSortOrder, value); }
        }
        decimal fDebit;
        public decimal Debit
        {
            get { return fDebit; }
            set { SetPropertyValue<decimal>("Debit", ref fDebit, value); }
        }
        decimal fCredit;
        public decimal Credit
        {
            get { return fCredit; }
            set { SetPropertyValue<decimal>("Credit", ref fCredit, value); }
        }
        int fDocumentId;
        public int DocumentId
        {
            get { return fDocumentId; }
            set { SetPropertyValue<int>("DocumentId", ref fDocumentId, value); }
        }
        DateTime fStartDate;
        public DateTime StartDate
        {
            get { return fStartDate; }
            set { SetPropertyValue<DateTime>("StartDate", ref fStartDate, value); }
        }
        DateTime fEndDate;
        public DateTime EndDate
        {
            get { return fEndDate; }
            set { SetPropertyValue<DateTime>("EndDate", ref fEndDate, value); }
        }
        int fTrialBalanceId;
        public int TrialBalanceId
        {
            get { return fTrialBalanceId; }
            set { SetPropertyValue<int>("TrialBalanceId", ref fTrialBalanceId, value); }
        }

        int? fCompanyId;
        public int? CompanyId
        {
            get { return fCompanyId; }
            set { SetPropertyValue<int?>("CompanyId", ref fCompanyId, value); }
        }

        int? fBranchId;
        public int? BranchId
        {
            get { return fBranchId; }
            set { SetPropertyValue<int?>("BranchId", ref fBranchId, value); }
        }
        int? fDivisionId;
        public int? DivisionId
        {
            get { return fDivisionId; }
            set { SetPropertyValue<int?>("DivisionId", ref fDivisionId, value); }
        }
        int? fDepartmentId;
        public int? DepartmentId
        {
            get { return fDepartmentId; }
            set { SetPropertyValue<int?>("DepartmentId", ref fDepartmentId, value); }
        }
        int? fSectionId;
        public int? SectionId
        {
            get { return fSectionId; }
            set { SetPropertyValue<int?>("SectionId", ref fSectionId, value); }
        }
        int? fCostCenterId;
        public int? CostCenterId
        {
            get { return fCostCenterId; }
            set { SetPropertyValue<int?>("CostCenterId", ref fCostCenterId, value); }
        }
        string fCostCenterName;
        public string CostCenterName
        {
            get { return fCostCenterName; }
            set { SetPropertyValue<string>("CostCenterName", ref fCostCenterName, value); }
        }

        string fBranchCode;
        public string BranchCode
        {
            get { return fBranchCode; }
            set { SetPropertyValue<string>("BranchCode", ref fBranchCode, value); }
        }

        string fBranchName;
        public string BranchName
        {
            get { return fBranchName; }
            set { SetPropertyValue<string>("BranchName", ref fBranchName, value); }
        }


        string fDivisionCode;
        public string DivisionCode
        {
            get { return fDivisionCode; }
            set { SetPropertyValue<string>("DivisionCode", ref fDivisionCode, value); }
        }

        string fDivisionName;
        public string DivisionName
        {
            get { return fDivisionName; }
            set { SetPropertyValue<string>("DivisionName", ref fDivisionName, value); }
        }


        string fDepartmentCode;
        public string DepartmentCode
        {
            get { return fDepartmentCode; }
            set { SetPropertyValue<string>("DepartmentCode", ref fDepartmentCode, value); }
        }

        string fDepartmentName;
        public string DepartmentName
        {
            get { return fDepartmentName; }
            set { SetPropertyValue<string>("DepartmentName", ref fDepartmentName, value); }
        }


        string fSectionCode;
        public string SectionCode
        {
            get { return fSectionCode; }
            set { SetPropertyValue<string>("SectionCode", ref fSectionCode, value); }
        }

        string fSectionName;
        public string SectionName
        {
            get { return fSectionName; }
            set { SetPropertyValue<string>("SectionName", ref fSectionName, value); }
        }

        int? fAF_SortOrder;
        public int? AF_SortOrder
        {
            get { return fAF_SortOrder; }
            set { SetPropertyValue<int?>("AF_SortOrder", ref fAF_SortOrder, value); }
        }

        int? fAC_SortOrder;
        public int? AC_SortOrder
        {
            get { return fAC_SortOrder; }
            set { SetPropertyValue<int?>("AC_SortOrder", ref fAC_SortOrder, value); }
        }

        string fParentAccount;
        public string ParentAccount
        {
            get { return fParentAccount; }
            set { SetPropertyValue<string>("ParentAccount", ref fParentAccount, value); }
        }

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
        public TrialBalanceDetailView() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    [NonPersistent]
    public class VoucherDetailView : PersistentBase
    {
        int fAccountId;
        public int AccountId
        {
            get { return fAccountId; }
            set { SetPropertyValue<int>("AccountId", ref fAccountId, value); }
        }

        int fBranchId;
        public int BranchId
        {
            get { return fBranchId; }
            set { SetPropertyValue<int>("BranchId", ref fBranchId, value); }
        }

       int fCostCenterId;
        public int CostCenterId
        {
            get { return fCostCenterId; }
            set { SetPropertyValue<int>("CostCenterId", ref fCostCenterId, value); }
        }

        string fAccountCode;
        public string AccountCode
        {
            get { return fAccountCode; }
            set { SetPropertyValue<string>("AccountCode", ref fAccountCode, value); }
        }
        string fAccountName;
        public string AccountName
        {
            get { return fAccountName; }
            set { SetPropertyValue<string>("AccountName", ref fAccountName, value); }
        }
      string fAccountShortName;
        public string AccountShortName
        {
            get { return fAccountShortName; }
            set { SetPropertyValue<string>("AccountShortName", ref fAccountShortName, value); }
        }
        string fAccountClassName;
        public string AccountClassName
        {
            get { return fAccountClassName; }
            set { SetPropertyValue<string>("AccountClassName", ref fAccountClassName, value); }
        }
        string fAccountFamilyName;
        public string AccountFamilyName
        {
            get { return fAccountFamilyName; }
            set { SetPropertyValue<string>("AccountFamilyName", ref fAccountFamilyName, value); }
        }
        int fParentAccountId;
        public int ParentAccountId
        {
            get { return fParentAccountId; }
            set { SetPropertyValue<int>("ParentAccountId", ref fParentAccountId, value); }
        }
        string fReportPart;
        public string ReportPart
        {
            get { return fReportPart; }
            set { SetPropertyValue<string>("ReportPart", ref fReportPart, value); }
        }
        short fSortOrder;
        public short SortOrder
        {
            get { return fSortOrder; }
            set { SetPropertyValue<short>("SortOrder", ref fSortOrder, value); }
        }
        decimal fDebit;
        public decimal Debit
        {
            get { return fDebit; }
            set { SetPropertyValue<decimal>("Debit", ref fDebit, value); }
        }
        decimal fCredit;
        public decimal Credit
        {
            get { return fCredit; }
            set { SetPropertyValue<decimal>("Credit", ref fCredit, value); }
        }
        //int fDocumentId;
        //public int DocumentId
        //{
        //    get { return fDocumentId; }
        //    set { SetPropertyValue<int>("DocumentId", ref fDocumentId, value); }
        //}
        //DateTime fTransactionDate;
        //public DateTime TransactionDate
        //{
        //    get { return fTransactionDate; }
        //    set { SetPropertyValue<DateTime>("TransactionDate", ref fTransactionDate, value); }
        //}
 
        //int fVoucherId;
        //public int VoucherId
        //{
        //    get { return fVoucherId; }
        //    set { SetPropertyValue<int>("VoucherId", ref fVoucherId, value); }
        //}

        public System.Collections.Generic.ICollection<VoucherDetailView> Execsp_GetVoucherDetailIntoObjects(Session session, DateTime date1, DateTime date2)
        {
            ICollection<VoucherDetailView> result = null;
            try
            {
                result = session.GetObjectsFromSproc<VoucherDetailView>("GetVoucherDetailByDateRange", new OperandValue(date1), new OperandValue(date2));
            }
            catch (Exception err)
            {

                throw;
            }


            return result;
        }

        public VoucherDetailView(Session session) : base(session) { }
        public VoucherDetailView() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }



    public class EnterpriseSprocHelper
    {

        public static DevExpress.Xpo.DB.SelectedData ExecGetTrialBalanceDetailByDateRange(Session session, DateTime Date1, DateTime Date2)
        {
            return session.ExecuteSproc("GetTrialBalanceDetailByDateRange", new OperandValue(Date1), new OperandValue(Date2));
        }

        public static System.Collections.Generic.ICollection<TrialBalanceDetailByDateRangeView> ExecGetTrialBalanceDetailByDateRangeIntoObjects(Session session, DateTime Date1, DateTime Date2)
        {
            return session.GetObjectsFromSproc<TrialBalanceDetailByDateRangeView>("GetTrialBalanceDetailByDateRange", new OperandValue(Date1), new OperandValue(Date2));
        }

        public static XPDataView ExecGetTrialBalanceDetailByDateRangeIntoDataView(Session session, DateTime Date1, DateTime Date2)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetTrialBalanceDetailByDateRange", new OperandValue(Date1), new OperandValue(Date2));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(TrialBalanceDetailByDateRangeView)), sprocData);
        }
        public static void ExecGetTrialBalanceDetailByDateRangeIntoDataView(XPDataView dataView, Session session, DateTime Date1, DateTime Date2)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetTrialBalanceDetailByDateRange", new OperandValue(Date1), new OperandValue(Date2));
            dataView.PopulateProperties(session.GetClassInfo(typeof(TrialBalanceDetailByDateRangeView)));
            dataView.LoadData(sprocData);
        }

        public static DevExpress.Xpo.DB.SelectedData Execsp_GetTrialBalanceDetail(Session session, int trialBalanceId)
        {
            return session.ExecuteSproc("sp_GetTrialBalanceDetail", new OperandValue(trialBalanceId));
        }

        public System.Collections.Generic.ICollection<TrialBalanceDetailView> Execsp_GetTrialBalanceDetailIntoObjects(Session session, int trialBalanceId)
        {
            ICollection<TrialBalanceDetailView> result = null;
            try
            {
                result = session.GetObjectsFromSproc<TrialBalanceDetailView>("sp_GetTrialBalanceDetail", new OperandValue(trialBalanceId));
            }
            catch (Exception)
            {

                throw;
            }


            return result;
        }

        public static XPDataView Execsp_GetTrialBalanceDetailIntoDataView(Session session, int trialBalanceId)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("sp_GetTrialBalanceDetail", new OperandValue(trialBalanceId));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(TrialBalanceDetailView)), sprocData);
        }
        public static void Execsp_GetTrialBalanceDetailIntoDataView(XPDataView dataView, Session session, int trialBalanceId)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("sp_GetTrialBalanceDetail", new OperandValue(trialBalanceId));
            dataView.PopulateProperties(session.GetClassInfo(typeof(TrialBalanceDetailView)));
            dataView.LoadData(sprocData);
        }



        public static DevExpress.Xpo.DB.SelectedData ExecGetVoucherDetailByDateRange(Session session, DateTime Date1, DateTime Date2)
        {
            return session.ExecuteSproc("GetVoucherDetailByDateRange", new OperandValue(Date1), new OperandValue(Date2));
        }

        public static System.Collections.Generic.ICollection<VoucherDetailView> ExecGetVoucherDetailByDateRangeIntoObjects(Session session, DateTime Date1, DateTime Date2)
        {
            return session.GetObjectsFromSproc<VoucherDetailView>("GetVoucherDetailByDateRange", new OperandValue(Date1), new OperandValue(Date2));
        }

        public static XPDataView ExecGetVoucherDetailByDateRangeIntoDataView(Session session, DateTime Date1, DateTime Date2)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetVoucherDetailByDateRange", new OperandValue(Date1), new OperandValue(Date2));
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(VoucherDetailView)), sprocData);
        }
        public static void ExecGetVoucherDetailByDateRangeIntoDataView(XPDataView dataView, Session session, DateTime Date1, DateTime Date2)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("GetVoucherDetailByDateRange", new OperandValue(Date1), new OperandValue(Date2));
            dataView.PopulateProperties(session.GetClassInfo(typeof(VoucherDetailView)));
            dataView.LoadData(sprocData);
        }


    }


}
