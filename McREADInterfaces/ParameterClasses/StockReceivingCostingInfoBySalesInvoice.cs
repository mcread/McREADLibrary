using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace McREAD.Interfaces.ParameterClasses
{

    public class StockReceivingCostingInfoBySalesInvoice
    {
        public int SalesHeaderId
        {
            get; set;
        }
        public int PurchaseRequestBranchId
        {
            get;
            set;
        }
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
        { get; set; }

        public int? VoucherId
        {
            get;
            set;
        }

        public System.Collections.Generic.List<StockReceivingCostingInfo> StockSalesItems
        {
            get;
            set;
        }
        public decimal TotalPrice { get; set; }
        public decimal TotalPriceTaxExcluded { get; set; }
        public decimal TotalPriceTaxIncluded { get; set; }
    }


}
