using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using// Enterprise.UI.Helpers;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.DataAccess.ConnectionParameters;
using DevExpress.DataAccess.Sql;
using DevExpress.XtraReports.UI;
using DevExpress.XtraReports.Configuration;
using McREAD.Utilities;
using Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.Generated.XPO.Database;
using DevExpress.Xpo;
using DevExpress.Utils.Extensions;
using DevExpress.XtraPrinting;
using DevExpress.XtraSpreadsheet.Forms;
using Remotion.Mixins.Definitions;
using System.IO;
using System.Net.Mail;
using System.Collections.Generic;
using System.Threading;
using DevExpress.XtraPrinting.Preview;
using DevExpress.CodeParser;
using DevExpress.XtraPivotGrid.Data;
using System.Data.SqlClient;
using McREAD.Forms;
using System.Drawing.Printing;
using DevExpress.XtraBars;
using DevExpress.XtraCharts.GLGraphics;

namespace Enterprise.UI.Inventory.UserCtrl
{
    public partial class ReportGenerator 
    {   


        string strKey = "Software\\" + Application.CompanyName + "\\" + Application.ProductName + "\\reports\\";

        public void PrintIssuance(int DocumentId)
        {
            Thread thread = new Thread(() =>
            {

                this.stockIssuanceTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                this.stockIssuanceHeaderViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                this.stockIssuanceDetailViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                this.documentInfoViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;


                this.stockIssuanceTableAdapter.FillByDocumentId(this.inventoryDataset1.StockIssuance, DocumentId);
                this.stockIssuanceHeaderViewTableAdapter.FillByDocumentId(this.inventoryDataset1.StockIssuanceHeaderView, DocumentId);
                this.stockIssuanceDetailViewTableAdapter.FillByDocumentId(this.inventoryDataset1.StockIssuanceDetailView, DocumentId);
                this.documentInfoViewTableAdapter.FillByDocumentId(this.inventoryDataset1.DocumentInfoView, Convert.ToInt32(DocumentId));

                foreach (DataRow row in this.inventoryDataset1.StockIssuanceDetailView.Rows)
                {
                    row.BeginEdit();
                    string desc = row["Description"].ToString();
                    desc = desc.Replace("¾", " 3/4");
                    desc = desc.Replace("¼", " 1/4");
                    row["Description"] = desc.Replace("½", " 1/2");
                    if (Convert.ToString(row["SerialNumbers"]) != string.Empty)
                        row["Description"] = row["Description"].ToString() + " SN: " + row["SerialNumbers"].ToString();

                    row.EndEdit();
                }

                Enterprise.UI.Inventory.XtraReportWithdrawal rpt = new Inventory.XtraReportWithdrawal();
                // rpt.RestoreReportLayout(rpt.Name);
                McREAD.Utilities.CFunctions.RestoreReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

                rpt.BindLoadedReport();
                rpt.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Custom;
                //if (this.inventoryDataset1.StockIssuanceDetailView.Count > 5)
                //    rpt.PageSize = new Size(850, 1100);
                //else
                rpt.PageSize = new Size(850, 550);
                rpt.DataSource = this.inventoryDataset1;

                ReportPrintTool printTool = new ReportPrintTool(rpt);
                printTool.Print();
                //printTool.ShowPreviewDialog();
                //ReportDesignTool designTool = new ReportDesignTool(rpt);
                //designTool();


            }
           );

            thread.SetApartmentState(ApartmentState.STA);
            thread.Name = $"PrintIssuance-{DocumentId.ToString()}";
            Program.threads.Add(thread);
            thread.Start();


        }

        public void PreviewIssuance(int DocumentId)
        {
            Thread thread = new Thread(() =>
            {

                this.stockIssuanceTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                this.stockIssuanceHeaderViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                this.stockIssuanceDetailViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                this.documentInfoViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;


                this.stockIssuanceTableAdapter.FillByDocumentId(this.inventoryDataset1.StockIssuance, DocumentId);
                this.stockIssuanceHeaderViewTableAdapter.FillByDocumentId(this.inventoryDataset1.StockIssuanceHeaderView, DocumentId);
                this.stockIssuanceDetailViewTableAdapter.FillByDocumentId(this.inventoryDataset1.StockIssuanceDetailView, DocumentId);
                this.documentInfoViewTableAdapter.FillByDocumentId(this.inventoryDataset1.DocumentInfoView, Convert.ToInt32(DocumentId));
                foreach (DataRow row in this.inventoryDataset1.StockIssuanceDetailView.Rows)
                {
                    row.BeginEdit();
                    string desc = row["Description"].ToString();
                    desc = desc.Replace("¾", " 3/4");
                    desc = desc.Replace("¼", " 1/4");
                    row["Description"] = desc.Replace("½", " 1/2");
                    if (Convert.ToString(row["SerialNumbers"]) != string.Empty)
                        row["Description"] = row["Description"].ToString() + " SN: " + row["SerialNumbers"].ToString();

                    row.EndEdit();
                }
                Enterprise.UI.Inventory.XtraReportWithdrawal rpt = new Inventory.XtraReportWithdrawal();
                McREAD.Utilities.CFunctions.RestoreReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
                //OpenFileDialog dlg = new OpenFileDialog();
                //dlg.DefaultExt = "repx";
                //dlg.ShowDialog();

                //if (dlg.FileName != null)
                //    rpt.LoadLayout(dlg.FileName);


                rpt.BindLoadedReport();
                rpt.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Custom;
                //if (this.inventoryDataset1.StockIssuanceDetailView.Count > 5)
                //    rpt.PageSize = new Size(850, 1100);
                //else
                rpt.PageSize = new Size(850, 550);
                rpt.DataSource = this.inventoryDataset1;

                ReportPrintTool printTool = new ReportPrintTool(rpt);
                printTool.ShowPreviewDialog();
                ///  ReportDesignTool designTool = new ReportDesignTool(rpt);
                // designTool.ShowDesignerDialog();

            }
           );
            thread.SetApartmentState(ApartmentState.STA);
            thread.Name = $"PreviewIssuance-{DocumentId.ToString()}";
            Program.threads.Add(thread);
            thread.Start();

        }

        public void PreviewSOA(int DocumentId, bool IsPreview = true, bool IsDesign = false, ArrayList preApprovePersonnelIds = null, bool IsSendAsEmail = false)
        {
            Thread thread = new Thread(() =>
            {
                this.sOAHeaderViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                this.sOADetailViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                this.documentInfoViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;


                this.sOAHeaderViewTableAdapter.FillByDocumentId(this.inventoryDataset1.SOAHeaderView, DocumentId);
                var SOAId = this.inventoryDataset1.SOAHeaderView.Rows[0]["StatementOfAccountId"];

                DocumentInfoView docLog = DocumentInfoView.GetByDocumentId(DocumentId);

                this.sOADetailViewTableAdapter.FillBySOAId(this.inventoryDataset1.SOADetailView, Convert.ToInt32(SOAId));
                this.documentInfoViewTableAdapter.FillByDocumentId(this.inventoryDataset1.DocumentInfoView, Convert.ToInt32(DocumentId));
                DataRowView SOADocNo = this.inventoryDataset1.DocumentInfoView.Rows[0]["BranchDocNo"] as DataRowView;
                ////foreach (DataRow row in this.inventoryDataset1.StockIssuanceDetailView.Rows)
                ////{
                ////    row.BeginEdit();
                ////    string desc = row["Description"].ToString();
                ////    desc = desc.Replace("¾", " 3/4");
                ////    desc = desc.Replace("¼", " 1/4");
                ////    row["Description"] = desc.Replace("½", " 1/2");
                ////    row.EndEdit();
                ////}


                Enterprise.UI.Reports.xrptSOA rpt = new Reports.xrptSOA();
                McREAD.Utilities.CFunctions.RestoreReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
                //OpenFileDialog dlg = new OpenFileDialog();
                //dlg.DefaultExt = "repx";
                //dlg.ShowDialog();

                //if (dlg.FileName != null)
                //    rpt.LoadLayout(dlg.FileName);
                XRLabel contactName = rpt.FindControl("xrLabelContact", true) as XRLabel;

                // var poDoc = DocumentLog.GetByDocumentId(po.DocumentId);
                rpt.preparedBy = Personnel.GetByPersonnelId(Convert.ToInt32(SOADocNo["CreatedBy"]));
                if (contactName != null)
                {
                    //if (SOADocNo.ContactIdId != null)
                    //{
                    //    var contact = Contact.GetByContactId((int)po.ProviderContactIdId);
                    //    if (contact != null)
                    //    {
                    //        contactName.Text = "Attention: " + contact.FullNameWithMiddleInitial();
                    //    }
                    //}
                }
                rpt.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Letter;
                //if (this.inventoryDataset1.StockIssuanceDetailView.Count > 5)
                //    rpt.PageSize = new Size(850, 1100);
                //else
                //  rpt.PageSize = new Size(850, 550);
                rpt.DataSource = this.inventoryDataset1;

                ReportPrintTool printTool = new ReportPrintTool(rpt);
                if (IsPreview & !IsDesign)
                {
                    // Override the Send Pdf command.
                    var commHandler = new Enterprise.Controls.Reports.MyCommandHandler();
                    commHandler.DocLog = docLog;
                    commHandler.contactName = string.Empty;
                    printTool.PrintingSystem.AddCommandHandler(commHandler);

                    printTool.ShowPreviewDialog();
                }
                else if (!IsPreview && !IsDesign)
                    printTool.Print();
                else
                {
                    if (IsSendAsEmail)
                    {

                        Enterprise.Controls.Utils.SendReport(rpt, SOADocNo["BranchDocNO"] != null ? SOADocNo["BranchDocNo"].ToString() : string.Empty, contactName != null ? contactName.Text : string.Empty, Enterprise.Controls.Globals.DefaultBranch);


                        //// Create a new memory stream and export the report into it as PDF.
                        //MemoryStream mem = new MemoryStream();
                        //rpt.ExportToPdf(mem);

                        //// Create a new attachment and put the PDF report into it.
                        //mem.Seek(0, System.IO.SeekOrigin.Begin);
                        //Attachment att = new Attachment(mem, Enterprise.Controls.Globals.DefaultCompany.CompanyCode.Trim() +" - "+ SOADocNo.ToString().Trim() + ".pdf", "application/pdf");

                        //Enterprise.Controls.Dialogs.xfrmMailDialog xfrm = new Controls.Dialogs.xfrmMailDialog();
                        //if (Enterprise.Controls.Globals.DefaultBranch.BranchContactInfoId > 0)
                        //{
                        //    ContactInfo branchContactInfo = ContactInfo.GetByContactInfoId(Convert.ToInt32(Enterprise.Controls.Globals.DefaultBranch.BranchContactInfoId));
                        //    if (branchContactInfo != null)
                        //        if (branchContactInfo.Email != null)
                        //           xfrm.LoadEmailValues(MailFrom: branchContactInfo.Email.Trim(), MailPassword: string.Empty, MailTo: string.Empty, Subject: Enterprise.Controls.Globals.DefaultCompany.CompanyCode.Trim() + " - " + SOADocNo.ToString().Trim(), (contactName != null ? contactName.Text : string.Empty) + " Please download attached Purchase Order in PDF format", attach: att);
                        //}
                        //else
                        //            xfrm.LoadEmailValues(MailFrom: string.Empty, MailPassword: string.Empty, MailTo: string.Empty, Subject: Enterprise.Controls.Globals.DefaultCompany.CompanyCode.Trim() + " - " + SOADocNo.ToString().Trim(), (contactName != null ? contactName.Text : string.Empty) + " Please download attached Purchase Order in PDF format", attach: att);

                        //xfrm.Show();

                    }
                }

                ///  ReportDesignTool designTool = new ReportDesignTool(rpt);
                // designTool.ShowDesignerDialog();

            }
            );
            thread.SetApartmentState(ApartmentState.STA);
            thread.Name = $"Pewview-{DocumentId.ToString()}";
            Program.threads.Add(thread);
            thread.Start();

        }


        public void PrintPO(int purchaseOrderId, bool IsViewOnly = true, bool IsDesign = false, ArrayList preApprovePersonnelIds = null, bool IsSendAsEmail = false)
        {
            Thread thread = new Thread(() =>
            {

                PurchaseOrder po = new PurchaseOrder();
                po = po.Load(purchaseOrderId);

                this.documentInfoViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                this.pOHeaderViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                this.purchaseOrderDetailforStockViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;

                this.documentInfoViewTableAdapter.FillByDocumentId(this.inventoryDataset1.DocumentInfoView, Convert.ToInt32(po.DocumentId));
                this.pOHeaderViewTableAdapter.FillByPurchaseOrderId(this.inventoryDataset1.POHeaderView, purchaseOrderId);
                this.purchaseOrderDetailforStockViewTableAdapter.FillByPurchaseOrderId(this.inventoryDataset1.PurchaseOrderDetailforStockView, purchaseOrderId);


                XPCollection listOfPersonnelApproved = null;

                foreach (DataRow drv in this.inventoryDataset1.PurchaseOrderDetailforStockView.Rows)
                {
                    if (Convert.IsDBNull(drv["Description"]))
                        drv["Description"] = drv["StockGenericDescription"];
                    if (Convert.ToDecimal(drv["PackedQty"]) > 0)
                    {
                        drv["NumberOfItems"] = drv["PackedQty"];
                        drv["ItemType"] = drv["StockPackageType"];
                        drv["Description"] += " (" + string.Format("{0:N0}", drv["NumberOfContents"]) + " " + drv["UnitOfMeasure"].ToString().Trim().ToLower() + "/" + drv["StockPackageType"].ToString().Trim() + ")";
                        drv["UnitCostTaxIncluded"] = drv["PackedUnitCost"];
                        //drv["TotalCostTaxExcluded"] = drv["TotalCostTaxExcluded"];
                        // drv["VAT_Amount"] = drv["VAT_Amount"];
                        // drv["TotalCostTaxIncluded"] = drv["TotalCostTaxIncluded"];

                    }
                    else
                    {
                        drv["NumberOfItems"] = drv["Quantity"];
                        drv["ItemType"] = drv["UnitOfMeasure"];
                        //   drv["UnitPrice"] = drv["UnitCost"];
                        //   drv["TotalPrice"] = drv["TotalCost"];
                        //drv["UnitCostTaxtIncluded"] = drv["PackedUnitCostTaxIncluded"];
                        //drv["TotalPriceTaxExcluded"] = drv["PackedTotalCostTaxExcluded"];
                        //drv["VAT_InputAmount"] = drv["PackedTotalCostTaxExcluded"];
                        // drv["TotalPriceTaxIncluded"] = drv["PackedTotalCostTaxIncluded"];

                    }

                }

                Enterprise.UI.Reports.xrptPurchaseOrder rpt = new Reports.xrptPurchaseOrder();

                McREAD.Utilities.CFunctions.RestoreReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

                if (po.IsCancelled)
                    rpt.AddTextWaterMark("CANCELLED");


                XRLabel paymentTerm = rpt.FindControl("TextTerm", true) as XRLabel;
                XRLabel prepayment = rpt.FindControl("xrLabelPrePayment", true) as XRLabel;
                XRLabel refCV = rpt.FindControl("xrLabelRefCV", true) as XRLabel;
                XRLabel prepaymentAmount = rpt.FindControl("xrLabelPrePaymentAmount", true) as XRLabel;
                XRLabel refCVNo = rpt.FindControl("xrLabelCVNo", true) as XRLabel;
                XRLabel contactName = rpt.FindControl("xrLabelContact", true) as XRLabel;
                XRLabel preparedByName = rpt.FindControl("PersonName2", true) as XRLabel;

                DocumentInfoView poDocLog = DocumentInfoView.GetByDocumentId(po.DocumentId);
                rpt.preparedBy = Personnel.GetByPersonnelId((int)poDocLog.CreatedBy);
                if (contactName != null)
                {
                    if (po.ProviderContactIds != null)
                    {
                        List<String> fn = new List<String>(po.ProviderContactIds.Split(','));
                        string contactNames = "";
                        foreach (string contactId in fn)
                        {
                            if (Microsoft.VisualBasic.Information.IsNumeric(contactId))
                            {
                                var contact = Contact.GetByContactId(Convert.ToInt32(contactId));
                                if (contact != null)
                                {
                                    contactNames += contactNames == string.Empty ? contact.FullNameWithMiddleInitial() : (", " + contact.FullNameWithMiddleInitial());
                                }
                            }
                        }

                        contactName.Text = contactNames == string.Empty ? string.Empty : ("Attention: " + contactNames);
                    }
                }

                if (po.PrepaymentAmount == 0)
                {
                    prepayment.Visible = false;
                    refCV.Visible = false;
                    refCVNo.Visible = false;
                    prepaymentAmount.Visible = false;
                }

                if (paymentTerm != null)
                    if (po.PaymentTerm == 0)
                        paymentTerm.Text = "C O D";
                    else
                        paymentTerm.Text = "Net " + string.Format("{0:n0}", po.PaymentTerm);

                if (preparedByName != null)
                    preparedByName.Text = rpt.preparedBy.FullNameWithMiddleInitial();

                XRLabel txtApproveBy1 = rpt.FindControl("txtApprovedBy1", true) as XRLabel;
                // XRLabel txtApproveBy1 = rpt.FindControl("txtApprovedBy1", true) as XRLabel;
                XRLabel txtApproveBy2 = rpt.FindControl("txtApprovedBy2", true) as XRLabel;
                Personnel approverPersonnel = null;// Personnel.GetByPersonnelId(Convert.ToInt32(preApprovePersonnelIds[0]));
                Personnel approverPersonnel2 = null;// Personnel.GetByPersonnelId(Convert.ToInt32(preApprovePersonnelIds[1]));

                if (po.CheckVoucherDocumentIds != null)
                {
                    refCVNo.Text = "";
                    int[] documentIds = Array.ConvertAll(po.CheckVoucherDocumentIds.Split(','), int.Parse);
                    for (int i = 0; i < documentIds.Length; i++)
                    {
                        var docInfo = VoucherHeaderView.GetByDocumentId(documentIds[i]);
                        if (docInfo != null)
                        {
                            if (!docInfo.IsCancelled)
                                refCVNo.Text += (i == 0 ? "" : ", ") + docInfo.DocNo;
                            else
                            {
                                po.UpdateCheckVoucherDocumentIds(docInfo.DocumentId, isRemove: true);
                            }
                        }
                    }

                }
                else
                {
                    if (po.CheckVoucherDocumentId != null)
                    {
                        refCVNo.Text = DocumentInfoView.GetByDocumentId(Convert.ToInt32(po.CheckVoucherDocumentId)).DocNo;
                    }
                }

                if (preApprovePersonnelIds != null)
                    if (preApprovePersonnelIds.Count > 0)
                    {
                        if (preApprovePersonnelIds.Count == 1)
                        {
                            approverPersonnel = Personnel.GetByPersonnelId(Convert.ToInt32(preApprovePersonnelIds[0]));

                            if (approverPersonnel != null)
                            {
                                if (txtApproveBy1.Visible)
                                    txtApproveBy1.Text = approverPersonnel.FullNameWithMiddleInitial();
                                else
                                    txtApproveBy2.Text = approverPersonnel.FullNameWithMiddleInitial();
                            }
                        }
                        if (preApprovePersonnelIds.Count >= 2)
                        {
                            approverPersonnel = Personnel.GetByPersonnelId(Convert.ToInt32(preApprovePersonnelIds[0]));
                            approverPersonnel2 = Personnel.GetByPersonnelId(Convert.ToInt32(preApprovePersonnelIds[1]));

                            if (approverPersonnel != null)
                                txtApproveBy1.Text = approverPersonnel.FullNameWithMiddleInitial();

                            if (approverPersonnel2 != null)
                                txtApproveBy2.Text = approverPersonnel2.FullNameWithMiddleInitial();
                        }
                    }

                if (IsPrintSignature || po.IsApproved)
                {
                    listOfPersonnelApproved = Enterprise.Types.GeneratedTypes.XPO.DocumentActionLog.GetPersonnelByActionTakenId(po.DocumentId, (int)Enterprise.Types.Enum.DocumentStatusActionTaken.Approved);
                    if (listOfPersonnelApproved != null)
                    {
                        XRPictureBox txtApprovedBy1 = rpt.FindControl("xrPictureApprovedBy1", true) as XRPictureBox;
                        XRPictureBox txtApprovedBy2 = rpt.FindControl("xrPictureApprovedBy2", true) as XRPictureBox;
                        int i = 0;
                        foreach (Enterprise.Types.GeneratedTypes.XPO.DocumentActionLog docActionLog in listOfPersonnelApproved)
                        {
                            Personnel approvedByPersonnel = Personnel.GetByPersonnelId(docActionLog.PersonnelId);

                            if (i == 0)
                            {
                                rpt.approvedBy1 = approvedByPersonnel;
                                // txtApproveBy1.Text = approvedByPersonnel.FullNameWithMiddleInitial();     
                                if (approvedByPersonnel != null)
                                    if (txtApprovedBy1 != null)
                                    {
                                        txtApproveBy1.Text = approvedByPersonnel.FullNameWithMiddleInitial();
                                        //  txtApprovedBy1.Top = 0;
                                        // txtApprovedBy1.Left = txtApproveBy1.Left;
                                    }
                            }
                            if (i == 1)
                            {
                                rpt.approvedBy2 = approvedByPersonnel;
                                txtApproveBy2.Text = approvedByPersonnel.FullNameWithMiddleInitial();
                                if (txtApprovedBy2 != null)
                                {
                                    // txtApprovedBy2.Top = 0;
                                    //txtApprovedBy2.Left = txtApproveBy2.Left;
                                }
                            }
                            i++;
                        }

                        // BlobFieldObject signature = rpt.ReportDefinition.ReportObjects["PictureSignature"] as BlobFieldObject;
                        //signature.ObjectFormat.
                        //   signature.ObjectFormat.EnableSuppress = signature.ObjectFormat.EnableSuppress = Enterprise.Controls.Globals.IsSuppressShowingOfVoucherSignature;
                    }

                }

                XRLabel pageFooter = rpt.FindControl("TextPageFooter", true) as XRLabel;

                if (pageFooter != null)
                {
                    pageFooter.Text = "Printed: " + DateTime.Now + ", Doc#:" + po.DocumentId;
                }

                rpt.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Custom;
                // if (this.inventoryDataset1.StockReceiptDetailView.Count > 5)
                rpt.PageSize = new Size(850, 1100);
                // else
                //     rpt.PageSize = new Size(850, 550);
                rpt.DataSource = this.inventoryDataset1;

                if (!IsDesign)
                {

                    ReportPrintTool printTool = new ReportPrintTool(rpt);
                    printTool.PreviewForm.Tag = poDocLog.DocNo;
                    printTool.PreviewForm.FormClosed += new FormClosedEventHandler(PreviewForm_FormClosed);
                    if (IsViewOnly && !IsSendAsEmail)
                    {
                        // Override the Send Pdf command.
                        var commHandler = new Enterprise.Controls.Reports.MyCommandHandler();
                        commHandler.DocLog = poDocLog;
                        commHandler.contactName = contactName.Text;
                        printTool.PrintingSystem.AddCommandHandler(commHandler);

                        printTool.ShowPreviewDialog();
                    }
                    if (!IsViewOnly && !IsSendAsEmail)
                        printTool.Print();
                    if (IsSendAsEmail)
                    {
                        Enterprise.Controls.Utils.SendReport(rpt, poDocLog, contactName != null ? contactName.Text : string.Empty, Enterprise.Controls.Globals.DefaultBranch);
                        // Create a new memory stream and export the report into it as PDF.
                        // MemoryStream mem = new MemoryStream();
                        // rpt.ExportToPdf(mem);

                        // // Create a new attachment and put the PDF report into it.
                        // mem.Seek(0, System.IO.SeekOrigin.Begin);
                        // Attachment att = new Attachment(mem, Enterprise.Controls.Globals.DefaultCompany.CompanyCode.Trim()+poDoc.BranchDocNo.Trim()+".pdf", "application/pdf");

                        // Enterprise.Controls.Dialogs.xfrmMailDialog xfrm = new Controls.Dialogs.xfrmMailDialog();
                        // if (Enterprise.Controls.Globals.DefaultBranch.BranchContactInfoId > 0)
                        // {
                        //     ContactInfo branchContactInfo = ContactInfo.GetByContactInfoId(Convert.ToInt32(Enterprise.Controls.Globals.DefaultBranch.BranchContactInfoId));
                        //     if (branchContactInfo != null)
                        //         if (branchContactInfo.Email != null)
                        //             xfrm.LoadEmailValues(MailFrom: branchContactInfo.Email.Trim(), MailPassword: string.Empty, MailTo: string.Empty, Subject: Enterprise.Controls.Globals.DefaultCompany.CompanyCode.Trim() + " - " + poDoc.BranchDocNo.ToString().Trim(), (contactName != null ? contactName.Text : string.Empty) + " Please download attached Purchase Order in PDF format", attach: att);
                        // }
                        // else
                        //     xfrm.LoadEmailValues(MailFrom: string.Empty, MailPassword: string.Empty, MailTo: string.Empty, Subject: Enterprise.Controls.Globals.DefaultCompany.CompanyCode.Trim() + " - " + poDoc.BranchDocNo.ToString().Trim(), (contactName != null ? contactName.Text : string.Empty) + " Please download attached Purchase Order in PDF format", attach: att);

                        ////xfrm.LoadEmailValues("edmcread@gmail.com", "CyberGene123##", "edmcread@hotmail.com", Enterprise.Controls.Globals.DefaultCompany.CompanyCode.Trim() + poDoc.BranchDocNo.Trim(),( contactName!=null? contactName.Text:string.Empty) + " Please download attached Purchase Order in PDF format", att);
                        // xfrm.Show();
                    }
                }

                else
                {
                    ReportDesignTool designTool = new ReportDesignTool(rpt);
                    designTool.ShowDesignerDialog();
                    McREAD.Utilities.CFunctions.SaveReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
                }
            });
            thread.SetApartmentState(ApartmentState.STA);
            thread.Name = $"PrintPO-{purchaseOrderId}";
            Program.threads.Add(thread);
            thread.Start();

        }


