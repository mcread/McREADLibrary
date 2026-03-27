using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace McREAD.Interfaces.ParameterClasses
{

    public class StockReceivingCostingInfoByPO
    {
        public int PurchaseOrderId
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

        public System.Collections.Generic.List<StockReceivingCostingInfo> StockPOItems
        {
            get;
            set;
        }

    }


}
