using Enterprise.Types.GeneratedTypes.XPO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Enterprise.Types.Generated.XPO.Database;


namespace McREAD.Interfaces.ParameterClasses
{
    public class AccountTransactionDetails
    {
        public int VoucherId
        { get; set; }

        public AccountsPayableConfig APConfig
        { get; set; }

        public AccountsReceivableConfig ARConfig
        { get; set; }

        public AccountsReceivableTrade ARAccount
        { get; set; }

        public DocumentInfoView AR_DocInfo
        {
            get;
            set;
        }

        public DocumentInfoView AP_DocInfo
        {
            get;
            set;
        }

        public VoucherHeader AR_Voucher
        {
            get;
            set;
        }

        public VoucherHeader AP_Voucher
        {
            get;
            set;
        }



        public AccountsPayableTrade APAccount
        {
            get;
            set;
        }

        public List<VoucherDetail> LiquidationVoucherDetails
        {
            get;
            set;
        }

        public List<VoucherDetail> PaymentVoucherDetails
        {
            get;
            set;
        }

        public string LiquidationRemarks
        {
            get;
            set;
        }

        public string PaymentRemarks
        {
            get;
            set;
        }

        public VoucherHeader VoucherHeader { get; set; }

        public DocumentInfoView VoucherDocInfo
        {
            get;
            set;
        }

        public decimal ARBalanceAmount
        {
            get; set;
        }

        public decimal AR_Amount
        { get; set; }
        public decimal AP_Amount
        { get; set; }
        public decimal AR_TaxAmount
        { get; set; }
        public decimal AP_TaxAmount
        { get; set; }
        public decimal APBalanceAmount
        {
            get; set;
        }

        public decimal ToBeLiquidatedAmount
        { get; set; }
        public VoucherDetail AccountToBeLiquidated { get; set; }

        public int? LiquidationVoucherId
        { get; set; }

        public string Remarks
        {
            get;
            set;
        }
    }



}