        private void PreviewForm_FormClosed(object sender, EventArgs e)
        {
            try
            {
                var tag = ((PrintPreviewFormEx)sender).Tag;
                foreach (Thread thread in Program.threads)
                {
                    if (thread.Name != null)
                        if (tag != null)
                            if (thread.Name.Contains(tag.ToString()))
                            {
                                Program.threads.Remove(thread);
                                thread.Interrupt();
                                break;
                            }
                }
            }
            catch (ThreadInterruptedException exception)
            {

            }
        }

        public void PrintBarcodeByPurchaseOrderDetailId(int purchaseOrderDetailId, bool IsViewOnly = true, bool IsDesign = false)
        {
            //  PurchaseOrder po = new PurchaseOrder();
            // po = po.Load(purchaseOrderId);
            //this.documentInfoViewTableAdapter.FillByDocumentId(this.inventoryDataset1.DocumentInfoView, Convert.ToInt32(po.DocumentId));
            //this.pOHeaderViewTableAdapter.FillByPurchaseOrderId(this.inventoryDataset1.POHeaderView, purchaseOrderId);
            this.purchaseOrderDetailforStockViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
            this.purchaseOrderDetailforStockViewTableAdapter.FillByPurchaseOrderDetailsForStockId(this.inventoryDataset1.PurchaseOrderDetailforStockView, purchaseOrderDetailId);

            InventoryDataset dataSet = new InventoryDataset();


            string strBarcode = string.Empty;
            foreach (DataRow drv in this.inventoryDataset1.PurchaseOrderDetailforStockView.Rows)
            {
                //short qty = Convert.ToInt16(drv["Quantity"]);
                //if (qty > 3)
                //{
                //    short i = Convert.ToInt16( qty /3);
                //    int mod = 0;
                //    Math.DivRem((int)qty, 3, out mod) ;
                //    numberOfCopies = Convert.ToInt16(i + (mod == 0 ? 0 : 1));
                //}
                //else
                //{

                //}
                // numberOfCopies = qty > 3 ? Convert.ToInt16(qty / 3)  as short: 1;
                string desc = drv["Description"].ToString();
                desc = desc.Length > 40 ? desc.Substring(0, 40) : desc;
                drv["Description"] = desc;
                if (Convert.IsDBNull(drv["Description"]))
                    drv["Description"] = drv["StockGenericDescription"];
                if (Convert.ToDecimal(drv["PackedQty"]) > 0)
                {
                    drv["NumberOfItems"] = drv["PackedQty"];
                    drv["ItemType"] = drv["StockPackageType"];
                    drv["Description"] += " (" + drv["NumberOfContents"] + " " + drv["UnitOfMeasure"].ToString().Trim().ToLower() + "/" + drv["StockPackageType"].ToString().Trim() + ")";
                    drv["UnitCostTaxtIncluded"] = drv["PackedUnitCostTaxIncluded"];
                    drv["TotalPriceTaxExcluded"] = drv["PackedTotalCostTaxExcluded"];
                    //drv["VAT_InputAmount"] = drv["PackedTotalCostTaxExcluded"];
                    drv["TotalPriceTaxIncluded"] = drv["PackedTotalCostTaxIncluded"];

                }
                else
                {
                    drv["NumberOfItems"] = drv["Quantity"];
                    drv["ItemType"] = drv["UnitOfMeasure"];
                    //   drv["UnitPrice"] = drv["UnitCost"];
                    //   drv["TotalPrice"] = drv["TotalCost"];
                    //drv["UnitCostTaxtIncluded"] = drv["PackedUnitCostTaxIncluded"];
                    //drv["TotalPriceTaxExcluded"] = drv["PackedTotalCostTaxExcluded"];
                    //drv["VAT_InputAmount"] = drv["PackedTotalCostTaxExcluded"];
                    // drv["TotalPriceTaxIncluded"] = drv["PackedTotalCostTaxIncluded"];

                }

                strBarcode = Convert.ToString(drv["PurchaseOrderStockId"]);

            }

            foreach (DataRow drv in this.inventoryDataset1.PurchaseOrderDetailforStockView.Rows)
            {
                for (int i = 0; i < Convert.ToInt32(drv["Quantity"]); i++)
                {

                    dataSet.PurchaseOrderDetailforStockView.ImportRow(drv);
                }
            }

            dataSet.AcceptChanges();

            Enterprise.UI.Reports.xrptBarcode rpt = new Reports.xrptBarcode();
            McREAD.Utilities.CFunctions.RestoreReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

            // XRBarCode xrBarcode1 = rpt.FindControl("xrBarCode1", true) as XRBarCode;
            //  XRBarCode xrBarcode2 = rpt.FindControl("xrBarCode2", true) as XRBarCode;
            // XRBarCode xrBarcode3 = rpt.FindControl("xrBarCode3", true) as XRBarCode;

            // xrBarcode1.Text = strBarcode;
            // xrBarcode2.Text = strBarcode;
            //  xrBarcode3.Text = strBarcode;

            // rpt.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Custom;
            // if (this.inventoryDataset1.StockReceiptDetailView.Count > 5)
            //  rpt.PageSize = new Size(850, 1100);
            // else
            //     rpt.PageSize = new Size(850, 550);

            //rpt.DataSource = this.inventoryDataset1;
            rpt.DataSource = dataSet;


            if (!IsDesign)
            {
                ReportPrintTool printTool = new ReportPrintTool(rpt);
                if (IsViewOnly && !IsDesign)
                    printTool.ShowPreviewDialog();
                if (!IsViewOnly && !IsDesign)
                {
                    printTool.PrintingSystem.StartPrint += PrintingSystem_StartPrint;
                    printTool.Print();
                }
            }
            else
            {
                ReportDesignTool designTool = new ReportDesignTool(rpt);
                designTool.ShowDesignerDialog();
                McREAD.Utilities.CFunctions.SaveReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            }
        }


        //public void PrintBarcodeByPurchaseOrderDetailId(int[] purchaseOrderDetailId, bool IsViewOnly = true, bool IsDesign = false)
        //{
        //    //  PurchaseOrder po = new PurchaseOrder();
        //    // po = po.Load(purchaseOrderId);
        //    //this.documentInfoViewTableAdapter.FillByDocumentId(this.inventoryDataset1.DocumentInfoView, Convert.ToInt32(po.DocumentId));
        //    //this.pOHeaderViewTableAdapter.FillByPurchaseOrderId(this.inventoryDataset1.POHeaderView, purchaseOrderId);

        //    this.purchaseOrderDetailforStockViewTableAdapter.FillByPurchaseOrderDetailsForStockId(this.inventoryDataset1.PurchaseOrderDetailforStockView, purchaseOrderDetailId);

        //    InventoryDataset dataSet = new InventoryDataset();


        //    string strBarcode = string.Empty;
        //    foreach (DataRow drv in this.inventoryDataset1.PurchaseOrderDetailforStockView.Rows)
        //    {
        //        //short qty = Convert.ToInt16(drv["Quantity"]);
        //        //if (qty > 3)
        //        //{
        //        //    short i = Convert.ToInt16( qty /3);
        //        //    int mod = 0;
        //        //    Math.DivRem((int)qty, 3, out mod) ;
        //        //    numberOfCopies = Convert.ToInt16(i + (mod == 0 ? 0 : 1));
        //        //}
        //        //else
        //        //{

        //        //}
        //       // numberOfCopies = qty > 3 ? Convert.ToInt16(qty / 3)  as short: 1;
        //        string desc = drv["Description"].ToString();
        //        desc = desc.Length > 40 ? desc.Substring(0, 40) : desc;
        //        drv["Description"] = desc;
        //        if (Convert.IsDBNull(drv["Description"]))
        //            drv["Description"] = drv["StockGenericDescription"];
        //        if (Convert.ToDecimal(drv["PackedQty"]) > 0)
        //        {
        //            drv["NumberOfItems"] = drv["PackedQty"];
        //            drv["ItemType"] = drv["StockPackageType"];
        //            drv["Description"] += " (" + drv["NumberOfContents"] + " " + drv["UnitOfMeasure"].ToString().Trim().ToLower() + "/" + drv["StockPackageType"].ToString().Trim() + ")";
        //            drv["UnitCostTaxtIncluded"] = drv["PackedUnitCostTaxIncluded"];
        //            drv["TotalPriceTaxExcluded"] = drv["PackedTotalCostTaxExcluded"];
        //            //drv["VAT_InputAmount"] = drv["PackedTotalCostTaxExcluded"];
        //            drv["TotalPriceTaxIncluded"] = drv["PackedTotalCostTaxIncluded"];

        //        }
        //        else
        //        {
        //            drv["NumberOfItems"] = drv["Quantity"];
        //            drv["ItemType"] = drv["UnitOfMeasure"];
        //            //   drv["UnitPrice"] = drv["UnitCost"];
        //            //   drv["TotalPrice"] = drv["TotalCost"];
        //            //drv["UnitCostTaxtIncluded"] = drv["PackedUnitCostTaxIncluded"];
        //            //drv["TotalPriceTaxExcluded"] = drv["PackedTotalCostTaxExcluded"];
        //            //drv["VAT_InputAmount"] = drv["PackedTotalCostTaxExcluded"];
        //            // drv["TotalPriceTaxIncluded"] = drv["PackedTotalCostTaxIncluded"];

        //        }

        //        strBarcode =Convert.ToString(drv["PurchaseOrderStockId"]);

        //    }

        //    foreach (DataRow drv in this.inventoryDataset1.PurchaseOrderDetailforStockView.Rows)
        //    {
        //        for (int i = 0; i < Convert.ToInt32(drv["Quantity"]); i++)
        //        {

        //            dataSet.PurchaseOrderDetailforStockView.ImportRow(drv);
        //        }
        //    }

        //    dataSet.AcceptChanges();

        //    Enterprise.UI.Reports.xrptBarcode rpt = new Reports.xrptBarcode();
        //    McREAD.Utilities.CFunctions.RestoreReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

        //   // XRBarCode xrBarcode1 = rpt.FindControl("xrBarCode1", true) as XRBarCode;
        //  //  XRBarCode xrBarcode2 = rpt.FindControl("xrBarCode2", true) as XRBarCode;
        //   // XRBarCode xrBarcode3 = rpt.FindControl("xrBarCode3", true) as XRBarCode;

        //   // xrBarcode1.Text = strBarcode;
        //   // xrBarcode2.Text = strBarcode;
        //  //  xrBarcode3.Text = strBarcode;

        //    // rpt.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Custom;
        //    // if (this.inventoryDataset1.StockReceiptDetailView.Count > 5)
        //    //  rpt.PageSize = new Size(850, 1100);
        //    // else
        //    //     rpt.PageSize = new Size(850, 550);

        //   //rpt.DataSource = this.inventoryDataset1;
        //    rpt.DataSource = dataSet;


        //    if (!IsDesign)
        //    {
        //        ReportPrintTool printTool = new ReportPrintTool(rpt);
        //        if (IsViewOnly && !IsDesign)
        //            printTool.ShowPreviewDialog();
        //        if (!IsViewOnly && !IsDesign)
        //        {
        //            printTool.PrintingSystem.StartPrint += PrintingSystem_StartPrint;
        //            printTool.Print();
        //        }
        //    }
        //    else
        //    {
        //        ReportDesignTool designTool = new ReportDesignTool(rpt);
        //        designTool.ShowDesignerDialog();
        //        McREAD.Utilities.CFunctions.SaveReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
        //    }
        //}

        public void PrintBarcodeByPurchaseOrderId(int purchaseOrderId, bool IsViewOnly = true, bool IsDesign = false)
        {
            Thread thread = new Thread(() =>
            {
                this.purchaseOrderDetailforStockViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;

                PurchaseOrder po = new PurchaseOrder();
                po = po.Load(purchaseOrderId);
                //this.documentInfoViewTableAdapter.FillByDocumentId(this.inventoryDataset1.DocumentInfoView, Convert.ToInt32(po.DocumentId));
                //this.pOHeaderViewTableAdapter.FillByPurchaseOrderId(this.inventoryDataset1.POHeaderView, purchaseOrderId);
                this.purchaseOrderDetailforStockViewTableAdapter.FillByPurchaseOrderId(this.inventoryDataset1.PurchaseOrderDetailforStockView, po.PurchaseOrderId);

                InventoryDataset dataSet = new InventoryDataset();

                string strBarcode = string.Empty;
                foreach (DataRow drv in this.inventoryDataset1.PurchaseOrderDetailforStockView.Rows)
                {
                    //short qty = Convert.ToInt16(drv["Quantity"]);
                    //if (qty > 3)
                    //{
                    //    short i = Convert.ToInt16(qty / 3);
                    //    int mod = 0;
                    //    Math.DivRem((int)qty, 3, out mod);
                    //    numberOfCopies = Convert.ToInt16(i + (mod == 0 ? 0 : 1));
                    //}
                    //else
                    //{

                    //}
                    // numberOfCopies = qty > 3 ? Convert.ToInt16(qty / 3)  as short: 1;
                    string desc = drv["Description"].ToString();
                    desc = desc.Length > 40 ? desc.Substring(0, 40) : desc;
                    drv["Description"] = desc;
                    if (Convert.IsDBNull(drv["Description"]))
                        drv["Description"] = drv["StockGenericDescription"];
                    if (Convert.ToDecimal(drv["PackedQty"]) > 0)
                    {
                        drv["NumberOfItems"] = drv["PackedQty"];
                        drv["ItemType"] = drv["StockPackageType"];
                        drv["Description"] += " (" + drv["NumberOfContents"] + " " + drv["UnitOfMeasure"].ToString().Trim().ToLower() + "/" + drv["StockPackageType"].ToString().Trim() + ")";
                        drv["UnitCostTaxtIncluded"] = drv["PackedUnitCostTaxIncluded"];
                        drv["TotalPriceTaxExcluded"] = drv["PackedTotalCostTaxExcluded"];
                        //drv["VAT_InputAmount"] = drv["PackedTotalCostTaxExcluded"];
                        drv["TotalPriceTaxIncluded"] = drv["PackedTotalCostTaxIncluded"];

                    }
                    else
                    {
                        drv["NumberOfItems"] = drv["Quantity"];
                        drv["ItemType"] = drv["UnitOfMeasure"];
                        //   drv["UnitPrice"] = drv["UnitCost"];
                        //   drv["TotalPrice"] = drv["TotalCost"];
                        //drv["UnitCostTaxtIncluded"] = drv["PackedUnitCostTaxIncluded"];
                        //drv["TotalPriceTaxExcluded"] = drv["PackedTotalCostTaxExcluded"];
                        //drv["VAT_InputAmount"] = drv["PackedTotalCostTaxExcluded"];
                        // drv["TotalPriceTaxIncluded"] = drv["PackedTotalCostTaxIncluded"];

                    }

                    //  strBarcode = Convert.ToString(drv["PurchaseOrderStockId"]);

                }

                foreach (DataRow drv in this.inventoryDataset1.PurchaseOrderDetailforStockView.Rows)
                {
                    for (int i = 0; i < Convert.ToInt32(drv["Quantity"]); i++)
                    {

                        dataSet.PurchaseOrderDetailforStockView.ImportRow(drv);
                    }
                }

                dataSet.AcceptChanges();
                Enterprise.UI.Reports.xrptBarcode rpt = new Reports.xrptBarcode();
                McREAD.Utilities.CFunctions.RestoreReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

                //  XRBarCode xrBarcode1 = rpt.FindControl("xrBarCode1", true) as XRBarCode;
                // XRBarCode xrBarcode2 = rpt.FindControl("xrBarCode2", true) as XRBarCode;
                // XRBarCode xrBarcode3 = rpt.FindControl("xrBarCode3", true) as XRBarCode;

                //  xrBarcode1.Text = strBarcode;
                // xrBarcode2.Text = strBarcode;
                // xrBarcode3.Text = strBarcode;

                // rpt.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Custom;
                // if (this.inventoryDataset1.StockReceiptDetailView.Count > 5)
                //  rpt.PageSize = new Size(850, 1100);
                // else
                //     rpt.PageSize = new Size(850, 550);

                // rpt.DataSource = this.inventoryDataset1;
                rpt.DataSource = dataSet;


                if (!IsDesign)
                {
                    ReportPrintTool printTool = new ReportPrintTool(rpt);
                    if (IsViewOnly && !IsDesign)
                        printTool.ShowPreviewDialog();
                    if (!IsViewOnly && !IsDesign)
                    {
                        printTool.PrintingSystem.StartPrint += PrintingSystem_StartPrint;
                        printTool.Print();
                    }
                }
                else
                {
                    ReportDesignTool designTool = new ReportDesignTool(rpt);
                    designTool.ShowDesignerDialog();
                    McREAD.Utilities.CFunctions.SaveReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
                }

            }
            );
            thread.SetApartmentState(ApartmentState.STA);
            thread.Name = $"PrintBarcodePO-{purchaseOrderId}";
            Program.threads.Add(thread);
            thread.Start();
        }


        public void PrintBarcodeByStockReceiptDetailId(List<int> stockReceiptDetailIds, bool IsViewOnly = true, bool IsDesign = false)
        {

            Thread thread = new Thread(() =>
            {
                this.stockReceiptDetailViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;


                this.inventoryDataset1.StockReceiptDetailView.Clear();
                foreach (int stockReceiptDetailId in stockReceiptDetailIds)
                {
                    this.stockReceiptDetailViewTableAdapter.FillByStockReceiptDetailId(this.inventoryDataset1.StockReceiptDetailView, stockReceiptDetailId);
                }

                string desc = string.Empty;

                string strBarcode = string.Empty;

                InventoryDataset dataSet = new InventoryDataset();

                foreach (DataRow drv in this.inventoryDataset1.StockReceiptDetailView.Rows)
                {
                    short qty = Convert.ToInt16(drv["QuantityIn"]);

                    if (qty > 3)
                    {
                        short i = Convert.ToInt16(qty / 3);
                        int mod = 0;
                        Math.DivRem((int)qty, 3, out mod);
                        numberOfCopies = Convert.ToInt16(i + (mod == 0 ? 0 : 1));
                    }
                    else
                    {

                    }

                    desc = drv["Description"].ToString();
                    desc = desc.Length > 40 ? desc.Substring(0, 40) : desc;
                    drv["Description"] = desc;

                    strBarcode = Convert.ToString(drv["StockReceiptDetailId"]);

                }

                foreach (DataRow drv in this.inventoryDataset1.StockReceiptDetailView.Rows)
                {
                    for (int i = 0; i < Convert.ToInt32(drv["QuantityIn"]); i++)
                    {
                        dataSet.StockReceiptDetailView.ImportRow(drv);
                    }
                }

                dataSet.AcceptChanges();

                Enterprise.UI.Reports.xrptBarcodeLabel rpt = new Reports.xrptBarcodeLabel();

                McREAD.Utilities.CFunctions.RestoreReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

                XRBarCode xrBarcode1 = rpt.FindControl("xrBarCode1", true) as XRBarCode;

                XRLabel xrLabel = rpt.FindControl("xrLabelDescription", true) as XRLabel;

                xrBarcode1.Text = strBarcode;
                if (xrLabel != null)
                    xrLabel.Text = desc;

                rpt.DataSource = dataSet;

                if (!IsDesign)
                {
                    ReportPrintTool printTool = new ReportPrintTool(rpt);

                    printTool.PrintingSystem.StartPrint += PrintingSystem_StartPrint;

                    if (IsViewOnly && !IsDesign)
                        printTool.ShowPreviewDialog();

                    if (!IsViewOnly && !IsDesign)
                    {
                        printTool.Print();
                    }

                }
                else
                {
                    ReportDesignTool designTool = new ReportDesignTool(rpt);
                    designTool.ShowDesignerDialog();
                    McREAD.Utilities.CFunctions.SaveReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
                }
            }
            );
            thread.SetApartmentState(ApartmentState.STA);
            thread.Name = $"PrintBarcode-{stockReceiptDetailIds[0]}";
            Program.threads.Add(thread);
            thread.Start();
        }

        public void PrintBarcodeSerialNumbers(List<int> stockReceiptDetailIds, bool IsViewOnly = true, bool IsDesign = false)
        {

            Thread thread = new Thread(() =>
            {
                this.stockReceiptDetailViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;

                this.stockReceiptDetailViewTableAdapter.ClearBeforeFill = false;
                this.inventoryDataset1.StockReceiptDetailView.Clear();
                foreach (int stockReceiptDetailId in stockReceiptDetailIds)
                {
                    this.stockReceiptDetailViewTableAdapter.FillByStockReceiptDetailId(this.inventoryDataset1.StockReceiptDetailView, stockReceiptDetailId);
                }

                string desc = string.Empty;

                string strBarcode = string.Empty;

                InventoryDataset dataSet = new InventoryDataset();

                foreach (DataRow drv in this.inventoryDataset1.StockReceiptDetailView.Rows)
                {
                    short qty = Convert.ToInt16(drv["QuantityIn"]);

                    if (qty > 3)
                    {
                        short i = Convert.ToInt16(qty / 3);
                        int mod = 0;
                        Math.DivRem((int)qty, 3, out mod);
                        numberOfCopies = Convert.ToInt16(i + (mod == 0 ? 0 : 1));
                    }
                    else
                    {

                    }

                    desc = drv["Description"].ToString();
                    desc = desc.Length > 40 ? desc.Substring(0, 40) : desc;
                    drv["Description"] = desc;

                    strBarcode = Convert.ToString(drv["StockReceiptDetailId"]);

                }

                foreach (DataRow drv in this.inventoryDataset1.StockReceiptDetailView.Rows)
                {
                    if (!Convert.IsDBNull(drv["SerialNumbers"]))
                    {
                        string[] serialNumbers = drv["SerialNumbers"].ToString().Split(',');
                        foreach (string serialNumber in serialNumbers)
                        {
                            DataRow drv1 = dataSet.StockReceiptDetailView.NewStockReceiptDetailViewRow();
                            drv1.ItemArray = drv.ItemArray.Clone() as object[];
                            drv1["SerialNumbers"] = serialNumber;
                            dataSet.StockReceiptDetailView.Rows.Add(drv1);
                        }
                    }
                }

                dataSet.AcceptChanges();

                Enterprise.UI.Reports.xrptBarcodeSerialNumber2 rpt = new Reports.xrptBarcodeSerialNumber2();

                McREAD.Utilities.CFunctions.RestoreReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

                XRBarCode xrBarcode1 = rpt.FindControl("xrBarCode1", true) as XRBarCode;

                XRLabel xrLabel = rpt.FindControl("xrLabelDescription", true) as XRLabel;


                rpt.DataSource = dataSet;

                if (!IsDesign)
                {
                    ReportPrintTool printTool = new ReportPrintTool(rpt);

                    printTool.PrintingSystem.StartPrint += PrintingSystem_StartPrint;

                    if (IsViewOnly && !IsDesign)
                        printTool.ShowPreviewDialog();

                    if (!IsViewOnly && !IsDesign)
                    {
                        printTool.Print();
                    }

                }
                else
                {
                    ReportDesignTool designTool = new ReportDesignTool(rpt);
                    designTool.ShowDesignerDialog();
                    McREAD.Utilities.CFunctions.SaveReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
                }
            }
            );
            thread.SetApartmentState(ApartmentState.STA);
            thread.Name = $"PrintBarcode-{stockReceiptDetailIds[0]}";
            Program.threads.Add(thread);
            thread.Start();
        }

