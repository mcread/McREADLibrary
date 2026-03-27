using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace McREAD.Interfaces.ParameterClasses
{
    public class VoucherAdjustDetail
    {
        public int VoucherId
        { get; set; }
        public decimal AmountToAdjust
        { get; set; }
        public decimal TaxAmountToAdjust
        {
            get;
            set;
        }
        public string Remarks
        {
            get;
            set;
        }
    }


}
