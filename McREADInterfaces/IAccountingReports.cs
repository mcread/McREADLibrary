using System.Collections;
using Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.Generated.XPO.PersonalData;
using DevExpress.Xpo;
using System.Collections.Generic;
using System;
using System.Threading.Tasks;

namespace McREAD.Interfaces
{
    public interface IAccountingReports
    {

        void InitReportFactory();
        void PreviewARSummaryAccordingToSOA(DateTime asOfDate, int? yearmonth = null);

        void PrintVoucher(int voucherId, bool IsSuppressedCheckInfo, bool IsPrint = false, string reportName = null, bool IsPrintSignature = false, bool IsPreviewPrint = false, ArrayList preApprovePersonnelIds = null, int? preparedByPersonnelId = null, bool isAllowCancelled = false);

        void GenerateReportDocument(ReportData reportData);

        Task GenerateReportDocumentAsync(ReportData reportData, TaskCompletionSource<bool> previewShownTcs = null);

        void GenerateVoucher(Dictionary<string, object> parameters); //,int voucherId, bool IsSuppressedCheckInfo, bool IsPrint = false, string reportName = null, bool IsPrintSignature = false, bool IsPreviewPrint = false, ArrayList preApprovePersonnelIds = null, int? preparedByPersonnelId = null, bool isAllowCancelled = false)

        Task GenerateVoucherAsync(Dictionary<string, object> parameters, TaskCompletionSource<bool> previewShownTcs = null);

        void PrintCashReceipt(int documentId, bool IsSuppressedCheckInfo, bool IsPrint = false, string reportName = null, bool IsPrintSignature = false, bool IsPreviewPrint = false, ArrayList preApprovePersonnelIds = null, int? preparedByPersonnelId = null, bool IsDesign = false);

        void PrintCashReceipt0(int documentId, bool IsSuppressedCheckInfo, bool IsPrint = false, string reportName = null, bool IsPrintSignature = false, bool IsPreviewPrint = false, ArrayList preApprovePersonnelIds = null, int? preparedByPersonnelId = null, bool IsDesign = false );

        byte[] PrintCashReceipt(int documentId, bool IsSuppressedCheckInfo, bool IsPrint = false, string reportName = null, bool IsPrintSignature = false, bool IsPreviewPrint = false, ArrayList preApprovePersonnelIds = null, int? preparedByPersonnelId = null, bool IsDesign = false, bool IsOutputAsByteStream = false, string EmailAddress = null);
        void PrintCashReceipt2(int documentId, bool IsSuppressedCheckInfo, bool IsPrint = false, string reportName = null, bool IsPrintSignature = false, bool IsPreviewPrint = false, ArrayList preApprovePersonnelIds = null, int? preparedByPersonnelId = null);

        void DesignVoucher(int voucherId, bool IsSuppressedCheckInfo, bool IsPrint = false, string reportName = null, bool IsPrintSignature = false, bool IsPreviewPrint = false);

        void GetTrialBalanceEntries2(AccountingPeriod accPeriod, bool IsIncomeStatement = true);

        void GetTrialBalanceEntries(AccountingPeriod accPeriod, bool IsIncomeStatement = true);

        void GetTrialBalanceDetailSummary(TrialBalanceHeader tbHead, bool IsIncomeStatement = true, decimal netSurplus = 0);

        void GetTrialBalanceDetailSummary2(TrialBalanceHeader tbHead, bool IsIncomeStatement = true, decimal netSurplus = 0);

        void ComputeDebitCreditTotal();

        void PrintIncomeStatement(TrialBalanceHeader tbHeader = null);

        void PrintBalanceSheet(TrialBalanceHeader tbHeader = null);

        void GenerateBIR_2307(string excelFile, int? providerId, int? authorizedSignaturePersonnelId, DateTime startDate, DateTime endDate, List<DataViewRecord> items = null, Session session = null, bool IsPrint = false, bool IsExportToPDF = false, bool IsSaveAsExcel = false);


        void PrintCheck(int voucherId, bool IsPrint = false, string reportName = null, bool IsDesign = false);


    }




}