        public void PrintBarcodeSerialNumbers(int documentId, bool IsViewOnly = true, bool IsDesign = false)
        {

            Thread thread = new Thread(() =>
            {
                this.stockReceiptDetailViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;

                this.stockReceiptDetailViewTableAdapter.ClearBeforeFill = false;
                this.inventoryDataset1.StockReceiptDetailView.Clear();

                this.stockReceiptDetailViewTableAdapter.FillByDocumentId(this.inventoryDataset1.StockReceiptDetailView, documentId);


                string desc = string.Empty;

                string strBarcode = string.Empty;

                InventoryDataset dataSet = new InventoryDataset();

                foreach (DataRow drv in this.inventoryDataset1.StockReceiptDetailView.Rows)
                {
                    short qty = Convert.ToInt16(drv["QuantityIn"]);

                    if (qty > 3)
                    {
                        short i = Convert.ToInt16(qty / 3);
                        int mod = 0;
                        Math.DivRem((int)qty, 3, out mod);
                        numberOfCopies = Convert.ToInt16(i + (mod == 0 ? 0 : 1));
                    }
                    else
                    {

                    }

                    desc = drv["Description"].ToString();
                    desc = desc.Length > 40 ? desc.Substring(0, 40) : desc;
                    drv["Description"] = desc;

                    strBarcode = Convert.ToString(drv["StockReceiptDetailId"]);

                }

                foreach (DataRow drv in this.inventoryDataset1.StockReceiptDetailView.Rows)
                {
                    if (!Convert.IsDBNull(drv["SerialNumbers"]))
                    {
                        string[] serialNumbers = drv["SerialNumbers"].ToString().Split(',');
                        foreach (string serialNumber in serialNumbers)
                        {
                            DataRow drv1 = dataSet.StockReceiptDetailView.NewStockReceiptDetailViewRow();
                            drv1.ItemArray = drv.ItemArray.Clone() as object[];
                            drv1["SerialNumbers"] = serialNumber;
                            dataSet.StockReceiptDetailView.Rows.Add(drv1);
                        }
                    }
                }

                dataSet.AcceptChanges();

                Enterprise.UI.Reports.xrptBarcodeSerialNumber2 rpt = new Reports.xrptBarcodeSerialNumber2();

                McREAD.Utilities.CFunctions.RestoreReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

                XRBarCode xrBarcode1 = rpt.FindControl("xrBarCode1", true) as XRBarCode;

                XRLabel xrLabel = rpt.FindControl("xrLabelDescription", true) as XRLabel;


                rpt.DataSource = dataSet;

                if (!IsDesign)
                {
                    ReportPrintTool printTool = new ReportPrintTool(rpt);

                    printTool.PrintingSystem.StartPrint += PrintingSystem_StartPrint;

                    if (IsViewOnly && !IsDesign)
                        printTool.ShowPreviewDialog();

                    if (!IsViewOnly && !IsDesign)
                    {
                        printTool.Print();
                    }

                }
                else
                {
                    ReportDesignTool designTool = new ReportDesignTool(rpt);
                    designTool.ShowDesignerDialog();
                    McREAD.Utilities.CFunctions.SaveReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
                }
            }
            );
            thread.SetApartmentState(ApartmentState.STA);
            thread.Name = $"PrintBarcode-{documentId}";
            Program.threads.Add(thread);
            thread.Start();
        }



        public void PrintBarcodeByStockReceiptDocumentId(int documentId, bool IsViewOnly = true, bool IsDesign = false)
        {

            Thread thread = new Thread(() =>
            {
                this.stockReceiptDetailViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;


                //  PurchaseOrder po = new PurchaseOrder();
                // po = po.Load(purchaseOrderId);
                //this.documentInfoViewTableAdapter.FillByDocumentId(this.inventoryDataset1.DocumentInfoView, Convert.ToInt32(po.DocumentId));
                //this.pOHeaderViewTableAdapter.FillByPurchaseOrderId(this.inventoryDataset1.POHeaderView, purchaseOrderId);
                this.inventoryDataset1.StockReceiptDetailView.Clear();
                this.stockReceiptDetailViewTableAdapter.FillByDocumentId(this.inventoryDataset1.StockReceiptDetailView, documentId);
                //.purchaseOrderDetailforStockViewTableAdapter.FillByPurchaseOrderDetailsForStockId(this.inventoryDataset1.PurchaseOrderDetailforStockView, purchaseOrderDetailId);
                string desc = string.Empty;
                string strBarcode = string.Empty;



                InventoryDataset dataSet = new InventoryDataset();

                foreach (DataRow drv in this.inventoryDataset1.StockReceiptDetailView.Rows)
                {
                    short qty = Convert.ToInt16(drv["QuantityIn"]);
                    if (qty > 3)
                    {
                        short i = Convert.ToInt16(qty / 3);
                        int mod = 0;
                        Math.DivRem((int)qty, 3, out mod);
                        numberOfCopies = Convert.ToInt16(i + (mod == 0 ? 0 : 1));
                    }
                    else
                    {

                    }
                    // numberOfCopies = qty > 3 ? Convert.ToInt16(qty / 3)  as short: 1;
                    desc = drv["Description"].ToString();
                    desc = desc.Length > 40 ? desc.Substring(0, 40) : desc;
                    drv["Description"] = desc;

                    strBarcode = Convert.ToInt32(drv["StockReceiptDetailId"]).ToString();

                }

                foreach (DataRow drv in this.inventoryDataset1.StockReceiptDetailView.Rows)
                {
                    for (int i = 0; i < Convert.ToInt32(drv["QuantityIn"]); i++)
                    {
                        dataSet.StockReceiptDetailView.ImportRow(drv);
                    }
                }

                dataSet.AcceptChanges();

                Enterprise.UI.Reports.xrptBarcodeLabel rpt = new Reports.xrptBarcodeLabel();
                McREAD.Utilities.CFunctions.RestoreReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

                XRBarCode xrBarcode1 = rpt.FindControl("xrBarCode1", true) as XRBarCode;
                XRLabel xrLabel = rpt.FindControl("xrLabelDescription", true) as XRLabel;
                // XRBarCode xrBarcode3 = rpt.FindControl("xrBarCode3", true) as XRBarCode;

                xrBarcode1.Text = strBarcode;
                if (xrLabel != null)
                    xrLabel.Text = desc;
                // xrBarcode2.Text = strBarcode;
                //// xrBarcode3.Text = strBarcode;

                // rpt.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Custom;
                // if (this.inventoryDataset1.StockReceiptDetailView.Count > 5)
                //  rpt.PageSize = new Size(850, 1100);
                // else
                //     rpt.PageSize = new Size(850, 550);

                rpt.DataSource = dataSet;



                if (!IsDesign)
                {
                    ReportPrintTool printTool = new ReportPrintTool(rpt);
                    printTool.PrintingSystem.StartPrint += PrintingSystem_StartPrint;
                    if (IsViewOnly && !IsDesign)
                        printTool.ShowPreviewDialog();
                    if (!IsViewOnly && !IsDesign)
                    {
                        //printTool.PrintingSystem.StartPrint += PrintingSystem_StartPrint;
                        printTool.Print();
                    }
                }
                else
                {
                    ReportDesignTool designTool = new ReportDesignTool(rpt);
                    designTool.ShowDesignerDialog();
                    McREAD.Utilities.CFunctions.SaveReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
                }


            }
            );
            thread.SetApartmentState(ApartmentState.STA);
            thread.Name = $"PrintBarcodeRR-{documentId}";
            Program.threads.Add(thread);
            thread.Start();
        }



        private short numberOfCopies = 1;

        public bool IsPrintSignature { get; private set; }

        private void PrintingSystem_StartPrint(object sender, PrintDocumentEventArgs e)
        {
            // Set the number of document copies to print.
            e.PrintDocument.PrinterSettings.Copies = numberOfCopies;
        }
        public void PrintStockReceipt(int DocumentId)
        {
            if (!McREAD.Utilities.MoreFunctions.IsInDesignMode())
            {
                Thread thread = new Thread(() =>
                {
                    this.stockReceiptHeaderViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                    this.stockReceiptDetailViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                    this.documentInfoViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;

                    this.stockReceiptHeaderViewTableAdapter.FillByDocumentId(this.inventoryDataset1.StockReceiptHeaderView, DocumentId);
                    // this.stockIssuanceHeaderViewTableAdapter.FillByDocumentId(this.inventoryDataset1.StockIssuanceHeaderView, DocumentId);
                    this.stockReceiptDetailViewTableAdapter.FillByDocumentId(this.inventoryDataset1.StockReceiptDetailView, DocumentId);
                    this.documentInfoViewTableAdapter.FillByDocumentId(this.inventoryDataset1.DocumentInfoView, Convert.ToInt32(DocumentId));

                    foreach (DataRow row in this.inventoryDataset1.StockReceiptDetailView.Rows)
                    {
                        row.BeginEdit();
                        string desc = row["Description"].ToString();
                        desc = desc.Replace("¾", " 3/4");
                        desc = desc.Replace("¼", " 1/4");
                        row["Description"] = desc.Replace("½", " 1/2");
                        if (Convert.ToString(row["SerialNumbers"]) != string.Empty)
                            row["Description"] = row["Description"].ToString() + " SN: " + row["SerialNumbers"].ToString();

                        row.EndEdit();
                    }
                    Enterprise.UI.Inventory.xrptStockReceipt rpt = new Inventory.xrptStockReceipt();

                    McREAD.Utilities.CFunctions.RestoreReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);



                    XRLabel PORef = rpt.FindControl("xrLabelPORef", true) as XRLabel;
                    var stockReceipt = StockReceipt.GetByDocumentId(DocumentId);
                    string poRef = string.Empty;

                    if (stockReceipt != null)
                    {
                        if (stockReceipt.IsCancelled)
                            rpt.AddTextWaterMark("CANCELLED");

                        if (stockReceipt.PurchaseOrderId != null)
                        {
                            var po = PurchaseOrder.GetByPurchaseOrderId(Convert.ToInt32(stockReceipt.PurchaseOrderId));
                            DocumentInfoView poDoc = DocumentInfoView.GetByDocumentId(Convert.ToInt32(po.DocumentId), new Session());
                            if (poDoc != null)
                            {
                                poRef = poDoc.DocNo;
                                if (PORef != null)
                                    PORef.Text = "";
                            }
                        }
                    }
                    // var drHeader = Delivery.GetByDocumentId(DocumentId);
                    var drDocLog = DocumentLog.GetByDocumentId(DocumentId);
                    var preparedByPersonnel = Personnel.GetByPersonnelId((int)drDocLog.CreatedBy);
                    // var receivedByPersonnel = Personnel.GetByPersonnelId((int)drHeader.StockReceivedBy);

                    rpt.preparedBy = preparedByPersonnel;
                    // rpt.receivedBy = receivedByPersonnel;
                    rpt.receivedBy = Personnel.GetByPersonnelId(stockReceipt.StockReceivedBy);


                    rpt.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Custom; ;
                    if (this.inventoryDataset1.StockReceiptDetailView.Count > 5)
                        rpt.PageSize = new Size(850, 1100);
                    else
                        rpt.PageSize = new Size(850, 550);
                    rpt.DataSource = this.inventoryDataset1;

                    ReportPrintTool printTool = new ReportPrintTool(rpt);
                    printTool.Print();
                    //ReportDesignTool designTool = new ReportDesignTool(rpt);
                    //designTool.ShowDesignerDialog();
                }
            );
                thread.SetApartmentState(ApartmentState.STA);
                thread.Name = $"PrintStockReceipt-{DocumentId.ToString()}";
                Program.threads.Add(thread);
                thread.Start();

            }
        }



        public void PrintPurchaseRequest(int DocumentId, bool IsPreview, bool IsDesign = false, ArrayList preApprovePersonnelIds = null, bool IsSendAsEmail = false, bool IsSuppressPreparedBySignature = false, bool IsSuppressApprovedBySignature = false, Session session = null)
        {
            if (!McREAD.Utilities.MoreFunctions.IsInDesignMode())
            {
                Thread thread = new Thread(() =>
                {
                    XPCollection listOfPersonnelApproved = null;
                    if (session != null)
                    {
                        if (session.Equals(Enterprise.Controls.Globals.DataSessions.SessionMain))
                        {
                            SqlConnection connection = null;
                            if (Enterprise.Controls.Globals.DataSessions.DataSourceList.Count > 0)
                                foreach (DataSource dataSource in Enterprise.Controls.Globals.DataSessions.DataSourceList)
                                {
                                    if (dataSource.Alias.ToLower() == "main")
                                    {
                                        connection = McREAD.Utilities.Database.CFunctions.GetSqlConnection(serverName: @dataSource.ServerName, dbName: @dataSource.DatabaseName, dbUserName: @dataSource.DBUsername, dbPassword: @dataSource.DBPassword, Timeout: 5000, IsTrustServerCertificate: dataSource.IsTrustServerCertificate, IsEncrypt: dataSource.IsEncryptConnection);
                                        break;
                                    }

                                }

                            // var connection = new System.Data.SqlClient.SqlConnection(session.ConnectionString);
                            this.pRHeaderViewTableAdapter.Connection = connection;
                            this.pRStockDetailsViewTableAdapter.Connection = connection;
                            this.documentInfoViewTableAdapter.Connection = connection;
                        }
                    }
                    else
                    {
                        this.pRHeaderViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                        this.pRStockDetailsViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                        this.documentInfoViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;

                    }

                    this.pRHeaderViewTableAdapter.FillByDocumentId(this.inventoryDataset1.PRHeaderView, DocumentId);
                    // this.stockIssuanceHeaderViewTableAdapter.FillByDocumentId(this.inventoryDataset1.StockIssuanceHeaderView, DocumentId);
                    this.pRStockDetailsViewTableAdapter.FillByDocumentId(this.inventoryDataset1.PRStockDetailsView, DocumentId);
                    this.documentInfoViewTableAdapter.FillByDocumentId(this.inventoryDataset1.DocumentInfoView, Convert.ToInt32(DocumentId));

                    var docInfoRow = this.inventoryDataset1.DocumentInfoView.Rows[0];

                    var headerRow = this.inventoryDataset1.PRHeaderView.Rows[0];

                    PurchaseRequest purchaseRequest = PurchaseRequest.GetByPurchaseRequestId(Convert.ToInt32(headerRow["PurchaseRequestId"]));

                    foreach (DataRow row in this.inventoryDataset1.PRStockDetailsView.Rows)
                    {
                        row.BeginEdit();
                        string desc = row["Description"].ToString();
                        string itemRemarks = "";
                        string customerRef = "";

                        //if (Convert.ToInt32(row["StockId"]) > 0)
                        //{
                        //    var stock = Stock.GetByStockId(Convert.ToInt32(row["StockId"]), session: session);
                        //    row["Description"] = stock.Description;
                        //    //row["PackageId"] = stock.PackageId;
                        //    row["UnitOfMeasure"] = stock.UnitOfMeasure;
                        //    desc = stock.Description;
                        //}
                        desc = desc.Replace("¾", " 3/4");
                        desc = desc.Replace("¼", " 1/4");

                        if (!Convert.IsDBNull(row["PartNumber"]))
                        {
                            desc += $", PartNumber:{Convert.ToString(row["PartNumber"])}";
                        }

                        row["Description"] = desc.Replace("½", " 1/2");


                        if (!Convert.IsDBNull(row["Remarks"]))
                        {
                            itemRemarks = Convert.ToString(row["Remarks"]);
                        }
                        if (!Convert.IsDBNull(row["DeliveryLeadTime"]))
                        {
                            itemRemarks += $" LT:{Convert.ToString(row["DeliveryLeadTime"])}";
                        }
                        if (!Convert.IsDBNull(row["DeliveryPlace"]))
                        {
                            itemRemarks += $" DP:{Convert.ToString(row["DeliveryPlace"])}";
                        }
                        if (!Convert.IsDBNull(row["CostCenterName"]))
                        {
                            itemRemarks += $" CC:{Convert.ToString(row["CostCenterName"])}";
                        }

                        if (!Convert.IsDBNull(row["RequiredDate"]))
                        {
                            itemRemarks += $" RD:{Convert.ToDateTime(row["RequiredDate"]).ToString("d")}";
                        }

                        if (!Convert.IsDBNull(row["CustomerName"]))
                        {
                            customerRef = Convert.ToString(row["CustomerName"]);
                        }

                        if (!Convert.IsDBNull(row["CustomerReferenceDoc"]))
                        {
                            customerRef += $", Ref Doc:{Convert.ToString(row["CustomerReferenceDoc"])}";
                        }

                        if (!Convert.IsDBNull(row["CustomerDocReceiptDate"]))
                        {
                            customerRef += $", Rcpt Date:{Convert.ToDateTime(row["CustomerDocReceiptDate"]).ToString("d")}";
                        }

                        row["Remarks"] = itemRemarks;
                        row["CustomerName"] = customerRef;

                        /*
                        if (Convert.ToString(row["SerialNumbers"]) != string.Empty)
                        {
                            row["Description"] = row["Description"].ToString() + " SN: " + row["SerialNumbers"].ToString();

                            var itemTrack = ItemTracking.GetByStockIdAndSerialNumber(Convert.ToInt32(row["StockId"]), row["SerialNumbers"].ToString().Trim(), session: session);
                            if (itemTrack != null)
                            {

                                string insideComponentsDescription = "";
                                if (!string.IsNullOrEmpty(row["SerialNumbers"].ToString().Trim()))
                                {
                                    string[] serials = row["SerialNumbers"].ToString().Trim().Split(',');
                                    foreach (string sn in serials)
                                    {

                                        insideComponentsDescription += Enterprise.Controls.Globals.GetInsideComponents(Convert.ToInt32(row["StockId"]), sn, session: session);

                                        // insideCompoentsDescription += Enterprise.Controls.Globals.GetInsideComponents(Convert.ToInt32(row["StockId"]), sn, out arVoucherId, session: session);
                                    }

                                    if (!string.IsNullOrEmpty(insideComponentsDescription))
                                        row["Description"] += "\r\nComponents: \r\n" + insideComponentsDescription;

                                }
                            }
                        }

                        //if (!Convert.IsDBNull(row["ExpiryDate"]))
                        //{
                        //    DateTime xpiry = Convert.ToDateTime(row["ExpiryDate"]);
                        //    if (xpiry != DateTime.MinValue)
                        //        row["Description"] += " Expiry Date: " + xpiry.ToShortDateString();
                        //}
                       
                        if (!Convert.IsDBNull(row["PONo"]))
                            if (Convert.ToString(row["PONo"]) != string.Empty)
                            {
                                row["Description"] += " (" + row["PONo"].ToString().Trim() + ")";
                            }
                        if (!Convert.IsDBNull(row["RRNo"]))
                            if (Convert.ToString(row["RRNo"]) != string.Empty)
                            {
                                row["Description"] += " (" + row["RRNo"].ToString().Trim() + ")";
                            }
                        if (!Convert.IsDBNull(row["PRNo"]))
                            if (Convert.ToString(row["PRNo"]) != string.Empty)
                            {
                                row["Description"] += " (" + row["PRNo"].ToString().Trim() + ")";
                            }
                        */

                        row.EndEdit();
                    }



                    //   Enterprise.UI.Inventory.xrptStockDelivery rpt = new Inventory.xrptStockDelivery();
                    Enterprise.UI.Reports.xrptPurchaseRequest rpt = new Reports.xrptPurchaseRequest();

                    McREAD.Utilities.CFunctions.RestoreReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

                    var rrNo = rpt.Report.FindControl("xrBarCodeDocNo", true);
                    if (rrNo != null)
                        rrNo.Text = docInfoRow["DocNo"].ToString().Contains(docInfoRow["OfficeCode"].ToString()) ? docInfoRow["DocNo"].ToString() : docInfoRow["OfficeCode"].ToString() + "-" + docInfoRow["DocNo"].ToString();


                    if (headerRow != null)
                    {
                        rpt.HasRemarks = !Convert.IsDBNull(headerRow["Remarks"]);
                    }

                    Personnel preparedByPersonnel = null;
                    Personnel requestedByPersonnel = null;

                    // var drHeader = Delivery.GetByDocumentId(DocumentId);
                    rpt.Doc_Info = DocumentInfoView.GetByDocumentId(DocumentId, session: session);

                    preparedByPersonnel = Personnel.GetByPersonnelId((int)rpt.Doc_Info.CreatedBy, session: session);

                    if (purchaseRequest.RequestedBy != null)
                        requestedByPersonnel = Personnel.GetByPersonnelId((int)purchaseRequest.RequestedBy, session: session);

                    // var receivedByPersonnel = Personnel.GetByPersonnelId((int)drHeader.StockReceivedBy);

                    XRLabel preparedByName = rpt.FindControl("xrLabelPreparedByName", true) as XRLabel;
                    if (preparedByName != null)
                    {
                        preparedByName.Text = null;
                        preparedByName.Text = preparedByPersonnel.FullNameWithMiddleInitial();
                    }

                    XRLabel requestedByName = rpt.FindControl("xrLabelRequestedByName", true) as XRLabel;
                    if (requestedByName != null)
                    {
                        requestedByName.Text = null;
                        if (requestedByPersonnel != null)
                            requestedByName.Text = requestedByPersonnel.FullNameWithMiddleInitial();
                    }

                    rpt.preparedBy = preparedByPersonnel;
                    //  rpt.receivedBy = receivedByPersonnel;

                    XRLabel approvedBy1 = rpt.FindControl("xrLabelApproveByName1", true) as XRLabel;
                    XRLabel approvedBy2 = rpt.FindControl("xrLabelApproveByName2", true) as XRLabel;
                    XRLabel remarks = rpt.FindControl("xrLabelRemarks", true) as XRLabel;

                    if (remarks != null)
                        if (rpt.HasRemarks)
                            remarks.Text = Convert.ToString(headerRow["Remarks"]);

                    //XRLabel receivedBy = rpt.FindControl("xrLabelReceivedBy", true) as XRLabel;


                    // if (IsPrintSignature || RRHeader.IsApproved)
                    // {

                    Branch hostBranch = Branch.GetByBranchId((int)rpt.Doc_Info.HostBranchId);

                    XRPictureBox imgApprovedBy1 = rpt.FindControl("xrPictureBoxApprovedBy1", true) as XRPictureBox;
                    XRPictureBox imgApprovedBy2 = rpt.FindControl("xrPictureBoxApprovedBy2", true) as XRPictureBox;
                    if (imgApprovedBy1 != null)
                    {
                        imgApprovedBy1.Image = null;
                        imgApprovedBy1.Visible = true;
                    }
                    if (imgApprovedBy2 != null)
                    {
                        imgApprovedBy2.Image = null;
                        imgApprovedBy2.Visible = true;
                    }

                    XRPictureBox imgPreparedBy = rpt.FindControl("xrPictureBoxPreparedBySign", true) as XRPictureBox;
                    if (imgPreparedBy != null)
                    {
                        imgPreparedBy.Image = null;
                        imgPreparedBy.Visible = true;
                        if (!IsSuppressPreparedBySignature)
                        {
                            var image = McREAD.Utilities.MoreFunctions.ByteArrayToImage(preparedByPersonnel.Signature);
                            if (image != null)
                            {
                                imgPreparedBy.Image = image;
                                imgPreparedBy.Visible = true;
                            }
                        }
                    }

                    listOfPersonnelApproved = Enterprise.Types.GeneratedTypes.XPO.DocumentActionLog.GetPersonnelByActionTakenId(DocumentId, (int)Enterprise.Types.Enum.DocumentStatusActionTaken.Approved, session: session);

                    if (listOfPersonnelApproved != null)
                    {
                        int i = 0;
                        foreach (Enterprise.Types.GeneratedTypes.XPO.DocumentActionLog docActionLog in listOfPersonnelApproved)
                        {
                            Personnel approvedByPersonnel = Personnel.GetByPersonnelId(docActionLog.PersonnelId, session: session);

                            if (i == 0)
                            {
                                //  rpt.checkedBy = approvedByPersonnel;
                                // txtApproveBy1.Text = approvedByPersonnel.FullNameWithMiddleInitial();     
                                if (approvedByPersonnel != null)
                                    if (imgApprovedBy1 != null)
                                        if (!IsSuppressApprovedBySignature)
                                        {
                                            var image = McREAD.Utilities.MoreFunctions.ByteArrayToImage(approvedByPersonnel.Signature);
                                            if (image != null)
                                            {
                                                imgApprovedBy1.Image = image;
                                                imgApprovedBy1.Visible = true;
                                            }
                                            approvedBy1.Visible = true;
                                            approvedBy1.Text = approvedByPersonnel.FullNameWithMiddleInitial();
                                            if (DocumentActionLog.IsActionTaken(DocumentId, Convert.ToInt32(Enterprise.Types.Enum.DocumentStatusActionTaken.Approved)))
                                                imgApprovedBy1.Visible = true;

                                            imgApprovedBy1.Top = 0;
                                            imgApprovedBy1.Left = approvedBy1.Left;
                                        }
                            }
                            if (i == 1)
                            {
                                rpt.approvedBy2 = approvedByPersonnel;
                                imgApprovedBy2.Text = approvedByPersonnel.FullNameWithMiddleInitial();
                                if (imgApprovedBy2 != null)
                                    if (!IsSuppressApprovedBySignature)
                                    {
                                        var image = McREAD.Utilities.MoreFunctions.ByteArrayToImage(approvedByPersonnel.Signature);
                                        if (image != null)
                                        {
                                            imgApprovedBy2.Image = image;
                                            //imgApprovedBy2.Visible = true;
                                        }
                                        imgApprovedBy2.Top = 0;
                                        imgApprovedBy2.Left = approvedBy2.Left;
                                    }
                            }
                            i++;
                        }

                        // BlobFieldObject signature = rpt.ReportDefinition.ReportObjects["PictureSignature"] as BlobFieldObject;
                        //signature.ObjectFormat.
                        //   signature.ObjectFormat.EnableSuppress = signature.ObjectFormat.EnableSuppress = Enterprise.Controls.Globals.IsSuppressShowingOfVoucherSignature;
                    }



                    Personnel toApproveByPersonnel = null;
                    if (preApprovePersonnelIds != null)
                    {
                        if (preApprovePersonnelIds.Count > 0)
                            foreach (int id in preApprovePersonnelIds)
                            {
                                toApproveByPersonnel = Personnel.GetByPersonnelId(id, session: session);


                                //  rpt.checkedBy = approvedByPersonnel;
                                // txtApproveBy1.Text = approvedByPersonnel.FullNameWithMiddleInitial();     



                            }
                    }
                    else
                    {
                        if (hostBranch.BranchHeadPersonnelId != null)
                            toApproveByPersonnel = Personnel.GetByPersonnelId((int)hostBranch.BranchHeadPersonnelId, session: session);

                        if (DocumentActionLog.IsActionTaken(DocumentId, Convert.ToInt32(Enterprise.Types.Enum.DocumentStatusActionTaken.Approved)))
                            rpt.approvedBy1 = toApproveByPersonnel;


                        if (toApproveByPersonnel != null)
                            if (imgApprovedBy1 != null)
                            {
                                approvedBy1.Visible = true;
                                approvedBy1.Text = toApproveByPersonnel.FullNameWithMiddleInitial();
                                imgApprovedBy1.Top = 0;
                                imgApprovedBy1.Left = imgApprovedBy1.Left;
                            }

                    }

                    //rpt.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Letter;
                    //if (this.inventoryDataset1.StockReceiptDetailView.Count > 5)
                    //    rpt.PageSize = new Size(850, 1100);
                    //else
                    //    rpt.PageSize = new Size(850, 550);

                    rpt.DataSource = this.inventoryDataset1;


                    //ReportPrintTool printTool = new ReportPrintTool(rpt);
                    //if (IsPreview)
                    //    printTool.ShowPreviewDialog();
                    //else
                    //    printTool.Print();
                    //ReportDesignTool designTool = new ReportDesignTool(rpt);
                    //designTool.ShowDesignerDialog();

                    if (!IsDesign)
                    {
                        ReportPrintTool printTool = new ReportPrintTool(rpt);
                        printTool.PreviewForm.Tag = rpt.Doc_Info.DocNo;
                        printTool.PreviewForm.FormClosed += new FormClosedEventHandler(PreviewForm_FormClosed);

                        if (IsPreview && !IsSendAsEmail)
                        {
                            // Override the Send Pdf command.
                            var commHandler = new Enterprise.Controls.Reports.MyCommandHandler();
                            commHandler.DocLog = rpt.Doc_Info as DocumentInfoView;
                            commHandler.contactName = string.Empty;
                            printTool.PrintingSystem.AddCommandHandler(commHandler);

                            printTool.ShowPreviewDialog();
                        }
                        if (!IsPreview && !IsSendAsEmail)
                            printTool.Print();
                        if (IsSendAsEmail)
                        {
                            Enterprise.Controls.Utils.SendReport(rpt, rpt.Doc_Info, contactName: string.Empty, Enterprise.Controls.Globals.DefaultBranch);
                        }
                    }
                    else
                    {
                        ReportDesignTool designTool = new ReportDesignTool(rpt);
                        designTool.ShowDesignerDialog();
                        McREAD.Utilities.CFunctions.SaveReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
                    }

                }
            );
                thread.SetApartmentState(ApartmentState.STA);
                thread.Name = $"PrintPurchaseRequest-{DocumentId.ToString()}";
                Program.threads.Add(thread);
                thread.Start();

            }
        }



