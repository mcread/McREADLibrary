using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace McREAD.GlobalClasses
{
    public class cVoucherHeader
    {
        
        public int VoucherId
        {
            get;set;
        }
        
        public int DocumentId
        {
            get;set;
        }
             public string VoucherNumber
        {            
            get;
            set;
        }
        public string Name
        {
            get;
            set;
        }

        public int? BranchId
        {
            get;
            set;
        }
        public DateTime TransactionDate
        {
            get;
            set;
        }
        public string Particulars
        {
            get;
            set;
        }
        public DateTime DatePrepared
        {
            get;
            set;
        }
        public string UserName
        {
            get;
            set;
        }
        public string PreparedBy
        {
            get;
            set;
        }
        public int? CustomerId
        {
            get;
            set;
        }
        public int? PersonnelId
        {
            get;
            set;
        }
        public int? ProviderId
        {
            get;
            set;
        }
        public int? MemberId
        {
            get;
            set;
        }

        public int? ClientId
        {
            get;
            set;
        }

        public int? SubsidiaryAccountId
        {
            get;
            set;
        }

        public int? ContactId
        {
            get;
            set;
        }

        public bool IsValidated
        {
            get;
            set;
        }

        public bool IsCancelled
        {
            get;
            set;
        }

        public int? JournalHeaderId
        {
            get;
            set;
        }
        public int TransactionId
        {
            get;
            set;
        }


        public int? CostCenterId
        {
            get;
            set;
        }


        public string DocReference
        {
            get;
            set;
        }
public int? ReferenceDocumentId
        {
            get;
            set;
        }
        public int? CashRegisterTransactionEntryID
        {
            get;
            set;
        }


        public decimal TotalAmount
        {
            get;
            set;
        }

        public short NumberOfApprovingPersonnel
        {
            get;
            set;
        }

        public bool IsChecked
        {
            get;
            set;
        }

        public byte StatusId
        {
            get;
            set;
        }

        public int? HostBranchId
        {
            get;
            set;
        }

        public bool IsLedgerPosted
        {
            get;
            set;
        }


        public bool IsForLiquidation
        {
            get;
            set;
        }
        public string AckRefDoc
        {
            get;
            set;
        }
        public int? DepartmentId { get; set; }
        public int? DivisionId { get; set; }
        public int? SectionId { get; set; }
    }


}
