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
        private readonly Dictionary<string, HashSet<int>> _attachedEntities = new Dictionary<string, HashSet<int>>();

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

        public new int VoucherId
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

        public bool TryAttachEntityRef(string entityName, int id)
        {
            if (!_attachedEntities.ContainsKey(entityName))
            {
                _attachedEntities[entityName] = new HashSet<int>();
            }

            if (_attachedEntities[entityName].Add(id))
            {
                _attachments.Add(new EntityRef(entity: entityName, id: id));
                return true;
            }

            return false; // Already attached
        }

        public bool TryAttach(object attachment)
        {
            try
            {
                if (attachment == null)
                    return false;

                if (attachment is EntityRef entityRef)
                {
                    return TryAttachEntityRef(entityRef.Entity, entityRef.Id);
                }

                // For non-EntityRef objects, prevent duplicates by type
                if (_attachments.Any(a => a.GetType() == attachment.GetType()))
                {
                    return false;
                }

                _attachments.Add(attachment);
                return true;
            }
            catch
            {
                return false;
            }
        }     

        public IEnumerable<T> GetAttachments<T>()
        {
            return _attachments.OfType<T>();
        }

        public T GetSingle<T>() where T : class
        {
            return _attachments.OfType<T>().SingleOrDefault();
        }

        // Get all EntityRef objects
        public IEnumerable<EntityRef> GetEntityRefs()
        {
            return _attachments.OfType<EntityRef>();
        }

        // Get EntityRefs for a specific entity type
        public IEnumerable<EntityRef> GetEntityRefs(string entityName)
        {
            return _attachments.OfType<EntityRef>()
                .Where(er => er.Entity == entityName);
        }

        // Get IDs for a specific entity type
        public IEnumerable<int> GetEntityRefIds(string entityName)
        {
            if (_attachedEntities.TryGetValue(entityName, out var ids))
            {
                return ids;
            }
            return Enumerable.Empty<int>();
        }

        // Check if a specific EntityRef exists
        public bool HasEntityRef(string entityName, int id)
        {
            return _attachedEntities.TryGetValue(entityName, out var ids)
                && ids.Contains(id);
        }

        #endregion

    }


}