        public void PrintDeliveryReceipt(int DocumentId, bool IsPreview, bool IsDesign = false, ArrayList preApprovePersonnelIds = null, bool IsSendAsEmail = false, Session session = null)
        {
            if (!McREAD.Utilities.MoreFunctions.IsInDesignMode())
            {
                Thread thread = new Thread(() =>
                {
                    XPCollection listOfPersonnelApproved = null;
                    if (session != null)
                    {
                        if (session.Equals(Enterprise.Controls.Globals.DataSessions.SessionMain))
                        {
                            SqlConnection connection = null;
                            if (Enterprise.Controls.Globals.DataSessions.DataSourceList.Count > 0)
                                foreach (DataSource dataSource in Enterprise.Controls.Globals.DataSessions.DataSourceList)
                                {
                                    if (dataSource.Alias.ToLower() == "main")
                                    {
                                        connection = McREAD.Utilities.Database.CFunctions.GetSqlConnection(serverName: @dataSource.ServerName, dbName: @dataSource.DatabaseName, dbUserName: @dataSource.DBUsername, dbPassword: @dataSource.DBPassword, Timeout: 5000, IsTrustServerCertificate: dataSource.IsTrustServerCertificate, IsEncrypt: dataSource.IsEncryptConnection);
                                        break;
                                    }

                                }

                            // var connection = new System.Data.SqlClient.SqlConnection(session.ConnectionString);
                            this.dRHeaderEntityViewTableAdapter.Connection = connection;
                            this.deliveryDetailViewTableAdapter.Connection = connection;
                            this.documentInfoViewTableAdapter.Connection = connection;
                        }
                    }
                    else
                    {
                        this.dRHeaderEntityViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                        this.deliveryDetailViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                        this.documentInfoViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;

                    }

                    this.dRHeaderEntityViewTableAdapter.FillByDocumentId(this.inventoryDataset1.DRHeaderEntityView, DocumentId);
                    // this.stockIssuanceHeaderViewTableAdapter.FillByDocumentId(this.inventoryDataset1.StockIssuanceHeaderView, DocumentId);
                    this.deliveryDetailViewTableAdapter.FillByDocumentId(this.inventoryDataset1.DeliveryDetailView, DocumentId);
                    this.documentInfoViewTableAdapter.FillByDocumentId(this.inventoryDataset1.DocumentInfoView, Convert.ToInt32(DocumentId));

                    var docInfoRow = this.inventoryDataset1.DocumentInfoView.Rows[0];


                    foreach (DataRow row in this.inventoryDataset1.DeliveryDetailView.Rows)
                    {
                        row.BeginEdit();
                        string desc = row["exDescription"].ToString();
                        if (Convert.ToInt32(row["InventoryId"]) == 0)
                        {

                            var stock = Stock.GetByStockId(Convert.ToInt32(row["StockId"]), session: session);
                            row["Description"] = stock.Description;
                            row["PackageId"] = stock.PackageId;
                            row["UnitOfMeasure"] = stock.UnitOfMeasure;
                            desc = stock.Description;
                        }
                        desc = desc.Replace("¾", " 3/4");
                        desc = desc.Replace("¼", " 1/4");
                        row["Description"] = desc.Replace("½", " 1/2");

                        if (Convert.ToString(row["SerialNumbers"]) != string.Empty)
                        {
                            row["Description"] = row["Description"].ToString() + " SN: " + row["SerialNumbers"].ToString();

                            var itemTrack = ItemTracking.GetByStockIdAndSerialNumber(Convert.ToInt32(row["StockId"]), row["SerialNumbers"].ToString().Trim(), session: session);
                            if (itemTrack != null)
                            {

                                string insideComponentsDescription = "";
                                if (!string.IsNullOrEmpty(row["SerialNumbers"].ToString().Trim()))
                                {
                                    string[] serials = row["SerialNumbers"].ToString().Trim().Split(',');
                                    foreach (string sn in serials)
                                    {

                                        insideComponentsDescription += Enterprise.Controls.Globals.GetInsideComponents(Convert.ToInt32(row["StockId"]), sn, session: session);

                                        // insideCompoentsDescription += Enterprise.Controls.Globals.GetInsideComponents(Convert.ToInt32(row["StockId"]), sn, out arVoucherId, session: session);
                                    }

                                    if (!string.IsNullOrEmpty(insideComponentsDescription))
                                        row["Description"] += "\r\nComponents: \r\n" + insideComponentsDescription;

                                }
                            }
                        }

                        //if (!Convert.IsDBNull(row["ExpiryDate"]))
                        //{
                        //    DateTime xpiry = Convert.ToDateTime(row["ExpiryDate"]);
                        //    if (xpiry != DateTime.MinValue)
                        //        row["Description"] += " Expiry Date: " + xpiry.ToShortDateString();
                        //}

                        if (!Convert.IsDBNull(row["PONo"]))
                            if (Convert.ToString(row["PONo"]) != string.Empty)
                            {
                                row["Description"] += " (" + row["PONo"].ToString().Trim() + ")";
                            }
                        if (!Convert.IsDBNull(row["RRNo"]))
                            if (Convert.ToString(row["RRNo"]) != string.Empty)
                            {
                                row["Description"] += " (" + row["RRNo"].ToString().Trim() + ")";
                            }
                        if (!Convert.IsDBNull(row["PRNo"]))
                            if (Convert.ToString(row["PRNo"]) != string.Empty)
                            {
                                row["Description"] += " (" + row["PRNo"].ToString().Trim() + ")";
                            }
                        row.EndEdit();
                    }



                    //   Enterprise.UI.Inventory.xrptStockDelivery rpt = new Inventory.xrptStockDelivery();
                    Enterprise.UI.Reports.xrptDR rpt = new Reports.xrptDR();

                    McREAD.Utilities.CFunctions.RestoreReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
                    var rrNo = rpt.Report.FindControl("xrBarCodeDrNo", true);
                    if (rrNo != null)
                        rrNo.Text = docInfoRow["DocNo"].ToString().Contains(docInfoRow["OfficeCode"].ToString()) ? docInfoRow["DocNo"].ToString() : docInfoRow["OfficeCode"].ToString() + "-" + docInfoRow["DocNo"].ToString();



                    // var drHeader = Delivery.GetByDocumentId(DocumentId);
                    DocumentInfoView drDocLog = DocumentInfoView.GetByDocumentId(DocumentId, session: session);
                    var preparedByPersonnel = Personnel.GetByPersonnelId((int)drDocLog.CreatedBy, session: session);
                    // var receivedByPersonnel = Personnel.GetByPersonnelId((int)drHeader.StockReceivedBy);
                    XRLabel preparedByName = rpt.FindControl("xrLabelPreparedBy", true) as XRLabel;
                    if (preparedByName != null)
                        preparedByName.Text = preparedByPersonnel.FullNameWithMiddleInitial();
                    rpt.preparedBy = preparedByPersonnel;
                    //  rpt.receivedBy = receivedByPersonnel;

                    // XRLabel approvedBy1 = rpt.FindControl("xrLabelApprovedBy", true) as XRLabel;
                    //XRLabel receivedBy = rpt.FindControl("xrLabelReceivedBy", true) as XRLabel;


                    // if (IsPrintSignature || RRHeader.IsApproved)
                    // {
                    listOfPersonnelApproved = Enterprise.Types.GeneratedTypes.XPO.DocumentActionLog.GetPersonnelByActionTakenId(DocumentId, (int)Enterprise.Types.Enum.DocumentStatusActionTaken.Approved, session: session);
                    if (listOfPersonnelApproved != null)
                    {
                        XRPictureBox txtApprovedBy1 = rpt.FindControl("xrPictureApprovedBy1", true) as XRPictureBox;
                        XRPictureBox txtApprovedBy2 = rpt.FindControl("xrPictureApprovedBy2", true) as XRPictureBox;
                        int i = 0;
                        foreach (Enterprise.Types.GeneratedTypes.XPO.DocumentActionLog docActionLog in listOfPersonnelApproved)
                        {
                            Personnel approvedByPersonnel = Personnel.GetByPersonnelId(docActionLog.PersonnelId, session: session);

                            if (i == 0)
                            {
                                rpt.checkedBy = approvedByPersonnel;
                                // txtApproveBy1.Text = approvedByPersonnel.FullNameWithMiddleInitial();     
                                if (approvedByPersonnel != null)
                                    if (txtApprovedBy1 != null)
                                    {
                                        // approvedBy1.Text = approvedByPersonnel.FullNameWithMiddleInitial();
                                        //  txtApprovedBy1.Top = 0;
                                        // txtApprovedBy1.Left = txtApproveBy1.Left;
                                    }
                            }
                            //if (i == 1)
                            //{
                            //    rpt.approvedBy2 = approvedByPersonnel;
                            //    txtApproveBy2.Text = approvedByPersonnel.FullNameWithMiddleInitial();
                            //    if (txtApprovedBy2 != null)
                            //    {
                            //        // txtApprovedBy2.Top = 0;
                            //        //txtApprovedBy2.Left = txtApproveBy2.Left;
                            //    }
                            //}
                            i++;
                        }

                        // BlobFieldObject signature = rpt.ReportDefinition.ReportObjects["PictureSignature"] as BlobFieldObject;
                        //signature.ObjectFormat.
                        //   signature.ObjectFormat.EnableSuppress = signature.ObjectFormat.EnableSuppress = Enterprise.Controls.Globals.IsSuppressShowingOfVoucherSignature;
                    }

                    //}





                    rpt.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Letter;
                    //if (this.inventoryDataset1.StockReceiptDetailView.Count > 5)
                    //    rpt.PageSize = new Size(850, 1100);
                    //else
                    //    rpt.PageSize = new Size(850, 550);
                    rpt.DataSource = this.inventoryDataset1;

                    //ReportPrintTool printTool = new ReportPrintTool(rpt);
                    //if (IsPreview)
                    //    printTool.ShowPreviewDialog();
                    //else
                    //    printTool.Print();
                    //ReportDesignTool designTool = new ReportDesignTool(rpt);
                    //designTool.ShowDesignerDialog();
                    if (!IsDesign)
                    {
                        ReportPrintTool printTool = new ReportPrintTool(rpt);
                        printTool.PreviewForm.Tag = drDocLog.DocNo;
                        printTool.PreviewForm.FormClosed += new FormClosedEventHandler(PreviewForm_FormClosed);

                        if (IsPreview && !IsSendAsEmail)
                        {
                            // Override the Send Pdf command.
                            var commHandler = new Enterprise.Controls.Reports.MyCommandHandler();
                            commHandler.DocLog = drDocLog as DocumentInfoView;
                            commHandler.contactName = string.Empty;
                            printTool.PrintingSystem.AddCommandHandler(commHandler);

                            printTool.ShowPreviewDialog();
                        }
                        if (!IsPreview && !IsSendAsEmail)
                            printTool.Print();
                        if (IsSendAsEmail)
                        {
                            Enterprise.Controls.Utils.SendReport(rpt, drDocLog, contactName: string.Empty, Enterprise.Controls.Globals.DefaultBranch);
                        }
                    }
                    else
                    {
                        ReportDesignTool designTool = new ReportDesignTool(rpt);
                        designTool.ShowDesignerDialog();
                        McREAD.Utilities.CFunctions.SaveReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
                    }

                }
            );
                thread.SetApartmentState(ApartmentState.STA);
                thread.Name = $"PrintDeliveryReceipt-{DocumentId.ToString()}";
                Program.threads.Add(thread);
                thread.Start();

            }
        }

