using DocumentFormat.OpenXml.Office.CoverPageProps;
using McREAD.Utilities.GlobalClasses;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace McREAD.GlobalClasses
{

    public class cVoucher : IVoucherContext
    {
        List<EntityRef> refs = new List<EntityRef>();

        public string DocCode
        {
            get;
            set;
        }

        public int HostBranchId
        {
            get; set;
        }
        public cVoucherHeader Header
        {
            get; set;
        }

        public int VoucherId
        {
            get;
            set;
        }
        public int DocumentId
        {
            get;
            set;
        }

        public List<cVoucherDetail> Detail
        {
            get;
            set;
        }
        public double TotalAmount { get; set; }
        public string Particulars { get; set; }
        public string ReferenceDoc { get; set; }
        public int? PersonnelId { get; set; }
        public int? SubsidiaryAccountId { get; set; }
        public int? BranchId { get; set; }
        public int? MemberId { get; set; }
        public int? ClientId { get; set; }
        public int? ContactId { get; set; }
        public int? CustomerId { get; set; }
        public int? CostCenterId { get; set; }
        public int? ProviderId { get; set; }
        public int? DepartmentId { get; set; }
        public int? DivisionId { get; set; }
        public int? SectionId { get; set; }

        //voucher document to be liquidated or if non voucher, the document referred to by the voucher
        public int? ReferenceDocumentId { get; set; }

        //flag to indicate if the voucher document is for liquidation
        public bool IsForLiquidation { get; set; }
        public bool IsCancelled { get; set; }
        public bool IsValidate { get; set; }
        public string DocReference { get; set; }
        public DateTime TransactionDate { get; set; }

        //document that will liquidate the reference document
        public int? ServiceDocumentId { get; set; }
        public int? VoucherIdToBeLiquidated { get; set; }

        public string Tag
        {
            get;
            set;
        }
        public int TransactionId { get; set; }
        public string Name { get; set; }
        public DateTime DatePrepared { get; set; }

        public int LoggedPersonnelId { get; set; }

        public int CurrentSeries { get; set; }

        public string ForcedDocNo { get; set; }

        public string SourceMACAddress { get; set; }  

        public bool IsValidated { get; set; }
        public int VoucherDetailIdToBeLiquidated { get; set; }

        #region "IVoucherContext implementation"

        private readonly List<object> _attachments =
              new List<object>();

        public IEnumerable<object> Attachments
        {
            get { return _attachments; }
        }

        public int? ReferenceVoucherDocumentId { get; set; }

        public void Attach(object attachment)
        {
            if (attachment == null)
                throw new ArgumentNullException(nameof(attachment));

            _attachments.Add(attachment);
        }

        public IEnumerable<T> GetAttachments<T>()
        {
            return _attachments.OfType<T>();
        }

        public T GetSingle<T>() where T : class
        {
            return _attachments.OfType<T>().SingleOrDefault();
        }

        #endregion

    }


}
