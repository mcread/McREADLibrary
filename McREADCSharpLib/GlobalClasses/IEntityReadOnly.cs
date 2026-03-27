using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace McREAD.GlobalClasses
{
    public interface IEntityReadOnly
    {
        // DateTime TransactionDate { get; }
        int? BranchId { get; }
        int? ClientId { get; }
        int? ContactId { get; }
        int? CustomerId { get; }
        int? MemberId { get; }
        int? PersonnelId { get; }
        int? SubsidiaryAccountId { get; }
        int? ProviderId { get; }
        int? DepartmentId { get; }
        int? DivisionId { get; }
        int? SectionId { get; }

    }



  



}
