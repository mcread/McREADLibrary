using DevExpress.Data.Filtering;
using DevExpress.Xpo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    public static class EntityHelper
    {
        public static string GetEntityNameByDocType<TDocumentType>(this TDocumentType docType, Session session = null)
            where TDocumentType : XPCustomObject, new()           
        {
            string entityName = "Unknown Entity";
            if (docType == null) return entityName;
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            if( docType is SalesHeader)
            {
                SalesHeader doc = docType as SalesHeader;
                entityName = GetEntityName(customerId: doc.CustomerId, personnelId: doc.PersonnelId, providerId: doc.ProviderId, contactId: doc.ContactId,clientId: doc.ClientId, branchId: doc.BranchId,subsidiaryAccountId: doc.SubsidiaryAccountId, memberId: doc.MemberId, session: session);
            }
            if (docType is Delivery)
            {
                Delivery doc = docType as Delivery;
                entityName = GetEntityName(customerId: doc.CustomerId, personnelId: doc.PersonnelId, providerId: doc.ProviderId, contactId: doc.ContactId, clientId: doc.ClientId, branchId: doc.BranchId, subsidiaryAccountId: doc.SubsidiaryAccountId, memberId: doc.MemberId, session: session);
            }

            if (docType is StockReceipt)
            {
                StockReceipt doc = docType as StockReceipt;
                entityName = GetEntityName(customerId: doc.CustomerId, personnelId: doc.PersonnelId, providerId: doc.ProviderId, contactId: doc.ContactId, clientId: doc.ClientId, branchId: doc.BranchId, subsidiaryAccountId: doc.SubsidiaryAccountId, memberId: doc.MemberId, session: session);
            }

            if (docType is PurchaseOrder)
            {
                PurchaseOrder doc = docType as PurchaseOrder;
                entityName = GetEntityName(customerId: doc.CustomerId, personnelId: doc.PersonnelId, providerId: doc.ProviderId, contactId: doc.ContactId, clientId: doc.ClientId, branchId: doc.BranchId, subsidiaryAccountId: doc.SubsidiaryAccountId, memberId: doc.MemberId, session: session);
            }

            if (docType is VoucherHeader)
            {
                VoucherHeader doc = docType as VoucherHeader;
                entityName = GetEntityName(customerId: doc.CustomerId, personnelId: doc.PersonnelId, providerId: doc.ProviderId, contactId: doc.ContactId, clientId: doc.ClientId, branchId: doc.BranchId, subsidiaryAccountId: doc.SubsidiaryAccountId, memberId: doc.MemberId, session: session);
            }

            if (docType is VoucherDetail)
            {
                VoucherDetail doc = docType as VoucherDetail;
                entityName = GetEntityName(customerId: doc.CustomerId, personnelId: doc.PersonnelId, providerId: doc.ProviderId, contactId: doc.ContactId, clientId: doc.ClientId, branchId: doc.BranchId, subsidiaryAccountId: doc.SubsidiaryAccountId, memberId: doc.MemberId, session: session);
            }

            if (docType is PurchaseReturn)
            {
                PurchaseReturn doc = docType as PurchaseReturn;
                entityName = GetEntityName(customerId: doc.CustomerId, personnelId: doc.PersonnelId, providerId: doc.ProviderId, contactId: doc.ContactId, clientId: doc.ClientId, branchId: doc.BranchId, subsidiaryAccountId: doc.SubsidiaryAccountId, memberId: doc.MemberId, session: session);
            }

            if (docType is SalesReturn)
            {
                SalesReturn doc = docType as SalesReturn;
                entityName = GetEntityName(customerId: doc.CustomerId, personnelId: doc.PersonnelId, providerId: doc.ProviderId, contactId: doc.ContactId, clientId: doc.ClientId, branchId: doc.BranchId, subsidiaryAccountId: doc.SubsidiaryAccountId, memberId: doc.MemberId, session: session);
            }

            if (docType is ItemTracking)
            {
                ItemTracking doc = docType as ItemTracking;
                entityName = GetEntityName(customerId: doc.CustomerId, personnelId: doc.PersonnelId, providerId: doc.ProviderId, contactId: doc.ContactId, clientId: doc.ClientId, branchId: doc.BranchId, subsidiaryAccountId: doc.SubsidiaryAccountId, memberId: doc.MemberId, session: session);
            }
            if (docType is StockIssuance)
            {
                StockIssuance doc = docType as StockIssuance;
                entityName = GetEntityName(customerId: doc.CustomerId, personnelId: doc.PersonnelId, providerId: doc.ProviderId, contactId: doc.ContactId, clientId: doc.ClientId, branchId: doc.BranchId, subsidiaryAccountId: doc.SubsidiaryAccountId, memberId: doc.MemberId, session: session);
            }

            if (docType is StockRequest)
            {
                StockRequest doc = docType as StockRequest;
                entityName = GetEntityName(customerId: doc.CustomerId, personnelId: doc.PersonnelId, providerId: doc.ProviderId, contactId: doc.ContactId, clientId: doc.ClientId, branchId: doc.BranchId, subsidiaryAccountId: doc.SubsidiaryAccountId, memberId: doc.MemberId, session: session);
            }
            return entityName;
        }
        public static string GetEntityName(int? customerId, int? personnelId, int? providerId, int? contactId, int? clientId, int? branchId, int? subsidiaryAccountId, int? memberId, Session session= null)
        {
             if (session == null)
                { session = new Session(); }    

            var entityName = string.Empty;
            try
            {
                if (customerId != null)
                {
                    entityName = Customer.GetByCustomerId(Convert.ToInt32(customerId), session).CustomerName;
                }
                else if (personnelId != null)
                {
                    entityName = Personnel.GetByPersonnelId(Convert.ToInt32(personnelId), session).PersonName;
                }
                else if (providerId != null)
                {
                    entityName = Provider.GetByProviderId(Convert.ToInt32(providerId), session).ProviderName;
                }
                else if (contactId != null)
                {
                    entityName = Contact.GetByContactId(Convert.ToInt32(contactId), session).ContactName;
                }
                else if (clientId != null)
                {
                    entityName = Client.GetByClientId(Convert.ToInt32(clientId), session).ClientName;
                }
                else if (branchId != null)
                {
                    entityName = Branch.GetByBranchId(Convert.ToInt32(branchId), session).BranchCode;
                }
                else if (subsidiaryAccountId != null)
                {
                    entityName = SubsidiaryAccount.GetBySubsidiaryAccountId(Convert.ToInt32(subsidiaryAccountId), session).AccountName;
                }
                else if (memberId != null)
                {
                    entityName = Enterprise.Types.Generated.XPO.Coop.Member.GetByMemberId(Convert.ToInt32(memberId), session).MemberName;
                }
            }
            catch (Exception ex)
            {                
                entityName = "Unknown Entity";
            }
           
            return entityName;
        }

       


    }
}
