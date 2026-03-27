using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace McREAD.GlobalClasses
{
    public interface IEntity : IEntityReadOnly
    {
        new int? BranchId { get; set; }
        new int? ClientId { get; set; }
        new int? ContactId { get; set; }
        new int? CustomerId { get; set; }
        new int? MemberId { get; set; }
        new int? PersonnelId { get; set; }
        new int? SubsidiaryAccountId { get; set; }
        new int? ProviderId { get; set; }
        new int? DepartmentId { get; set; }
        new int? DivisionId { get; set; }
        new int? SectionId { get; set; }
    }


}
