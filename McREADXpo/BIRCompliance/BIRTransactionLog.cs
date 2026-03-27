using System;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class BIRTransactionLog : XPCustomObject
    {
        int fLogId;
        [Key(true)]
        public int LogId
        {
            get { return fLogId; }
            set { SetPropertyValue<int>("LogId", ref fLogId, value); }
        }

        int fVoucherId;
        [Indexed]
        public int VoucherId
        {
            get { return fVoucherId; }
            set { SetPropertyValue<int>("VoucherId", ref fVoucherId, value); }
        }

        DateTime fTransactionDate;
        public DateTime TransactionDate
        {
            get { return fTransactionDate; }
            set { SetPropertyValue<DateTime>("TransactionDate", ref fTransactionDate, value); }
        }

        decimal fTotalAmount;
        public decimal TotalAmount
        {
            get { return fTotalAmount; }
            set { SetPropertyValue<decimal>("TotalAmount", ref fTotalAmount, value); }
        }

        decimal fTaxBaseAmount;
        public decimal TaxBaseAmount
        {
            get { return fTaxBaseAmount; }
            set { SetPropertyValue<decimal>("TaxBaseAmount", ref fTaxBaseAmount, value); }
        }

        decimal fTaxAmount;
        public decimal TaxAmount
        {
            get { return fTaxAmount; }
            set { SetPropertyValue<decimal>("TaxAmount", ref fTaxAmount, value); }
        }

        string fTIN;
        [Size(15)]
        public string TIN
        {
            get { return fTIN; }
            set { SetPropertyValue<string>("TIN", ref fTIN, value); }
        }

        string fDocumentReference;
        [Size(30)]
        public string DocumentReference
        {
            get { return fDocumentReference; }
            set { SetPropertyValue<string>("DocumentReference", ref fDocumentReference, value); }
        }

        string fTaxType;
        [Size(10)]
        public string TaxType
        {
            get { return fTaxType; }
            set { SetPropertyValue<string>("TaxType", ref fTaxType, value); }
        }

        int fRecordedBy;
        public int RecordedBy
        {
            get { return fRecordedBy; }
            set { SetPropertyValue<int>("RecordedBy", ref fRecordedBy, value); }
        }

        int fBranchId;
        public int BranchId
        {
            get { return fBranchId; }
            set { SetPropertyValue<int>("BranchId", ref fBranchId, value); }
        }

        string fMachineId;
        [Size(50)]
        public string MachineId
        {
            get { return fMachineId; }
            set { SetPropertyValue<string>("MachineId", ref fMachineId, value); }
        }

        string fDigitalSignature;
        [Size(255)]
        public string DigitalSignature
        {
            get { return fDigitalSignature; }
            set { SetPropertyValue<string>("DigitalSignature", ref fDigitalSignature, value); }
        }

        [Association("BIRTransactionLog-BIRTransactionDetailLogs")]
        public XPCollection<BIRTransactionDetailLog> DetailLogs
        {
            get { return GetCollection<BIRTransactionDetailLog>("DetailLogs"); }
        }

        public BIRTransactionLog(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

    public partial class BIRTransactionDetailLog : XPCustomObject
    {
        int fDetailLogId;
        [Key(true)]
        public int DetailLogId
        {
            get { return fDetailLogId; }
            set { SetPropertyValue<int>("DetailLogId", ref fDetailLogId, value); }
        }

        BIRTransactionLog fHeaderLog;
        [Association("BIRTransactionLog-BIRTransactionDetailLogs")]
        public BIRTransactionLog HeaderLog
        {
            get { return fHeaderLog; }
            set { SetPropertyValue<BIRTransactionLog>("HeaderLog", ref fHeaderLog, value); }
        }

        int fAccountId;
        public int AccountId
        {
            get { return fAccountId; }
            set { SetPropertyValue<int>("AccountId", ref fAccountId, value); }
        }

        string fAccountCode;
        [Size(20)]
        public string AccountCode
        {
            get { return fAccountCode; }
            set { SetPropertyValue<string>("AccountCode", ref fAccountCode, value); }
        }

        string fAccountName;
        [Size(100)]
        public string AccountName
        {
            get { return fAccountName; }
            set { SetPropertyValue<string>("AccountName", ref fAccountName, value); }
        }

        decimal fAmount;
        public decimal Amount
        {
            get { return fAmount; }
            set { SetPropertyValue<decimal>("Amount", ref fAmount, value); }
        }

        string fTaxCode;
        [Size(10)]
        public string TaxCode
        {
            get { return fTaxCode; }
            set { SetPropertyValue<string>("TaxCode", ref fTaxCode, value); }
        }

        string fReference;
        [Size(50)]
        public string Reference
        {
            get { return fReference; }
            set { SetPropertyValue<string>("Reference", ref fReference, value); }
        }

        public BIRTransactionDetailLog(Session session) : base(session) { }
    }

}