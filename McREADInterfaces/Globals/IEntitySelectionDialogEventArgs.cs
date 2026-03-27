using System;
using System.Data;
using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.Generated.XPO.Coop;
using System.Drawing;

namespace McREAD.Interfaces.Globals
{
    public interface IEntitySelectionDialogEventArgs
    {
        int? ContactId { get; set; }
        int? CustomerId { get; set; }
        int? PersonnelId { get; set; }
        int? ProviderId { get; set; }
        string SubsidiaryName { get; set; }
        string Remarks { get; set; }
        int? MemberId { get; set; }
        int? ClientId { get; set; }
        int? BranchId { get; set; }
        int? SubsidiaryAccountId { get; set; }
    }
}
