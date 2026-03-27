using System;
using System.Data;
using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.Generated.XPO.Coop;
using System.Drawing;

namespace McREAD.Interfaces.Globals
{
    public interface IAccountUpdatedEventArgs
    {
        int? ContactId { get; set; }
        int? CustomerId { get; set; }
        int? PersonnelId { get; set; }
        int? ProviderId { get; set; }
        string SubsidiaryName { get; set; }
        decimal Debit { get; set; }
        decimal Credit { get; set; }
        string Remarks { get; set; }
        int AccountId { get; set; }
        string AccountName { get; set; }
        decimal TotalDebit { get; set; }
        decimal TotalCredit { get; set; }
    }
}
