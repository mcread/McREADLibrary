using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace McREAD.Types
{
    public interface ICostInfo
    {
        decimal UnitCost { get; }
        decimal TotalCost { get; }
        decimal TotalCostTaxExcluded { get; }
        decimal TotalCostTaxIncluded { get; }
        decimal UnitCostTax { get; }
        decimal UnitCostTaxExcluded { get; }
        decimal UnitCostTaxIncluded { get; }


    }
}
