using DevExpress.ReportServer.ServiceModel.DataContracts;
using DevExpress.Xpo;
using DevExpress.XtraReports.ReportGeneration.Wizard.Views;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.GeneratedTypes.XPO;
using McREAD.Interfaces;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Enterprise.Reports
{
    public partial class DocumentActionTool : McREAD.Interfaces.IDocumentService
    {

        public async Task PerformDocumentActionAsync(McREAD.Interfaces.DocumentData documentData, TaskCompletionSource<bool> previewShownTcs = null)
        {
            if (!McREAD.Utilities.MoreFunctions.IsInDesignMode())
            {
                try
                {
                    if (documentData.DocumentType.IsVoucher)
                    {


                    }
                    else
                    {
                        if (documentData.DocumentType.DocCode == Enterprise.Controls.DocumentTypeCodes.ChargeSalesInvoiceDocumentCode.ToUpper())
                        {
                            // PrintChargeInvoice(documentData.Parameters);
                        }
                        else if (documentData.DocumentType.DocCode == Enterprise.Controls.DocumentTypeCodes.SalesOrderDocumentCode.ToUpper())
                        {
                            //PrintSalesOrder(documentData.Parameters);
                        }
                        else if (documentData.DocumentType.DocCode == Enterprise.Controls.DocumentTypeCodes.StockReceivingDocumentCode)
                        {
                            //PrintStockReceipt(documentData.Parameters);
                        }
                        else if (documentData.DocumentType.DocCode == Enterprise.Controls.DocumentTypeCodes.DeliveryReceiptDocumentCode.ToUpper())
                        {
                            //PrintDeliveryReceipt(documentData.Parameters);
                        }
                        else if (documentData.DocumentType.DocCode == Enterprise.Controls.DocumentTypeCodes.CommercialDeliveryReceiptDocumentCode.ToUpper())
                        {
                            // PrintCommercialDeliveryReceipt(documentData.Parameters);
                        }
                        else if (documentData.DocumentType.DocCode == Enterprise.Controls.DocumentTypeCodes.PurchaseOrderDocumentCode.ToUpper())
                        {

                            ApprovePO(documentData);
                        }
                        else if (documentData.DocumentType.DocCode == Enterprise.Controls.DocumentTypeCodes.PurchaseRequestDocumentCode.ToUpper())
                        {
                            //PrintPurchaseRequest(documentData.Parameters);
                        }
                        else if (documentData.DocumentType.DocCode == Enterprise.Controls.DocumentTypeCodes.SalesReturnDocumentCode.ToUpper())
                        {
                            //PrintSalesReturn(documentData.Parameters);
                        }
                        else if (documentData.DocumentType.DocCode == Enterprise.Controls.DocumentTypeCodes.CashSalesInvoiceDocumentCode.ToUpper())
                        {
                            //PrintCashSalesInvoice(documentData.Parameters);
                        }
                        else if (documentData.DocumentType.DocCode == Enterprise.Controls.DocumentTypeCodes.WithdrawalSlipDocumentCode.ToUpper())
                        {
                            //PrintStockIssuance(documentData.Parameters);
                        }
                    }
                }
                catch (Exception err)
                {
                    throw err;
                }
            }
        }


        #region "Document Actions"

        Session session = null;

        public bool ApprovePO(McREAD.Interfaces.DocumentData documentData)
        {

            bool returnValue = false;
            Dictionary<string, object> parameters = (Dictionary<string, object>)documentData.Parameters;

            Session session = parameters.ContainsKey("session") ? (Session)parameters["session"] : null;

            int DocumentId = parameters.ContainsKey("DocumentId") ? Convert.ToInt32(parameters["DocumentId"]) : 0;

            Personnel approvingPersonnel = Personnel.GetByPersonnelId(Convert.ToInt32(parameters["ApprovingPersonnelId"]));

            DateTime approvalDate = documentData.ActionDate; // Convert.ToDateTime(parameters["DateOfApproval"]);

            bool IsDoNotChangeTransactionDate = parameters.ContainsKey("IsDoNotChangeTransactionDate") ? Convert.ToBoolean(parameters["IsDoNotChangeTransactionDate"]) : false;

            DocumentType docType = documentData.DocumentType;

            int actionTakenId = Convert.ToInt32(Enterprise.Types.Enum.DocumentStatusActionTaken.Approved);

            if (docType == null)
            {
                var docLog = DocumentLog.GetByDocumentId(DocumentId);
                docType = DocumentType.GetByDocCode(docLog.DocCode);

            }

            foreach (var item in documentData.Parameters)
            {
                if (item.Key == "session")
                    session = (Session)item.Value;
                else
                    session = new Session();

                ArrayList PurchaseOrderIds = parameters.ContainsKey("PurchaseOrderIds") ? (ArrayList)(parameters["PurchaseOrderIds"]) : new ArrayList();

                if (PurchaseOrderIds.Count > 0)
                {
                    if (MessageBox.Show("About to APPROVE PO/s ", "APPROVE Purchase Order", MessageBoxButtons.OKCancel) == System.Windows.Forms.DialogResult.OK)
                    {
                        foreach (var poId in PurchaseOrderIds)
                        {
                            PurchaseOrder po = PurchaseOrder.GetByPurchaseOrderId(Convert.ToInt32(poId), session);
                            returnValue = po.Approve(Personnel.GetByPersonnelId(documentData.ActionTakenByPersonnelId), DateTime.Now, Enterprise.Controls.Globals.IsDoNotChangeTransactionDate);

                            // DocumentLog docLogPO = new DocumentLog(session);

                            DocumentLog docLogCV = new DocumentLog(session);
                            Personnel pers = Enterprise.Controls.Globals.LoggedPersonnel;
                            TransactionLog transLog = new TransactionLog(session);
                            Provider provider = new Provider(session);
                            provider = Provider.GetByProviderId(Convert.ToInt32(po.ProviderId));

                            DocumentInfoView docLogPO = DocumentInfoView.GetByDocumentId(po.DocumentId, session: session);

                            string po_no = docLogPO.DocNo;
                            transLog.GetTransactionLogId(Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId), DateTime.Now, String.Format("{0}  {1}", Convert.ToString(docLogPO.DocNo) + "-" + docLogPO.DocNo, Convert.ToString(provider.ProviderName)), "Approved PO", hostBranch: Enterprise.Controls.Globals.DefaultBranch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: docLogPO.DocumentId);

                            Nullable<int> createdBy = docLogPO.CreatedBy;


                            DocumentLog doc = DocumentLog.GetByDocumentId(DocumentId);
                            var docTakenLog = Enterprise.Types.GeneratedTypes.XPO.DocumentActionLog.IsNotActionTakenYet(approvingPersonnel.PersonnelId, DocumentId, actionTakenId, session: session);
                            if (docTakenLog == null)
                            {
                                if (docType.NumberOfApprovingPersonnel == 1 || docType.NumberOfApprovingPersonnel == 0)
                                {
                                    if (documentData.DocumentType.DocCode == Enterprise.Controls.DocumentTypeCodes.ChargeSalesInvoiceDocumentCode.ToUpper())
                                    {
                                        //PrintChargeInvoice(documentData.Parameters);
                                    }
                                    else if (documentData.DocumentType.DocCode == Enterprise.Controls.DocumentTypeCodes.SalesOrderDocumentCode.ToUpper())
                                    {
                                        //PrintSalesOrder(documentData.Parameters);
                                    }
                                    else if (documentData.DocumentType.DocCode == Enterprise.Controls.DocumentTypeCodes.StockReceivingDocumentCode)
                                    {
                                        //PrintStockReceipt(documentData.Parameters);
                                    }
                                    else if (documentData.DocumentType.DocCode == Enterprise.Controls.DocumentTypeCodes.DeliveryReceiptDocumentCode.ToUpper())
                                    {
                                        //PrintDeliveryReceipt(documentData.Parameters);
                                    }
                                    else if (documentData.DocumentType.DocCode == Enterprise.Controls.DocumentTypeCodes.CommercialDeliveryReceiptDocumentCode.ToUpper())
                                    {
                                        //PrintCommercialDeliveryReceipt(documentData.Parameters);
                                    }
                                    else if (documentData.DocumentType.DocCode == Enterprise.Controls.DocumentTypeCodes.PurchaseOrderDocumentCode.ToUpper())
                                    {
                                        //PrintPurchaseOrder(documentData.Parameters);
                                    }
                                    else if (documentData.DocumentType.DocCode == Enterprise.Controls.DocumentTypeCodes.PurchaseRequestDocumentCode.ToUpper())
                                    {
                                        //PrintPurchaseRequest(documentData.Parameters);
                                    }
                                    else if (documentData.DocumentType.DocCode == Enterprise.Controls.DocumentTypeCodes.SalesReturnDocumentCode.ToUpper())
                                    {
                                        //PrintSalesReturn(documentData.Parameters);
                                    }
                                    else if (documentData.DocumentType.DocCode == Enterprise.Controls.DocumentTypeCodes.CashSalesInvoiceDocumentCode.ToUpper())
                                    {
                                        //PrintCashSalesInvoice(documentData.Parameters);
                                    }
                                    else if (documentData.DocumentType.DocCode == Enterprise.Controls.DocumentTypeCodes.WithdrawalSlipDocumentCode.ToUpper())
                                    {
                                        //PrintStockIssuance(documentData.Parameters);
                                    }



                                    po.IsApproved = true;
                                    //po.IsHold = false;
                                    po.ApprovedBy = approvingPersonnel.PersonnelId;
                                    //this.DateOfApproval = approvalDate;
                                    //Enterprise.Types.GeneratedTypes.XPO.DocumentActionLog.LogDocumentAction(approvingPersonnel.PersonnelId, this.DocumentId, 100);
                                }


                                if (doc.DocNo.Substring(0, 2) == docType.DocCode)
                                {
                                    if (approvalDate < DateTime.Now.Date)
                                    {
                                        if (IsDoNotChangeTransactionDate)
                                        { }
                                        else
                                            po.TransactionDate = approvalDate;
                                        po.DateOfApproval = approvalDate;
                                    }
                                    else
                                    {
                                        po.DateOfApproval = approvalDate;
                                        if (approvalDate > DateTime.Now.Date)
                                            if (IsDoNotChangeTransactionDate)
                                            { }
                                            else
                                                po.TransactionDate = DateTime.Now;
                                        else
                                        {
                                            if (IsDoNotChangeTransactionDate)
                                            { }
                                            else
                                                po.TransactionDate = po.DateOfApproval;
                                        }
                                    }
                                }

                                Enterprise.Types.GeneratedTypes.XPO.DocumentActionLog.LogDocumentAction(approvingPersonnel.PersonnelId, DocumentId, actionTakenId, approvalDate);

                                int numberOfApprovers = docType.NumberOfApprovingPersonnel;
                                int numberOfApproved = DocumentActionLog.CountNumberOfActionTakenByDocumentIdAndActionTaken((int)DocumentId, (byte)Enterprise.Types.Enum.DocumentStatusActionTaken.Approved);

                                po.IsApproved = Enterprise.Types.GeneratedTypes.XPO.DocumentActionLog.IsActionTaken(DocumentId, actionTakenId, docType.NumberOfApprovingPersonnel);

                                if (!po.IsApproved)
                                {
                                    if (numberOfApproved < numberOfApprovers && numberOfApprovers > 0 && numberOfApproved > 0)
                                        po.POStatus = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.PartiallyApproved);

                                }

                                //if (numberOfApproved >= numberOfApprovers && numberOfApprovers > 0)
                                //    this.IsApproved = true;
                                //else
                                //    this.IsApproved = false;


                                //if (numberOfApproved + 1 >= numberOfApprovers)
                                //    this.IsApproved = true;
                                //else
                                //    this.IsApproved = false;


                                if (po.IsApproved)
                                    po.POStatus = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Approved);
                                po.Save();
                                po.Reload();

                            }
                    
                            
                            
                            else
                                MessageBox.Show($"You have already approved this document on {docTakenLog.DateOfAction.ToShortDateString()}", "Approve Document", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }

            return returnValue;
        }


        public bool PerformDocumentAction(McREAD.Interfaces.DocumentData documentData)
        {
            bool returnValue = false;
            Dictionary<string, object> parameters = (Dictionary<string, object>)documentData.Parameters;

            Session session = parameters.ContainsKey("session") ? (Session)parameters["session"] : null;

            int DocumentId = parameters.ContainsKey("DocumentId") ? Convert.ToInt32(parameters["DocumentId"]) : 0;

            Personnel actionTakenByPersonnel = Personnel.GetByPersonnelId(Convert.ToInt32(documentData.ActionTakenByPersonnelId));

            DateTime actionDate = documentData.ActionDate; // Convert.ToDateTime(parameters["DateOfApproval"]);

            bool IsDoNotChangeTransactionDate = parameters.ContainsKey("IsDoNotChangeTransactionDate") ? Convert.ToBoolean(parameters["IsDoNotChangeTransactionDate"]) : false;

            DocumentType docType = documentData.DocumentType;

            byte actionTakenId = Convert.ToByte(documentData.ActionTobeTakenId);

            string actionDescription = string.Empty;
            string action = string.Empty;

            if (actionTakenId == Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Approved))
            {
                actionDescription = "Approved";
                action = "Approve";
            }
            else if (actionTakenId == Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.DisApproved))
            {
                actionDescription = "Disapproved";
                action = "Disapprove";
            }
            else if (actionTakenId == Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Checked))
            {
                actionDescription = "Checked";
                action = "Check";
            }
            else if (actionTakenId == Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Audited))
            {
                actionDescription = "Audited";
                action = "Audit";
            }
            else if (actionTakenId == Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Held))
            {
                actionDescription = "Held";
                action = "Hold";
            }
            else if (actionTakenId == Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Cancelled))
            {
                actionDescription = "Cancelled";
                action = "Cancel";
            }
            else if (actionTakenId == Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Paid))
            {
                actionDescription = "Paid"; 
                action = "Pay";
            }
            else if (actionTakenId == Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Released))
            {
                actionDescription = "Released";
                action = "Release";
            }
            else if (actionTakenId == Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Served))
            {
                actionDescription = "Served";
                action = "Serve";
            }
            else if (actionTakenId == Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Pending))
            {
                actionDescription = "Pending";  
                action = "Set to Pending";
            }
            else if (actionTakenId == Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Closed))
            {
                actionDescription = "Closed";
                action = "Close";
            }
            else if (actionTakenId == Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Validated))
            {
                actionDescription = "Validated";
                action = "Validate";
            }
            else if (actionTakenId == Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.PartiallyApproved))
            {
                actionDescription = "Partially Approved";
                action = "Partially Approve";
            }
            else if (actionTakenId == Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Partial))
            {
                actionDescription = "Partial";
                action = "Set to Partial";
            }
            else if (actionTakenId == Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Received))
            {
                actionDescription = "Received";
                action = "Receive";
            }
            else if (actionTakenId == Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Released))
            {
                actionDescription = "Released";
                action = "Release";
            }

            foreach (var item in documentData.Parameters)
            {
                if (item.Key == "session")
                    session = (Session)item.Value;
                else
                    session = new Session();

                ArrayList DocumentIds = parameters.ContainsKey("DocumentIds") ? (ArrayList)(parameters["DocumentIds"]) : new ArrayList();

                if (DocumentIds.Count > 0)
                {
                    if (MessageBox.Show($"About to mark as {actionDescription} ", $"{action} {documentData.DocumentType.DocumentTitle}", MessageBoxButtons.OKCancel) == System.Windows.Forms.DialogResult.OK)
                    {
                        foreach (int documentId in DocumentIds)
                        {
                            var docLog = DocumentLog.GetByDocumentId(DocumentId);
                            docType = DocumentType.GetByDocCode(docLog.DocCode);

                            XPCustomObject document = null;

                            if (documentData.DocumentType.DocCode == Enterprise.Controls.DocumentTypeCodes.ChargeSalesInvoiceDocumentCode.ToUpper())
                            {
                                document = SalesHeader.GetByDocumentId(documentId, session);
                            }
                            else if (documentData.DocumentType.DocCode == Enterprise.Controls.DocumentTypeCodes.SalesOrderDocumentCode.ToUpper())
                            {
                                document = SalesOrder.GetByDocumentId(documentId, session);
                            }
                            else if (documentData.DocumentType.DocCode == Enterprise.Controls.DocumentTypeCodes.StockReceivingDocumentCode)
                            {
                                document = StockReceipt.GetByDocumentId(documentId, session);
                            }
                            else if (documentData.DocumentType.DocCode == Enterprise.Controls.DocumentTypeCodes.DeliveryReceiptDocumentCode.ToUpper())
                            {
                                document = Delivery.GetByDocumentId(documentId, session);
                            }
                            else if (documentData.DocumentType.DocCode == Enterprise.Controls.DocumentTypeCodes.CommercialDeliveryReceiptDocumentCode.ToUpper())
                            {
                                document = Delivery.GetByDocumentId(documentId, session);
                            }
                            else if (documentData.DocumentType.DocCode == Enterprise.Controls.DocumentTypeCodes.PurchaseOrderDocumentCode.ToUpper())
                            {
                                document = PurchaseOrder.GetByDocumentId(documentId, session);
                            }
                            else if (documentData.DocumentType.DocCode == Enterprise.Controls.DocumentTypeCodes.PurchaseRequestDocumentCode.ToUpper())
                            {
                                document = PurchaseRequest.GetByDocumentId(documentId, session);
                            }
                            else if (documentData.DocumentType.DocCode == Enterprise.Controls.DocumentTypeCodes.SalesReturnDocumentCode.ToUpper())
                            {
                                document = SalesReturn.GetByDocumentId(documentId, session);
                            }
                            else if (documentData.DocumentType.DocCode == Enterprise.Controls.DocumentTypeCodes.CashSalesInvoiceDocumentCode.ToUpper())
                            {
                                document = SalesHeader.GetByDocumentId(documentId, session);
                            }
                            else if (documentData.DocumentType.DocCode == Enterprise.Controls.DocumentTypeCodes.WithdrawalSlipDocumentCode.ToUpper())
                            {
                                document = StockIssuance.GetByDocumentId(documentId, session);
                            }

                            DocumentLog docLogCV = new DocumentLog(session);
                            Personnel pers = Enterprise.Controls.Globals.LoggedPersonnel;
                            TransactionLog transLog = new TransactionLog(session);

                            DocumentInfoView docInfo = DocumentInfoView.GetByDocumentId(documentId, session: session);

                            Branch hostBranch = Branch.GetByBranchId(docInfo.HostBranchId, session);

                            transLog.GetTransactionLogId(Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId), DateTime.Now, description: String.Format("{0}  {1}", Convert.ToString(docInfo.DocNo) + "-" + docInfo.DocNo, GetEntityName(document)), actionDescription, hostBranch: hostBranch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: docInfo.DocumentId);

                            Nullable<int> createdBy = docInfo.CreatedBy;

                            //DocumentLog doc = DocumentLog.GetByDocumentId(DocumentId);
                            var docTakenLog = Enterprise.Types.GeneratedTypes.XPO.DocumentActionLog.IsNotActionTakenYet(actionTakenByPersonnel.PersonnelId, DocumentId, actionTakenId, session: session);
                            if (docTakenLog == null)
                            {
                                if (docType.NumberOfApprovingPersonnel == 1 || docType.NumberOfApprovingPersonnel == 0)
                                {
                                    if (documentData.DocumentType.DocCode == Enterprise.Controls.DocumentTypeCodes.ChargeSalesInvoiceDocumentCode.ToUpper())
                                    {
                                        //PrintChargeInvoice(documentData.Parameters);
                                    }
                                    else if (documentData.DocumentType.DocCode == Enterprise.Controls.DocumentTypeCodes.SalesOrderDocumentCode.ToUpper())
                                    {
                                        //PrintSalesOrder(documentData.Parameters);
                                    }
                                    else if (documentData.DocumentType.DocCode == Enterprise.Controls.DocumentTypeCodes.StockReceivingDocumentCode)
                                    {
                                        //PrintStockReceipt(documentData.Parameters);
                                    }
                                    else if (documentData.DocumentType.DocCode == Enterprise.Controls.DocumentTypeCodes.DeliveryReceiptDocumentCode.ToUpper())
                                    {
                                        //PrintDeliveryReceipt(documentData.Parameters);
                                    }
                                    else if (documentData.DocumentType.DocCode == Enterprise.Controls.DocumentTypeCodes.CommercialDeliveryReceiptDocumentCode.ToUpper())
                                    {
                                        //PrintCommercialDeliveryReceipt(documentData.Parameters);
                                    }
                                    else if (documentData.DocumentType.DocCode == Enterprise.Controls.DocumentTypeCodes.PurchaseOrderDocumentCode.ToUpper())
                                    {
                                        //PrintPurchaseOrder(documentData.Parameters);
                                    }
                                    else if (documentData.DocumentType.DocCode == Enterprise.Controls.DocumentTypeCodes.PurchaseRequestDocumentCode.ToUpper())
                                    {
                                        //PrintPurchaseRequest(documentData.Parameters);
                                    }
                                    else if (documentData.DocumentType.DocCode == Enterprise.Controls.DocumentTypeCodes.SalesReturnDocumentCode.ToUpper())
                                    {
                                        //PrintSalesReturn(documentData.Parameters);
                                    }
                                    else if (documentData.DocumentType.DocCode == Enterprise.Controls.DocumentTypeCodes.CashSalesInvoiceDocumentCode.ToUpper())
                                    {
                                        //PrintCashSalesInvoice(documentData.Parameters);
                                    }
                                    else if (documentData.DocumentType.DocCode == Enterprise.Controls.DocumentTypeCodes.WithdrawalSlipDocumentCode.ToUpper())
                                    {
                                        //PrintStockIssuance(documentData.Parameters);
                                    }
                                }

                                if (docInfo.DocNo.Substring(0, 2) == docType.DocCode)
                                {
                                    if (actionDate < DateTime.Now.Date)
                                    {
                                        if (IsDoNotChangeTransactionDate)
                                        { }
                                        else
                                            EditTransactionDate(document, actionDate);
                                        //po.DateOfApproval = actionDate;
                                    }
                                    else
                                    {
                                        //po.DateOfApproval = actionDate;
                                        if (actionDate > DateTime.Now.Date)
                                            if (IsDoNotChangeTransactionDate)
                                            { }
                                            else
                                                EditTransactionDate(document, DateTime.Now);
                                        else
                                        {
                                            if (IsDoNotChangeTransactionDate)
                                            { }
                                            else
                                                EditTransactionDate(document, actionDate);
                                        }
                                    }
                                }

                                Enterprise.Types.GeneratedTypes.XPO.DocumentActionLog.LogDocumentAction(documentData.ActionTakenByPersonnelId, DocumentId, actionTakenId, actionDate);
                                Byte DocStatus = 0;
                                int numberOfApprovers = docType.NumberOfApprovingPersonnel;
                                int numberOfApproved = 0;
                                if (actionTakenId == Convert.ToInt32(Enterprise.Types.Enum.DocumentStatusActionTaken.Approved))
                                    numberOfApproved = DocumentActionLog.CountNumberOfActionTakenByDocumentIdAndActionTaken((int)DocumentId, (byte)actionTakenId);

                                bool isActionTaken =  Enterprise.Types.GeneratedTypes.XPO.DocumentActionLog.IsActionTaken(DocumentId, actionTakenId, docType.NumberOfApprovingPersonnel);

                                if (isActionTaken)
                                {
                                    DocStatus = Convert.ToByte(actionTakenId);
                                    SetDocumentStatus(document, DocStatus);
                                }

                                if (actionTakenId == Convert.ToInt32(Enterprise.Types.Enum.DocumentStatusActionTaken.Approved))
                                {
                                    if (numberOfApproved < numberOfApprovers && numberOfApprovers > 0 && numberOfApproved > 0)
                                    {
                                        DocStatus = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.PartiallyApproved);
                                        SetDocumentStatus(document, DocStatus);
                                    }
                                }
                            }
                            else
                                MessageBox.Show($"You have already marked as {actionDescription} this document on {docTakenLog.DateOfAction.ToShortDateString()}", $"{action} {documentData.DocumentType.DocumentTitle}", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }

            }

            return returnValue;
        }

        public void EditTransactionDate<XPCustomObject>(XPCustomObject xpoObject, DateTime targetDate) where XPCustomObject : DevExpress.Xpo.XPCustomObject
        {
            if (xpoObject is StockIssuance)
            {
                ((StockIssuance)(object)xpoObject).TransactionDate = targetDate;
            }
            else if (xpoObject is PurchaseOrder)
            {
                ((PurchaseOrder)(object)xpoObject).TransactionDate = targetDate;
            }
            else if (xpoObject is SalesOrder)
            {
                ((SalesOrder)(object)xpoObject).TransactionDate = targetDate;
            }
            else if (xpoObject is Delivery)
            {
                ((Delivery)(object)xpoObject).DeliveryDate = targetDate;
            }
            else if (xpoObject is StockReceipt)
            {
                ((StockReceipt)(object)xpoObject).TransactionDate = targetDate;
            }
            else if (xpoObject is SalesHeader)
            {
                ((SalesHeader)(object)xpoObject).TransactionDate = targetDate;
            }
            else if (xpoObject is PurchaseRequest)
            {  
                ((PurchaseRequest)(object)xpoObject).TransactionDate = targetDate;
            }
            else if (xpoObject is SalesReturn)
            {
                ((SalesReturn)(object)xpoObject).TransactionDate = targetDate; 
            }
                 


            xpoObject.Save();
            xpoObject.Reload();

        }




        public string GetEntityName<XPCustomObject>(XPCustomObject xpoObject) where XPCustomObject : DevExpress.Xpo.XPCustomObject
        {
            if (xpoObject is StockIssuance)
            {
                if (((StockIssuance)(object)xpoObject).CustomerId != null)
                {
                    Customer cust = Customer.GetByCustomerId(Convert.ToInt32(((StockIssuance)(object)xpoObject).CustomerId));
                    return cust.CustomerName;
                }
                else if (((StockIssuance)(object)xpoObject).PersonnelId != null)
                {
                    Personnel pers = Personnel.GetByPersonnelId(Convert.ToInt32(((StockIssuance)(object)xpoObject).PersonnelId));
                    return pers.PersonName;
                }
                else if (((StockIssuance)(object)xpoObject).ProviderId != null)
                {
                    Provider prov = Provider.GetByProviderId(Convert.ToInt32(((StockIssuance)(object)xpoObject).ProviderId));
                    return prov.ProviderName;
                }
                else if (((StockIssuance)(object)xpoObject).ContactId != null)
                {
                    Contact cont = Contact.GetByContactId(Convert.ToInt32(((StockIssuance)(object)xpoObject).ContactId));
                    return cont.ContactName;
                }
                else if (((StockIssuance)(object)xpoObject).ClientId != null)
                {
                    Client client = Client.GetByClientId(Convert.ToInt32(((StockIssuance)(object)xpoObject).ClientId));
                    return client.ClientName;
                }
                else if (((StockIssuance)(object)xpoObject).MemberId != null)
                {
                    Enterprise.Types.Generated.XPO.Coop.Member Member = Enterprise.Types.Generated.XPO.Coop.Member.GetByMemberId(Convert.ToInt32(((StockIssuance)(object)xpoObject).MemberId));
                    return Member.MemberName;
                }
                else if (((StockIssuance)(object)xpoObject).SubsidiaryAccountId != null)
                {
                    SubsidiaryAccount SubsidiaryAccount = SubsidiaryAccount.GetBySubsidiaryAccountId(Convert.ToInt32(((StockIssuance)(object)xpoObject).SubsidiaryAccountId));
                    return SubsidiaryAccount.AccountName;
                }
                else if (((StockIssuance)(object)xpoObject).BranchId != null)
                {
                    Branch Branch = Branch.GetByBranchId(Convert.ToInt32(((StockIssuance)(object)xpoObject).BranchId));
                    return Branch.BranchName;
                }
                else
                {
                    return string.Empty;
                }


            }
            else if (xpoObject is PurchaseOrder)
            {
                if (((PurchaseOrder)(object)xpoObject).CustomerId != null)
                {
                    Customer cust = Customer.GetByCustomerId(Convert.ToInt32(((PurchaseOrder)(object)xpoObject).CustomerId));
                    return cust.CustomerName;
                }
                else if (((PurchaseOrder)(object)xpoObject).PersonnelId != null)
                {
                    Personnel pers = Personnel.GetByPersonnelId(Convert.ToInt32(((PurchaseOrder)(object)xpoObject).PersonnelId));
                    return pers.PersonName;
                }
                else if (((PurchaseOrder)(object)xpoObject).ProviderId != null)
                {
                    Provider prov = Provider.GetByProviderId(Convert.ToInt32(((PurchaseOrder)(object)xpoObject).ProviderId));
                    return prov.ProviderName;
                }
                else if (((PurchaseOrder)(object)xpoObject).ContactId != null)
                {
                    Contact cont = Contact.GetByContactId(Convert.ToInt32(((PurchaseOrder)(object)xpoObject).ContactId));
                    return cont.ContactName;
                }
                else if (((PurchaseOrder)(object)xpoObject).ClientId != null)
                {
                    Client client = Client.GetByClientId(Convert.ToInt32(((PurchaseOrder)(object)xpoObject).ClientId));
                    return client.ClientName;
                }
                else if (((PurchaseOrder)(object)xpoObject).MemberId != null)
                {
                    Enterprise.Types.Generated.XPO.Coop.Member Member = Enterprise.Types.Generated.XPO.Coop.Member.GetByMemberId(Convert.ToInt32(((PurchaseOrder)(object)xpoObject).MemberId));
                    return Member.MemberName;
                }
                else if (((PurchaseOrder)(object)xpoObject).SubsidiaryAccountId != null)
                {
                    SubsidiaryAccount SubsidiaryAccount = SubsidiaryAccount.GetBySubsidiaryAccountId(Convert.ToInt32(((PurchaseOrder)(object)xpoObject).SubsidiaryAccountId));
                    return SubsidiaryAccount.AccountName;
                }
                else if (((PurchaseOrder)(object)xpoObject).BranchId != null)
                {
                    Branch Branch = Branch.GetByBranchId(Convert.ToInt32(((PurchaseOrder)(object)xpoObject).BranchId));
                    return Branch.BranchName;
                }
                else
                {
                    return string.Empty;
                }
            }
            else if (xpoObject is SalesOrder)
            {
                if (((SalesOrder)(object)xpoObject).CustomerId != null)
                {
                    Customer cust = Customer.GetByCustomerId(Convert.ToInt32(((SalesOrder)(object)xpoObject).CustomerId));
                    return cust.CustomerName;
                }
                else if (((SalesOrder)(object)xpoObject).PersonnelId != null)
                {
                    Personnel pers = Personnel.GetByPersonnelId(Convert.ToInt32(((SalesOrder)(object)xpoObject).PersonnelId));
                    return pers.PersonName;
                }
                else if (((SalesOrder)(object)xpoObject).ProviderId != null)
                {
                    Provider prov = Provider.GetByProviderId(Convert.ToInt32(((SalesOrder)(object)xpoObject).ProviderId));
                    return prov.ProviderName;
                }
                else if (((SalesOrder)(object)xpoObject).ContactId != null)
                {
                    Contact cont = Contact.GetByContactId(Convert.ToInt32(((SalesOrder)(object)xpoObject).ContactId));
                    return cont.ContactName;
                }
                else if (((SalesOrder)(object)xpoObject).ClientId != null)
                {
                    Client client = Client.GetByClientId(Convert.ToInt32(((SalesOrder)(object)xpoObject).ClientId));
                    return client.ClientName;
                }
                else if (((SalesOrder)(object)xpoObject).MemberId != null)
                {
                    Enterprise.Types.Generated.XPO.Coop.Member Member = Enterprise.Types.Generated.XPO.Coop.Member.GetByMemberId(Convert.ToInt32(((SalesOrder)(object)xpoObject).MemberId));
                    return Member.MemberName;
                }
                else if (((SalesOrder)(object)xpoObject).SubsidiaryAccountId != null)
                {
                    SubsidiaryAccount SubsidiaryAccount = SubsidiaryAccount.GetBySubsidiaryAccountId(Convert.ToInt32(((SalesOrder)(object)xpoObject).SubsidiaryAccountId));
                    return SubsidiaryAccount.AccountName;
                }
                else if (((SalesOrder)(object)xpoObject).BranchId != null)
                {
                    Branch Branch = Branch.GetByBranchId(Convert.ToInt32(((SalesOrder)(object)xpoObject).BranchId));
                    return Branch.BranchName;
                }
                else
                {
                    return string.Empty;
                }
            }
            else if (xpoObject is Delivery)
            {
                if (((Delivery)(object)xpoObject).CustomerId != null)
                {
                    Customer cust = Customer.GetByCustomerId(Convert.ToInt32(((Delivery)(object)xpoObject).CustomerId));
                    return cust.CustomerName;
                }
                else if (((Delivery)(object)xpoObject).PersonnelId != null)
                {
                    Personnel pers = Personnel.GetByPersonnelId(Convert.ToInt32(((Delivery)(object)xpoObject).PersonnelId));
                    return pers.PersonName;
                }
                else if (((Delivery)(object)xpoObject).ProviderId != null)
                {
                    Provider prov = Provider.GetByProviderId(Convert.ToInt32(((Delivery)(object)xpoObject).ProviderId));
                    return prov.ProviderName;
                }
                else if (((Delivery)(object)xpoObject).ContactId != null)
                {
                    Contact cont = Contact.GetByContactId(Convert.ToInt32(((Delivery)(object)xpoObject).ContactId));
                    return cont.ContactName;
                }
                else if (((Delivery)(object)xpoObject).ClientId != null)
                {
                    Client client = Client.GetByClientId(Convert.ToInt32(((Delivery)(object)xpoObject).ClientId));
                    return client.ClientName;
                }
                else if (((Delivery)(object)xpoObject).MemberId != null)
                {
                    Enterprise.Types.Generated.XPO.Coop.Member Member = Enterprise.Types.Generated.XPO.Coop.Member.GetByMemberId(Convert.ToInt32(((Delivery)(object)xpoObject).MemberId));
                    return Member.MemberName;
                }
                else if (((Delivery)(object)xpoObject).SubsidiaryAccountId != null)
                {
                    SubsidiaryAccount SubsidiaryAccount = SubsidiaryAccount.GetBySubsidiaryAccountId(Convert.ToInt32(((Delivery)(object)xpoObject).SubsidiaryAccountId));
                    return SubsidiaryAccount.AccountName;
                }
                else if (((Delivery)(object)xpoObject).BranchId != null)
                {
                    Branch Branch = Branch.GetByBranchId(Convert.ToInt32(((Delivery)(object)xpoObject).BranchId));
                    return Branch.BranchName;
                }
                else
                {
                    return string.Empty;
                }
            }
            else if (xpoObject is StockReceipt)
            {
                if (((StockReceipt)(object)xpoObject).CustomerId != null)
                {
                    Customer cust = Customer.GetByCustomerId(Convert.ToInt32(((StockReceipt)(object)xpoObject).CustomerId));
                    return cust.CustomerName;
                }
                else if (((StockReceipt)(object)xpoObject).PersonnelId != null)
                {
                    Personnel pers = Personnel.GetByPersonnelId(Convert.ToInt32(((StockReceipt)(object)xpoObject).PersonnelId));
                    return pers.PersonName;
                }
                else if (((StockReceipt)(object)xpoObject).ProviderId != null)
                {
                    Provider prov = Provider.GetByProviderId(Convert.ToInt32(((StockReceipt)(object)xpoObject).ProviderId));
                    return prov.ProviderName;
                }
                else if (((StockReceipt)(object)xpoObject).ContactId != null)
                {
                    Contact cont = Contact.GetByContactId(Convert.ToInt32(((StockReceipt)(object)xpoObject).ContactId));
                    return cont.ContactName;
                }
                else if (((StockReceipt)(object)xpoObject).ClientId != null)
                {
                    Client client = Client.GetByClientId(Convert.ToInt32(((StockReceipt)(object)xpoObject).ClientId));
                    return client.ClientName;
                }
                else if (((StockReceipt)(object)xpoObject).MemberId != null)
                {
                    Enterprise.Types.Generated.XPO.Coop.Member Member = Enterprise.Types.Generated.XPO.Coop.Member.GetByMemberId(Convert.ToInt32(((StockReceipt)(object)xpoObject).MemberId));
                    return Member.MemberName;
                }
                else if (((StockReceipt)(object)xpoObject).SubsidiaryAccountId != null)
                {
                    SubsidiaryAccount SubsidiaryAccount = SubsidiaryAccount.GetBySubsidiaryAccountId(Convert.ToInt32(((StockReceipt)(object)xpoObject).SubsidiaryAccountId));
                    return SubsidiaryAccount.AccountName;
                }
                else if (((StockReceipt)(object)xpoObject).BranchId != null)
                {
                    Branch Branch = Branch.GetByBranchId(Convert.ToInt32(((StockReceipt)(object)xpoObject).BranchId));
                    return Branch.BranchName;
                }
                else
                {
                    return string.Empty;
                }
            }
            else if (xpoObject is SalesHeader)
            {
                if (((SalesHeader)(object)xpoObject).CustomerId != null)
                {
                    Customer cust = Customer.GetByCustomerId(Convert.ToInt32(((SalesHeader)(object)xpoObject).CustomerId));
                    return cust.CustomerName;
                }
                else if (((SalesHeader)(object)xpoObject).PersonnelId != null)
                {
                    Personnel pers = Personnel.GetByPersonnelId(Convert.ToInt32(((SalesHeader)(object)xpoObject).PersonnelId));
                    return pers.PersonName;
                }
                else if (((SalesHeader)(object)xpoObject).ProviderId != null)
                {
                    Provider prov = Provider.GetByProviderId(Convert.ToInt32(((SalesHeader)(object)xpoObject).ProviderId));
                    return prov.ProviderName;
                }
                else if (((SalesHeader)(object)xpoObject).ContactId != null)
                {
                    Contact cont = Contact.GetByContactId(Convert.ToInt32(((SalesHeader)(object)xpoObject).ContactId));
                    return cont.ContactName;
                }
                else if (((SalesHeader)(object)xpoObject).ClientId != null)
                {
                    Client client = Client.GetByClientId(Convert.ToInt32(((SalesHeader)(object)xpoObject).ClientId));
                    return client.ClientName;
                }
                else if (((SalesHeader)(object)xpoObject).MemberId != null)
                {
                    Enterprise.Types.Generated.XPO.Coop.Member Member = Enterprise.Types.Generated.XPO.Coop.Member.GetByMemberId(Convert.ToInt32(((SalesHeader)(object)xpoObject).MemberId));
                    return Member.MemberName;
                }
                else if (((SalesHeader)(object)xpoObject).SubsidiaryAccountId != null)
                {
                    SubsidiaryAccount SubsidiaryAccount = SubsidiaryAccount.GetBySubsidiaryAccountId(Convert.ToInt32(((SalesHeader)(object)xpoObject).SubsidiaryAccountId));
                    return SubsidiaryAccount.AccountName;
                }
                else if (((SalesHeader)(object)xpoObject).BranchId != null)
                {
                    Branch Branch = Branch.GetByBranchId(Convert.ToInt32(((SalesHeader)(object)xpoObject).BranchId));
                    return Branch.BranchName;
                }
                else
                {
                    return string.Empty;
                }
            }
            else if (xpoObject is PurchaseRequest)
            {
                if (((PurchaseRequest)(object)xpoObject).CustomerId != null)
                {
                    Customer cust = Customer.GetByCustomerId(Convert.ToInt32(((PurchaseRequest)(object)xpoObject).CustomerId));
                    return cust.CustomerName;
                }
                else if (((PurchaseRequest)(object)xpoObject).PersonnelId != null)
                {
                    Personnel pers = Personnel.GetByPersonnelId(Convert.ToInt32(((PurchaseRequest)(object)xpoObject).PersonnelId));
                    return pers.PersonName;
                }
                else if (((PurchaseRequest)(object)xpoObject).ProviderId != null)
                {
                    Provider prov = Provider.GetByProviderId(Convert.ToInt32(((PurchaseRequest)(object)xpoObject).ProviderId));
                    return prov.ProviderName;
                }
                else if (((PurchaseRequest)(object)xpoObject).ContactId != null)
                {
                    Contact cont = Contact.GetByContactId(Convert.ToInt32(((PurchaseRequest)(object)xpoObject).ContactId));
                    return cont.ContactName;
                }
                else if (((PurchaseRequest)(object)xpoObject).ClientId != null)
                {
                    Client client = Client.GetByClientId(Convert.ToInt32(((PurchaseRequest)(object)xpoObject).ClientId));
                    return client.ClientName;
                }
                else if (((PurchaseRequest)(object)xpoObject).MemberId != null)
                {
                    Enterprise.Types.Generated.XPO.Coop.Member Member = Enterprise.Types.Generated.XPO.Coop.Member.GetByMemberId(Convert.ToInt32(((PurchaseRequest)(object)xpoObject).MemberId));
                    return Member.MemberName;
                }
                else if (((PurchaseRequest)(object)xpoObject).SubsidiaryAccountId != null)
                {
                    SubsidiaryAccount SubsidiaryAccount = SubsidiaryAccount.GetBySubsidiaryAccountId(Convert.ToInt32(((PurchaseRequest)(object)xpoObject).SubsidiaryAccountId));
                    return SubsidiaryAccount.AccountName;
                }
                else if (((PurchaseRequest)(object)xpoObject).BranchId != null)
                {
                    Branch Branch = Branch.GetByBranchId(Convert.ToInt32(((PurchaseRequest)(object)xpoObject).BranchId));
                    return Branch.BranchName;
                }
                else
                {
                    return string.Empty;
                }
            }
            else if (xpoObject is SalesReturn)
            {
                if (((SalesReturn)(object)xpoObject).CustomerId != null)
                {
                    Customer cust = Customer.GetByCustomerId(Convert.ToInt32(((SalesReturn)(object)xpoObject).CustomerId));
                    return cust.CustomerName;
                }
                else if (((SalesReturn)(object)xpoObject).PersonnelId != null)
                {
                    Personnel pers = Personnel.GetByPersonnelId(Convert.ToInt32(((SalesReturn)(object)xpoObject).PersonnelId));
                    return pers.PersonName;
                }
                else if (((SalesReturn)(object)xpoObject).ProviderId != null)
                {
                    Provider prov = Provider.GetByProviderId(Convert.ToInt32(((SalesReturn)(object)xpoObject).ProviderId));
                    return prov.ProviderName;
                }
                else if (((SalesReturn)(object)xpoObject).ContactId != null)
                {
                    Contact cont = Contact.GetByContactId(Convert.ToInt32(((SalesReturn)(object)xpoObject).ContactId));
                    return cont.ContactName;
                }
                else if (((SalesReturn)(object)xpoObject).ClientId != null)
                {
                    Client client = Client.GetByClientId(Convert.ToInt32(((SalesReturn)(object)xpoObject).ClientId));
                    return client.ClientName;
                }
                else if (((SalesReturn)(object)xpoObject).MemberId != null)
                {
                    Enterprise.Types.Generated.XPO.Coop.Member Member = Enterprise.Types.Generated.XPO.Coop.Member.GetByMemberId(Convert.ToInt32(((SalesReturn)(object)xpoObject).MemberId));
                    return Member.MemberName;
                }
                else if (((SalesReturn)(object)xpoObject).SubsidiaryAccountId != null)
                {
                    SubsidiaryAccount SubsidiaryAccount = SubsidiaryAccount.GetBySubsidiaryAccountId(Convert.ToInt32(((SalesReturn)(object)xpoObject).SubsidiaryAccountId));
                    return SubsidiaryAccount.AccountName;
                }
                else if (((SalesReturn)(object)xpoObject).BranchId != null)
                {
                    Branch Branch = Branch.GetByBranchId(Convert.ToInt32(((SalesReturn)(object)xpoObject).BranchId));
                    return Branch.BranchName;
                }
                else
                {
                    return string.Empty;
                }
            }
            else if (xpoObject is VoucherHeader)
            {
                if (((VoucherHeader)(object)xpoObject).CustomerId != null)
                {
                    Customer cust = Customer.GetByCustomerId(Convert.ToInt32(((VoucherHeader)(object)xpoObject).CustomerId));
                    return cust.CustomerName;
                }
                else if (((VoucherHeader)(object)xpoObject).PersonnelId != null)
                {
                    Personnel pers = Personnel.GetByPersonnelId(Convert.ToInt32(((VoucherHeader)(object)xpoObject).PersonnelId));
                    return pers.PersonName;
                }
                else if (((VoucherHeader)(object)xpoObject).ProviderId != null)
                {
                    Provider prov = Provider.GetByProviderId(Convert.ToInt32(((VoucherHeader)(object)xpoObject).ProviderId));
                    return prov.ProviderName;
                }
                else if (((VoucherHeader)(object)xpoObject).ContactId != null)
                {
                    Contact cont = Contact.GetByContactId(Convert.ToInt32(((VoucherHeader)(object)xpoObject).ContactId));
                    return cont.ContactName;
                }
                else if (((VoucherHeader)(object)xpoObject).ClientId != null)
                {
                    Client client = Client.GetByClientId(Convert.ToInt32(((VoucherHeader)(object)xpoObject).ClientId));
                    return client.ClientName;
                }
                else if (((VoucherHeader)(object)xpoObject).MemberId != null)
                {
                    Enterprise.Types.Generated.XPO.Coop.Member Member = Enterprise.Types.Generated.XPO.Coop.Member.GetByMemberId(Convert.ToInt32(((VoucherHeader)(object)xpoObject).MemberId));
                    return Member.MemberName;
                }
                else if (((VoucherHeader)(object)xpoObject).SubsidiaryAccountId != null)
                {
                    SubsidiaryAccount SubsidiaryAccount = SubsidiaryAccount.GetBySubsidiaryAccountId(Convert.ToInt32(((VoucherHeader)(object)xpoObject).SubsidiaryAccountId));
                    return SubsidiaryAccount.AccountName;
                }
                else if (((VoucherHeader)(object)xpoObject).BranchId != null)
                {
                    Branch Branch = Branch.GetByBranchId(Convert.ToInt32(((VoucherHeader)(object)xpoObject).BranchId));
                    return Branch.BranchName;
                }
                else
                {
                    return string.Empty;
                }


            }

            return string.Empty;
        }


        public void SetDocumentStatus<XPCustomObject>(XPCustomObject xpoObject, Byte docStatus) where XPCustomObject : DevExpress.Xpo.XPCustomObject
        {
            if (xpoObject is StockIssuance)
            {
                ((StockIssuance)(object)xpoObject).Status = docStatus;
            }
            else if (xpoObject is PurchaseOrder)
            {
                ((PurchaseOrder)(object)xpoObject).POStatus = docStatus;
            }
            else if (xpoObject is SalesOrder)
            {
                ((SalesOrder)(object)xpoObject).Status = docStatus;
            }
            else if (xpoObject is Delivery)
            {
                ((Delivery)(object)xpoObject).Status = docStatus;
            }
            else if (xpoObject is StockReceipt)
            {
                ((StockReceipt)(object)xpoObject).Status = docStatus;
            }
            else if (xpoObject is SalesHeader)
            {
                ((SalesHeader)(object)xpoObject).Status = docStatus;
            }
            else if (xpoObject is PurchaseRequest)
            {
                ((PurchaseRequest)(object)xpoObject).Status = docStatus;
            }
            else if (xpoObject is SalesReturn)
            {
                ((SalesReturn)(object)xpoObject).Status = docStatus;
            }

            xpoObject.Save();
            xpoObject.Reload();

        }




        #endregion "Document Actions"

    }
}

