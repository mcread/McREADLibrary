using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DevExpress.Xpo ;
using DevExpress.Data.Filtering;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class DocumentLog 
    {

        public DocumentLog Load(Int32 id)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, id) as DocumentLog;
        }

        public static DocumentLog GetByDocumentId(Int32 id, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
     
            
            return session.GetObjectByKey(typeof(DocumentLog), id) as DocumentLog;
        }

        public static DocumentLog UpdateTransactionIds(Int32 documentId, int transactionId, bool IsRemove =false, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }


            var doc = session.GetObjectByKey(typeof(DocumentLog), documentId) as DocumentLog;
            doc = doc.UpdateTransactionIds(TransactionId:transactionId, isRemove: IsRemove);

            return doc;
        }

     
        
        //public static DocumentLog UpdateTransactionIds(this DocumentLog doc, int transactionId, bool IsRemove = false, Session session = null)
        //{
        //    if (session == null)
        //    { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
          
        //    doc = doc.UpdateTransactionIds(TransactionId:transactionId, isRemove: IsRemove);

        //    return doc;
        //}
    
        public DocumentLog UpdateTransactionIds(int? TransactionId, bool isRemove = false)
        {
            if (TransactionId != null)
            {
                if (this.TransactionIds == null)
                    this.TransactionIds = TransactionId.ToString();
                else
                {
                    bool isTransactionIdExists = false;
                    int[] nums = Array.ConvertAll(this.TransactionIds.Split(','), int.Parse);
                    foreach (int n in nums)
                    {
                        if (n == TransactionId)
                        {
                            isTransactionIdExists = true;
                            break;
                        }
                    }
                    if (!isTransactionIdExists && !isRemove)
                        this.TransactionIds += "," + TransactionId;
                    else
                    {
                        if (isRemove)
                        {
                            int numIndex = Array.IndexOf(nums, TransactionId);
                            nums = nums.Where((val, idx) => idx != numIndex).ToArray();
                        }
                        //     else                            
                        //       nums = nums.Where(val => val != TransactionId).ToArray();

                        if (nums.Length > 0)
                            this.TransactionIds = nums.Select(a => a.ToString()).Aggregate((i, j) => i + "," + j);
                        else
                            this.TransactionIds = null;
                    }
                }
            }

            this.Save();
            this.Reload();
            return this;
        }




        public static DocumentLog GetByDocNo(string docNo, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string criteria = "DocNo='" + docNo.ToString() + "'";
            XPCollection DocumentLogList = new XPCollection(session, typeof(DocumentLog), CriteriaOperator.Parse(criteria));
            if (DocumentLogList.Count > 0)
                return DocumentLogList[0] as DocumentLog;
            else
                return null;
        }

        public int GetNextDocNo(String docCode, Int32 personnelId, DateTime transactionDate, Int32 branchId, Session session = null, int currentSeries = 0, string lastDocReference = null, string DocReference2 = null, string ForcedDocNo=null, bool IsSaveSeries=true)
        {

            if (session == null)
            {
                if (XpoDefault.Session == null)
                    session = new Session();
                else
                    session = XpoDefault.Session;
            }

            //using (session)
            //{

            Branch branch;
            Company company;
            DocumentType docType;
            BranchDocumentCounter branchDocCounter;
            Personnel personnel;
            if (session != null)
            {
                branch = (Branch)session.GetObjectByKey(typeof(Branch), Convert.ToInt32(branchId));
                company = new Company(session);
                docType = new DocumentType(session);
                personnel = new Personnel(session);
                branchDocCounter = new BranchDocumentCounter(session);
            }
            else
            {
                branch = (Branch)session.GetObjectByKey(typeof(Branch), Convert.ToInt32(branchId));

                docType = new DocumentType();
                company = new Company();
                personnel = new Personnel();
                branchDocCounter = new BranchDocumentCounter();

            }

            //XPCollection companyList;
            //ICollection companyList2;

            //if (session == null)
            //{
            //    companyList = new XPCollection(new Session(), typeof(Company));
            //    foreach (Company comp in companyList)
            //    {
            //        companyId = comp.CompanyId;
            //    }

            //}
            //else
            //{
            //    companyList2 = company.Session.GetObjectsFromQuery(company.ClassInfo, "Select * from Company");
            //    foreach (Company comp in companyList2)
            //    {
            //        companyId = comp.CompanyId;
            //    }

            //}

            personnel = personnel.Load(personnelId);


            this.CompanyId = branch.CompanyId;
            this.DocCode = docCode;

            docType = docType.Load(this.DocCode);

            if (ForcedDocNo == null)
            {
                if (currentSeries > 0)
                {
                    this.DocNo = docType.SetDocNo(docCode, currentSeries, lastDocReference, IsSaveSeries:IsSaveSeries);
                    this.BranchDocNo = branchDocCounter.SetDocNo(docCode, branch.BranchId, currentSeries);
                }
                else
                {
                    this.DocNo = docType.GetDocNo(docCode, lastDocReference);
                    this.BranchDocNo = branchDocCounter.GetDocNo(docCode, branch.BranchId, lastDocReference);
                }
            }
            else
            {
                this.DocNo = ForcedDocNo;
                this.BranchDocNo = ForcedDocNo;

               
               // this.DocNo = docType.SetDocNo(docCode, currentSeries, lastDocReference);
                //this.BranchDocNo = branchDocCounter.SetDocNo(docCode, branch.BranchId, currentSeries);

            }
            this.TransactionDate = transactionDate;
            this.CreatedBy = personnelId;
            this.HostBranchId = branch.BranchId;
            this.IsUndone = false;
           // this.BranchId = branch.BranchId;
            this.Created = transactionDate;
            this.IsCancelled = false;
            if (lastDocReference != null)
                this.LastDocReference = lastDocReference;
            this.ReferenceDoc = lastDocReference;
            if (DocReference2 != null)
                this.ReferenceDoc2 = DocReference2;
            //session.BeginTransaction();
            try
            {

                this.Save();
                this.Reload();
                personnel = null;

                docType = null;
                company = null;
                personnel = null;
                branchDocCounter = null;


                //  session.CommitTransaction();

                return this.DocumentId;

            }
            catch (Exception err)
            {
                throw err;
            }

            //}

        }


        public static void ChangeDocumentInfo(int documentId, string transactionDate = null, int currentSeries = 0, string referenceDoc1 = null, string referenceDoc2 = null, string docCode = null, Session session = null)
        {
            bool IsModified = false;
            if (session == null)
            {
                if (XpoDefault.Session == null)
                    session = new Session();
                else
                    session = XpoDefault.Session;
            }

            var documentLog = session.GetObjectByKey(typeof(DocumentLog), documentId) as DocumentLog;
            DocumentType docType = DocumentType.GetByDocCode(documentLog.DocCode, session);
            if (docCode != null)
                if (!string.IsNullOrEmpty(docCode.ToString()))
                {
               
                    docType = DocumentType.GetByDocCode(docCode, session);
                }

            BranchDocumentCounter branchDocCounter = new BranchDocumentCounter(session);
            if (currentSeries > 0)
            {
                documentLog.DocNo = docType.SetDocNo(docType.DocCode, currentSeries, lastDocReference: null, IsSaveSeries: false);
                documentLog.BranchDocNo = branchDocCounter.SetDocNo(docType.DocCode, branchId: (int)documentLog.HostBranchId, currentSeries: currentSeries);
                IsModified = true;
            }

            if (!string.IsNullOrEmpty(referenceDoc1))
            {
                if (documentLog.ReferenceDoc != null)
                {
                    if (documentLog.ReferenceDoc.Trim() != referenceDoc1.Trim())
                        IsModified = true;
                }
                else
                    IsModified = true;
                documentLog.ReferenceDoc = referenceDoc1;
            }
            if (!string.IsNullOrEmpty(referenceDoc2))
            {
                if (documentLog.ReferenceDoc2 != null)
                {  
                    if (documentLog.ReferenceDoc2.Trim() != referenceDoc2.Trim())
                        IsModified = true;  
                }
                else 
                    IsModified = true; 
                documentLog.ReferenceDoc2 = referenceDoc2;
            }

            if (!string.IsNullOrEmpty(transactionDate))
            {
                if (!documentLog.TransactionDate.Equals(Convert.ToDateTime(transactionDate)))
                {
                    documentLog.TransactionDate = Convert.ToDateTime(transactionDate);
                    IsModified = true;
                }
            }


            if (docCode != null)
            {
                if (documentLog.DocCode != docCode)
                    IsModified = true;
                documentLog.DocCode = docCode;
            }

            if (IsModified)
            {
                documentLog.Save();
                documentLog.Reload();



                int voucherHeaderDocumentId = 0;
                //check if sales
                var salesHeader = SalesHeader.GetByDocumentId(documentLog.DocumentId);
                if (salesHeader != null)
                {
                    //  if (currentSeries > 0)                
                    //   salesHeader.ReferenceDoc = documentLog.BranchDocNo;

                    // if (!string.IsNullOrEmpty(referenceDoc1))
                    //    salesHeader.ReferenceDoc = referenceDoc1;
                    if (!string.IsNullOrEmpty(referenceDoc2))
                        salesHeader.ReferenceDoc = referenceDoc2;

                    if (!string.IsNullOrEmpty(transactionDate))
                        salesHeader.TransactionDate = Convert.ToDateTime(transactionDate);

                    salesHeader.Save();
                    salesHeader.Reload();

                    var arSales = AccountsReceivableTrade.GetBySalesHeaderId(salesHeader.SalesHeaderId);
                    if (arSales != null)
                    {
                        if (currentSeries > 0)
                            arSales.Reference = documentLog.BranchDocNo;

                        if (!string.IsNullOrEmpty(referenceDoc2))
                            arSales.CustomerReference = referenceDoc2;

                        if (!string.IsNullOrEmpty(transactionDate))
                            arSales.TransactionDate = Convert.ToDateTime(transactionDate);


                        arSales.Save();
                        arSales.Reload();

                        var arDocLog = DocumentLog.GetByDocumentId(arSales.DocumentId);
                        if (arDocLog != null)
                        {
                            if (currentSeries > 0)
                                arDocLog.ReferenceDoc = documentLog.BranchDocNo;

                            if (!string.IsNullOrEmpty(referenceDoc2))
                                arDocLog.ReferenceDoc2 = referenceDoc2;

                            if (!string.IsNullOrEmpty(transactionDate))
                                arSales.TransactionDate = Convert.ToDateTime(transactionDate);


                            arDocLog.Save();
                            arDocLog.Reload();

                            voucherHeaderDocumentId = arDocLog.DocumentId;

                        }
                    }
                }
                else
                {
                    // check if AR entry only
                    var arTrade = AccountsReceivableTrade.GetByDocumentId(documentLog.DocumentId);
                    if (arTrade != null)
                    {

                        if (!string.IsNullOrEmpty(referenceDoc2))
                            arTrade.CustomerReference = referenceDoc2;

                        if (!string.IsNullOrEmpty(transactionDate))
                            arTrade.TransactionDate = Convert.ToDateTime(transactionDate);

                        if (currentSeries > 0)
                            arTrade.Reference = documentLog.BranchDocNo;

                        arTrade.Save();
                        arTrade.Reload();

                        voucherHeaderDocumentId = arTrade.DocumentId;

                    }

                    var arNonTrade = AccountsReceivableNonTrade.GetByDocumentId(documentLog.DocumentId);
                    if (arNonTrade != null)
                    {
                        //if (!string.IsNullOrEmpty(referenceDoc2))
                        //    arNonTrade..CustomerReference = referenceDoc2;

                        if (!string.IsNullOrEmpty(transactionDate))
                            arNonTrade.TransactionDate = Convert.ToDateTime(transactionDate);

                        if (currentSeries > 0)
                            arNonTrade.Reference = documentLog.BranchDocNo;
                        arNonTrade.Save();
                        arNonTrade.Reload();

                        voucherHeaderDocumentId = arNonTrade.DocumentId;

                    }

                    var apTrade = AccountsPayableTrade.GetByDocumentId(documentLog.DocumentId);
                    if (apTrade != null)
                    {
                        // if (!string.IsNullOrEmpty(referenceDoc2))
                        //    apTrade.CustomerReference = referenceDoc2;

                        if (!string.IsNullOrEmpty(transactionDate))
                            apTrade.TransactionDate = Convert.ToDateTime(transactionDate);

                        if (currentSeries > 0)
                            apTrade.Reference = documentLog.BranchDocNo;

                        apTrade.Save();
                        apTrade.Reload();

                        voucherHeaderDocumentId = apTrade.DocumentId;

                    }

                    var apNonTrade = AccountsPayableNonTrade.GetByDocumentId(documentLog.DocumentId);
                    if (apNonTrade != null)
                    {
                        // if (!string.IsNullOrEmpty(referenceDoc2))
                        //     aNonTrade.CustomerReference = referenceDoc2;

                        if (!string.IsNullOrEmpty(transactionDate))
                            apNonTrade.TransactionDate = Convert.ToDateTime(transactionDate);

                        if (currentSeries > 0)
                            apNonTrade.Reference = documentLog.BranchDocNo;
                        apNonTrade.Save();
                        apNonTrade.Reload();

                        voucherHeaderDocumentId = apNonTrade.DocumentId;

                    }
                }

                if (voucherHeaderDocumentId > 0)
                {
                    var voucherHeader = VoucherHeader.GetByDocumentId(voucherHeaderDocumentId);
                    if (voucherHeader != null)
                    {
                        if (currentSeries > 0)
                            voucherHeader.DocReference = documentLog.BranchDocNo;

                        //if (!string.IsNullOrEmpty(referenceDoc2))
                        //    voucherHeader arDocLog.ReferenceDoc2 = referenceDoc2;

                        if (!string.IsNullOrEmpty(transactionDate))
                            voucherHeader.TransactionDate = Convert.ToDateTime(transactionDate);

                        voucherHeader.Save();
                        voucherHeader.Reload();

                        var voucherDetails = VoucherDetail.GetByVoucherId(voucherHeader.VoucherId);
                        if (voucherDetails != null)
                        {
                            foreach (VoucherDetail vDetail in voucherDetails)
                            {
                                if (!string.IsNullOrEmpty(transactionDate))
                                {
                                    vDetail.TransactionDate = Convert.ToDateTime(transactionDate);
                                    vDetail.Save();
                                    vDetail.Reload();
                                }


                                if (vDetail.LedgerId != null)
                                    if (Convert.ToInt32(vDetail.LedgerId) > 0)
                                    {
                                        if (vDetail.CustomerId != null)
                                            if (Convert.ToInt32(vDetail.CustomerId) > 0)
                                            {
                                                var customerLedger = CustomerLedger.GetByCustomerLedgerId((int)vDetail.LedgerId);
                                                if (customerLedger != null)
                                                {
                                                    if (currentSeries > 0)
                                                        customerLedger.DocReference = documentLog.BranchDocNo;
                                                    if (!string.IsNullOrEmpty(transactionDate))
                                                        customerLedger.TransactionDate = Convert.ToDateTime(transactionDate);

                                                    customerLedger.Save();
                                                    customerLedger.Reload();

                                                }

                                            }

                                        if (vDetail.ContactId != null)
                                            if (Convert.ToInt32(vDetail.ContactId) > 0)
                                            {
                                                var contactLedger = ContactLedger.GetByContactLedgerId((int)vDetail.LedgerId);
                                                if (contactLedger != null)
                                                {

                                                    if (!string.IsNullOrEmpty(transactionDate))
                                                        contactLedger.TransactionDate = Convert.ToDateTime(transactionDate);
                                                    if (currentSeries > 0)
                                                        contactLedger.DocReference = documentLog.BranchDocNo;
                                                    contactLedger.Save();
                                                    contactLedger.Reload();

                                                }

                                            }

                                        if (vDetail.PersonnelId != null)
                                            if (Convert.ToInt32(vDetail.PersonnelId) > 0)
                                            {
                                                var personnelLedger = PersonnelLedger.GetByPersonnelLedgerId((int)vDetail.LedgerId);
                                                if (personnelLedger != null)
                                                {
                                                    if (!string.IsNullOrEmpty(transactionDate))
                                                        personnelLedger.TransactionDate = Convert.ToDateTime(transactionDate);
                                                    if (currentSeries > 0)
                                                        personnelLedger.DocReference = documentLog.BranchDocNo;
                                                    personnelLedger.Save();
                                                    personnelLedger.Reload();

                                                }

                                            }

                                        if (vDetail.ProviderId != null)
                                            if (Convert.ToInt32(vDetail.ProviderId) > 0)
                                            {
                                                var providerLedger = ProviderLedger.GetByProviderLedgerId((int)vDetail.LedgerId);
                                                if (providerLedger != null)
                                                {
                                                    if (!string.IsNullOrEmpty(transactionDate))
                                                        providerLedger.TransactionDate = Convert.ToDateTime(transactionDate);
                                                    if (currentSeries > 0)
                                                        providerLedger.DocReference = documentLog.BranchDocNo;
                                                    providerLedger.Save();
                                                    providerLedger.Reload();

                                                }

                                            }


                                        if (vDetail.BranchId != null)
                                            if (Convert.ToInt32(vDetail.BranchId) > 0)
                                            {
                                                var branchLedger = BranchLedger.GetByBranchLedgerId((int)vDetail.LedgerId);
                                                if (branchLedger != null)
                                                {
                                                    if (!string.IsNullOrEmpty(transactionDate))
                                                        branchLedger.TransactionDate = Convert.ToDateTime(transactionDate);
                                                    if (currentSeries > 0)
                                                        branchLedger.DocReference = documentLog.BranchDocNo;
                                                    branchLedger.Save();
                                                    branchLedger.Reload();

                                                }

                                            }

                                        if (vDetail.ClientId != null)
                                            if (Convert.ToInt32(vDetail.ClientId) > 0)
                                            {
                                                var clientLedger = ClientLedger.GetByClientLedgerId((int)vDetail.LedgerId);
                                                if (clientLedger != null)
                                                {
                                                    if (!string.IsNullOrEmpty(transactionDate))
                                                        clientLedger.TransactionDate = Convert.ToDateTime(transactionDate);
                                                    if (currentSeries > 0)
                                                        clientLedger.DocReference = documentLog.BranchDocNo;
                                                    clientLedger.Save();
                                                    clientLedger.Reload();

                                                }

                                            }


                                        if (vDetail.MemberId != null)
                                            if (Convert.ToInt32(vDetail.MemberId) > 0)
                                            {
                                                var memberLedger = Generated.XPO.Coop.MemberLedger.GetByMemberLedgerId((int)vDetail.LedgerId);
                                                if (memberLedger != null)
                                                {
                                                    if (!string.IsNullOrEmpty(transactionDate))
                                                        memberLedger.TransactionDate = Convert.ToDateTime(transactionDate);
                                                    if (currentSeries > 0)
                                                        memberLedger.DocReference = documentLog.BranchDocNo;
                                                    memberLedger.Save();
                                                    memberLedger.Reload();

                                                }

                                            }


                                        if (vDetail.SubsidiaryAccountId != null)
                                            if (Convert.ToInt32(vDetail.SubsidiaryAccountId) > 0)
                                            {
                                                var subsidiaryAccountLedger = SubsidiaryAccountLedger.GetBySubsidiaryAccountLedgerId((int)vDetail.LedgerId);
                                                if (subsidiaryAccountLedger != null)
                                                {
                                                    if (!string.IsNullOrEmpty(transactionDate))
                                                        subsidiaryAccountLedger.TransactionDate = Convert.ToDateTime(transactionDate);
                                                    if (currentSeries > 0)
                                                        subsidiaryAccountLedger.DocReference = documentLog.BranchDocNo;
                                                    subsidiaryAccountLedger.Save();
                                                    subsidiaryAccountLedger.Reload();

                                                }

                                            }


                                    }
                            }

                        }



                    }

                }

            }
        }

        //public Int32 GetNextDocNo(String docCode, Int32 personnelId, DateTime transactionDate, Int32 branchId , Session session = null, int currentSeries = 0, string lastDocReference=null, string DocReference2=null, ref Dictionary<int,XPCustomObject> xpDict)
        //{
        //    Branch branch;
        //    Company company;
        //    DocumentType docType;
        //    BranchDocumentCounter branchDocCounter;
        //    Personnel personnel;
        //    if (session != null)
        //    {
        //        branch = (Branch)session.GetObjectByKey(typeof(Branch), Convert.ToInt32(branchId));
        //        company = new Company(session);
        //        docType = new DocumentType(session);
        //        personnel = new Personnel(session);
        //        branchDocCounter = new BranchDocumentCounter(session);
        //    }
        //    else
        //    {
        //        branch =(Branch)new Session().GetObjectByKey(typeof(Branch), Convert.ToInt32(branchId));

        //        docType = new DocumentType();
        //        company = new Company();
        //        personnel = new Personnel();
        //        branchDocCounter = new BranchDocumentCounter();

        //    }

        //    //XPCollection companyList;
        //    //ICollection companyList2;

        //    //if (session == null)
        //    //{
        //    //    companyList = new XPCollection(new Session(), typeof(Company));
        //    //    foreach (Company comp in companyList)
        //    //    {
        //    //        companyId = comp.CompanyId;
        //    //    }

        //    //}
        //    //else
        //    //{
        //    //    companyList2 = company.Session.GetObjectsFromQuery(company.ClassInfo, "Select * from Company");
        //    //    foreach (Company comp in companyList2)
        //    //    {
        //    //        companyId = comp.CompanyId;
        //    //    }

        //    //}

        //    personnel = personnel.Load(personnelId);

        //    this.CompanyId = branch.CompanyId;
        //    this.DocCode = docCode;
        //    if (currentSeries > 0)
        //    {
        //        this.DocNo = docType.SetDocNo(docCode, currentSeries, lastDocReference);
        //        this.BranchDocNo = branchDocCounter.SetDocNo(docCode, branch.BranchId, currentSeries, ref xpDict);
        //    }
        //    else
        //    {
        //        this.DocNo = docType.GetDocNo(docCode, lastDocReference);
        //        this.BranchDocNo = branchDocCounter.GetDocNo(docCode,branch.BranchId, lastDocReference);
        //    }
        //    this.TransactionDate = transactionDate;
        //    this.CreatedBy = personnelId;
        //    this.BranchId = branch.BranchId;
        //    this.Created = transactionDate;
        //    this.IsCancelled = false;
        //    if (lastDocReference != null)
        //        this.LastDocReference = lastDocReference;
        //    this.ReferenceDoc = lastDocReference;
        //    if (DocReference2 != null)
        //        this.ReferenceDoc2 = DocReference2;
        //    this.Save();
        //    personnel = null;
        //    return this.DocumentId;


        //}

        public Int32 GetNextDocNo(String docCode, Personnel personnel, DateTime transactionDate, Int32 branchId, Session session, string lastDocReference = null)
        {
           // Int32 companyId = 0;
            Company company;
            DocumentType docType;
            // this.OnChanged += PropChanged;
            BranchDocumentCounter branchDocCounter;
            if (session != null)
            {
                company = new Company(session);
                docType = new DocumentType(session);
                branchDocCounter = new BranchDocumentCounter(session);
            }
            else
            {

                docType = new DocumentType();
                company = new Company();
                branchDocCounter = new BranchDocumentCounter();
            }
            XPCollection companyList;
            ICollection companyList2;

            Branch branch = Branch.GetByBranchId(branchId, session);

            this.CompanyId = branch.CompanyId;
            this.DocCode = docCode;
            this.DocNo = docType.GetDocNo(docCode);
            this.BranchDocNo = branchDocCounter.GetDocNo(docCode, Convert.ToInt32(branchId));
            this.TransactionDate = transactionDate;
            this.CreatedBy = personnel.PersonnelId;
            this.HostBranchId = branchId;
          //  this.BranchId = branchId;
            this.Created = transactionDate;
            this.IsCancelled = false;

            if (lastDocReference != null)
                this.LastDocReference = lastDocReference;

            this.Save();

            return this.DocumentId;

        }

        public static string GetByDocNoByDocumentId(Int32 DocumentId, Session session = null)

        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            DocumentLog docLog = session.GetObjectByKey(typeof(DocumentLog), DocumentId) as DocumentLog;
            string docNo = null;
            if (docLog != null)
                docNo = docLog.BranchDocNo;
            return docNo;
        }

        public static DocumentLog GetByReferenceDoc(int branchId, string docCode, string referenceDoc, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string criteria = "HostBranchId="+ branchId + " AND DocCode='"+ docCode +"' AND ReferenceDoc='" + referenceDoc.ToString().Trim() + "'";
            XPCollection documentList = new XPCollection(session, typeof(DocumentLog), CriteriaOperator.Parse(criteria));
            if (documentList.Count > 0)
                return documentList[0] as DocumentLog;
            else
                return null;
        }
        public static DocumentLog GetByReferenceDoc2(int branchId, string docCode, string referenceDoc, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string criteria = "HostBranchId=" + branchId + " AND DocCode='" + docCode + "' AND ReferenceDoc2='" + referenceDoc.ToString().Trim() + "'";
            XPCollection documentList = new XPCollection(session, typeof(DocumentLog), CriteriaOperator.Parse(criteria));
            if (documentList.Count > 0)
                return documentList[0] as DocumentLog;
            else
                return null;
        }


        public static DocumentLog CancelDocument(int documentId, int? transactionId = null, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            var doc = DocumentLog.GetByDocumentId(documentId, session: session);
            if (doc != null)
            {
                doc.IsCancelled = true;
                doc.Save();
                doc.Reload();

                if (transactionId != null)
                {
                    doc.UpdateTransactionIds(transactionId, isRemove: false);
                }




            }

            return doc;
        }
    }
}
