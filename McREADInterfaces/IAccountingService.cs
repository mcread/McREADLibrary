using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;
using System;
using System.Collections.Generic;
using System.ServiceModel;
using System.Threading.Tasks;

namespace Enterprise.DataService
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the interface name "IAccountingService" in both code and config file together.
    [ServiceContract]
    public interface IAccountingService
    {
        //[OperationContract]
        //int SaveVoucher(string docCode, string entityName, DateTime transactionDate, string particulars, decimal voucherAmount, int hostBranchId, int? loggedPersonnelId, string actionTaken, string forcedDocNo = null, string referenceDoc1 = null, string referenceDoc2 = null, int? voucherHeaderId = null, bool isForLiquidation = false,
        //    int? branchId = null, int? contactId = null, int? clientId = null, int? customerId = null, int? personnelId = null, int? providerId = null, int? subsidiaryAccountId = null, int? transactionId = null, int? costCenterId = null, bool isValidated = false, int? referenceVoucherInfoDocumentId = null);

        //[OperationContract]
        //int SaveVoucherDetail(string entityName, DateTime transactionDate, string particulars, int hostBranchId, int? loggedPersonnelId, int? voucherHeaderId = null, bool isForLiquidation = false,
        //   int? branchId = null, int? contactId = null, int? clientId = null, int? customerId = null, int? personnelId = null, int? providerId = null, int? subsidiaryAccountId = null);

        //[OperationContract]
        //int SaveCashReceipt();

        [OperationContract]
        bool IsVoucherBalanced(int voucherId, Session session = null);

        [OperationContract]
        Task<bool> CancelVoucher(VoucherHeader voucherHeader, string strReason, decimal testAmount = 0);
       // Task<bool> CancelVoucher(VoucherHeader voucherHeader, string strReason, decimal testAmount = 0);

        [OperationContract]
        Task<VoucherHeader> GenerateVoucher<T_Input>(T_Input voucherStruct, Session session = null);

        //System.Threading.Tasks.Task ProcessVoucherDetails(List<McREAD.GlobalClasses.cVoucherDetail> voucherDetails, VoucherHeader voucherHeader, JournalHeader journalHeader, Session session, VoucherProcessingArgs arg);
        [OperationContract]
        Task<T_Output> LoadEntries<T_Output>(int voucherId, Session session = null);

    }
}
