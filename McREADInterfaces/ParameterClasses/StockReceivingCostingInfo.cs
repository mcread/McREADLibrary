using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace McREAD.Interfaces.ParameterClasses
{
    public class StockReceivingCostingInfo
    {
        public int VoucherId
        {
            get; set;
        }
        public string LiquidationVoucherIds
        {
            get; set;
        }

        public string CreditMemoVoucherIds
        {
            get; set;
        }

        public string AdjustmentVoucherIds
        {
            get; set;
        }

        public int PurchaseOrderId
        {
            get; set;
        }
        public int PurchaseRequestBranchId
        {
            get; set;
        }
        public string PurchaseOrderStockIdAndPrepaymentVoucherId
        { get; set; }
        public string StockReceiptDetailIds
        { get; set; }

        public int SalesHeaderId
        {
            get; set;
        }

        public string SalesDetailIds
        { get; set; }


        public int SalesReturnId
        {
            get; set;
        }

        public string SalesReturnDetailIds
        {
            get; set;
        }


        public string PurchaseReturnDetailIds
        {
            get; set;
        }

        public int DeliveryId
        {
            get;
            set;
        }

        public string ItemDescription
        { get; set; }
        public decimal TotalCost
        {
            get; set;
        }
        public decimal TotalCostTaxExcluded
        {
            get; set;
        }
        public decimal TotalCostTaxIncluded
        {
            get; set;
        }

        public decimal TotalPriceTaxExcluded
        {
            get; set;
        }
        public decimal TotalPriceTaxIncluded
        {
            get; set;
        }
        public decimal VAT_InputAmount
        {
            get; set;
        }

        public decimal VAT_OutputAmount
        {
            get; set;
        }

        public decimal Discount
        {
            get; set;
        }

        public decimal FreightIn
        {
            get; set;
        }

        public decimal FreightOut
        {
            get; set;
        }

        public int? CostCenterId
        {
            get;
            set;
        }
        public decimal TotalPrice { get; set; }
    }


}