        public void PrintCommercialDeliveryReceipt(int DocumentId, bool IsPreview, bool IsDesign = false, ArrayList preApprovePersonnelIds = null, bool IsSendAsEmail = false, bool IsRemovePictureWaterMark = true, bool IsPrintPriceInfo = true)
        {
            if (!McREAD.Utilities.MoreFunctions.IsInDesignMode())
            {
                Thread thread = new Thread(() =>
                {

                    try
                    {


                        Session session = new Session();

                        this.dRHeaderEntityViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                        this.deliveryDetailViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                        this.documentInfoViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;


                        this.dRHeaderEntityViewTableAdapter.FillByDocumentId(this.inventoryDataset1.DRHeaderEntityView, DocumentId);
                        // this.stockIssuanceHeaderViewTableAdapter.FillByDocumentId(this.inventoryDataset1.StockIssuanceHeaderView, DocumentId);
                        this.deliveryDetailViewTableAdapter.FillByDocumentId(this.inventoryDataset1.DeliveryDetailView, DocumentId);
                        this.documentInfoViewTableAdapter.FillByDocumentId(this.inventoryDataset1.DocumentInfoView, Convert.ToInt32(DocumentId));
                        int lastPackageId = 0;
                        PackageAlias aliasUoM = null;

                        foreach (DataRow row in this.inventoryDataset1.DeliveryDetailView.Rows)
                        {
                            if (!Convert.IsDBNull(row["PackageId"]))
                                if (!Convert.ToInt32(row["PackageId"]).Equals(lastPackageId))
                                    aliasUoM = PackageAlias.GetByPackageIdAndHostBranchId(Convert.ToInt32(row["PackageId"]), Convert.ToInt32(row["HostBranchId"]), session: session);
                            row.BeginEdit();
                            string desc = row["Description"].ToString();

                            if (Convert.ToInt32(row["InventoryId"]) == 0)
                            {
                                var stock = Stock.GetByStockId(Convert.ToInt32(row["StockId"]), session: session);
                                row["Description"] = stock.Description;
                                row["PackageId"] = stock.PackageId;
                                row["UnitOfMeasure"] = stock.UnitOfMeasure;
                                desc = stock.Description;
                            }
                            desc = desc.Replace("¾", " 3/4");
                            desc = desc.Replace("¼", " 1/4");
                            row["Description"] = desc.Replace("½", " 1/2");
                            if (Convert.ToString(row["SerialNumbers"]) != string.Empty)
                                row["Description"] = row["Description"].ToString() + " SN: " + row["SerialNumbers"].ToString();

                            if (!Convert.IsDBNull(row["SerialNumbers"]))
                                if (!string.IsNullOrEmpty(row["SerialNumbers"].ToString().Trim()))
                                {
                                    var itemTrack = ItemTracking.GetByStockIdAndSerialNumber(Convert.ToInt32(row["StockId"]), row["SerialNumbers"].ToString().Trim(), session: session);
                                    if (itemTrack != null)
                                    {
                                        string insideCompoentsDescription = "";
                                        string[] serials = row["SerialNumbers"].ToString().Trim().Split(',');
                                        foreach (string sn in serials)
                                        {
                                            insideCompoentsDescription += Enterprise.Controls.Globals.GetInsideComponents(Convert.ToInt32(row["StockId"]), serialNumber: sn, session: session);
                                        }

                                        if (!string.IsNullOrEmpty(insideCompoentsDescription))
                                            row["Description"] += "\r\nComponents: \r\n" + insideCompoentsDescription;
                                    }
                                }

                            if (aliasUoM != null)
                            {
                                row["UnitOfMeasure"] = aliasUoM.UnitOfMeasure.Trim();
                            }
                            row.EndEdit();
                            if (!Convert.IsDBNull(row["PackageId"]))
                                lastPackageId = Convert.ToInt32(row["PackageId"]);
                        }

                        Enterprise.UI.Inventory.xrptCommercialStockDelivery rpt = new Inventory.xrptCommercialStockDelivery();
                        McREAD.Utilities.CFunctions.RestoreReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

                        XRLabel consigneeAddress = rpt.FindControl("xrLabelConsigneeAddress", true) as XRLabel;

                        if (consigneeAddress != null)
                        {
                            DataRow drHeaderRow = this.inventoryDataset1.DRHeaderEntityView[0] as DataRow;
                            consigneeAddress.Text = drHeaderRow["Address1"].ToString();
                        }

                        if (rpt.Watermarks.Count == 1)
                        {
                            rpt.SetPictureWatermark(imageName: "CommercialDR.jpg", isNew: false, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, NetworkFolder: Enterprise.Controls.Globals.NetworkFolder);
                            if (IsRemovePictureWaterMark)
                                rpt.Watermarks[0].ImageTransparency = 255;
                            else
                                rpt.Watermarks[0].ImageTransparency = 0;
                        }
                        else
                        {
                            rpt.SetPictureWatermark(imageName: "CommercialDR.jpg", isNew: true, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, NetworkFolder: Enterprise.Controls.Globals.NetworkFolder);
                            if (IsRemovePictureWaterMark)
                                rpt.Watermarks[0].ImageTransparency = 255;
                            else
                                rpt.Watermarks[0].ImageTransparency = 0;
                        }

                        var preparedByPersonnel = Personnel.GetByPersonnelId((int)(DocumentLog.GetByDocumentId(DocumentId).CreatedBy));
                        // var receivedByPersonnel = Personnel.GetByPersonnelId((int)drHeader.StockReceivedBy);
                        XRLabel preparedByName = rpt.FindControl("xrLabelPreparedBy", true) as XRLabel;
                        if (preparedByName != null)
                            preparedByName.Text = preparedByPersonnel.FullNameWithMiddleInitial();
                        rpt.preparedBy = preparedByPersonnel;

                        XRLabel SalesPerson = rpt.FindControl("xrLabelSalesPerson", true) as XRLabel;
                        if (SalesPerson != null)
                        {

                        }

                        Enterprise.Types.GeneratedTypes.XPO.Delivery dr = Enterprise.Types.GeneratedTypes.XPO.Delivery.GetByDocumentId(DocumentId);
                        if (dr != null)
                        {
                            if (dr.IssuanceTypeId == Convert.ToInt32(Enterprise.Controls.StockInventoryMovementMode.CashPurchase))
                            {
                                //unit price
                                XRLabel unitPrice = rpt.FindControl("xrTableCelUnitPrice", true) as XRLabel;
                                if (unitPrice != null)
                                {
                                    unitPrice.Visible = IsPrintPriceInfo;
                                }
                                //total price
                                XRLabel totalPrice = rpt.FindControl("xrTableCellTotalPrice", true) as XRLabel;
                                if (totalPrice != null)
                                {
                                    totalPrice.Visible = IsPrintPriceInfo; ;
                                }
                                XRLabel labelPrice = rpt.FindControl("xrLabelPrice", true) as XRLabel;
                                if (labelPrice != null)
                                {
                                    labelPrice.Visible = IsPrintPriceInfo;
                                }
                                XRLabel labelTotalPrice = rpt.FindControl("xrLabelTotalPrice", true) as XRLabel;
                                if (labelTotalPrice != null)
                                {
                                    labelTotalPrice.Visible = true;
                                }
                            }



                            if (dr.IssuanceTypeId == Convert.ToInt32(Enterprise.Controls.StockInventoryMovementMode.CreditPurchase))
                            {
                                XRTableCell labelDesc = rpt.FindControl("xrTableCellDescription", true) as XRTableCell;
                                XRTableCell tableCellQuatity = rpt.FindControl("xrTableCellQuantity", true) as XRTableCell;
                                XRTableCell tableCellUoM = rpt.FindControl("xrTableCellUoM", true) as XRTableCell;



                                //unit price
                                XRTableCell unitPrice = rpt.FindControl("xrTableCellUnitPrice", true) as XRTableCell;
                                if (unitPrice != null)
                                {
                                    unitPrice.Visible = IsPrintPriceInfo;
                                }
                                //total price
                                XRTableCell totalPrice = rpt.FindControl("xrTableCellTotalPrice", true) as XRTableCell;
                                if (totalPrice != null)
                                {
                                    totalPrice.Visible = IsPrintPriceInfo;
                                }
                                //Total Price Label
                                XRLabel labelPrice = rpt.FindControl("xrLabelPrice", true) as XRLabel;
                                if (labelPrice != null)
                                {
                                    labelPrice.Visible = IsPrintPriceInfo;
                                }
                                //Sum Total Price
                                XRLabel labelTotalPrice = rpt.FindControl("xrLabelTotalPrice", true) as XRLabel;
                                if (labelTotalPrice != null)
                                {
                                    labelTotalPrice.Visible = IsPrintPriceInfo;
                                }

                                if (labelDesc != null && !IsPrintPriceInfo)
                                {
                                    XRTable detailTable = rpt.FindControl("xrTable2", true) as XRTable;

                                    labelDesc.Width += unitPrice.Width + totalPrice.Width;
                                }
                            }

                            //Total Remarks Label
                            int remarksLength = 0;
                            XRLabel labelContentRemarks = rpt.FindControl("xrLabelContentRemarks", true) as XRLabel;
                            if (labelContentRemarks != null)
                            {
                                if (labelContentRemarks.Text != null)
                                    remarksLength = labelContentRemarks.Text.ToString().Trim().Length;

                                labelContentRemarks.Visible = remarksLength > 0 ? true : false;

                                XRLabel labelRemarks = rpt.FindControl("xrLabelRemarks", true) as XRLabel;
                                if (labelRemarks != null)
                                {
                                    labelRemarks.Visible = remarksLength > 0 ? true : false;
                                }
                            }
                        }



                        rpt.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Letter;
                        //if (this.inventoryDataset1.StockReceiptDetailView.Count > 5)
                        //    rpt.PageSize = new Size(850, 1100);
                        //else
                        //    rpt.PageSize = new Size(850, 550);
                        rpt.DataSource = this.inventoryDataset1;
                        if (!IsDesign)
                        {
                            ReportPrintTool printTool = new ReportPrintTool(rpt);
                            if (IsPreview)
                                printTool.ShowPreviewDialog();
                            else
                                printTool.Print();
                        }
                        else
                        {
                            ReportDesignTool designTool = new ReportDesignTool(rpt);
                            designTool.ShowDesignerDialog();
                            McREAD.Utilities.CFunctions.SaveReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
                        }
                        //ReportDesignTool designTool = new ReportDesignTool(rpt);
                        //designTool.ShowDesignerDialog();

                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                }
            );
                thread.SetApartmentState(ApartmentState.STA);
                thread.Name = $"PrintCDR-{DocumentId}";
                Program.threads.Add(thread);
                thread.Start();
            }
        }


        public void PrintSalesOrder(int DocumentId, bool IsPreview, bool IsDesign = false, ArrayList preApprovePersonnelIds = null, bool IsSendAsEmail = false, bool IsRemovePictureWaterMark = true)
        {
            if (!McREAD.Utilities.MoreFunctions.IsInDesignMode())
            {

                Thread thread = new Thread(() =>
                {
                    try
                    {

                        Session session = new Session();

                        this.salesOrderHeaderViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                        this.salesOrderDetailViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                        this.documentInfoViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;

                        this.salesOrderHeaderViewTableAdapter.FillByDocumentId(this.inventoryDataset1.SalesOrderHeaderView, DocumentId);
                        // this.stockIssuanceHeaderViewTableAdapter.FillByDocumentId(this.inventoryDataset1.StockIssuanceHeaderView, DocumentId);
                        this.salesOrderDetailViewTableAdapter.FillByDocumentId(this.inventoryDataset1.SalesOrderDetailView, DocumentId);
                        this.documentInfoViewTableAdapter.FillByDocumentId(this.inventoryDataset1.DocumentInfoView, Convert.ToInt32(DocumentId));
                        // if Sales doc Exist
                        if (this.inventoryDataset1.SalesOrderHeaderView.Rows.Count > 0)
                        {
                            string strRefDoc = "";
                            int lastPackageId = 0;
                            PackageAlias aliasUoM = null;
                            foreach (DataRow row in this.inventoryDataset1.SalesOrderDetailView.Rows)
                            {
                                if (!Convert.IsDBNull(row["PackageId"]))
                                    if (!Convert.ToInt32(row["PackageId"]).Equals(lastPackageId))
                                        aliasUoM = PackageAlias.GetByPackageIdAndHostBranchId(Convert.ToInt32(row["PackageId"]), Convert.ToInt32(row["HostBranchId"]), session: session);

                                row.BeginEdit();
                                string desc = row["Description"].ToString();
                                desc = desc.Replace("¾", " 3/4");
                                desc = desc.Replace("¼", " 1/4");
                                row["Description"] = desc.Replace("½", " 1/2");
                                if (Convert.ToString(row["SerialNumbers"]) != string.Empty)
                                    row["Description"] = row["Description"].ToString() + " SN: " + row["SerialNumbers"].ToString();

                                if (!string.IsNullOrEmpty(row["SerialNumbers"].ToString().Trim()))
                                {
                                    var itemTrack = ItemTracking.GetByStockIdAndSerialNumber(Convert.ToInt32(row["StockId"]), row["SerialNumbers"].ToString().Trim(), session: session);
                                    if (itemTrack != null)
                                    {
                                        string insideCompoentsDescription = "";
                                        string[] serials = row["SerialNumbers"].ToString().Trim().Split(',');
                                        foreach (string sn in serials)
                                        {
                                            insideCompoentsDescription += Enterprise.Controls.Globals.GetInsideComponents(Convert.ToInt32(row["StockId"]), serialNumber: sn, session: session);

                                            //insideCompoentsDescription += Enterprise.Controls.Globals.GetInsideComponents(Convert.ToInt32(row["StockId"]), sn, out arVoucherId);
                                        }

                                        if (!string.IsNullOrEmpty(insideCompoentsDescription))
                                            row["Description"] += "\r\nComponents: \r\n" + insideCompoentsDescription;
                                    }
                                }



                                if (aliasUoM != null)
                                {
                                    row["UnitOfMeasure"] = aliasUoM.UnitOfMeasure.Trim();
                                }
                                row.EndEdit();
                                if (!Convert.IsDBNull(row["PackageId"]))
                                    lastPackageId = Convert.ToInt32(row["PackageId"]);

                                if (!Convert.IsDBNull(row["DocNo"]))
                                {
                                    if (!strRefDoc.Contains(Convert.ToString(row["DocNo"])))
                                    {
                                        strRefDoc += (strRefDoc.Equals(string.Empty) ? string.Empty : "/") + Convert.ToString(row["DocNo"]);
                                    }
                                }
                            }


                            if (!Convert.IsDBNull(this.inventoryDataset1.SalesOrderHeaderView.Rows[0]["ReferenceDoc2"]))
                            {
                                this.inventoryDataset1.SalesOrderHeaderView.Rows[0]["ReferenceDoc2"] += "/" + strRefDoc;
                            }
                            else
                            {
                                this.inventoryDataset1.SalesOrderHeaderView.Rows[0]["ReferenceDoc2"] += strRefDoc;
                            }

                            Enterprise.UI.Inventory.xrptSalesOrder rpt = new xrptSalesOrder();
                            //McREAD.Reports.xrptChargeInvoice rpt = new xrptChargeInvoice();

                            McREAD.Utilities.CFunctions.RestoreReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

                            rpt.BindLoadedReport();

                            //if (rpt.Watermarks.Count == 1)
                            //    rpt.SetPictureWatermark(imageName: "ChargeInvoice.jpg", isNew: false, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, NetworkFolder: Enterprise.Controls.Globals.NetworkFolder);
                            //else
                            //    rpt.SetPictureWatermark(imageName: "ChargeInvoice.jpg", isNew: true, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, NetworkFolder: Enterprise.Controls.Globals.NetworkFolder);

                            //if (IsRemovePictureWaterMark && !IsDesign)
                            //    rpt.Watermarks[0].ImageTransparency = 255;
                            //else
                            //    rpt.Watermarks[0].ImageTransparency = 0;



                            Enterprise.Types.GeneratedTypes.XPO.SalesOrder salesOrderHeader = Enterprise.Types.GeneratedTypes.XPO.SalesOrder.GetByDocumentId(DocumentId);
                            DocumentInfoView docInfo = DocumentInfoView.GetByDocumentId(DocumentId);

                            Enterprise.Types.EntityInfo entityInfo = null;

                            XRLabel xrBuyerAddress = rpt.FindControl("xrLabelBuyerAddress", true) as XRLabel;
                            XRLabel xrBuyerTIN = rpt.FindControl("xrLabelBuyerTIN", true) as XRLabel;
                            XRLabel xrBusinessStyle = rpt.FindControl("xrLabelBusinessStyle", true) as XRLabel;

                            XRLabel xrTotalPriceTaxExcluded = rpt.FindControl("xrLabelTotalPriceTaxExcluded", true) as XRLabel;
                            XRLabel xrTotalPriceTaxIncluded = rpt.FindControl("xrLabelTotalPriceTaxIncluded", true) as XRLabel;
                            XRLabel xrVATBeforeDiscount = rpt.FindControl("xrLabelVATBeforeDiscount", true) as XRLabel;
                            XRLabel xrVATAfterDiscount = rpt.FindControl("xrLabelVATAfterDiscount", true) as XRLabel;
                            XRLabel xrTotalDiscount = rpt.FindControl("xrLabelTotalDiscount", true) as XRLabel;
                            XRLabel xrAmountDue = rpt.FindControl("xrLabelAmountDue", true) as XRLabel;
                            XRLabel xrNetSales = rpt.FindControl("xrLabelNetSales", true) as XRLabel;


                            decimal totalPriceTaxExcluded = 0;// Convert.ToDecimal(salesOrderHeader.NetOfVAT);
                            decimal totalPriceTaxIncluded = Convert.ToDecimal(salesOrderHeader.GrossAmount);
                            decimal totalSalesTax = 0;// Convert.ToDecimal(salesOrderHeader.TotalSalesTax);
                            decimal totalDiscount = Convert.ToDecimal(salesOrderHeader.TotalDiscount);
                            decimal totalAmountDue = totalPriceTaxExcluded - totalDiscount;
                            decimal addVAT = 0;
                            //  if (totalDiscount > 0)
                            addVAT = Math.Round(totalAmountDue * Enterprise.Controls.Globals.VAT_OutputRate, 2);

                            decimal netSales = totalAmountDue + addVAT;

                            // var receivedByPersonnel = Personnel.GetByPersonnelId((int)drHeader.StockReceivedBy);
                            XRLabel preparedByName = rpt.FindControl("xrLabelPreparedBy", true) as XRLabel;

                            if (salesOrderHeader != null)
                            {
                                entityInfo = Enterprise.Controls.Globals.GetEntityInfo(salesOrderHeader);

                                if (xrBuyerAddress != null)
                                {
                                    if (entityInfo.ContactInfo != null)
                                        xrBuyerAddress.Text = entityInfo.ContactInfo.Address1;
                                }
                                if (xrBusinessStyle != null)
                                    xrBusinessStyle.Text = entityInfo.BusinessStyle;
                                if (xrBuyerTIN != null)
                                    xrBuyerTIN.Text = entityInfo.TIN;

                                var preparedByPersonnel = Personnel.GetByPersonnelId(DocumentInfoView.GetByDocumentId(salesOrderHeader.DocumentId).CreatedBy);
                                if (preparedByName != null)
                                {
                                    if (preparedByPersonnel != null)
                                    {
                                        preparedByName.Text = preparedByPersonnel.FullNameWithMiddleInitial();
                                        rpt.preparedBy = preparedByPersonnel;
                                    }
                                }

                                if (salesOrderHeader.SalesType == Convert.ToInt32(Enterprise.Controls.StockInventoryMovementMode.CreditPurchase))
                                {
                                    //unit price
                                    XRLabel unitPrice = rpt.FindControl("xrLabelUnitPrice", true) as XRLabel;
                                    if (unitPrice != null)
                                    {
                                        unitPrice.Visible = false;
                                    }
                                    //total price
                                    XRLabel totalPrice = rpt.FindControl("xrLabelTotalPrice", true) as XRLabel;
                                    if (totalPrice != null)
                                    {
                                        totalPrice.Visible = false;
                                    }
                                }

                                XRLabel labelPaymentTerms = rpt.FindControl("xrLabelPaymentTerms", true) as XRLabel;
                                if (labelPaymentTerms != null)
                                {
                                    if (salesOrderHeader.PaymentTerms > 0)
                                        labelPaymentTerms.Text = $"{salesOrderHeader.PaymentTerms} Days";

                                }

                                XRLabel labelBuyerReference = rpt.FindControl("xrLabelReferenceDoc", true) as XRLabel;
                                if (labelBuyerReference != null)
                                {
                                    if (docInfo.ReferenceDoc2 != null)
                                        labelBuyerReference.Text = docInfo.ReferenceDoc2;

                                }
                                XRLabel labelDocReceiptDate = rpt.FindControl("xrLabelPO_Date", true) as XRLabel;
                                if (labelDocReceiptDate != null)
                                {
                                    if (salesOrderHeader.DocReceiptDate != null)
                                        if (salesOrderHeader.DocReceiptDate != DateTime.MinValue)
                                            labelDocReceiptDate.Text = salesOrderHeader.DocReceiptDate.ToShortDateString();
                                }

                            }
                            // rpt.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Letter;
                            //if (this.inventoryDataset1.StockReceiptDetailView.Count > 5)
                            //    rpt.PageSize = new Size(850, 1100);
                            //else
                            //    rpt.PageSize = new Size(850, 550);
                            rpt.DataSource = this.inventoryDataset1;
                            if (!IsDesign)
                            {
                                ReportPrintTool printTool = new ReportPrintTool(rpt);
                                if (IsPreview)
                                    printTool.ShowRibbonPreviewDialog();
                                else
                                    printTool.Print();
                            }
                            else
                            {
                                ReportDesignTool designTool = new ReportDesignTool(rpt);

                                designTool.ShowRibbonDesignerDialog();
                                if (MessageBox.Show("Do you want to save the layout?", "Save Layout", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                                    McREAD.Utilities.CFunctions.SaveReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
                            }
                            //ReportDesignTool designTool = new ReportDesignTool(rpt);
                            //designTool.ShowDesignerDialog();
                        }


                    }
                    catch (Exception ex)
                    {
                        throw ex;
                        // Enterprise.Controls.Globals.LogError(ex);
                        // MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            );
                thread.SetApartmentState(ApartmentState.STA);
                thread.Name = $"PrintChargeInvoice-{DocumentId}";
                Program.threads.Add(thread);
                thread.Start();
            }
        }


        public void PrintChargeInvoice(int DocumentId, bool IsPreview, bool IsDesign = false, ArrayList preApprovePersonnelIds = null, bool IsSendAsEmail = false, bool IsRemovePictureWaterMark = true)
        {
            if (!McREAD.Utilities.MoreFunctions.IsInDesignMode())
            {

                Thread thread = new Thread(() =>
                {
                    try
                    {

                        Session session = new Session();

                        this.salesHeaderViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                        this.salesViewByStockItemTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                        this.documentInfoViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;

                        this.salesHeaderViewTableAdapter.FillByDocumentId(this.inventoryDataset1.SalesHeaderView, DocumentId);
                        // this.stockIssuanceHeaderViewTableAdapter.FillByDocumentId(this.inventoryDataset1.StockIssuanceHeaderView, DocumentId);
                        this.salesViewByStockItemTableAdapter.FillByDocumentId(this.inventoryDataset1.SalesViewByStockItem, DocumentId);
                        this.documentInfoViewTableAdapter.FillByDocumentId(this.inventoryDataset1.DocumentInfoView, Convert.ToInt32(DocumentId));
                        // if Sales doc Exist
                        if (this.inventoryDataset1.SalesHeaderView.Rows.Count > 0)
                        {
                            string strRefDoc = "";
                            int lastPackageId = 0;
                            PackageAlias aliasUoM = null;
                            foreach (DataRow row in this.inventoryDataset1.SalesViewByStockItem.Rows)
                            {
                                if (!Convert.IsDBNull(row["PackageId"]))
                                    if (!Convert.ToInt32(row["PackageId"]).Equals(lastPackageId))
                                        aliasUoM = PackageAlias.GetByPackageIdAndHostBranchId(Convert.ToInt32(row["PackageId"]), Convert.ToInt32(row["HostBranchId"]), session: session);

                                row.BeginEdit();
                                string desc = row["Description"].ToString();
                                desc = desc.Replace("¾", " 3/4");
                                desc = desc.Replace("¼", " 1/4");
                                row["Description"] = desc.Replace("½", " 1/2");
                                if (Convert.ToString(row["SerialNumbers"]) != string.Empty)
                                    row["Description"] = row["Description"].ToString() + " SN: " + row["SerialNumbers"].ToString();

                                if (!string.IsNullOrEmpty(row["SerialNumbers"].ToString().Trim()))
                                {
                                    var itemTrack = ItemTracking.GetByStockIdAndSerialNumber(Convert.ToInt32(row["StockId"]), row["SerialNumbers"].ToString().Trim(), session: session);
                                    if (itemTrack != null)
                                    {
                                        string insideCompoentsDescription = "";
                                        string[] serials = row["SerialNumbers"].ToString().Trim().Split(',');
                                        foreach (string sn in serials)
                                        {
                                            insideCompoentsDescription += Enterprise.Controls.Globals.GetInsideComponents(Convert.ToInt32(row["StockId"]), serialNumber: sn, session: session);

                                            //insideCompoentsDescription += Enterprise.Controls.Globals.GetInsideComponents(Convert.ToInt32(row["StockId"]), sn, out arVoucherId);
                                        }

                                        if (!string.IsNullOrEmpty(insideCompoentsDescription))
                                            row["Description"] += "\r\nComponents: \r\n" + insideCompoentsDescription;
                                    }
                                }



                                if (aliasUoM != null)
                                {
                                    row["UnitOfMeasure"] = aliasUoM.UnitOfMeasure.Trim();
                                }
                                row.EndEdit();
                                if (!Convert.IsDBNull(row["PackageId"]))
                                    lastPackageId = Convert.ToInt32(row["PackageId"]);

                                if (!Convert.IsDBNull(row["BranchDocNo"]))
                                {
                                    if (!strRefDoc.Contains(Convert.ToString(row["BranchDocNo"])))
                                    {
                                        strRefDoc += (strRefDoc.Equals(string.Empty) ? string.Empty : "/") + Convert.ToString(row["BranchDocNo"]);
                                    }
                                }
                            }


                            if (!Convert.IsDBNull(this.inventoryDataset1.SalesHeaderView.Rows[0]["ReferenceDoc2"]))
                            {
                                this.inventoryDataset1.SalesHeaderView.Rows[0]["ReferenceDoc2"] += "/" + strRefDoc;
                            }
                            else
                            {
                                this.inventoryDataset1.SalesHeaderView.Rows[0]["ReferenceDoc2"] += strRefDoc;
                            }

                            Enterprise.UI.Inventory.xrptChargeInvoice rpt = new xrptChargeInvoice();
                            //McREAD.Reports.xrptChargeInvoice rpt = new xrptChargeInvoice();

                            McREAD.Utilities.CFunctions.RestoreReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

                            rpt.BindLoadedReport();

                            if (rpt.Watermarks.Count == 1)
                                rpt.SetPictureWatermark(imageName: "ChargeInvoice.jpg", isNew: false, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, NetworkFolder: Enterprise.Controls.Globals.NetworkFolder);
                            else
                                rpt.SetPictureWatermark(imageName: "ChargeInvoice.jpg", isNew: true, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, NetworkFolder: Enterprise.Controls.Globals.NetworkFolder);

                            if (IsRemovePictureWaterMark && !IsDesign)
                                rpt.Watermarks[0].ImageTransparency = 255;
                            else
                                rpt.Watermarks[0].ImageTransparency = 0;



                            Enterprise.Types.GeneratedTypes.XPO.SalesHeader salesHeader = Enterprise.Types.GeneratedTypes.XPO.SalesHeader.GetByDocumentId(DocumentId);
                            DocumentInfoView docInfo = DocumentInfoView.GetByDocumentId(DocumentId);

                            Enterprise.Types.EntityInfo entityInfo = null;

                            XRLabel xrBuyerAddress = rpt.FindControl("xrLabelBuyerAddress", true) as XRLabel;
                            XRLabel xrBuyerTIN = rpt.FindControl("xrLabelBuyerTIN", true) as XRLabel;
                            XRLabel xrBusinessStyle = rpt.FindControl("xrLabelBusinessStyle", true) as XRLabel;

                            XRLabel xrTotalPriceTaxExcluded = rpt.FindControl("xrLabelTotalPriceTaxExcluded", true) as XRLabel;
                            XRLabel xrTotalPriceTaxIncluded = rpt.FindControl("xrLabelTotalPriceTaxIncluded", true) as XRLabel;
                            XRLabel xrVATBeforeDiscount = rpt.FindControl("xrLabelVATBeforeDiscount", true) as XRLabel;
                            XRLabel xrVATAfterDiscount = rpt.FindControl("xrLabelVATAfterDiscount", true) as XRLabel;
                            XRLabel xrTotalDiscount = rpt.FindControl("xrLabelTotalDiscount", true) as XRLabel;
                            XRLabel xrAmountDue = rpt.FindControl("xrLabelAmountDue", true) as XRLabel;
                            XRLabel xrNetSales = rpt.FindControl("xrLabelNetSales", true) as XRLabel;


                            decimal totalPriceTaxExcluded = Convert.ToDecimal(salesHeader.NetOfVAT);
                            decimal totalPriceTaxIncluded = Convert.ToDecimal(salesHeader.GrossAmount);
                            decimal totalSalesTax = Convert.ToDecimal(salesHeader.TotalSalesTax);
                            decimal totalDiscount = Convert.ToDecimal(salesHeader.TotalDiscount);
                            decimal totalAmountDue = totalPriceTaxExcluded - totalDiscount;
                            decimal addVAT = 0;
                            //  if (totalDiscount > 0)
                            addVAT = Math.Round(totalAmountDue * Enterprise.Controls.Globals.VAT_OutputRate, 2);

                            decimal netSales = totalAmountDue + addVAT;

                            // var receivedByPersonnel = Personnel.GetByPersonnelId((int)drHeader.StockReceivedBy);
                            XRLabel preparedByName = rpt.FindControl("xrLabelPreparedBy", true) as XRLabel;

                            if (salesHeader != null)
                            {
                                entityInfo = Enterprise.Controls.Globals.GetEntityInfo(salesHeader);

                                if (xrBuyerAddress != null)
                                {
                                    xrBuyerAddress.Text = entityInfo.ContactInfo.Address1;
                                }
                                if (xrBusinessStyle != null)
                                    xrBusinessStyle.Text = entityInfo.BusinessStyle;
                                if (xrBuyerTIN != null)
                                    xrBuyerTIN.Text = entityInfo.TIN;

                                var preparedByPersonnel = Personnel.GetByPersonnelId(DocumentInfoView.GetByDocumentId(salesHeader.DocumentId).CreatedBy);
                                if (preparedByName != null)
                                {
                                    if (preparedByPersonnel != null)
                                    {
                                        preparedByName.Text = preparedByPersonnel.FullNameWithMiddleInitial();
                                        rpt.preparedBy = preparedByPersonnel;
                                    }
                                }

                                if (salesHeader.SalesType == Convert.ToInt32(Enterprise.Controls.StockInventoryMovementMode.CreditPurchase))
                                {
                                    //unit price
                                    XRLabel unitPrice = rpt.FindControl("xrLabelUnitPrice", true) as XRLabel;
                                    if (unitPrice != null)
                                    {
                                        unitPrice.Visible = false;
                                    }
                                    //total price
                                    XRLabel totalPrice = rpt.FindControl("xrLabelTotalPrice", true) as XRLabel;
                                    if (totalPrice != null)
                                    {
                                        totalPrice.Visible = false;
                                    }
                                }

                                XRLabel labelPaymentTerms = rpt.FindControl("xrLabelPaymentTerms", true) as XRLabel;
                                if (labelPaymentTerms != null)
                                {
                                    if (salesHeader.PaymentTerms > 0)
                                        labelPaymentTerms.Text = $"{salesHeader.PaymentTerms} Days";

                                }

                                XRLabel labelBuyerReference = rpt.FindControl("xrLabelReferenceDoc", true) as XRLabel;
                                if (labelBuyerReference != null)
                                {
                                    if (docInfo.ReferenceDoc2 != null)
                                        labelBuyerReference.Text = docInfo.ReferenceDoc2;

                                }
                                XRLabel labelDocReceiptDate = rpt.FindControl("xrLabelPO_Date", true) as XRLabel;
                                if (labelDocReceiptDate != null)
                                {
                                    if (salesHeader.DocReceiptDate != null)
                                        if (salesHeader.DocReceiptDate != DateTime.MinValue)
                                            labelDocReceiptDate.Text = salesHeader.DocReceiptDate.ToShortDateString();
                                }

                            }
                            // rpt.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Letter;
                            //if (this.inventoryDataset1.StockReceiptDetailView.Count > 5)
                            //    rpt.PageSize = new Size(850, 1100);
                            //else
                            //    rpt.PageSize = new Size(850, 550);
                            rpt.DataSource = this.inventoryDataset1;
                            if (!IsDesign)
                            {
                                ReportPrintTool printTool = new ReportPrintTool(rpt);
                                if (IsPreview)
                                    printTool.ShowPreviewDialog();
                                else
                                    printTool.Print();
                            }
                            else
                            {
                                ReportDesignTool designTool = new ReportDesignTool(rpt);

                                designTool.ShowRibbonDesignerDialog();
                                if (MessageBox.Show("Do you want to save the layout?", "Save Layout", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                                    McREAD.Utilities.CFunctions.SaveReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
                            }
                            //ReportDesignTool designTool = new ReportDesignTool(rpt);
                            //designTool.ShowDesignerDialog();
                        }


                    }
                    catch (Exception ex)
                    {
                        throw ex;
                        // Enterprise.Controls.Globals.LogError(ex);
                        // MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            );
                thread.SetApartmentState(ApartmentState.STA);
                thread.Name = $"PrintChargeInvoice-{DocumentId}";
                Program.threads.Add(thread);
                thread.Start();
            }
        }


        public void PrintChargeInvoice(BarManager barManager, int DocumentId, bool IsPreview, bool IsDesign = false, ArrayList preApprovePersonnelIds = null, bool IsSendAsEmail = false, bool IsRemovePictureWaterMark = true)
        {
            if (!McREAD.Utilities.MoreFunctions.IsInDesignMode())
            {
                Thread thread = new Thread(() =>
                {
                    Session session = new Session();

                    this.salesHeaderViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                    this.salesViewByStockItemTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                    this.documentInfoViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;

                    this.salesHeaderViewTableAdapter.FillByDocumentId(this.inventoryDataset1.SalesHeaderView, DocumentId);
                    // this.stockIssuanceHeaderViewTableAdapter.FillByDocumentId(this.inventoryDataset1.StockIssuanceHeaderView, DocumentId);
                    this.salesViewByStockItemTableAdapter.FillByDocumentId(this.inventoryDataset1.SalesViewByStockItem, DocumentId);
                    this.documentInfoViewTableAdapter.FillByDocumentId(this.inventoryDataset1.DocumentInfoView, Convert.ToInt32(DocumentId));
                    // if Sales doc Exist
                    if (this.inventoryDataset1.SalesHeaderView.Rows.Count > 0)
                    {
                        string strRefDoc = "";
                        int lastPackageId = 0;
                        PackageAlias aliasUoM = null;
                        foreach (DataRow row in this.inventoryDataset1.SalesViewByStockItem.Rows)
                        {
                            if (!Convert.IsDBNull(row["PackageId"]))
                                if (!Convert.ToInt32(row["PackageId"]).Equals(lastPackageId))
                                    aliasUoM = PackageAlias.GetByPackageIdAndHostBranchId(Convert.ToInt32(row["PackageId"]), Convert.ToInt32(row["HostBranchId"]), session: session);

                            row.BeginEdit();
                            string desc = row["Description"].ToString();
                            desc = desc.Replace("¾", " 3/4");
                            desc = desc.Replace("¼", " 1/4");
                            row["Description"] = desc.Replace("½", " 1/2");
                            if (Convert.ToString(row["SerialNumbers"]) != string.Empty)
                                row["Description"] = row["Description"].ToString() + " SN: " + row["SerialNumbers"].ToString();

                            if (!string.IsNullOrEmpty(row["SerialNumbers"].ToString().Trim()))
                            {
                                var itemTrack = ItemTracking.GetByStockIdAndSerialNumber(Convert.ToInt32(row["StockId"]), row["SerialNumbers"].ToString().Trim(), session: session);
                                if (itemTrack != null)
                                {
                                    string insideCompoentsDescription = "";
                                    string[] serials = row["SerialNumbers"].ToString().Trim().Split(',');
                                    foreach (string sn in serials)
                                    {
                                        insideCompoentsDescription += Enterprise.Controls.Globals.GetInsideComponents(Convert.ToInt32(row["StockId"]), serialNumber: sn, session: session);

                                        //insideCompoentsDescription += Enterprise.Controls.Globals.GetInsideComponents(Convert.ToInt32(row["StockId"]), sn, out arVoucherId);
                                    }

                                    if (!string.IsNullOrEmpty(insideCompoentsDescription))
                                        row["Description"] += "\r\nComponents: \r\n" + insideCompoentsDescription;
                                }
                            }



                            if (aliasUoM != null)
                            {
                                row["UnitOfMeasure"] = aliasUoM.UnitOfMeasure.Trim();
                            }
                            row.EndEdit();
                            if (!Convert.IsDBNull(row["PackageId"]))
                                lastPackageId = Convert.ToInt32(row["PackageId"]);

                            if (!Convert.IsDBNull(row["BranchDocNo"]))
                            {
                                if (!strRefDoc.Contains(Convert.ToString(row["BranchDocNo"])))
                                {
                                    strRefDoc += (strRefDoc.Equals(string.Empty) ? string.Empty : "/") + Convert.ToString(row["BranchDocNo"]);
                                }
                            }
                        }


                        if (!Convert.IsDBNull(this.inventoryDataset1.SalesHeaderView.Rows[0]["ReferenceDoc2"]))
                        {
                            this.inventoryDataset1.SalesHeaderView.Rows[0]["ReferenceDoc2"] += "/" + strRefDoc;
                        }
                        else
                        {
                            this.inventoryDataset1.SalesHeaderView.Rows[0]["ReferenceDoc2"] += strRefDoc;
                        }

                        Enterprise.UI.Inventory.xrptChargeInvoice rpt = new xrptChargeInvoice();
                        // McREAD.Utilities.CFunctions.RestoreReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
                        McREAD.Utilities.CFunctions.RestoreReportLayout(barManager, this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

                        rpt.BindLoadedReport();

                        if (rpt.Watermarks.Count == 1)
                            rpt.SetPictureWatermark(imageName: "ChargeInvoice.jpg", isNew: false, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, NetworkFolder: Enterprise.Controls.Globals.NetworkFolder);
                        else
                            rpt.SetPictureWatermark(imageName: "ChargeInvoice.jpg", isNew: true, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, NetworkFolder: Enterprise.Controls.Globals.NetworkFolder);

                        if (IsRemovePictureWaterMark && !IsDesign)
                            rpt.Watermarks[0].ImageTransparency = 255;
                        else
                            rpt.Watermarks[0].ImageTransparency = 0;



                        Enterprise.Types.GeneratedTypes.XPO.SalesHeader salesHeader = Enterprise.Types.GeneratedTypes.XPO.SalesHeader.GetByDocumentId(DocumentId);
                        DocumentInfoView docInfo = DocumentInfoView.GetByDocumentId(DocumentId);

                        Enterprise.Types.EntityInfo entityInfo = null;

                        XRLabel xrBuyerAddress = rpt.FindControl("xrLabelBuyerAddress", true) as XRLabel;
                        XRLabel xrBuyerTIN = rpt.FindControl("xrLabelBuyerTIN", true) as XRLabel;
                        XRLabel xrBusinessStyle = rpt.FindControl("xrLabelBusinessStyle", true) as XRLabel;

                        XRLabel xrTotalPriceTaxExcluded = rpt.FindControl("xrLabelTotalPriceTaxExcluded", true) as XRLabel;
                        XRLabel xrTotalPriceTaxIncluded = rpt.FindControl("xrLabelTotalPriceTaxIncluded", true) as XRLabel;
                        XRLabel xrVATBeforeDiscount = rpt.FindControl("xrLabelVATBeforeDiscount", true) as XRLabel;
                        XRLabel xrVATAfterDiscount = rpt.FindControl("xrLabelVATAfterDiscount", true) as XRLabel;
                        XRLabel xrTotalDiscount = rpt.FindControl("xrLabelTotalDiscount", true) as XRLabel;
                        XRLabel xrAmountDue = rpt.FindControl("xrLabelAmountDue", true) as XRLabel;
                        XRLabel xrNetSales = rpt.FindControl("xrLabelNetSales", true) as XRLabel;


                        decimal totalPriceTaxExcluded = Convert.ToDecimal(salesHeader.NetOfVAT);
                        decimal totalPriceTaxIncluded = Convert.ToDecimal(salesHeader.GrossAmount);
                        decimal totalSalesTax = Convert.ToDecimal(salesHeader.TotalSalesTax);
                        decimal totalDiscount = Convert.ToDecimal(salesHeader.TotalDiscount);
                        decimal totalAmountDue = totalPriceTaxExcluded - totalDiscount;
                        decimal addVAT = 0;
                        //  if (totalDiscount > 0)
                        addVAT = Math.Round(totalAmountDue * Enterprise.Controls.Globals.VAT_OutputRate, 2);

                        decimal netSales = totalAmountDue + addVAT;

                        // var receivedByPersonnel = Personnel.GetByPersonnelId((int)drHeader.StockReceivedBy);
                        XRLabel preparedByName = rpt.FindControl("xrLabelPreparedBy", true) as XRLabel;

                        if (salesHeader != null)
                        {
                            entityInfo = Enterprise.Controls.Globals.GetEntityInfo(salesHeader);

                            if (xrBuyerAddress != null)
                            {
                                xrBuyerAddress.Text = entityInfo.ContactInfo.Address1;
                            }
                            if (xrBusinessStyle != null)
                                xrBusinessStyle.Text = entityInfo.BusinessStyle;
                            if (xrBuyerTIN != null)
                                xrBuyerTIN.Text = entityInfo.TIN;

                            var preparedByPersonnel = Personnel.GetByPersonnelId(DocumentInfoView.GetByDocumentId(salesHeader.DocumentId).CreatedBy);
                            if (preparedByName != null)
                            {
                                if (preparedByPersonnel != null)
                                {
                                    preparedByName.Text = preparedByPersonnel.FullNameWithMiddleInitial();
                                    rpt.preparedBy = preparedByPersonnel;
                                }
                            }

                            if (salesHeader.SalesType == Convert.ToInt32(Enterprise.Controls.StockInventoryMovementMode.CreditPurchase))
                            {
                                //unit price
                                XRLabel unitPrice = rpt.FindControl("xrLabelUnitPrice", true) as XRLabel;
                                if (unitPrice != null)
                                {
                                    unitPrice.Visible = false;
                                }
                                //total price
                                XRLabel totalPrice = rpt.FindControl("xrLabelTotalPrice", true) as XRLabel;
                                if (totalPrice != null)
                                {
                                    totalPrice.Visible = false;
                                }
                            }

                            XRLabel labelPaymentTerms = rpt.FindControl("xrLabelPaymentTerms", true) as XRLabel;
                            if (labelPaymentTerms != null)
                            {
                                if (salesHeader.PaymentTerms > 0)
                                    labelPaymentTerms.Text = $"{salesHeader.PaymentTerms} Days";

                            }

                            XRLabel labelBuyerReference = rpt.FindControl("xrLabelReferenceDoc", true) as XRLabel;
                            if (labelBuyerReference != null)
                            {
                                if (docInfo.ReferenceDoc2 != null)
                                    labelBuyerReference.Text = docInfo.ReferenceDoc2;

                            }
                            XRLabel labelDocReceiptDate = rpt.FindControl("xrLabelPO_Date", true) as XRLabel;
                            if (labelDocReceiptDate != null)
                            {
                                if (salesHeader.DocReceiptDate != null)
                                    if (salesHeader.DocReceiptDate != DateTime.MinValue)
                                        labelDocReceiptDate.Text = salesHeader.DocReceiptDate.ToShortDateString();
                            }

                        }
                        // rpt.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Letter;
                        //if (this.inventoryDataset1.StockReceiptDetailView.Count > 5)
                        //    rpt.PageSize = new Size(850, 1100);
                        //else
                        //    rpt.PageSize = new Size(850, 550);
                        rpt.DataSource = this.inventoryDataset1;
                        if (!IsDesign)
                        {
                            ReportPrintTool printTool = new ReportPrintTool(rpt);
                            if (IsPreview)
                                printTool.ShowPreviewDialog();
                            else
                                printTool.Print();
                        }
                        else
                        {
                            ReportDesignTool designTool = new ReportDesignTool(rpt);
                            designTool.ShowDesignerDialog();
                            McREAD.Utilities.CFunctions.SaveReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
                        }
                        //ReportDesignTool designTool = new ReportDesignTool(rpt);
                        //designTool.ShowDesignerDialog();
                    }
                }
            );
                thread.SetApartmentState(ApartmentState.STA);
                thread.Name = $"PrintChargeInvoice-{DocumentId}";
                Program.threads.Add(thread);
                thread.Start();
            }
        }


        public void PrintCashSalesInvoice(int DocumentId, bool IsPreview, bool IsDesign = false, ArrayList preApprovePersonnelIds = null, bool IsSendAsEmail = false, bool IsRemovePictureWaterMark = false)
        {
            if (!McREAD.Utilities.MoreFunctions.IsInDesignMode())
            {

                Thread thread = new Thread(() =>
                {

                    this.salesHeaderViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                    this.salesViewByStockItemTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                    this.documentInfoViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;


                    this.salesHeaderViewTableAdapter.FillByDocumentId(this.inventoryDataset1.SalesHeaderView, DocumentId);
                    // this.stockIssuanceHeaderViewTableAdapter.FillByDocumentId(this.inventoryDataset1.StockIssuanceHeaderView, DocumentId);
                    this.salesViewByStockItemTableAdapter.FillByDocumentId(this.inventoryDataset1.SalesViewByStockItem, DocumentId);
                    this.documentInfoViewTableAdapter.FillByDocumentId(this.inventoryDataset1.DocumentInfoView, Convert.ToInt32(DocumentId));
                    foreach (DataRow row in this.inventoryDataset1.SalesViewByStockItem.Rows)
                    {
                        row.BeginEdit();
                        string desc = row["Description"].ToString();
                        desc = desc.Replace("¾", " 3/4");
                        desc = desc.Replace("¼", " 1/4");
                        row["Description"] = desc.Replace("½", " 1/2");
                        if (Convert.ToString(row["SerialNumbers"]) != string.Empty)
                            row["Description"] = row["Description"].ToString() + " SN: " + row["SerialNumbers"].ToString();

                        row.EndEdit();
                    }
                    Enterprise.UI.Inventory.xrptCashSalesInvoice rpt = new xrptCashSalesInvoice();
                    McREAD.Utilities.CFunctions.RestoreReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

                    if (IsRemovePictureWaterMark)
                        rpt.Watermark.ImageTransparency = 255;
                    else
                        rpt.Watermark.ImageTransparency = 0;

                    Enterprise.Types.GeneratedTypes.XPO.SalesHeader salesHeader = Enterprise.Types.GeneratedTypes.XPO.SalesHeader.GetByDocumentId(DocumentId);
                    SalesHeaderView salesHeaderView = null; //SalesHeaderView.GetBySalesHeaderId(Convert.ToInt32(salesHeader.SalesHeaderId));
                                                            //  if (salesHeader!=null)
                                                            //   salesHeaderView = SalesHeaderView.GetBySalesHeaderId(Convert.ToInt32(salesHeader.SalesHeaderId));
                    Enterprise.Types.EntityInfo entityInfo = null;

                    XRLabel xrBuyerAddress = rpt.FindControl("xrLabelBuyerAddress", true) as XRLabel;
                    XRLabel xrBuyerTIN = rpt.FindControl("xrLabelBuyerTIN", true) as XRLabel;
                    XRLabel xrBusinessStyle = rpt.FindControl("xrLabelBusinessStyle", true) as XRLabel;

                    XRLabel xrTotalPriceTaxExcluded = rpt.FindControl("xrLabelTotalPriceTaxExcluded", true) as XRLabel;
                    XRLabel xrTotalPriceTaxIncluded = rpt.FindControl("xrLabelTotalPriceTaxIncluded", true) as XRLabel;
                    XRLabel xrVATBeforeDiscount = rpt.FindControl("xrLabelVATBeforeDiscount", true) as XRLabel;
                    XRLabel xrVATAfterDiscount = rpt.FindControl("xrLabelVATAfterDiscount", true) as XRLabel;
                    XRLabel xrTotalDiscount = rpt.FindControl("xrLabelTotalDiscount", true) as XRLabel;
                    XRLabel xrAmountDue = rpt.FindControl("xrLabelAmountDue", true) as XRLabel;
                    XRLabel xrNetSales = rpt.FindControl("xrLabelNetSales", true) as XRLabel;


                    decimal totalPriceTaxExcluded = Convert.ToDecimal(salesHeader.NetOfVAT);
                    decimal totalPriceTaxIncluded = Convert.ToDecimal(salesHeader.GrossAmount);
                    decimal totalSalesTax = Convert.ToDecimal(salesHeader.TotalSalesTax);
                    decimal totalDiscount = Convert.ToDecimal(salesHeader.TotalDiscount);
                    decimal totalAmountDue = totalPriceTaxExcluded - totalDiscount;
                    decimal addVAT = 0;
                    //  if (totalDiscount > 0)
                    addVAT = Math.Round(totalAmountDue * Enterprise.Controls.Globals.VAT_OutputRate, 2);


                    decimal netSales = totalAmountDue + addVAT;

                    XRLabel xrCashAmount = rpt.FindControl("xrLabelCashAmount", true) as XRLabel;
                    if (xrCashAmount != null)
                    {
                        if (salesHeaderView != null)
                        {
                            if (salesHeaderView.CheckAmount > 0)
                                xrCashAmount.Visible = false;
                        }
                    }

                    XRLabel preparedByName = rpt.FindControl("xrLabelPreparedBy", true) as XRLabel;


                    if (salesHeader != null)
                    {
                        entityInfo = Enterprise.Controls.Globals.GetEntityInfo(salesHeader);

                        if (xrBuyerAddress != null)
                        {
                            xrBuyerAddress.Text = entityInfo.ContactInfo.Address1;
                        }
                        if (xrBusinessStyle != null)
                            xrBusinessStyle.Text = entityInfo.BusinessStyle;
                        if (xrBuyerTIN != null)
                            xrBuyerTIN.Text = entityInfo.TIN;

                        var preparedByPersonnel = Personnel.GetByPersonnelId(salesHeader.SaleTransactedBy);
                        if (preparedByName != null)
                        {
                            if (preparedByPersonnel != null)
                            {
                                preparedByName.Text = preparedByPersonnel.FullNameWithMiddleInitial();
                                rpt.preparedBy = preparedByPersonnel;
                            }
                        }
                        if (salesHeader.SalesType == Convert.ToInt32(Enterprise.Controls.StockInventoryMovementMode.CreditPurchase))
                        {
                            //unit price
                            XRLabel unitPrice = rpt.FindControl("xrLabelUnitPrice", true) as XRLabel;
                            if (unitPrice != null)
                            {
                                unitPrice.Visible = false;
                            }
                            //total price
                            XRLabel totalPrice = rpt.FindControl("xrLabelTotalPrice", true) as XRLabel;
                            if (totalPrice != null)
                            {
                                totalPrice.Visible = false;
                            }
                        }
                    }
                    XRTableCell StockDescription = rpt.FindControl("xrTableCellStockDescription", true) as XRTableCell;
                    if (StockDescription != null)
                    {
                        //  StockDescription.WordWrap = false;
                    }

                    if (!IsPreview)
                    {
                        //if (IsRemovePictureWaterMark)
                        //rpt.Watermark.C = null;
                        rpt.DrawWatermark = false;
                    }

                    //rpt.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Letter;
                    //if (this.inventoryDataset1.StockReceiptDetailView.Count > 5)
                    //    rpt.PageSize = new Size(850, 1100);
                    //else
                    //    rpt.PageSize = new Size(850, 550);
                    rpt.DataSource = this.inventoryDataset1;
                    if (!IsDesign)
                    {
                        ReportPrintTool printTool = new ReportPrintTool(rpt);
                        if (IsPreview)
                            printTool.ShowPreviewDialog();
                        else
                            printTool.Print();
                    }
                    else
                    {
                        ReportDesignTool designTool = new ReportDesignTool(rpt);
                        designTool.ShowDesignerDialog();
                        McREAD.Utilities.CFunctions.SaveReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
                    }
                    //ReportDesignTool designTool = new ReportDesignTool(rpt);
                    //designTool.ShowDesignerDialog();
                }
            );
                thread.SetApartmentState(ApartmentState.STA);
                thread.Name = $"PrintCSI-{DocumentId}";
                Program.threads.Add(thread);
                thread.Start();
            }
        }


        public void PreviewStockReceipt(int DocumentId)
        {
            if (!McREAD.Utilities.MoreFunctions.IsInDesignMode())
            {
                Thread thread = new Thread(() =>
                {
                    // var stockReceipt = StockReceipt.GetByDocumentId(DocumentId);
                    DocumentInfoView rrDocLog = DocumentInfoView.GetByDocumentId(DocumentId);

                    this.documentInfoViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                    this.stockReceiptHeaderViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                    this.stockReceiptDetailViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;


                    this.documentInfoViewTableAdapter.FillByDocumentId(this.inventoryDataset1.DocumentInfoView, Convert.ToInt32(DocumentId));

                    DocumentInfoView docInfoRow = DocumentInfoView.GetByDocumentId(DocumentId);
                    this.inventoryDataset1.StockReceiptDetailView.Clear();
                    this.stockReceiptHeaderViewTableAdapter.FillByDocumentId(this.inventoryDataset1.StockReceiptHeaderView, DocumentId);

                    DataRow rrHeader = null;
                    if (this.inventoryDataset1.StockReceiptHeaderView.Rows.Count == 1)
                        rrHeader = this.inventoryDataset1.StockReceiptHeaderView.Rows[0] as DataRow;

                    // this.stockIssuanceHeaderViewTableAdapter.FillByDocumentId(this.inventoryDataset1.StockIssuanceHeaderView, DocumentId);
                    this.stockReceiptDetailViewTableAdapter.FillByDocumentId(this.inventoryDataset1.StockReceiptDetailView, DocumentId);

                    foreach (DataRow row in this.inventoryDataset1.StockReceiptDetailView.Rows)
                    {
                        decimal uCost = 0;
                        decimal uCostTotal = 0;
                        Package itemType = null;
                        if (!Convert.IsDBNull(row["PackageId"]))
                        {
                            itemType = Package.GetByPackageId(Convert.ToInt32(row["PackageId"]));
                            if (itemType != null)
                                if (itemType.NumberOfContents > 1)
                                {
                                    row["UnitOfMeasure"] = itemType.StockPackageType;
                                    row["Description"] = row["ExDescription"];
                                }
                        }

                        if (!Convert.IsDBNull(row["UnitCostTaxIncluded"]))
                            uCost = Convert.ToDecimal(row["UnitCostTaxIncluded"]);
                        if (!Convert.IsDBNull(row["TotalCostTaxIncluded"]))
                            uCostTotal = Convert.ToDecimal(row["TotalCostTaxIncluded"]);
                        row.BeginEdit();
                        string desc = row["Description"].ToString();
                        desc = desc.Replace("¾", " 3/4");
                        desc = desc.Replace("¼", " 1/4");
                        row["Description"] = desc.Replace("½", " 1/2");

                        if (Convert.ToString(row["SerialNumbers"]) != string.Empty)
                            row["Description"] = row["Description"].ToString() + " SN: " + row["SerialNumbers"].ToString();

                        if (!Convert.IsDBNull(row["ExpiryDate"]))
                        {
                            DateTime xpiry = Convert.ToDateTime(row["ExpiryDate"]);
                            if (xpiry != DateTime.MinValue)
                                row["Description"] += " Expiry Date: " + xpiry.ToShortDateString();
                        }

                        if (Convert.ToString(row["PONo"]) != string.Empty)
                        {
                            row["Description"] += " (" + row["PONo"].ToString().Trim() + ")";
                        }

                        if (Convert.ToString(row["PRNo"]) != string.Empty)
                        {
                            row["Description"] += " (" + row["PRNo"].ToString().Trim() + ")";
                        }
                        else
                        {
                            if (!Convert.IsDBNull(row["PurchaseRequestDetailId"]))
                            {
                                var prItem = PurchaseRequestDetail.GetByPurchaseRequestDetailId(Convert.ToInt32(row["PurchaseRequestDetailId"]));
                                var prHeader = PurchaseRequest.GetByPurchaseRequestId(prItem.PurchaseRequestId);
                                row["Description"] += $" ({DocumentInfoView.GetByDocumentId(prHeader.DocumentId).DocNo.Trim()})";
                            }
                        }
                        row.EndEdit();
                    }

                    Enterprise.UI.Inventory.xrptStockReceipt rpt = new xrptStockReceipt();// XtraReportStockReceipt();

                    bool IsExistCustommizedRpt = McREAD.Utilities.CFunctions.RestoreReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

                    StockReceipt stockReceipt = StockReceipt.GetByDocumentId(DocumentId);
                    XRLabel rrSource = rpt.FindControl("xrLabelSource", true) as XRLabel;
                    XRLabel rrSourceAddress = rpt.FindControl("xrLabelSourceAddress", true) as XRLabel;

                    if (stockReceipt.IsCancelled)
                        rpt.AddTextWaterMark("CANCELLED");


                    if (stockReceipt.BranchId != null)
                        if (stockReceipt.BranchId > 0)
                            if (rrSource != null)
                            {
                                BranchView branchView = BranchView.GetByBranchId((int)stockReceipt.BranchId);
                                if (branchView != null)
                                {
                                    rrSource.Text = branchView.BranchCode;
                                    rrSourceAddress.Text = branchView.BranchAddress;
                                }
                            }
                    if (stockReceipt.ProviderId != null)
                        if (stockReceipt.ProviderId > 0)
                        {
                            if (rrSource != null)
                            {
                                ProviderView ProviderView = ProviderView.GetByProviderId((int)stockReceipt.ProviderId);
                                if (ProviderView != null)
                                {
                                    rrSource.Text = ProviderView.ProviderName;
                                    rrSourceAddress.Text = ProviderView.Address1;
                                }
                            }

                        }
                    var rrNo = rpt.Report.FindControl("xrBarCodeRRNo", true);
                    if (rrNo != null)
                        rrNo.Text = rrDocLog.DocNo;

                    XRLabel rrRcvBy = rpt.FindControl("xrLabelReceivedBy", true) as XRLabel;


                    XRLabel PORef = rpt.FindControl("xrLabel_POreference", true) as XRLabel;

                    JV_Liquidation jvLiquidation = null;

                    if (PORef != null)
                    {
                        string poRef = string.Empty;

                        if (stockReceipt != null)
                        {
                            if (stockReceipt.PurchaseOrderId != null)
                            {
                                var po = PurchaseOrder.GetByPurchaseOrderId(Convert.ToInt32(stockReceipt.PurchaseOrderId));
                                var poDoc = DocumentInfoView.GetByDocumentId(Convert.ToInt32(po.DocumentId), new Session());
                                if (poDoc != null)
                                {
                                    poRef = poDoc.DocNo;
                                    PORef.Text = poRef;
                                    jvLiquidation = JV_Liquidation.GetByReferenceDocumentIdAndServiceDocumentId(poDoc.DocumentId, rrDocLog.DocumentId);
                                }
                            }
                            else
                            {
                                /// var rrDocLog = DocumentInfoView.GetByDocumentId(Convert.ToInt32(DocumentId), new Session());
                                if ((rrDocLog.ReferenceDoc2 != null))
                                    if (Convert.ToString(rrDocLog.ReferenceDoc2) != string.Empty)
                                    {
                                        poRef = rrDocLog.ReferenceDoc2.Trim();
                                        PORef.Text = poRef;
                                    }
                            }

                        }

                    }




                    if (rrHeader != null)
                    {


                        XRLabel JVref = rpt.FindControl("xrLabel_JVreference", true) as XRLabel;
                        XRLabel APref = rpt.FindControl("xrLabel_APreference", true) as XRLabel;
                        if (APref != null)
                        {
                            APref.Text = "A/P Reference: <u>";
                            if (stockReceipt.AP_VoucherIds != null)
                            {

                                int[] documentIds = Array.ConvertAll(stockReceipt.AP_VoucherIds.Split(','), int.Parse);
                                for (int i = 0; i < documentIds.Length; i++)
                                {
                                    var vHeader = VoucherHeader.GetByVoucherId(documentIds[i]);
                                    APref.Text += (i == 0 ? "" : ", ") + DocumentInfoView.GetByDocumentId(vHeader.DocumentId).DocNo;
                                }

                            }
                            else
                            {
                                if (stockReceipt.AP_VoucherId != null)
                                {
                                    var apVoucher = VoucherHeader.GetByVoucherId(Convert.ToInt32(stockReceipt.AP_VoucherId));
                                    if (apVoucher != null)
                                    {
                                        var apInfo = DocumentInfoView.GetByDocumentId(apVoucher.DocumentId);
                                        if (apInfo != null)
                                            APref.Text += apInfo.DocNo;
                                    }
                                }
                                else
                                    //if (!Convert.IsDBNull(rrHeader["APDocNo"]))
                                    //    APref.Text = "A/P Reference: <u>" + Convert.ToString(rrHeader["APDocNo"]) + "</u>";
                                    //else
                                    APref.Text = "A/P Reference: <u>None</u>";
                            }


                        }


                        if (JVref != null)
                        {
                            XPCollection jvLiquidations = JV_Liquidation.GetByReferenceServiceDocumentId(rrDocLog.DocumentId);
                            if (jvLiquidations.Count > 0)
                            {
                                JVref.Text = "Liquidation : <u>";
                                for (int i = 0; i < jvLiquidations.Count; i++)
                                {
                                    JV_Liquidation jv = jvLiquidations[i] as JV_Liquidation;
                                    var motherVoucher = VoucherHeaderView.GetByVoucherId((int)jv.Mother_VoucherId);
                                    var jvVoucher = VoucherHeaderView.GetByVoucherId((int)jv.Liquidation_VoucherId);
                                    JVref.Text += (i == 0 ? "" : ", ") + DocumentInfoView.GetByDocumentId(jvVoucher.DocumentId).DocNo;
                                    JVref.Text += $" > Pp {DocumentInfoView.GetByDocumentId(motherVoucher.DocumentId).DocNo}";
                                }
                            }
                            else
                                JVref.Text = "Liquidation JV: <u>None</u>";


                        }
                        XRLabel FreightForwarder = rpt.FindControl("xrLabel_FreightForwarder", true) as XRLabel;
                        if (FreightForwarder != null)
                        {
                            if (!Convert.IsDBNull(rrHeader["Freight_VoucherId"]))
                            {
                                this.voucherHeaderViewTableAdapter.FillByVoucherId(this.accountingDataset1.VoucherHeaderView, Convert.ToInt32(rrHeader["Freight_VoucherId"]));

                                DataRow voucherHeaderView = this.accountingDataset1.VoucherHeaderView.Rows[0] as DataRow;
                                FreightForwarder.Text = "Freight Forwarder: <u>" + Convert.ToString(voucherHeaderView["Name"]) + "</u>";

                                DocumentInfoView frDocLog = DocumentInfoView.GetByDocumentId(Convert.ToInt32(rrHeader["FreightDocId"]));
                            }
                            else
                                FreightForwarder.Text = "Freight Forwarder: <u>none specified</u>";
                        }
                        XRLabel FreightDocReference = rpt.FindControl("xrLabel_FreightDocReference", true) as XRLabel;
                        if (FreightDocReference != null)
                        {
                            FreightDocReference.Text = "";
                            if (!Convert.IsDBNull(rrHeader["FreightDocNo"]))
                                FreightDocReference.Text = "Freight A/P: <u>" + Convert.ToString(rrHeader["FreightDocNo"]) + "</u>" +
                                    "";
                            if (!Convert.IsDBNull(rrHeader["FreightDocRef"]))
                            {
                                var freightRef = Convert.ToString(rrHeader["FreightDocRef"]);
                                if (freightRef.Contains(rrDocLog.DocNo))
                                    freightRef = freightRef.Replace(rrDocLog.DocNo, string.Empty);
                                FreightDocReference.Text += " Doc Ref: <u>" + freightRef + "</u>";
                            }
                        }
                    }
                    // var drHeader = Delivery.GetByDocumentId(DocumentId);
                    // var drDocLog = DocumentLog.GetByDocumentId(DocumentId);

                    var preparedByPersonnel = Personnel.GetByPersonnelId((int)rrDocLog.CreatedBy);

                    // var receivedByPersonnel = Personnel.GetByPersonnelId((int)drHeader.StockReceivedBy);

                    rpt.preparedBy = preparedByPersonnel;
                    // rpt.receivedBy = receivedByPersonnel;
                    rpt.receivedBy = Personnel.GetByPersonnelId(stockReceipt.StockReceivedBy);

                    if (!IsExistCustommizedRpt)
                    {
                        rpt.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Custom;
                        if (this.inventoryDataset1.StockReceiptDetailView.Count > 5)
                            rpt.PageSize = new Size(850, 1100);
                        else
                            rpt.PageSize = new Size(850, 550);
                    }

                    rpt.DataSource = this.inventoryDataset1;


                    ReportPrintTool printTool = new ReportPrintTool(rpt);
                    printTool.PreviewForm.Tag = rrDocLog.DocNo;
                    printTool.PreviewForm.FormClosed += new FormClosedEventHandler(PreviewForm_FormClosed);

                    // Override the Send Pdf command.
                    var commHandler = new Enterprise.Controls.Reports.MyCommandHandler();

                    commHandler.DocLog = rrDocLog;
                    commHandler.contactName = string.Empty;
                    printTool.PrintingSystem.AddCommandHandler(commHandler);
                    printTool.ShowPreviewDialog();

                });
                thread.SetApartmentState(ApartmentState.STA);
                thread.Name = $"PrintRR-{DocumentId}";
                Program.threads.Add(thread);
                thread.Start();

                //ReportDesignTool designTool = new ReportDesignTool(rpt);
                //designTool.ShowDesignerDialog();

            }
        }


        public void PreviewSalesReturn(int DocumentId, bool IsPrint = false, bool IsDesign = false)
        {
            if (!McREAD.Utilities.MoreFunctions.IsInDesignMode())
            {
                Thread thread = new Thread(() =>
                {

                    this.documentInfoViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                    this.salesReturnHeaderViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                    this.salesReturnDetailViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;

                    // var salesReturn = SalesReturn.GetByDocumentId(DocumentId);
                    DocumentInfoView rrDocLog = DocumentInfoView.GetByDocumentId(DocumentId);

                    this.documentInfoViewTableAdapter.FillByDocumentId(this.inventoryDataset1.DocumentInfoView, Convert.ToInt32(DocumentId));

                    DocumentInfoView docInfoRow = DocumentInfoView.GetByDocumentId(DocumentId);
                    this.inventoryDataset1.SalesReturnDetailView.Clear();
                    this.salesReturnHeaderViewTableAdapter.FillByDocumentId(this.inventoryDataset1.SalesReturnHeaderView, DocumentId);

                    DataRow rrHeader = null;
                    if (this.inventoryDataset1.SalesReturnHeaderView.Rows.Count == 1)
                        rrHeader = this.inventoryDataset1.SalesReturnHeaderView.Rows[0] as DataRow;

                    // this.stockIssuanceHeaderViewTableAdapter.FillByDocumentId(this.inventoryDataset1.StockIssuanceHeaderView, DocumentId);
                    this.salesReturnDetailViewTableAdapter.FillByDocumentId(this.inventoryDataset1.SalesReturnDetailView, DocumentId);

                    foreach (DataRow row in this.inventoryDataset1.SalesReturnDetailView.Rows)
                    {
                        decimal uCost = 0;
                        decimal uCostTotal = 0;
                        Package itemType = null;
                        if (!Convert.IsDBNull(row["PackageId"]))
                        {
                            itemType = Package.GetByPackageId(Convert.ToInt32(row["PackageId"]));
                            if (itemType != null)
                                if (itemType.NumberOfContents > 1)
                                {
                                    row["UnitOfMeasure"] = itemType.StockPackageType;
                                    row["Description"] = row["ExDescription"];
                                }
                        }

                        if (!Convert.IsDBNull(row["UnitCostTaxIncluded"]))
                            uCost = Convert.ToDecimal(row["UnitCostTaxIncluded"]);
                        if (!Convert.IsDBNull(row["TotalCostTaxIncluded"]))
                            uCostTotal = Convert.ToDecimal(row["TotalCostTaxIncluded"]);
                        row.BeginEdit();
                        string desc = row["Description"].ToString();
                        desc = desc.Replace("¾", " 3/4");
                        desc = desc.Replace("¼", " 1/4");
                        row["Description"] = desc.Replace("½", " 1/2");

                        if (Convert.ToString(row["SerialNumbers"]) != string.Empty)
                            row["Description"] = row["Description"].ToString() + " SN: " + row["SerialNumbers"].ToString();

                        if (!Convert.IsDBNull(row["ExpiryDate"]))
                        {
                            DateTime xpiry = Convert.ToDateTime(row["ExpiryDate"]);
                            if (xpiry != DateTime.MinValue)
                                row["Description"] += " Expiry Date: " + xpiry.ToShortDateString();
                        }

                        if (row.IsExist("PONo"))
                        {
                            if (Convert.ToString(row["PONo"]) != string.Empty)
                            {
                                row["Description"] += " (" + row["PONo"].ToString().Trim() + ")";
                            }
                        }

                        if (row.IsExist("PRNo"))
                        {
                            if (Convert.ToString(row["PRNo"]) != string.Empty)
                            {
                                row["Description"] += " (" + row["PRNo"].ToString().Trim() + ")";
                            }
                        }
                        else
                        {
                            if (!Convert.IsDBNull(row["PurchaseRequestDetailId"]))
                            {
                                var prItem = PurchaseRequestDetail.GetByPurchaseRequestDetailId(Convert.ToInt32(row["PurchaseRequestDetailId"]));
                                var prHeader = PurchaseRequest.GetByPurchaseRequestId(prItem.PurchaseRequestId);
                                row["Description"] += $" ({DocumentInfoView.GetByDocumentId(prHeader.DocumentId).DocNo.Trim()})";
                            }
                        }
                        if (!Convert.IsDBNull(row["SalesDetailId"]))
                        {
                            var prItem = SalesDetail.GetBySalesDetailId(Convert.ToInt32(row["SalesDetailId"]));
                            var prHeader = SalesHeader.GetBySalesHeaderId(prItem.SalesHeaderId);
                            row["Description"] += $" ({DocumentInfoView.GetByDocumentId(prHeader.DocumentId).DocNo.Trim()})";
                        }

                        row.EndEdit();
                    }

                    Enterprise.UI.Reports.xrptSalesReturn2 rpt = new Reports.xrptSalesReturn2();// XtraReportSalesReturn();

                    bool IsExistCustommizedRpt = McREAD.Utilities.CFunctions.RestoreReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

                    SalesReturn salesReturn = SalesReturn.GetByDocumentId(DocumentId);
                    XRLabel rrSource = rpt.FindControl("xrLabelSource", true) as XRLabel;
                    XRLabel rrSourceAddress = rpt.FindControl("xrLabelSourceAddress", true) as XRLabel;

                    if (salesReturn.IsCancelled)
                        rpt.AddTextWaterMark("CANCELLED");


                    if (salesReturn.BranchId != null)
                        if (salesReturn.BranchId > 0)
                            if (rrSource != null)
                            {
                                BranchView branchView = BranchView.GetByBranchId((int)salesReturn.BranchId);
                                if (branchView != null)
                                {
                                    rrSource.Text = branchView.BranchCode;
                                    rrSourceAddress.Text = branchView.BranchAddress;
                                }
                            }
                    if (salesReturn.ProviderId != null)
                        if (salesReturn.ProviderId > 0)
                        {
                            if (rrSource != null)
                            {
                                ProviderView ProviderView = ProviderView.GetByProviderId((int)salesReturn.ProviderId);
                                if (ProviderView != null)
                                {
                                    rrSource.Text = ProviderView.ProviderName;
                                    rrSourceAddress.Text = ProviderView.Address1;
                                }
                            }

                        }
                    var rrNo = rpt.Report.FindControl("xrBarCodeRRNo", true);
                    if (rrNo != null)
                        rrNo.Text = rrDocLog.DocNo;

                    XRLabel rrRcvBy = rpt.FindControl("xrLabelReceivedBy", true) as XRLabel;


                    XRLabel PORef = rpt.FindControl("xrLabel_POreference", true) as XRLabel;

                    JV_Liquidation jvLiquidation = null;

                    if (PORef != null)
                    {
                        string poRef = string.Empty;

                        if (salesReturn != null)
                        {
                            if (salesReturn.PurchaseOrderId != null)
                            {
                                var po = PurchaseOrder.GetByPurchaseOrderId(Convert.ToInt32(salesReturn.PurchaseOrderId));
                                var poDoc = DocumentInfoView.GetByDocumentId(Convert.ToInt32(po.DocumentId), new Session());
                                if (poDoc != null)
                                {
                                    poRef = poDoc.DocNo;
                                    PORef.Text = poRef;
                                    jvLiquidation = JV_Liquidation.GetByReferenceDocumentIdAndServiceDocumentId(poDoc.DocumentId, rrDocLog.DocumentId);
                                }
                            }
                            else
                            {
                                /// var rrDocLog = DocumentInfoView.GetByDocumentId(Convert.ToInt32(DocumentId), new Session());
                                if ((rrDocLog.ReferenceDoc2 != null))
                                    if (Convert.ToString(rrDocLog.ReferenceDoc2) != string.Empty)
                                    {
                                        poRef = rrDocLog.ReferenceDoc2.Trim();
                                        PORef.Text = poRef;
                                    }
                            }

                        }

                    }




                    if (rrHeader != null)
                    {


                        XRLabel JVref = rpt.FindControl("xrLabel_JVreference", true) as XRLabel;
                        XRLabel CMref = rpt.FindControl("xrLabel_APreference", true) as XRLabel;
                        if (CMref != null)
                        {
                            CMref.Text = "CM Reference: <u>";
                            if (salesReturn.CM_VoucherIds != null)
                            {

                                int[] documentIds = Array.ConvertAll(salesReturn.CM_VoucherIds.Split(','), int.Parse);
                                for (int i = 0; i < documentIds.Length; i++)
                                {
                                    var vHeader = VoucherHeader.GetByVoucherId(documentIds[i]);
                                    CMref.Text += (i == 0 ? "" : ", ") + DocumentInfoView.GetByDocumentId(vHeader.DocumentId).DocNo;
                                }

                            }
                            else
                            {
                                if (salesReturn.CM_VoucherId != null)
                                {
                                    var apVoucher = VoucherHeader.GetByVoucherId(Convert.ToInt32(salesReturn.CM_VoucherId));
                                    if (apVoucher != null)
                                    {
                                        var apInfo = DocumentInfoView.GetByDocumentId(apVoucher.DocumentId);
                                        if (apInfo != null)
                                            CMref.Text += apInfo.DocNo;
                                    }
                                }
                                else
                                    //if (!Convert.IsDBNull(rrHeader["APDocNo"]))
                                    //    APref.Text = "A/P Reference: <u>" + Convert.ToString(rrHeader["APDocNo"]) + "</u>";
                                    //else
                                    CMref.Text = "CM Reference: <u>None</u>";
                            }


                        }


                        if (JVref != null)
                        {
                            XPCollection jvLiquidations = JV_Liquidation.GetByReferenceServiceDocumentId(rrDocLog.DocumentId);
                            if (jvLiquidations.Count > 0)
                            {
                                JVref.Text = "Liquidation : <u>";
                                for (int i = 0; i < jvLiquidations.Count; i++)
                                {
                                    JV_Liquidation jv = jvLiquidations[i] as JV_Liquidation;
                                    var motherVoucher = VoucherHeaderView.GetByVoucherId((int)jv.Mother_VoucherId);
                                    var jvVoucher = VoucherHeaderView.GetByVoucherId((int)jv.Liquidation_VoucherId);
                                    JVref.Text += (i == 0 ? "" : ", ") + DocumentInfoView.GetByDocumentId(jvVoucher.DocumentId).DocNo;
                                    JVref.Text += $" > Pp {DocumentInfoView.GetByDocumentId(motherVoucher.DocumentId).DocNo}";
                                }
                            }
                            else
                                JVref.Text = "Liquidation JV: <u>None</u>";


                        }
                        XRLabel FreightForwarder = rpt.FindControl("xrLabel_FreightForwarder", true) as XRLabel;
                        if (FreightForwarder != null)
                        {
                            if (!Convert.IsDBNull(rrHeader["Freight_VoucherId"]))
                            {
                                this.voucherHeaderViewTableAdapter.FillByVoucherId(this.accountingDataset1.VoucherHeaderView, Convert.ToInt32(rrHeader["Freight_VoucherId"]));

                                DataRow voucherHeaderView = this.accountingDataset1.VoucherHeaderView.Rows[0] as DataRow;
                                FreightForwarder.Text = "Freight Forwarder: <u>" + Convert.ToString(voucherHeaderView["Name"]) + "</u>";

                                DocumentInfoView frDocLog = DocumentInfoView.GetByDocumentId(Convert.ToInt32(rrHeader["FreightDocId"]));
                            }
                            else
                                FreightForwarder.Text = "Freight Forwarder: <u>none specified</u>";
                        }
                        XRLabel FreightDocReference = rpt.FindControl("xrLabel_FreightDocReference", true) as XRLabel;
                        if (FreightDocReference != null)
                        {
                            FreightDocReference.Text = "";
                            if (!Convert.IsDBNull(rrHeader["FreightDocNo"]))
                                FreightDocReference.Text = "Freight A/P: <u>" + Convert.ToString(rrHeader["FreightDocNo"]) + "</u>" +
                                    "";
                            if (!Convert.IsDBNull(rrHeader["FreightDocRef"]))
                            {
                                var freightRef = Convert.ToString(rrHeader["FreightDocRef"]);
                                if (freightRef.Contains(rrDocLog.DocNo))
                                    freightRef = freightRef.Replace(rrDocLog.DocNo, string.Empty);
                                FreightDocReference.Text += " Doc Ref: <u>" + freightRef + "</u>";
                            }
                        }
                    }
                    // var drHeader = Delivery.GetByDocumentId(DocumentId);
                    // var drDocLog = DocumentLog.GetByDocumentId(DocumentId);

                    var preparedByPersonnel = Personnel.GetByPersonnelId((int)rrDocLog.CreatedBy);

                    // var receivedByPersonnel = Personnel.GetByPersonnelId((int)drHeader.StockReceivedBy);

                    rpt.preparedBy = preparedByPersonnel;
                    // rpt.receivedBy = receivedByPersonnel;
                    rpt.receivedBy = Personnel.GetByPersonnelId(salesReturn.StockReceivedBy);

                    if (!IsExistCustommizedRpt)
                    {
                        rpt.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Custom;
                        if (this.inventoryDataset1.SalesReturnDetailView.Count > 5)
                            rpt.PageSize = new Size(850, 1100);
                        else
                            rpt.PageSize = new Size(850, 550);
                    }

                    rpt.DataSource = this.inventoryDataset1;

                    if (!IsDesign)
                    {
                        ReportPrintTool printTool = new ReportPrintTool(rpt);
                        printTool.PreviewForm.Tag = rrDocLog.DocNo;
                        printTool.PreviewForm.FormClosed += new FormClosedEventHandler(PreviewForm_FormClosed);

                        // Override the Send Pdf command.
                        var commHandler = new Enterprise.Controls.Reports.MyCommandHandler();

                        commHandler.DocLog = rrDocLog;
                        commHandler.contactName = string.Empty;
                        printTool.PrintingSystem.AddCommandHandler(commHandler);
                        if (!IsPrint)
                            printTool.ShowPreviewDialog();
                        else
                            printTool.Print();
                    }
                    else
                    {
                        ReportDesignTool designTool = new ReportDesignTool(rpt);
                        designTool.ShowDesignerDialog();
                        McREAD.Utilities.CFunctions.SaveReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
                    }

                });
                thread.SetApartmentState(ApartmentState.STA);
                thread.Name = $"PrintRR-{DocumentId}";
                Program.threads.Add(thread);
                thread.Start();

                //ReportDesignTool designTool = new ReportDesignTool(rpt);
                //designTool.ShowDesignerDialog();

            }
        }


        public void DesignDeliveryReceipt(int DocumentId)
        {
            if (!McREAD.Utilities.MoreFunctions.IsInDesignMode())
            {
                this.dRHeaderEntityViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                this.deliveryDetailViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                this.documentInfoViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;

                this.dRHeaderEntityViewTableAdapter.FillByDocumentId(this.inventoryDataset1.DRHeaderEntityView, DocumentId);
                // this.stockIssuanceHeaderViewTableAdapter.FillByDocumentId(this.inventoryDataset1.StockIssuanceHeaderView, DocumentId);
                this.deliveryDetailViewTableAdapter.FillByDocumentId(this.inventoryDataset1.DeliveryDetailView, DocumentId);
                this.documentInfoViewTableAdapter.FillByDocumentId(this.inventoryDataset1.DocumentInfoView, Convert.ToInt32(DocumentId));

                foreach (DataRow row in this.inventoryDataset1.DeliveryDetailView.Rows)
                {
                    row.BeginEdit();
                    string desc = row["Description"].ToString();
                    desc = desc.Replace("¾", " 3/4");
                    desc = desc.Replace("¼", " 1/4");
                    row["Description"] = desc.Replace("½", " 1/2");
                    if (row["SerialNumbers"].ToString() != string.Empty)
                        row["Description"] = row["Description"].ToString() + "SN/s: " + row["SerialNumbers"].ToString();

                    row.EndEdit();
                }
                Enterprise.UI.Inventory.xrptCommercialStockDelivery rpt = new Inventory.xrptCommercialStockDelivery();
                McREAD.Utilities.CFunctions.RestoreReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

                rpt.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Letter;
                //if (this.inventoryDataset1.StockReceiptDetailView.Count > 5)
                //    rpt.PageSize = new Size(850, 1100);
                //else
                //    rpt.PageSize = new Size(850, 550);
                rpt.DataSource = this.inventoryDataset1;

                ReportPrintTool printTool = new ReportPrintTool(rpt);

                ReportDesignTool designTool = new ReportDesignTool(rpt);
                designTool.ShowDesignerDialog();

            }
        }

        public void DesignIssuance(int DocumentId)
        {
            if (!McREAD.Utilities.MoreFunctions.IsInDesignMode())
            {
                this.documentInfoViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                this.stockIssuanceTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                this.stockIssuanceHeaderViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                this.stockIssuanceDetailViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;



                this.stockIssuanceTableAdapter.FillByDocumentId(this.inventoryDataset1.StockIssuance, DocumentId);
                this.stockIssuanceHeaderViewTableAdapter.FillByDocumentId(this.inventoryDataset1.StockIssuanceHeaderView, DocumentId);
                this.stockIssuanceDetailViewTableAdapter.FillByDocumentId(this.inventoryDataset1.StockIssuanceDetailView, DocumentId);
                this.documentInfoViewTableAdapter.FillByDocumentId(this.inventoryDataset1.DocumentInfoView, Convert.ToInt32(DocumentId));

                Enterprise.UI.Inventory.XtraReportWithdrawal rpt = new Inventory.XtraReportWithdrawal();
                McREAD.Utilities.CFunctions.RestoreReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

                rpt.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Custom;
                rpt.PageSize = new Size(850, 550);
                rpt.DataSource = this.inventoryDataset1;

                // ReportPrintTool printTool = new ReportPrintTool(rpt);
                //printTool.ShowPreviewDialog();
                ReportDesignTool designTool = new ReportDesignTool(rpt);
                designTool.ShowDesignerDialog();

                McREAD.Utilities.CFunctions.SaveReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

            }
        }

        public void DesignStockReceipt(int DocumentId)
        {

            this.documentInfoViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
            this.stockReceiptHeaderViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
            this.stockReceiptDetailViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;



            this.documentInfoViewTableAdapter.FillByDocumentId(this.inventoryDataset1.DocumentInfoView, Convert.ToInt32(DocumentId));
            this.stockReceiptHeaderViewTableAdapter.FillByDocumentId(this.inventoryDataset1.StockReceiptHeaderView, DocumentId);
            // this.stockIssuanceHeaderViewTableAdapter.FillByDocumentId(this.inventoryDataset1.StockIssuanceHeaderView, DocumentId);
            this.stockReceiptDetailViewTableAdapter.FillByDocumentId(this.inventoryDataset1.StockReceiptDetailView, DocumentId);

            Enterprise.UI.Inventory.xrptStockReceipt rpt = new xrptStockReceipt();// XtraReportStockReceipt();
            McREAD.Utilities.CFunctions.RestoreReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

            rpt.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Custom;
            if (this.inventoryDataset1.StockReceiptDetailView.Count > 5)
                rpt.PageSize = new Size(850, 1100);
            else
                rpt.PageSize = new Size(850, 550);
            rpt.DataSource = this.inventoryDataset1;

            // ReportPrintTool printTool = new ReportPrintTool(rpt);
            // printTool.ShowPreviewDialog();
            ReportDesignTool designTool = new ReportDesignTool(rpt);
            designTool.ShowDesignerDialog();
            McREAD.Utilities.CFunctions.SaveReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
        }

        private void ChangeSqlConnection()
        {
            this.stockIssuanceDetailViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
            this.stockIssuanceHeaderViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
            this.stockIssuanceTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
            this.stockReceiptDetailViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
            this.stockReceiptHeaderViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
            this.stockReceiptViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
            this.documentInfoViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
            this.documentInfoViewTableAdapter1.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
            this.dRHeaderEntityViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;

            this.pOHeaderViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
            this.purchaseOrderDetailforStockViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;

        }


        public void PrintStockRequest(int DocumentId, bool IsPreview, bool IsDesign = false, ArrayList preApprovePersonnelIds = null, bool IsSendAsEmail = false, Session session = null)
        {
            if (!McREAD.Utilities.MoreFunctions.IsInDesignMode())
            {
                Thread thread = new Thread(() =>
                {
                    XPCollection listOfPersonnelApproved = null;
                    if (session != null)
                    {
                        if (session.Equals(Enterprise.Controls.Globals.DataSessions.SessionMain))
                        {
                            SqlConnection connection = null;
                            if (Enterprise.Controls.Globals.DataSessions.DataSourceList.Count > 0)
                                foreach (DataSource dataSource in Enterprise.Controls.Globals.DataSessions.DataSourceList)
                                {
                                    if (dataSource.Alias.ToLower() == "main")
                                    {
                                        connection = McREAD.Utilities.Database.CFunctions.GetSqlConnection(serverName: @dataSource.ServerName, dbName: @dataSource.DatabaseName, dbUserName: @dataSource.DBUsername, dbPassword: @dataSource.DBPassword, Timeout: 5000, IsTrustServerCertificate: dataSource.IsTrustServerCertificate, IsEncrypt: dataSource.IsEncryptConnection);
                                        break;
                                    }

                                }

                            // var connection = new System.Data.SqlClient.SqlConnection(session.ConnectionString);
                            this.dRHeaderEntityViewTableAdapter.Connection = connection;
                            this.deliveryDetailViewTableAdapter.Connection = connection;
                            this.documentInfoViewTableAdapter.Connection = connection;

                            //Enterprise.Types.GeneratedTypes.XPO.StockRequest stockRequest = new Types.GeneratedTypes.XPO.StockRequest();
                            //stockRequest = stockRequest.Load(stockRequestId);
                            //this.documentInfoViewTableAdapter.FillByDocumentId(this.enterpriseReportsDataset1.DocumentInfoView, Convert.ToInt32(stockRequest.DocumentId));
                            //this.srHeaderViewTableAdapter.FillByStockRequestId(this.enterpriseReportsDataset1.SRHeaderView, stockRequestId);
                            //this.stockRequestDetailViewTableAdapter.FillByStockRequestId(this.enterpriseReportsDataset1.StockRequestDetailView, stockRequestId);

                        }
                    }
                    else
                    {
                        this.dRHeaderEntityViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                        this.deliveryDetailViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                        this.documentInfoViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;

                    }

                    this.dRHeaderEntityViewTableAdapter.FillByDocumentId(this.inventoryDataset1.DRHeaderEntityView, DocumentId);
                    // this.stockIssuanceHeaderViewTableAdapter.FillByDocumentId(this.inventoryDataset1.StockIssuanceHeaderView, DocumentId);
                    this.deliveryDetailViewTableAdapter.FillByDocumentId(this.inventoryDataset1.DeliveryDetailView, DocumentId);
                    this.documentInfoViewTableAdapter.FillByDocumentId(this.inventoryDataset1.DocumentInfoView, Convert.ToInt32(DocumentId));

                    var docInfoRow = this.inventoryDataset1.DocumentInfoView.Rows[0];


                    foreach (DataRow row in this.inventoryDataset1.DeliveryDetailView.Rows)
                    {
                        row.BeginEdit();
                        string desc = row["exDescription"].ToString();
                        if (Convert.ToInt32(row["InventoryId"]) == 0)
                        {

                            var stock = Stock.GetByStockId(Convert.ToInt32(row["StockId"]), session: session);
                            row["Description"] = stock.Description;
                            row["PackageId"] = stock.PackageId;
                            row["UnitOfMeasure"] = stock.UnitOfMeasure;
                            desc = stock.Description;
                        }
                        desc = desc.Replace("¾", " 3/4");
                        desc = desc.Replace("¼", " 1/4");
                        row["Description"] = desc.Replace("½", " 1/2");

                        if (Convert.ToString(row["SerialNumbers"]) != string.Empty)
                        {
                            row["Description"] = row["Description"].ToString() + " SN: " + row["SerialNumbers"].ToString();

                            var itemTrack = ItemTracking.GetByStockIdAndSerialNumber(Convert.ToInt32(row["StockId"]), row["SerialNumbers"].ToString().Trim(), session: session);
                            if (itemTrack != null)
                            {

                                string insideComponentsDescription = "";
                                if (!string.IsNullOrEmpty(row["SerialNumbers"].ToString().Trim()))
                                {
                                    string[] serials = row["SerialNumbers"].ToString().Trim().Split(',');
                                    foreach (string sn in serials)
                                    {

                                        insideComponentsDescription += Enterprise.Controls.Globals.GetInsideComponents(Convert.ToInt32(row["StockId"]), sn, session: session);

                                        // insideCompoentsDescription += Enterprise.Controls.Globals.GetInsideComponents(Convert.ToInt32(row["StockId"]), sn, out arVoucherId, session: session);
                                    }

                                    if (!string.IsNullOrEmpty(insideComponentsDescription))
                                        row["Description"] += "\r\nComponents: \r\n" + insideComponentsDescription;

                                }
                            }
                        }

                        //if (!Convert.IsDBNull(row["ExpiryDate"]))
                        //{
                        //    DateTime xpiry = Convert.ToDateTime(row["ExpiryDate"]);
                        //    if (xpiry != DateTime.MinValue)
                        //        row["Description"] += " Expiry Date: " + xpiry.ToShortDateString();
                        //}

                        if (!Convert.IsDBNull(row["PONo"]))
                            if (Convert.ToString(row["PONo"]) != string.Empty)
                            {
                                row["Description"] += " (" + row["PONo"].ToString().Trim() + ")";
                            }
                        if (!Convert.IsDBNull(row["RRNo"]))
                            if (Convert.ToString(row["RRNo"]) != string.Empty)
                            {
                                row["Description"] += " (" + row["RRNo"].ToString().Trim() + ")";
                            }
                        if (!Convert.IsDBNull(row["PRNo"]))
                            if (Convert.ToString(row["PRNo"]) != string.Empty)
                            {
                                row["Description"] += " (" + row["PRNo"].ToString().Trim() + ")";
                            }
                        row.EndEdit();
                    }



                    //   Enterprise.UI.Inventory.xrptStockDelivery rpt = new Inventory.xrptStockDelivery();
                    Enterprise.UI.Reports.xrptDR rpt = new Reports.xrptDR();

                    McREAD.Utilities.CFunctions.RestoreReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
                    var rrNo = rpt.Report.FindControl("xrBarCodeDrNo", true);
                    if (rrNo != null)
                        rrNo.Text = docInfoRow["DocNo"].ToString().Contains(docInfoRow["OfficeCode"].ToString()) ? docInfoRow["DocNo"].ToString() : docInfoRow["OfficeCode"].ToString() + "-" + docInfoRow["DocNo"].ToString();



                    // var drHeader = Delivery.GetByDocumentId(DocumentId);
                    DocumentInfoView drDocLog = DocumentInfoView.GetByDocumentId(DocumentId, session: session);
                    var preparedByPersonnel = Personnel.GetByPersonnelId((int)drDocLog.CreatedBy, session: session);
                    // var receivedByPersonnel = Personnel.GetByPersonnelId((int)drHeader.StockReceivedBy);
                    XRLabel preparedByName = rpt.FindControl("xrLabelPreparedBy", true) as XRLabel;
                    if (preparedByName != null)
                        preparedByName.Text = preparedByPersonnel.FullNameWithMiddleInitial();
                    rpt.preparedBy = preparedByPersonnel;
                    //  rpt.receivedBy = receivedByPersonnel;

                    // XRLabel approvedBy1 = rpt.FindControl("xrLabelApprovedBy", true) as XRLabel;
                    //XRLabel receivedBy = rpt.FindControl("xrLabelReceivedBy", true) as XRLabel;


                    // if (IsPrintSignature || RRHeader.IsApproved)
                    // {
                    listOfPersonnelApproved = Enterprise.Types.GeneratedTypes.XPO.DocumentActionLog.GetPersonnelByActionTakenId(DocumentId, (int)Enterprise.Types.Enum.DocumentStatusActionTaken.Approved, session: session);
                    if (listOfPersonnelApproved != null)
                    {
                        XRPictureBox txtApprovedBy1 = rpt.FindControl("xrPictureApprovedBy1", true) as XRPictureBox;
                        XRPictureBox txtApprovedBy2 = rpt.FindControl("xrPictureApprovedBy2", true) as XRPictureBox;
                        int i = 0;
                        foreach (Enterprise.Types.GeneratedTypes.XPO.DocumentActionLog docActionLog in listOfPersonnelApproved)
                        {
                            Personnel approvedByPersonnel = Personnel.GetByPersonnelId(docActionLog.PersonnelId, session: session);

                            if (i == 0)
                            {
                                rpt.checkedBy = approvedByPersonnel;
                                // txtApproveBy1.Text = approvedByPersonnel.FullNameWithMiddleInitial();     
                                if (approvedByPersonnel != null)
                                    if (txtApprovedBy1 != null)
                                    {
                                        // approvedBy1.Text = approvedByPersonnel.FullNameWithMiddleInitial();
                                        //  txtApprovedBy1.Top = 0;
                                        // txtApprovedBy1.Left = txtApproveBy1.Left;
                                    }
                            }
                            //if (i == 1)
                            //{
                            //    rpt.approvedBy2 = approvedByPersonnel;
                            //    txtApproveBy2.Text = approvedByPersonnel.FullNameWithMiddleInitial();
                            //    if (txtApprovedBy2 != null)
                            //    {
                            //        // txtApprovedBy2.Top = 0;
                            //        //txtApprovedBy2.Left = txtApproveBy2.Left;
                            //    }
                            //}
                            i++;
                        }

                        // BlobFieldObject signature = rpt.ReportDefinition.ReportObjects["PictureSignature"] as BlobFieldObject;
                        //signature.ObjectFormat.
                        //   signature.ObjectFormat.EnableSuppress = signature.ObjectFormat.EnableSuppress = Enterprise.Controls.Globals.IsSuppressShowingOfVoucherSignature;
                    }

                    //}





                    rpt.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Letter;
                    //if (this.inventoryDataset1.StockReceiptDetailView.Count > 5)
                    //    rpt.PageSize = new Size(850, 1100);
                    //else
                    //    rpt.PageSize = new Size(850, 550);
                    rpt.DataSource = this.inventoryDataset1;

                    //ReportPrintTool printTool = new ReportPrintTool(rpt);
                    //if (IsPreview)
                    //    printTool.ShowPreviewDialog();
                    //else
                    //    printTool.Print();
                    //ReportDesignTool designTool = new ReportDesignTool(rpt);
                    //designTool.ShowDesignerDialog();
                    if (!IsDesign)
                    {
                        ReportPrintTool printTool = new ReportPrintTool(rpt);
                        printTool.PreviewForm.Tag = drDocLog.DocNo;
                        printTool.PreviewForm.FormClosed += new FormClosedEventHandler(PreviewForm_FormClosed);

                        if (IsPreview && !IsSendAsEmail)
                        {
                            // Override the Send Pdf command.
                            var commHandler = new Enterprise.Controls.Reports.MyCommandHandler();
                            commHandler.DocLog = drDocLog as DocumentInfoView;
                            commHandler.contactName = string.Empty;
                            printTool.PrintingSystem.AddCommandHandler(commHandler);

                            printTool.ShowPreviewDialog();
                        }
                        if (!IsPreview && !IsSendAsEmail)
                            printTool.Print();
                        if (IsSendAsEmail)
                        {
                            Enterprise.Controls.Utils.SendReport(rpt, drDocLog, contactName: string.Empty, Enterprise.Controls.Globals.DefaultBranch);
                        }
                    }
                    else
                    {
                        ReportDesignTool designTool = new ReportDesignTool(rpt);
                        designTool.ShowDesignerDialog();
                        McREAD.Utilities.CFunctions.SaveReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
                    }

                }
            );
                thread.SetApartmentState(ApartmentState.STA);
                thread.Name = $"PrintDeliveryReceipt-{DocumentId.ToString()}";
                Program.threads.Add(thread);
                thread.Start();

            }
        }


        /*
        public void PrintSR(int stockRequestId, bool IsViewOnly = true)
        {
            Enterprise.Types.GeneratedTypes.XPO.StockRequest stockRequest = new Types.GeneratedTypes.XPO.StockRequest();
            stockRequest = stockRequest.Load(stockRequestId);
            this.documentInfoViewTableAdapter.FillByDocumentId(this.enterpriseReportsDataset1.DocumentInfoView, Convert.ToInt32(stockRequest.DocumentId));
            this.srHeaderViewTableAdapter1.FillByStockRequestId(this.enterpriseReportsDataset1.SRHeaderView, stockRequestId);
            this.stockRequestDetailViewTableAdapter.FillByStockRequestId(this.enterpriseReportsDataset1.StockRequestDetailView, stockRequestId);
            foreach (DataRow drv in this.enterpriseReportsDataset1.StockRequestDetailView.Rows)
            {
                if (!Convert.IsDBNull(drv["ShortDescription"]))
                    drv["Description"] = drv["ShortDescription"];
                // if (Convert.ToDecimal(drv["PackedQty"]) > 0)
                // {
                // drv["NumberOfItems"] = drv["PackedQty"];
                //  drv["ItemType"] = drv["StockPackageType"];
                //  drv["Description"] += " (" + drv["NumberOfContents"] + " " + drv["UnitOfMeasure"].ToString().Trim().ToLower() + "/" + drv["StockPackageType"].ToString().Trim() + ")";
                //  drv["UnitPrice"] = drv["PackedUnitCost"];
                //  drv["TotalPrice"] = drv["PackedTotalCost"];
                //}
                //else
                //{
                //drv["NumberOfItems"] = drv["Quantity"];
                //drv["ItemType"] = drv["UnitOfMeasure"];
                // drv["UnitPrice"] = drv["UnitCost"];
                // drv["TotalPrice"] = drv["TotalCost"];

                //}

            }

           // frmCrystalViewer crv = new frmCrystalViewer();
           // frmCrystalViewerViewOnly crvView = new frmCrystalViewerViewOnly();
          //  ReportDocument rpt = new ReportDocument();
          
            //string filepath = McREAD.Utilities.VBFunctions.OpenFile("Open Crystal Report", "RPT Files|*.rpt", "rpt").FileName;
         //   rpt.Load(global::Enterprise.UI.Properties.Settings.Default.ReportPath + "crStockRequest.rpt");
            PrinterSettings printerSettings;

            while (true)
            {
                printerSettings = new PrinterSettings();
                //if (printerSettings.PrinterName.Contains("EPSON"))
                //{
                if (!printerSettings.IsValid)
                {
                    MessageBox.Show("Printer Not Yet Ready. Please Fix", "Printer Error");
                    printerSettings = null;
                }
                else
                    break;
                //}
                //else
                //{
                //    MessageBox.Show("Epson Printer Not Yet Ready. Please Fix", "Printer Error");
                //  printerSettings = null;

                //}

            }
            PageSettings pageSettings = new PageSettings();
            pageSettings.PaperSize = new System.Drawing.Printing.PaperSize("LongBondPaper", 850, 1300);
            pageSettings.Landscape = false;

            //if (this.enterpriseReportsDataset1.StockRequestDetailView.Rows.Count > 7)
            //{
            //}
            //else
            // pageSettings.PaperSize = new System.Drawing.Printing.PaperSize("1/2 BondPaper", 850, 550);

            pageSettings.Margins.Bottom = 25;
            pageSettings.Margins.Top = 25;
            pageSettings.Margins.Left = 25;
            pageSettings.Margins.Right = 25;
            //   rpt.SetDataSource(this.ar);
            //if (this.enterpriseReportsDataset1.PurchaseOrderDetailforStockView.Rows.Count <= 3)
            //{
            CrystalDecisions.CrystalReports.Engine.Section Detailsection = rpt.ReportDefinition.Sections["DetailSection1"];
            Detailsection.SectionFormat.EnableSuppress = false;
            //}
            //else if (this.enterpriseReportsDataset1.StockRequestDetailView.Rows.Count > 7)
            //{


            //}
            // rpt.PrintOptions.DissociatePageSizeAndPrinterPaperSize = true;
            rpt.PrintOptions.CopyFrom(printerSettings, pageSettings); // false);

            rpt.SetDataSource(enterpriseReportsDataset1);
            crv.ReportSource = rpt;
            crvView.ReportSource = rpt;
            if (!IsViewOnly)
                rpt.PrintToPrinter(printerSettings, pageSettings, false);
            else
                crvView.ViewReport();
            //fileLocation = null;
            //op = null;
            rpt = null;
            crv = null;
            crvView = null;

        }

        */



    }
}
