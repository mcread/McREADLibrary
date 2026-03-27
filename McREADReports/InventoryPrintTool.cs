using DevExpress.CodeParser;
using DevExpress.DataAccess.ConnectionParameters;
using DevExpress.DataAccess.Sql;
using DevExpress.DocumentServices.ServiceModel.DataContracts;
using DevExpress.Utils.Extensions;
using DevExpress.Xpo;
using DevExpress.XtraBars;
using DevExpress.XtraCharts.GLGraphics;
using DevExpress.XtraDiagram.Base;
using DevExpress.XtraGrid.Views.Grid;
//using Enterprise.UI.Helpers;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using DevExpress.XtraPivotGrid.Data;
using DevExpress.XtraPrinting;
using DevExpress.XtraPrinting.Drawing;
using DevExpress.XtraPrinting.Native;
using DevExpress.XtraPrinting.Preview;
using DevExpress.XtraReports.Configuration;
using DevExpress.XtraReports.Serialization;
using DevExpress.XtraReports.UI;
using DevExpress.XtraSpreadsheet.Forms;
using Enterprise.Types.Generated.XPO.Coop;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.Generated.XPO.HelperClasses;
using Enterprise.Types.Generated.XPO.Views;
using Enterprise.Types.GeneratedTypes.XPO;
using McREAD.Interfaces;
using McREAD.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
//using McREAD.Forms;
using System.Drawing.Printing;
//using Remotion.Mixins.Definitions;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using BranchView = Enterprise.Types.Generated.XPO.Database.BranchView;
using DocumentInfoView = Enterprise.Types.Generated.XPO.Database.DocumentInfoView;
using ProviderView = Enterprise.Types.Generated.XPO.Database.ProviderView;
using SalesHeaderView = Enterprise.Types.Generated.XPO.Database.SalesHeaderView;
using VoucherHeaderView = Enterprise.Types.Generated.XPO.Database.VoucherHeaderView;

namespace Enterprise.Reports
{
    public partial class InventoryPrintTool : UserControl, McREAD.Interfaces.IInventoryReports
    {

        public static List<Thread> threads = new List<Thread>();

        public InventoryPrintTool()
        {
            InitializeComponent();

            ChangeSqlConnection();
        }

        string strKey = "Software\\" + Application.CompanyName + "\\" + Application.ProductName + "\\reports\\";

        #region "Print Reports"
        public void PrintIssuance(int DocumentId)
        {
            Thread thread = new Thread(() =>
            {
                var localInventoryDataset = new InventoryDataset();

                this.stockIssuanceTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                this.stockIssuanceHeaderViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                this.stockIssuanceDetailViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                this.documentInfoViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;


                this.stockIssuanceTableAdapter.FillByDocumentId(localInventoryDataset.StockIssuance, DocumentId);
                this.stockIssuanceHeaderViewTableAdapter.FillByDocumentId(localInventoryDataset.StockIssuanceHeaderView, DocumentId);
                this.stockIssuanceDetailViewTableAdapter.FillByDocumentId(localInventoryDataset.StockIssuanceDetailView, DocumentId);
                this.documentInfoViewTableAdapter.FillByDocumentId(localInventoryDataset.DocumentInfoView, Convert.ToInt32(DocumentId));

                foreach (DataRow row in localInventoryDataset.StockIssuanceDetailView.Rows)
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

                Enterprise.Reports.XtraReportWithdrawal rpt = new Enterprise.Reports.XtraReportWithdrawal();
                // rpt.RestoreReportLayout(rpt.Name);
                McREAD.Utilities.CFunctions.RestoreReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

                rpt.BindLoadedReport();
                rpt.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Custom;
                //if (localInventoryDataset.StockIssuanceDetailView.Count > 5)
                //    rpt.PageSize = new Size(850, 1100);
                //else
                rpt.PageSize = new Size(850, 550);
                rpt.DataSource = localInventoryDataset;

                ReportPrintTool printTool = new ReportPrintTool(rpt);
                printTool.Print();
                //printTool.ShowPreviewDialog();
                //ReportDesignTool designTool = new ReportDesignTool(rpt);
                //designTool();


            }
           );

            thread.SetApartmentState(ApartmentState.STA);
            thread.Name = $"PrintIssuance-{DocumentId.ToString()}";
            threads.Add(thread);
            thread.Start();


        }

        public void PreviewIssuance(int DocumentId)
        {
            Thread thread = new Thread(() =>
            {
                var localInventoryDataset = new InventoryDataset();

                this.stockIssuanceTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                this.stockIssuanceHeaderViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                this.stockIssuanceDetailViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                this.documentInfoViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;


                this.stockIssuanceTableAdapter.FillByDocumentId(localInventoryDataset.StockIssuance, DocumentId);
                this.stockIssuanceHeaderViewTableAdapter.FillByDocumentId(localInventoryDataset.StockIssuanceHeaderView, DocumentId);
                this.stockIssuanceDetailViewTableAdapter.FillByDocumentId(localInventoryDataset.StockIssuanceDetailView, DocumentId);
                this.documentInfoViewTableAdapter.FillByDocumentId(localInventoryDataset.DocumentInfoView, Convert.ToInt32(DocumentId));
                foreach (DataRow row in localInventoryDataset.StockIssuanceDetailView.Rows)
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
                Enterprise.Reports.XtraReportWithdrawal rpt = new Enterprise.Reports.XtraReportWithdrawal();
                McREAD.Utilities.CFunctions.RestoreReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
                //OpenFileDialog dlg = new OpenFileDialog();
                //dlg.DefaultExt = "repx";
                //dlg.ShowDialog();

                //if (dlg.FileName != null)
                //    rpt.LoadLayout(dlg.FileName);


                rpt.BindLoadedReport();
                rpt.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Custom;
                //if (localInventoryDataset.StockIssuanceDetailView.Count > 5)
                //    rpt.PageSize = new Size(850, 1100);
                //else
                rpt.PageSize = new Size(850, 550);
                rpt.DataSource = localInventoryDataset;

                ReportPrintTool printTool = new ReportPrintTool(rpt);
                printTool.ShowRibbonPreviewDialog();
                ///  ReportDesignTool designTool = new ReportDesignTool(rpt);
                // designTool.ShowDesignerDialog();

            }
           );
            thread.SetApartmentState(ApartmentState.STA);
            thread.Name = $"PreviewIssuance-{DocumentId.ToString()}";
            threads.Add(thread);
            thread.Start();

        }

        public void PrintStatementOfAccount(int DocumentId, bool IsPreview = true, bool IsDesign = false, ArrayList preApprovePersonnelIds = null, bool IsSendAsEmail = false)
        {
            Thread thread = new Thread(() =>
            {
                var localInventoryDataset = new InventoryDataset();
                this.sOAHeaderViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                this.sOADetailViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                this.documentInfoViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;


                this.sOAHeaderViewTableAdapter.FillByDocumentId(localInventoryDataset.SOAHeaderView, DocumentId);
                var SOAId = localInventoryDataset.SOAHeaderView.Rows[0]["StatementOfAccountId"];

                DocumentInfoView docLog = DocumentInfoView.GetByDocumentId(DocumentId);

                this.sOADetailViewTableAdapter.FillBySOAId(localInventoryDataset.SOADetailView, Convert.ToInt32(SOAId));
                this.documentInfoViewTableAdapter.FillByDocumentId(localInventoryDataset.DocumentInfoView, Convert.ToInt32(DocumentId));
                DataRowView SOADocNo = localInventoryDataset.DocumentInfoView.Rows[0]["BranchDocNo"] as DataRowView;
                ////foreach (DataRow row in localInventoryDataset.StockIssuanceDetailView.Rows)
                ////{
                ////    row.BeginEdit();
                ////    string desc = row["Description"].ToString();
                ////    desc = desc.Replace("¾", " 3/4");
                ////    desc = desc.Replace("¼", " 1/4");
                ////    row["Description"] = desc.Replace("½", " 1/2");
                ////    row.EndEdit();
                ////}


                Enterprise.Reports.xrptSOA rpt = new Reports.xrptSOA();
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
                //if (localInventoryDataset.StockIssuanceDetailView.Count > 5)
                //    rpt.PageSize = new Size(850, 1100);
                //else
                //  rpt.PageSize = new Size(850, 550);
                rpt.DataSource = localInventoryDataset;

                ReportPrintTool printTool = new ReportPrintTool(rpt);
                if (IsPreview & !IsDesign)
                {
                    // Override the Send Pdf command.
                    var commHandler = new Enterprise.Controls.Reports.MyCommandHandler();
                    commHandler.DocLog = docLog;
                    commHandler.contactName = string.Empty;
                    printTool.PrintingSystem.AddCommandHandler(commHandler);

                    printTool.ShowRibbonPreviewDialog();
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
            threads.Add(thread);
            thread.Start();

        }


        public void PrintPurchaseOrder(int purchaseOrderId, bool IsViewOnly = true, bool IsDesign = false, ArrayList preApprovePersonnelIds = null, bool IsSendAsEmail = false)
        {
            Thread thread = new Thread(() =>
            {

                var localInventoryDataset = new InventoryDataset();

                PurchaseOrder po = new PurchaseOrder();
                po = po.Load(purchaseOrderId);

                this.documentInfoViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                this.pOHeaderViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                this.purchaseOrderDetailforStockViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;

                this.documentInfoViewTableAdapter.FillByDocumentId(localInventoryDataset.DocumentInfoView, Convert.ToInt32(po.DocumentId));
                this.pOHeaderViewTableAdapter.FillByPurchaseOrderId(localInventoryDataset.POHeaderView, purchaseOrderId);
                this.purchaseOrderDetailforStockViewTableAdapter.FillByPurchaseOrderId(localInventoryDataset.PurchaseOrderDetailforStockView, purchaseOrderId);


                XPCollection listOfPersonnelApproved = null;

                foreach (DataRow drv in localInventoryDataset.PurchaseOrderDetailforStockView.Rows)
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

                Enterprise.Reports.xrptPurchaseOrder rpt = new Reports.xrptPurchaseOrder();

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
                // if (localInventoryDataset.StockReceiptDetailView.Count > 5)
                rpt.PageSize = new Size(850, 1100);
                // else
                //     rpt.PageSize = new Size(850, 550);
                rpt.DataSource = localInventoryDataset;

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

                        //printTool.ShowPreviewDialog();
                        printTool.ShowRibbonPreviewDialog();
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
                    designTool.ShowRibbonDesignerDialog();
                    if (MessageBox.Show("Do you want to save the Report Template?", "Save Report Template", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)

                        McREAD.Utilities.CFunctions.SaveReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
                }
            });
            thread.SetApartmentState(ApartmentState.STA);
            thread.Name = $"PrintPO-{purchaseOrderId}";
            threads.Add(thread);
            thread.Start();

        }

        private void PrintPreviewForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            PrintPreviewFormEx previewForm = ((PrintPreviewFormEx)sender);
            if (previewForm != null)
            {
                // Get the print control from the preview form
                //var printControl = FindPrintControl(previewForm.);
                //if (printControl != null)
                //{
                //  printControl.SavePrintSettings();
                //}
            }
        }

        //private PrintableComponentLink FindPrintControl(Control control)
        //{
        //    foreach (Control child in control.Controls)
        //    {
        //        if (child is PrintableComponentLink printLink)                    
        //        {
        //            return printLink;
        //        }

        //        var found = FindPrintControl(child);
        //        if (found != null) return found;
        //    }
        //    return null;
        //}


        private void PreviewForm_FormClosed(object sender, EventArgs e)
        {
            try
            {
                var tag = ((PrintPreviewFormEx)sender).Tag;
                foreach (Thread thread in threads)
                {
                    if (thread.Name != null)
                        if (tag != null)
                            if (thread.Name.Contains(tag.ToString()))
                            {
                                threads.Remove(thread);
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
            InventoryDataset localInventoryDataset = new InventoryDataset();

            //  PurchaseOrder po = new PurchaseOrder();
            // po = po.Load(purchaseOrderId);
            //this.documentInfoViewTableAdapter.FillByDocumentId(localInventoryDataset.DocumentInfoView, Convert.ToInt32(po.DocumentId));
            //this.pOHeaderViewTableAdapter.FillByPurchaseOrderId(localInventoryDataset.POHeaderView, purchaseOrderId);
            this.purchaseOrderDetailforStockViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
            this.purchaseOrderDetailforStockViewTableAdapter.FillByPurchaseOrderDetailsForStockId(localInventoryDataset.PurchaseOrderDetailforStockView, purchaseOrderDetailId);



            string strBarcode = string.Empty;
            foreach (DataRow drv in localInventoryDataset.PurchaseOrderDetailforStockView.Rows)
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

            foreach (DataRow drv in localInventoryDataset.PurchaseOrderDetailforStockView.Rows)
            {
                for (int i = 0; i < Convert.ToInt32(drv["Quantity"]); i++)
                {

                    localInventoryDataset.PurchaseOrderDetailforStockView.ImportRow(drv);
                }
            }

            localInventoryDataset.AcceptChanges();

            Enterprise.Reports.xrptBarcode rpt = new Reports.xrptBarcode();
            McREAD.Utilities.CFunctions.RestoreReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

            // XRBarCode xrBarcode1 = rpt.FindControl("xrBarCode1", true) as XRBarCode;
            //  XRBarCode xrBarcode2 = rpt.FindControl("xrBarCode2", true) as XRBarCode;
            // XRBarCode xrBarcode3 = rpt.FindControl("xrBarCode3", true) as XRBarCode;

            // xrBarcode1.Text = strBarcode;
            // xrBarcode2.Text = strBarcode;
            //  xrBarcode3.Text = strBarcode;

            // rpt.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Custom;
            // if (localInventoryDataset.StockReceiptDetailView.Count > 5)
            //  rpt.PageSize = new Size(850, 1100);
            // else
            //     rpt.PageSize = new Size(850, 550);

            //rpt.DataSource = localInventoryDataset;
            rpt.DataSource = localInventoryDataset;


            if (!IsDesign)
            {
                ReportPrintTool printTool = new ReportPrintTool(rpt);
                if (IsViewOnly && !IsDesign)
                    printTool.ShowRibbonPreviewDialog();
                if (!IsViewOnly && !IsDesign)
                {
                    printTool.PrintingSystem.StartPrint += PrintingSystem_StartPrint;
                    printTool.Print();
                }
            }
            else
            {
                ReportDesignTool designTool = new ReportDesignTool(rpt);
                designTool.ShowRibbonDesignerDialog();
                if (MessageBox.Show("Do you want to save the Report Template?", "Save Report Template", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)

                    McREAD.Utilities.CFunctions.SaveReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            }
        }


        //public void PrintBarcodeByPurchaseOrderDetailId(int[] purchaseOrderDetailId, bool IsViewOnly = true, bool IsDesign = false)
        //{
        //    //  PurchaseOrder po = new PurchaseOrder();
        //    // po = po.Load(purchaseOrderId);
        //    //this.documentInfoViewTableAdapter.FillByDocumentId(localInventoryDataset.DocumentInfoView, Convert.ToInt32(po.DocumentId));
        //    //this.pOHeaderViewTableAdapter.FillByPurchaseOrderId(localInventoryDataset.POHeaderView, purchaseOrderId);

        //    this.purchaseOrderDetailforStockViewTableAdapter.FillByPurchaseOrderDetailsForStockId(localInventoryDataset.PurchaseOrderDetailforStockView, purchaseOrderDetailId);

        //    InventoryDataset dataSet = new InventoryDataset();


        //    string strBarcode = string.Empty;
        //    foreach (DataRow drv in localInventoryDataset.PurchaseOrderDetailforStockView.Rows)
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

        //    foreach (DataRow drv in localInventoryDataset.PurchaseOrderDetailforStockView.Rows)
        //    {
        //        for (int i = 0; i < Convert.ToInt32(drv["Quantity"]); i++)
        //        {

        //            dataSet.PurchaseOrderDetailforStockView.ImportRow(drv);
        //        }
        //    }

        //    dataSet.AcceptChanges();

        //    Enterprise.Reports.Accounting.xrptBarcode rpt = new Reports.xrptBarcode();
        //    McREAD.Utilities.CFunctions.RestoreReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

        //   // XRBarCode xrBarcode1 = rpt.FindControl("xrBarCode1", true) as XRBarCode;
        //  //  XRBarCode xrBarcode2 = rpt.FindControl("xrBarCode2", true) as XRBarCode;
        //   // XRBarCode xrBarcode3 = rpt.FindControl("xrBarCode3", true) as XRBarCode;

        //   // xrBarcode1.Text = strBarcode;
        //   // xrBarcode2.Text = strBarcode;
        //  //  xrBarcode3.Text = strBarcode;

        //    // rpt.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Custom;
        //    // if (localInventoryDataset.StockReceiptDetailView.Count > 5)
        //    //  rpt.PageSize = new Size(850, 1100);
        //    // else
        //    //     rpt.PageSize = new Size(850, 550);

        //   //rpt.DataSource = localInventoryDataset;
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
                var localInventoryDataset = new InventoryDataset();

                this.purchaseOrderDetailforStockViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;

                PurchaseOrder po = new PurchaseOrder();
                po = po.Load(purchaseOrderId);
                //this.documentInfoViewTableAdapter.FillByDocumentId(localInventoryDataset.DocumentInfoView, Convert.ToInt32(po.DocumentId));
                //this.pOHeaderViewTableAdapter.FillByPurchaseOrderId(localInventoryDataset.POHeaderView, purchaseOrderId);
                this.purchaseOrderDetailforStockViewTableAdapter.FillByPurchaseOrderId(localInventoryDataset.PurchaseOrderDetailforStockView, po.PurchaseOrderId);

                InventoryDataset dataSet = new InventoryDataset();

                string strBarcode = string.Empty;
                foreach (DataRow drv in localInventoryDataset.PurchaseOrderDetailforStockView.Rows)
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

                foreach (DataRow drv in localInventoryDataset.PurchaseOrderDetailforStockView.Rows)
                {
                    for (int i = 0; i < Convert.ToInt32(drv["Quantity"]); i++)
                    {

                        dataSet.PurchaseOrderDetailforStockView.ImportRow(drv);
                    }
                }

                dataSet.AcceptChanges();
                Enterprise.Reports.xrptBarcode rpt = new Reports.xrptBarcode();
                McREAD.Utilities.CFunctions.RestoreReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

                //  XRBarCode xrBarcode1 = rpt.FindControl("xrBarCode1", true) as XRBarCode;
                // XRBarCode xrBarcode2 = rpt.FindControl("xrBarCode2", true) as XRBarCode;
                // XRBarCode xrBarcode3 = rpt.FindControl("xrBarCode3", true) as XRBarCode;

                //  xrBarcode1.Text = strBarcode;
                // xrBarcode2.Text = strBarcode;
                // xrBarcode3.Text = strBarcode;

                // rpt.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Custom;
                // if (localInventoryDataset.StockReceiptDetailView.Count > 5)
                //  rpt.PageSize = new Size(850, 1100);
                // else
                //     rpt.PageSize = new Size(850, 550);

                // rpt.DataSource = localInventoryDataset;
                rpt.DataSource = dataSet;


                if (!IsDesign)
                {
                    ReportPrintTool printTool = new ReportPrintTool(rpt);
                    if (IsViewOnly && !IsDesign)
                        printTool.ShowRibbonPreviewDialog();
                    if (!IsViewOnly && !IsDesign)
                    {
                        printTool.PrintingSystem.StartPrint += PrintingSystem_StartPrint;
                        printTool.Print();
                    }
                }
                else
                {
                    ReportDesignTool designTool = new ReportDesignTool(rpt);
                    designTool.ShowRibbonDesignerDialog();
                    if (MessageBox.Show("Do you want to save the Report Template?", "Save Report Template", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)

                        McREAD.Utilities.CFunctions.SaveReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
                }

            }
            );
            thread.SetApartmentState(ApartmentState.STA);
            thread.Name = $"PrintBarcodePO-{purchaseOrderId}";
            threads.Add(thread);
            thread.Start();
        }


        public void PrintBarcodeByStockReceiptDetailId(List<int> stockReceiptDetailIds, bool IsViewOnly = true, bool IsDesign = false)
        {

            Thread thread = new Thread(() =>
            {
                var localInventoryDataset = new InventoryDataset();

                this.stockReceiptDetailViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;


                localInventoryDataset.StockReceiptDetailView.Clear();

                foreach (int stockReceiptDetailId in stockReceiptDetailIds)
                {
                    this.stockReceiptDetailViewTableAdapter.FillByStockReceiptDetailId(localInventoryDataset.StockReceiptDetailView, stockReceiptDetailId);
                }

                string desc = string.Empty;

                string strBarcode = string.Empty;

                InventoryDataset dataSet = new InventoryDataset();

                foreach (DataRow drv in localInventoryDataset.StockReceiptDetailView.Rows)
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

                foreach (DataRow drv in localInventoryDataset.StockReceiptDetailView.Rows)
                {
                    for (int i = 0; i < Convert.ToInt32(drv["QuantityIn"]); i++)
                    {
                        dataSet.StockReceiptDetailView.ImportRow(drv);
                    }
                }

                dataSet.AcceptChanges();

                Enterprise.Reports.xrptBarcodeLabel rpt = new Reports.xrptBarcodeLabel();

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
                        printTool.ShowRibbonPreviewDialog();

                    if (!IsViewOnly && !IsDesign)
                    {
                        printTool.Print();
                    }

                }
                else
                {
                    ReportDesignTool designTool = new ReportDesignTool(rpt);
                    designTool.ShowRibbonDesignerDialog();
                    if (MessageBox.Show("Do you want to save the Report Template?", "Save Report Template", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)

                        McREAD.Utilities.CFunctions.SaveReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
                }
            }
            );
            thread.SetApartmentState(ApartmentState.STA);
            thread.Name = $"PrintBarcode-{stockReceiptDetailIds[0]}";
            threads.Add(thread);
            thread.Start();
        }

        public void PrintBarcodeSerialNumbers(List<int> stockReceiptDetailIds, bool IsViewOnly = true, bool IsDesign = false)
        {

            Thread thread = new Thread(() =>
            {

                var localInventoryDataset = new InventoryDataset();

                this.stockReceiptDetailViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;

                this.stockReceiptDetailViewTableAdapter.ClearBeforeFill = false;
                localInventoryDataset.StockReceiptDetailView.Clear();
                foreach (int stockReceiptDetailId in stockReceiptDetailIds)
                {
                    this.stockReceiptDetailViewTableAdapter.FillByStockReceiptDetailId(localInventoryDataset.StockReceiptDetailView, stockReceiptDetailId);
                }

                string desc = string.Empty;

                string strBarcode = string.Empty;

                InventoryDataset dataSet = new InventoryDataset();

                foreach (DataRow drv in localInventoryDataset.StockReceiptDetailView.Rows)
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

                foreach (DataRow drv in localInventoryDataset.StockReceiptDetailView.Rows)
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

                Enterprise.Reports.xrptBarcodeSerialNumber2 rpt = new Reports.xrptBarcodeSerialNumber2();

                McREAD.Utilities.CFunctions.RestoreReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

                XRBarCode xrBarcode1 = rpt.FindControl("xrBarCode1", true) as XRBarCode;

                XRLabel xrLabel = rpt.FindControl("xrLabelDescription", true) as XRLabel;


                rpt.DataSource = dataSet;

                if (!IsDesign)
                {
                    ReportPrintTool printTool = new ReportPrintTool(rpt);

                    printTool.PrintingSystem.StartPrint += PrintingSystem_StartPrint;

                    if (IsViewOnly && !IsDesign)
                        printTool.ShowRibbonPreviewDialog();

                    if (!IsViewOnly && !IsDesign)
                    {
                        printTool.Print();
                    }

                }
                else
                {
                    ReportDesignTool designTool = new ReportDesignTool(rpt);
                    designTool.ShowRibbonDesignerDialog();
                    if (MessageBox.Show("Do you want to save the Report Template?", "Save Report Template", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)

                        McREAD.Utilities.CFunctions.SaveReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
                }
            }
            );
            thread.SetApartmentState(ApartmentState.STA);
            thread.Name = $"PrintBarcode-{stockReceiptDetailIds[0]}";
            threads.Add(thread);
            thread.Start();
        }

        public void PrintBarcodeSerialNumbers(int documentId, bool IsViewOnly = true, bool IsDesign = false)
        {

            Thread thread = new Thread(() =>
            {

                var localInventoryDataset = new InventoryDataset();

                this.stockReceiptDetailViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;

                this.stockReceiptDetailViewTableAdapter.ClearBeforeFill = false;
                localInventoryDataset.StockReceiptDetailView.Clear();

                this.stockReceiptDetailViewTableAdapter.FillByDocumentId(localInventoryDataset.StockReceiptDetailView, documentId);


                string desc = string.Empty;

                string strBarcode = string.Empty;

                InventoryDataset dataSet = new InventoryDataset();

                foreach (DataRow drv in localInventoryDataset.StockReceiptDetailView.Rows)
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

                foreach (DataRow drv in localInventoryDataset.StockReceiptDetailView.Rows)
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

                Enterprise.Reports.xrptBarcodeSerialNumber2 rpt = new Reports.xrptBarcodeSerialNumber2();

                McREAD.Utilities.CFunctions.RestoreReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

                XRBarCode xrBarcode1 = rpt.FindControl("xrBarCode1", true) as XRBarCode;

                XRLabel xrLabel = rpt.FindControl("xrLabelDescription", true) as XRLabel;


                rpt.DataSource = dataSet;

                if (!IsDesign)
                {
                    ReportPrintTool printTool = new ReportPrintTool(rpt);

                    printTool.PrintingSystem.StartPrint += PrintingSystem_StartPrint;

                    if (IsViewOnly && !IsDesign)
                        printTool.ShowRibbonPreviewDialog();

                    if (!IsViewOnly && !IsDesign)
                    {
                        printTool.Print();
                    }

                }
                else
                {
                    ReportDesignTool designTool = new ReportDesignTool(rpt);
                    designTool.ShowRibbonDesignerDialog();
                    if (MessageBox.Show("Do you want to save the Report Template?", "Save Report Template", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)

                        McREAD.Utilities.CFunctions.SaveReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
                }
            }
            );
            thread.SetApartmentState(ApartmentState.STA);
            thread.Name = $"PrintBarcode-{documentId}";
            threads.Add(thread);
            thread.Start();
        }

        public void PrintBarcodeByStockReceiptDocumentId(int documentId, bool IsViewOnly = true, bool IsDesign = false)
        {

            Thread thread = new Thread(() =>
            {
                var localInventoryDataset = new InventoryDataset();

                this.stockReceiptDetailViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;


                //  PurchaseOrder po = new PurchaseOrder();
                // po = po.Load(purchaseOrderId);
                //this.documentInfoViewTableAdapter.FillByDocumentId(localInventoryDataset.DocumentInfoView, Convert.ToInt32(po.DocumentId));
                //this.pOHeaderViewTableAdapter.FillByPurchaseOrderId(localInventoryDataset.POHeaderView, purchaseOrderId);
                localInventoryDataset.StockReceiptDetailView.Clear();
                this.stockReceiptDetailViewTableAdapter.FillByDocumentId(localInventoryDataset.StockReceiptDetailView, documentId);
                //.purchaseOrderDetailforStockViewTableAdapter.FillByPurchaseOrderDetailsForStockId(localInventoryDataset.PurchaseOrderDetailforStockView, purchaseOrderDetailId);
                string desc = string.Empty;
                string strBarcode = string.Empty;



                InventoryDataset dataSet = new InventoryDataset();

                foreach (DataRow drv in localInventoryDataset.StockReceiptDetailView.Rows)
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

                foreach (DataRow drv in localInventoryDataset.StockReceiptDetailView.Rows)
                {
                    for (int i = 0; i < Convert.ToInt32(drv["QuantityIn"]); i++)
                    {
                        dataSet.StockReceiptDetailView.ImportRow(drv);
                    }
                }

                dataSet.AcceptChanges();

                Enterprise.Reports.xrptBarcodeLabel rpt = new Reports.xrptBarcodeLabel();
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
                // if (localInventoryDataset.StockReceiptDetailView.Count > 5)
                //  rpt.PageSize = new Size(850, 1100);
                // else
                //     rpt.PageSize = new Size(850, 550);

                rpt.DataSource = dataSet;



                if (!IsDesign)
                {
                    ReportPrintTool printTool = new ReportPrintTool(rpt);
                    printTool.PrintingSystem.StartPrint += PrintingSystem_StartPrint;
                    if (IsViewOnly && !IsDesign)
                        printTool.ShowRibbonPreviewDialog();
                    if (!IsViewOnly && !IsDesign)
                    {
                        //printTool.PrintingSystem.StartPrint += PrintingSystem_StartPrint;
                        printTool.Print();
                    }
                }
                else
                {
                    ReportDesignTool designTool = new ReportDesignTool(rpt);
                    designTool.ShowRibbonDesignerDialog();
                    if (MessageBox.Show("Do you want to save the Report Template?", "Save Report Template", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)

                        McREAD.Utilities.CFunctions.SaveReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
                }


            }
            );
            thread.SetApartmentState(ApartmentState.STA);
            thread.Name = $"PrintBarcodeRR-{documentId}";
            threads.Add(thread);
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
                var localInventoryDataset = new InventoryDataset();

                this.stockReceiptHeaderViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                this.stockReceiptDetailViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                this.documentInfoViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;

                this.stockReceiptHeaderViewTableAdapter.FillByDocumentId(localInventoryDataset.StockReceiptHeaderView, DocumentId);
                // this.stockIssuanceHeaderViewTableAdapter.FillByDocumentId(localInventoryDataset.StockIssuanceHeaderView, DocumentId);
                this.stockReceiptDetailViewTableAdapter.FillByDocumentId(localInventoryDataset.StockReceiptDetailView, DocumentId);
                this.documentInfoViewTableAdapter.FillByDocumentId(localInventoryDataset.DocumentInfoView, Convert.ToInt32(DocumentId));

                foreach (DataRow row in localInventoryDataset.StockReceiptDetailView.Rows)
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
                Enterprise.Reports.xrptStockReceipt rpt = new Enterprise.Reports.xrptStockReceipt();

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
                if (localInventoryDataset.StockReceiptDetailView.Count > 5)
                    rpt.PageSize = new Size(850, 1100);
                else
                    rpt.PageSize = new Size(850, 550);
                rpt.DataSource = localInventoryDataset;

                ReportPrintTool printTool = new ReportPrintTool(rpt);
                printTool.Print();
                //ReportDesignTool designTool = new ReportDesignTool(rpt);
                //designTool.ShowDesignerDialog();
            }
            );
                thread.SetApartmentState(ApartmentState.STA);
                thread.Name = $"PrintStockReceipt-{DocumentId.ToString()}";
                threads.Add(thread);
                thread.Start();

            }
        }

        public void PrintPurchaseRequest(int DocumentId, bool IsPreview, bool IsDesign = false, ArrayList preApprovePersonnelIds = null, bool IsSendAsEmail = false, bool IsSuppressPreparedBySignature = false, bool IsSuppressApprovedBySignature = false, Session session = null)
        {
            if (!McREAD.Utilities.MoreFunctions.IsInDesignMode())
            {
                Thread thread = new Thread(() =>
                {

                    var localInventoryDataset = new InventoryDataset();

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

                    this.pRHeaderViewTableAdapter.FillByDocumentId(localInventoryDataset.PRHeaderView, DocumentId);
                    // this.stockIssuanceHeaderViewTableAdapter.FillByDocumentId(localInventoryDataset.StockIssuanceHeaderView, DocumentId);
                    this.pRStockDetailsViewTableAdapter.FillByDocumentId(localInventoryDataset.PRStockDetailsView, DocumentId);
                    this.documentInfoViewTableAdapter.FillByDocumentId(localInventoryDataset.DocumentInfoView, Convert.ToInt32(DocumentId));

                    var docInfoRow = localInventoryDataset.DocumentInfoView.Rows[0];

                    var headerRow = localInventoryDataset.PRHeaderView.Rows[0];

                    PurchaseRequest purchaseRequest = PurchaseRequest.GetByPurchaseRequestId(Convert.ToInt32(headerRow["PurchaseRequestId"]));

                    foreach (DataRow row in localInventoryDataset.PRStockDetailsView.Rows)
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



                    //   Enterprise.Reports.xrptStockDelivery rpt = new Enterprise.Reports.xrptStockDelivery();
                    Enterprise.Reports.xrptPurchaseRequest rpt = new Reports.xrptPurchaseRequest();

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
                    //if (localInventoryDataset.StockReceiptDetailView.Count > 5)
                    //    rpt.PageSize = new Size(850, 1100);
                    //else
                    //    rpt.PageSize = new Size(850, 550);

                    rpt.DataSource = localInventoryDataset;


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

                            printTool.ShowRibbonPreviewDialog();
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
                        designTool.ShowRibbonDesignerDialog();
                        if (MessageBox.Show("Do you want to save the Report Template?", "Save Report Template", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)

                            McREAD.Utilities.CFunctions.SaveReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
                    }

                }
            );
                thread.SetApartmentState(ApartmentState.STA);
                thread.Name = $"PrintPurchaseRequest-{DocumentId.ToString()}";
                threads.Add(thread);
                thread.Start();

            }
        }

        public void PrintDeliveryReceipt(int DocumentId, bool IsPreview, bool IsDesign = false, ArrayList preApprovePersonnelIds = null, bool IsSendAsEmail = false, Session session = null)
        {
            if (!McREAD.Utilities.MoreFunctions.IsInDesignMode())
            {
                Thread thread = new Thread(() =>
            {

                var localInventoryDataset = new InventoryDataset();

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

                this.dRHeaderEntityViewTableAdapter.FillByDocumentId(localInventoryDataset.DRHeaderEntityView, DocumentId);
                // this.stockIssuanceHeaderViewTableAdapter.FillByDocumentId(localInventoryDataset.StockIssuanceHeaderView, DocumentId);
                this.deliveryDetailViewTableAdapter.FillByDocumentId(localInventoryDataset.DeliveryDetailView, DocumentId);
                this.documentInfoViewTableAdapter.FillByDocumentId(localInventoryDataset.DocumentInfoView, Convert.ToInt32(DocumentId));

                var docInfoRow = localInventoryDataset.DocumentInfoView.Rows[0];


                foreach (DataRow row in localInventoryDataset.DeliveryDetailView.Rows)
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



                //   Enterprise.Reports.xrptStockDelivery rpt = new Enterprise.Reports.xrptStockDelivery();
                Enterprise.Reports.xrptDR rpt = new Reports.xrptDR();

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
                //if (localInventoryDataset.StockReceiptDetailView.Count > 5)
                //    rpt.PageSize = new Size(850, 1100);
                //else
                //    rpt.PageSize = new Size(850, 550);
                rpt.DataSource = localInventoryDataset;

                //ReportPrintTool printTool = new ReportPrintTool(rpt);
                //if (IsPreview)
                //    printTool.ShowRibbonPreviewDialog();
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

                        printTool.ShowRibbonPreviewDialog();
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
                    designTool.ShowRibbonDesignerDialog();
                    if (MessageBox.Show("Do you want to save the Report Template?", "Save Report Template", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)

                        McREAD.Utilities.CFunctions.SaveReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
                }

            }
            );
                thread.SetApartmentState(ApartmentState.STA);
                thread.Name = $"PrintDeliveryReceipt-{DocumentId.ToString()}";
                threads.Add(thread);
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

                    var localInventoryDataset = new InventoryDataset();

                    Session session = new Session();

                    this.dRHeaderEntityViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                    this.deliveryDetailViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                    this.documentInfoViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;


                    this.dRHeaderEntityViewTableAdapter.FillByDocumentId(localInventoryDataset.DRHeaderEntityView, DocumentId);
                    // this.stockIssuanceHeaderViewTableAdapter.FillByDocumentId(localInventoryDataset.StockIssuanceHeaderView, DocumentId);
                    this.deliveryDetailViewTableAdapter.FillByDocumentId(localInventoryDataset.DeliveryDetailView, DocumentId);
                    this.documentInfoViewTableAdapter.FillByDocumentId(localInventoryDataset.DocumentInfoView, Convert.ToInt32(DocumentId));
                    int lastPackageId = 0;
                    PackageAlias aliasUoM = null;

                    foreach (DataRow row in localInventoryDataset.DeliveryDetailView.Rows)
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

                    Enterprise.Reports.xrptCommercialStockDelivery rpt = new Enterprise.Reports.xrptCommercialStockDelivery();
                    McREAD.Utilities.CFunctions.RestoreReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
                    rpt.ScriptsSource = string.Empty;
                    XRLabel consigneeAddress = rpt.FindControl("xrLabelConsigneeAddress", true) as XRLabel;

                    if (consigneeAddress != null)
                    {
                        DataRow drHeaderRow = localInventoryDataset.DRHeaderEntityView[0] as DataRow;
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
                    //if (localInventoryDataset.StockReceiptDetailView.Count > 5)
                    //    rpt.PageSize = new Size(850, 1100);
                    //else
                    //    rpt.PageSize = new Size(850, 550);
                    rpt.DataSource = localInventoryDataset;

                    rpt.CreateDocument();
                    int pageCount = 0;
                    for (int i = 0; i < rpt.PrintingSystem.Pages.Count; i++)
                    {
                        if (i > 0) // page index is zero-based, so 1 = 2nd page
                            rpt.PrintingSystem.Pages[i].AssignWatermark(new PageWatermark
                            {
                                Image = Image.FromFile(rpt.GetPictureWatermarkPath(imageName: "CommercialDR.jpg", isNew: true, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, NetworkFolder: Enterprise.Controls.Globals.NetworkFolder)),
                                ImageTransparency = 0,
                                ShowBehind = true,
                                ImageAlign = ContentAlignment.BottomCenter,
                                ImageTiling = false,
                                ImageViewMode = ImageViewMode.Stretch,
                                ImagePosition = WatermarkPosition.Behind
                            });
                    }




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
                        if (MessageBox.Show("Do you want to save the Report Template?", "Save Report Template", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)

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
                threads.Add(thread);
                thread.Start();
            }
        }


        Dictionary<int, List<int>> pageItemIds = new Dictionary<int, List<int>>();
        Dictionary<int, List<DataRow>> pageItemMap = new Dictionary<int, List<DataRow>>();

        public void PreviewUnsavedCommercialDeliveryReceipt(DataTable dataTable, int customerId, bool IsPreview, bool IsDesign = false, ArrayList preApprovePersonnelIds = null, bool IsSendAsEmail = false, bool IsRemovePictureWaterMark = true, bool IsPrintPriceInfo = true)
        {
            if (!McREAD.Utilities.MoreFunctions.IsInDesignMode())
            {
                Thread thread = new Thread(() =>
                {

                    try
                    {


                        var localInventoryDataset = new InventoryDataset();

                        localInventoryDataset.Merge(dataTable);
                        Session session = new Session();
                        Customer customer = null;
                        ContactInfo contactInfo = null;

                        customer = Customer.GetByCustomerId(customerId, session: session);
                        if (customer != null)
                            if (customer.ContactInfoId != null)
                                contactInfo = ContactInfo.GetByContactInfoId((int)customer.ContactInfoId, session: session);

                        //this.dRHeaderEntityViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                        //this.deliveryDetailViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                        //this.documentInfoViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;


                        //this.dRHeaderEntityViewTableAdapter.FillByDocumentId(localInventoryDataset.DRHeaderEntityView, DocumentId);
                        //// this.stockIssuanceHeaderViewTableAdapter.FillByDocumentId(localInventoryDataset.StockIssuanceHeaderView, DocumentId);
                        //this.deliveryDetailViewTableAdapter.FillByDocumentId(localInventoryDataset.DeliveryDetailView, DocumentId);
                        //this.documentInfoViewTableAdapter.FillByDocumentId(localInventoryDataset.DocumentInfoView, Convert.ToInt32(DocumentId));



                        int lastPackageId = 0;
                        PackageAlias aliasUoM = null;

                        foreach (DataRow row in localInventoryDataset.Tables["StockTransactionDetail"].Rows)
                        {
                            if (!Convert.IsDBNull(row["PackageId"]))
                                if (!Convert.ToInt32(row["PackageId"]).Equals(lastPackageId))
                                    aliasUoM = PackageAlias.GetByPackageIdAndHostBranchId(Convert.ToInt32(row["PackageId"]), Convert.ToInt32(Enterprise.Controls.Globals.DefaultBranch.BranchId), session: session);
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

                        Enterprise.Reports.xrptCommercialStockDelivery rpt = new Enterprise.Reports.xrptCommercialStockDelivery();
                        McREAD.Utilities.CFunctions.RestoreReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
                        rpt.ScriptsSource = string.Empty;
                        rpt.DataSource = localInventoryDataset;
                        rpt.DataMember = "StockTransactionDetail";


                        XRTableCell cellOrderNumber = rpt.FindControl("xrTableCellDeliveryDetailId", true) as XRTableCell;
                        if (cellOrderNumber != null)
                        {
                            cellOrderNumber.DataBindings.Clear();
                            cellOrderNumber.ExpressionBindings.Clear();
                            cellOrderNumber.ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "Text", "[OrderNumber]"));
                            //cellOrderNumber.ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "Tag", "[OrderNumber]"));
                            cellOrderNumber.WidthF = 0f;         // Collapse so it doesn’t consume space
                            cellOrderNumber.ForeColor = Color.White; // Optional: “invisible” on white paper
                            cellOrderNumber.Borders = DevExpress.XtraPrinting.BorderSide.None;
                            cellOrderNumber.Visible = true;
                        }


                        XRTableCell cellDesc = rpt.FindControl("xrTableCellDescription", true) as XRTableCell;
                        if (cellDesc != null)
                        {
                            cellDesc.DataBindings.Clear();
                            cellDesc.ExpressionBindings.Clear();
                            cellDesc.ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "Text", "[Description]"));
                        }

                        XRTableCell cellQty = rpt.FindControl("xrTableCellQuantity", true) as XRTableCell;
                        if (cellQty != null)
                        {
                            cellQty.DataBindings.Clear();
                            cellQty.ExpressionBindings.Clear();
                            cellQty.ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "Text", "[Quantity]"));
                            cellQty.ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "Tag", "FormatDigit"));
                        }


                        XRTableCell cellUOM = rpt.FindControl("xrTableCellUOM", true) as XRTableCell;
                        if (cellUOM != null)
                        {
                            cellUOM.DataBindings.Clear();
                            cellUOM.ExpressionBindings.Clear();
                            cellUOM.ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "Text", "[UnitOfrMeasure]"));
                        }


                        XRTableCell cellUnitPrice = rpt.FindControl("xrTableCellUnitPrice", true) as XRTableCell;
                        if (cellUnitPrice != null)
                        {
                            cellUnitPrice.DataBindings.Clear();
                            cellUnitPrice.ExpressionBindings.Clear();
                            cellUnitPrice.ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "Text", "[UnitPrice]"));
                            cellUnitPrice.TextFormatString = "{0:n2}"; // 2 decimal places
                        }

                        XRTableCell cellTotalPrice = rpt.FindControl("xrTableCellTotalPrice", true) as XRTableCell;
                        if (cellTotalPrice != null)
                        {
                            cellTotalPrice.DataBindings.Clear();
                            cellTotalPrice.ExpressionBindings.Clear();
                            cellTotalPrice.ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "Text", "[TotalPrice]"));
                            cellTotalPrice.TextFormatString = "{0:n2}"; // 2 decimal places
                        }



                        XRLabel consigneeName = rpt.FindControl("xrLabelConsigneeName", true) as XRLabel;

                        if (consigneeName != null)
                        {
                            consigneeName.Text = customer != null ? customer.CustomerName : string.Empty;
                        }


                        XRLabel DRDate = rpt.FindControl("xrLabelDRDate", true) as XRLabel;

                        if (DRDate != null)
                        {
                            DRDate.DataBindings.Clear();
                            DRDate.ExpressionBindings.Clear();
                            //DRDate.ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "Text", "FormatDateTime([DocDate], 'MM/dd/yyyy')"));

                        }

                        XRLabel consigneeAddress = rpt.FindControl("xrLabelConsigneeAddress", true) as XRLabel;

                        if (consigneeAddress != null)
                        {
                            // DataRow drHeaderRow = localInventoryDataset.DRHeaderEntityView[0] as DataRow;
                            //consigneeAddress.Text = drHeaderRow["Address1"].ToString();
                            if (contactInfo != null)
                                consigneeAddress.Text = contactInfo.Address1 != null ? contactInfo.Address1 : string.Empty;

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

                        var preparedByPersonnel = Enterprise.Controls.Globals.LoggedPersonnel; // Personnel.GetByPersonnelId((int)(DocumentLog.GetByDocumentId(DocumentId).CreatedBy));
                        // var receivedByPersonnel = Personnel.GetByPersonnelId((int)drHeader.StockReceivedBy);
                        XRLabel preparedByName = rpt.FindControl("xrLabelPreparedBy", true) as XRLabel;
                        if (preparedByName != null)
                            preparedByName.Text = preparedByPersonnel.FullNameWithMiddleInitial();
                        rpt.preparedBy = preparedByPersonnel;

                        XRLabel SalesPerson = rpt.FindControl("xrLabelSalesPerson", true) as XRLabel;
                        if (SalesPerson != null)
                        {

                        }

                        XRLabel TotalPrice = rpt.FindControl("xrLabelTotalPrice", true) as XRLabel;
                        if (TotalPrice != null)
                        {

                            decimal total = localInventoryDataset.Tables["StockTransactionDetail"].AsEnumerable()
                           .Sum(row => row.Field<decimal?>("TotalPriceTaxIncluded") ?? 0m);

                            TotalPrice.DataBindings.Clear();
                            TotalPrice.ExpressionBindings.Clear();
                            TotalPrice.ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "Text", "sumSum([TotalPriceTaxIncluded])"));
                        }

                        Enterprise.Types.GeneratedTypes.XPO.Delivery dr = null; // Enterprise.Types.GeneratedTypes.XPO.Delivery.GetByDocumentId(DocumentId);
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


                        rpt.CreateDocument();


                        // rpt.PrintingSystem.AfterBuildPages += (s, e) =>
                        //{
                        for (int pageIndex = 0; pageIndex < rpt.Pages.Count; pageIndex++)
                        {
                            PSPage page = (PSPage)rpt.Pages[pageIndex];
                            pageItemIds[pageIndex] = new List<int>();
                            pageItemMap[pageIndex] = new List<DataRow>();
                            //Console.WriteLine($"Page {pageIndex + 1} contains {page.Bricks.Count} root bricks");

                            foreach (var brick in page.Bricks)
                            {
                                //ParseDetailBricks(brick, pageIndex);
                                CollectItemBricks(brick, pageItemMap[pageIndex], localInventoryDataset);

                                CollectHiddenIds(brick, pageItemIds[pageIndex]);

                            }
                        }
                        // };


                        var map = BuildPageToDetailMap(rpt);

                        foreach (var kvp in map)
                        {
                            Console.WriteLine($"Page {kvp.Key}: {string.Join(",", kvp.Value)}");
                        }

                        var pageTexts = ExtractPageTexts(rpt);

                        foreach (var kvp in pageTexts)
                        {
                            Console.WriteLine($"--- Page {kvp.Key} ---");
                            foreach (var txt in kvp.Value)
                                Console.WriteLine(txt);
                        }

                        //for (int pageIndex = 0; pageIndex < rpt.Pages.Count; pageIndex++)
                        //{
                        //    pageItemIds[pageIndex] = new List<int>();
                        //    PSPage page =(PSPage) rpt.Pages[pageIndex];
                        //    pageItemMap[pageIndex] = new List<DataRow>();


                        //    foreach (var brick in page.Bricks)
                        //    {
                        //        CollectItemBricks(brick, pageItemMap[pageIndex], localInventoryDataset);

                        //        CollectHiddenIds(brick, pageItemIds[pageIndex]);
                        //    }
                        //}




                        //if (localInventoryDataset.StockReceiptDetailView.Count > 5)
                        //    rpt.PageSize = new Size(850, 1100);
                        //else
                        //    rpt.PageSize = new Size(850, 550);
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
                            if (MessageBox.Show("Do you want to save the Report Template?", "Save Report Template", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)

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
                //thread.Name = $"PrintCDR-{DocumentId}";
                threads.Add(thread);
                thread.Start();
            }
        }

        public static (string fitsOnPage, string remainder) SplitTextForPage(
    string fullText,
    Font font,
    float cellWidth,
    float availableHeight)
        {
            if (string.IsNullOrEmpty(fullText))
                return (string.Empty, string.Empty);

            using (Bitmap bmp = new Bitmap(1, 1))
            using (Graphics g = Graphics.FromImage(bmp))
            {
                StringFormat sf = new StringFormat(StringFormatFlags.LineLimit);

                // Measure how many characters fit in given rectangle
                int charsFitted, linesFilled;
                SizeF layoutSize = new SizeF(cellWidth, availableHeight);

                g.MeasureString(fullText, font, layoutSize, sf, out charsFitted, out linesFilled);

                if (charsFitted >= fullText.Length)
                {
                    // whole text fits
                    return (fullText, string.Empty);
                }

                string firstPart = fullText.Substring(0, charsFitted);
                string remainder = fullText.Substring(charsFitted);

                return (firstPart, remainder);
            }
        }



        private void ParseDetailBricks(DevExpress.XtraPrinting.Brick brick, int pageIndex)
        {
            if (brick == null) return;

            // If it's a TextBrick from a Detail row
            if (brick is DevExpress.XtraPrinting.TextBrick tb)
            {
                string text = tb.Text?.Trim();
                if (!string.IsNullOrEmpty(text))
                {
                    Console.WriteLine($"Page {pageIndex + 1} → Brick: {text}");
                    // Here you could map back to a hidden ID cell
                }
            }

            // Recurse into children
            if (brick.Bricks != null)
            {
                foreach (var child in brick.Bricks)
                    ParseDetailBricks(child, pageIndex);
            }
        }
        private void CollectItemBricks(Brick brick, List<DataRow> pageRows, InventoryDataset dataset)
        {
            if (brick == null) return;

            // Check if this brick corresponds to an item row
            if (brick is TextBrick textBrick)
            {
                if (textBrick.Tag != null && textBrick.Tag.ToString() == "Description")
                {
                    string text = textBrick.Text?.Trim();
                    if (!string.IsNullOrEmpty(text))
                    {
                        // Try to match to dataset row by Description
                        var row = dataset.Tables["StockTransactionDetail"].Rows
                                       .Cast<DataRow>()
                                       .FirstOrDefault(r => r["Description"].ToString().StartsWith(text));
                        if (row != null && !pageRows.Contains(row))
                            pageRows.Add(row);
                    }
                }
            }

            // Recurse into children
            if (brick.Bricks != null)
            {
                foreach (var child in brick.Bricks)
                {
                    CollectItemBricks(child, pageRows, dataset);
                }
            }
        }

        private void CollectHiddenIds(DevExpress.XtraPrinting.Brick brick, List<int> pageIds)
        {
            if (brick == null) return;

            if (brick is DevExpress.XtraPrinting.TextBrick tb)
            {
                if (tb.Tag != null && tb.Tag.ToString() == "DetailId")
                {
                    if (int.TryParse(tb.Text, out int detailId))
                    {
                        // Only collect if it looks like our hidden ID
                        if (!pageIds.Contains(detailId))
                            pageIds.Add(detailId);
                    }
                }
            }

            if (brick.Bricks != null)
            {
                foreach (var child in brick.Bricks)
                {
                    CollectHiddenIds(child, pageIds);
                }
            }
        }
        private void CollectTexts(DevExpress.XtraPrinting.Brick brick, List<string> texts)
        {
            if (brick == null) return;

            if (brick is DevExpress.XtraPrinting.TextBrick tb)
            {
                if (!string.IsNullOrWhiteSpace(tb.Text))
                {
                    texts.Add(tb.Text);
                }
            }

            if (brick.Bricks != null)
            {
                foreach (var child in brick.Bricks)
                    CollectTexts(child, texts);
            }
        }

        public Dictionary<int, List<string>> ExtractPageTexts(XtraReport rpt)
        {
            var result = new Dictionary<int, List<string>>();
            //rpt.CreateDocument();

            for (int pageIndex = 0; pageIndex < rpt.Pages.Count; pageIndex++)
            {
                var textsOnPage = new List<string>();
                foreach (var brick in ((PSPage)rpt.Pages[pageIndex]).Bricks)
                {
                    CollectTexts(brick, textsOnPage);
                }

                result[pageIndex + 1] = textsOnPage;
            }

            return result;
        }


        private void CollectDetailIds(DevExpress.XtraPrinting.Brick brick, HashSet<int> ids)
        {
            if (brick == null) return;

            if (brick is DevExpress.XtraPrinting.TextBrick tb)
            {
                // Our hidden ID cell produces only numeric values
                if (int.TryParse(tb.Text, out int detailId))
                {
                    ids.Add(detailId);
                }
            }

            if (brick.Bricks != null)
            {
                foreach (var child in brick.Bricks)
                    CollectDetailIds(child, ids);
            }
        }

        public Dictionary<int, List<int>> BuildPageToDetailMap(XtraReport rpt)
        {
            var result = new Dictionary<int, List<int>>();

            //rpt.CreateDocument(); // forces pagination

            for (int pageIndex = 0; pageIndex < rpt.Pages.Count; pageIndex++)
            {
                PSPage page = (PSPage)rpt.Pages[pageIndex];
                var idsOnPage = new HashSet<int>(); // prevents duplicate spill-over counts

                foreach (var brick in page.Bricks)
                {
                    CollectDetailIds(brick, idsOnPage);
                }

                result[pageIndex + 1] = idsOnPage.ToList(); // +1 for human-readable page numbers
            }

            return result;
        }


        public void PrintSalesOrder(int DocumentId, bool IsPreview, bool IsDesign = false, ArrayList preApprovePersonnelIds = null, bool IsSendAsEmail = false, bool IsRemovePictureWaterMark = true)
        {
            if (!McREAD.Utilities.MoreFunctions.IsInDesignMode())
            {

                Thread thread = new Thread(() =>
                {
                    try
                    {
                        var localInventoryDataset = new InventoryDataset();

                        Session session = new Session();

                        this.salesOrderHeaderViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                        this.salesOrderDetailViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                        this.documentInfoViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;

                        this.salesOrderHeaderViewTableAdapter.FillByDocumentId(localInventoryDataset.SalesOrderHeaderView, DocumentId);
                        // this.stockIssuanceHeaderViewTableAdapter.FillByDocumentId(localInventoryDataset.StockIssuanceHeaderView, DocumentId);
                        this.salesOrderDetailViewTableAdapter.FillByDocumentId(localInventoryDataset.SalesOrderDetailView, DocumentId);
                        this.documentInfoViewTableAdapter.FillByDocumentId(localInventoryDataset.DocumentInfoView, Convert.ToInt32(DocumentId));
                        // if Sales doc Exist
                        if (localInventoryDataset.SalesOrderHeaderView.Rows.Count > 0)
                        {
                            string strRefDoc = "";
                            int lastPackageId = 0;
                            PackageAlias aliasUoM = null;

                            foreach (DataRow row in localInventoryDataset.SalesOrderDetailView.Rows)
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


                            if (!Convert.IsDBNull(localInventoryDataset.SalesOrderHeaderView.Rows[0]["ReferenceDoc2"]))
                            {
                                localInventoryDataset.SalesOrderHeaderView.Rows[0]["ReferenceDoc2"] += "/" + strRefDoc;
                            }
                            else
                            {
                                localInventoryDataset.SalesOrderHeaderView.Rows[0]["ReferenceDoc2"] += strRefDoc;
                            }

                            Enterprise.Reports.xrptSalesOrder2 rpt = new xrptSalesOrder2();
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


                            //XRLabel xrTotalPriceTaxExcluded = rpt.FindControl("xrLabelTotalPriceTaxExcluded", true) as XRLabel;
                            //XRLabel xrTotalPriceTaxIncluded = rpt.FindControl("xrLabelTotalPriceTaxIncluded", true) as XRLabel;
                            //XRLabel xrVATBeforeDiscount = rpt.FindControl("xrLabelVATBeforeDiscount", true) as XRLabel;
                            //XRLabel xrVATAfterDiscount = rpt.FindControl("xrLabelVATAfterDiscount", true) as XRLabel;
                            //XRLabel xrTotalDiscount = rpt.FindControl("xrLabelTotalDiscount", true) as XRLabel;
                            //XRLabel xrAmountDue = rpt.FindControl("xrLabelAmountDue", true) as XRLabel;
                            //XRLabel xrNetSales = rpt.FindControl("xrLabelNetSales", true) as XRLabel;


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

                                XRLabel xrBuyerName = rpt.FindControl("xrLabelBuyerName", true) as XRLabel;
                                if (xrBuyerName != null)
                                    xrBuyerName.Text = entityInfo.EntityName;
                                XRLabel xrBuyerAddress = rpt.FindControl("xrLabelBuyerAddress", true) as XRLabel;

                                if (xrBuyerAddress != null)
                                {
                                    if (entityInfo.ContactInfo != null)
                                        xrBuyerAddress.Text = entityInfo.ContactInfo.Address1;
                                }

                                XRLabel xrBusinessStyle = rpt.FindControl("xrLabelBusinessStyle", true) as XRLabel;
                                if (xrBusinessStyle != null)
                                    xrBusinessStyle.Text = entityInfo.BusinessStyle;

                                XRLabel xrBuyerTIN = rpt.FindControl("xrLabelBuyerTIN", true) as XRLabel;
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
                            //if (localInventoryDataset.StockReceiptDetailView.Count > 5)
                            //    rpt.PageSize = new Size(850, 1100);
                            //else
                            //    rpt.PageSize = new Size(850, 550);
                            rpt.DataSource = localInventoryDataset;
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
                                if (MessageBox.Show("Do you want to save the Report Template?", "Save Report Template", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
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
                threads.Add(thread);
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

                    var localInventoryDataset = new InventoryDataset();

                    this.salesHeaderViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                    this.salesViewByStockItemTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                    this.documentInfoViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;

                    this.salesHeaderViewTableAdapter.FillByDocumentId(localInventoryDataset.SalesHeaderView, DocumentId);
                    // this.stockIssuanceHeaderViewTableAdapter.FillByDocumentId(localInventoryDataset.StockIssuanceHeaderView, DocumentId);
                    this.salesViewByStockItemTableAdapter.FillByDocumentId(localInventoryDataset.SalesViewByStockItem, DocumentId);
                    this.documentInfoViewTableAdapter.FillByDocumentId(localInventoryDataset.DocumentInfoView, Convert.ToInt32(DocumentId));
                    // if Sales doc Exist
                    if (localInventoryDataset.SalesHeaderView.Rows.Count > 0)
                    {
                        string strRefDoc = "";
                        int lastPackageId = 0;
                        PackageAlias aliasUoM = null;
                        foreach (DataRow row in localInventoryDataset.SalesViewByStockItem.Rows)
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


                        if (!Convert.IsDBNull(localInventoryDataset.SalesHeaderView.Rows[0]["ReferenceDoc2"]))
                        {
                            localInventoryDataset.SalesHeaderView.Rows[0]["ReferenceDoc2"] += "/" + strRefDoc;
                        }
                        else
                        {
                            localInventoryDataset.SalesHeaderView.Rows[0]["ReferenceDoc2"] += strRefDoc;
                        }

                        Enterprise.Reports.xrptChargeInvoice rpt = new xrptChargeInvoice();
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
                                if (entityInfo.ContactInfo != null)
                                    if (entityInfo.ContactInfo.Address1 != null)
                                        xrBuyerAddress.Text = entityInfo.ContactInfo.Address1;
                            }
                            if (xrBusinessStyle != null)
                                if (entityInfo.BusinessStyle != null)
                                    xrBusinessStyle.Text = entityInfo.BusinessStyle;
                            if (xrBuyerTIN != null)
                                if (entityInfo.TIN != null)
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
                        rpt.ScriptsSource = string.Empty;
                        rpt.DataSource = localInventoryDataset;
                        rpt.CreateDocument();

                        for (int i = 0; i < rpt.PrintingSystem.Pages.Count; i++)
                        {
                            if (i > 0) // page index is zero-based, so 1 = 2nd page
                                rpt.PrintingSystem.Pages[i].AssignWatermark(new PageWatermark
                                {
                                    Image = Image.FromFile(rpt.GetPictureWatermarkPath(imageName: "ChargeInvoice.jpg", isNew: true, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, NetworkFolder: Enterprise.Controls.Globals.NetworkFolder)),
                                    ImageTransparency = 0,
                                    ShowBehind = true,
                                    ImageAlign = ContentAlignment.BottomCenter,
                                    ImageTiling = false,
                                    ImageViewMode = ImageViewMode.Stretch,
                                    ImagePosition = WatermarkPosition.Behind
                                });
                        }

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
                            if (MessageBox.Show("Do you want to save the Report Template?", "Save Report Template", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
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
                threads.Add(thread);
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

                    var localInventoryDataset = new InventoryDataset();

                    this.salesHeaderViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                    this.salesViewByStockItemTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                    this.documentInfoViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;

                    this.salesHeaderViewTableAdapter.FillByDocumentId(localInventoryDataset.SalesHeaderView, DocumentId);
                    // this.stockIssuanceHeaderViewTableAdapter.FillByDocumentId(localInventoryDataset.StockIssuanceHeaderView, DocumentId);
                    this.salesViewByStockItemTableAdapter.FillByDocumentId(localInventoryDataset.SalesViewByStockItem, DocumentId);
                    this.documentInfoViewTableAdapter.FillByDocumentId(localInventoryDataset.DocumentInfoView, Convert.ToInt32(DocumentId));
                    // if Sales doc Exist
                    if (localInventoryDataset.SalesHeaderView.Rows.Count > 0)
                    {
                        string strRefDoc = "";
                        int lastPackageId = 0;
                        PackageAlias aliasUoM = null;
                        foreach (DataRow row in localInventoryDataset.SalesViewByStockItem.Rows)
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


                        if (!Convert.IsDBNull(localInventoryDataset.SalesHeaderView.Rows[0]["ReferenceDoc2"]))
                        {
                            localInventoryDataset.SalesHeaderView.Rows[0]["ReferenceDoc2"] += "/" + strRefDoc;
                        }
                        else
                        {
                            localInventoryDataset.SalesHeaderView.Rows[0]["ReferenceDoc2"] += strRefDoc;
                        }

                        Enterprise.Reports.xrptChargeInvoice rpt = new xrptChargeInvoice();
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
                        //if (localInventoryDataset.StockReceiptDetailView.Count > 5)
                        //    rpt.PageSize = new Size(850, 1100);
                        //else
                        //    rpt.PageSize = new Size(850, 550);
                        rpt.DataSource = localInventoryDataset;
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
                            if (MessageBox.Show("Do you want to save the Report Template?", "Save Report Template", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)

                                McREAD.Utilities.CFunctions.SaveReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
                        }
                        //ReportDesignTool designTool = new ReportDesignTool(rpt);
                        //designTool.ShowDesignerDialog();
                    }
                }
            );

                thread.SetApartmentState(ApartmentState.STA);
                thread.Name = $"PrintChargeInvoice-{DocumentId}";
                threads.Add(thread);
                thread.Start();
            }
        }

        public void PrintCashSalesInvoice(int DocumentId, bool IsPreview, bool IsDesign = false, ArrayList preApprovePersonnelIds = null, bool IsSendAsEmail = false, bool IsRemovePictureWaterMark = false)
        {
            if (!McREAD.Utilities.MoreFunctions.IsInDesignMode())
            {

                Thread thread = new Thread(async () =>
            {
                var localInventoryDataset = new InventoryDataset();

                //this.salesHeaderViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                //this.salesViewByStockItemTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                //this.documentInfoViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;


                //this.salesHeaderViewTableAdapter.FillByDocumentId(localInventoryDataset.SalesHeaderView, DocumentId);
                //// this.stockIssuanceHeaderViewTableAdapter.FillByDocumentId(localInventoryDataset.StockIssuanceHeaderView, DocumentId);
                //this.salesViewByStockItemTableAdapter.FillByDocumentId(localInventoryDataset.SalesViewByStockItem, DocumentId);
                //this.documentInfoViewTableAdapter.FillByDocumentId(localInventoryDataset.DocumentInfoView, Convert.ToInt32(DocumentId));

                using (UnitOfWork uow = new UnitOfWork())
                {
                    await Enterprise.Controls.Globals.CopyToDataSetAsync<InventoryDataset>(viewName: "DocumentInfoView", whereClause: $"DocumentId={DocumentId}", dataSet: localInventoryDataset, session: uow);

                    await Enterprise.Controls.Globals.CopyToDataSetAsync<InventoryDataset>(viewName: "SalesHeaderView", whereClause: $"DocumentId={DocumentId}", dataSet: localInventoryDataset, session: uow);

                    await Enterprise.Controls.Globals.CopyToDataSetAsync<InventoryDataset>(viewName: "SalesViewByStockItem", whereClause: $"DocumentId={DocumentId}", dataSet: localInventoryDataset, session: uow);
                }

                foreach (DataRow row in localInventoryDataset.SalesViewByStockItem.Rows)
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
                Enterprise.Reports.xrptCashSalesInvoice rpt = new xrptCashSalesInvoice();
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
                //if (localInventoryDataset.StockReceiptDetailView.Count > 5)
                //    rpt.PageSize = new Size(850, 1100);
                //else
                //    rpt.PageSize = new Size(850, 550);
                rpt.DataSource = localInventoryDataset;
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
                    if (MessageBox.Show("Do you want to save the Report Template?", "Save Report Template", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)

                        McREAD.Utilities.CFunctions.SaveReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
                }
                //ReportDesignTool designTool = new ReportDesignTool(rpt);
                //designTool.ShowDesignerDialog();
            }
            );
                thread.SetApartmentState(ApartmentState.STA);
                thread.Name = $"PrintCSI-{DocumentId}";
                threads.Add(thread);
                thread.Start();
            }
        }

        public void PreviewStockReceipt(int DocumentId)
        {
            if (!McREAD.Utilities.MoreFunctions.IsInDesignMode())
            {
                Thread thread = new Thread(() =>
            {
                var localInventoryDataset = new InventoryDataset();

                // var stockReceipt = StockReceipt.GetByDocumentId(DocumentId);
                DocumentInfoView rrDocLog = DocumentInfoView.GetByDocumentId(DocumentId);

                this.documentInfoViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                this.stockReceiptHeaderViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                this.stockReceiptDetailViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;


                this.documentInfoViewTableAdapter.FillByDocumentId(localInventoryDataset.DocumentInfoView, Convert.ToInt32(DocumentId));

                DocumentInfoView docInfoRow = DocumentInfoView.GetByDocumentId(DocumentId);
                localInventoryDataset.StockReceiptDetailView.Clear();
                this.stockReceiptHeaderViewTableAdapter.FillByDocumentId(localInventoryDataset.StockReceiptHeaderView, DocumentId);

                DataRow rrHeader = null;
                if (localInventoryDataset.StockReceiptHeaderView.Rows.Count == 1)
                    rrHeader = localInventoryDataset.StockReceiptHeaderView.Rows[0] as DataRow;

                // this.stockIssuanceHeaderViewTableAdapter.FillByDocumentId(localInventoryDataset.StockIssuanceHeaderView, DocumentId);
                this.stockReceiptDetailViewTableAdapter.FillByDocumentId(localInventoryDataset.StockReceiptDetailView, DocumentId);

                foreach (DataRow row in localInventoryDataset.StockReceiptDetailView.Rows)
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

                Enterprise.Reports.xrptStockReceipt rpt = new xrptStockReceipt();// XtraReportStockReceipt();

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
                    if (localInventoryDataset.StockReceiptDetailView.Count > 5)
                        rpt.PageSize = new Size(850, 1100);
                    else
                        rpt.PageSize = new Size(850, 550);
                }

                rpt.DataSource = localInventoryDataset;


                ReportPrintTool printTool = new ReportPrintTool(rpt);
                printTool.PreviewForm.Tag = rrDocLog.DocNo;
                printTool.PreviewForm.FormClosed += new FormClosedEventHandler(PreviewForm_FormClosed);

                // Override the Send Pdf command.
                var commHandler = new Enterprise.Controls.Reports.MyCommandHandler();

                commHandler.DocLog = rrDocLog;
                commHandler.contactName = string.Empty;
                printTool.PrintingSystem.AddCommandHandler(commHandler);
                printTool.ShowRibbonPreviewDialog();

            });

                thread.SetApartmentState(ApartmentState.STA);
                thread.Name = $"PrintRR-{DocumentId}";
                threads.Add(thread);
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
                    var localInventoryDataset = new InventoryDataset();

                    this.documentInfoViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                    this.salesReturnHeaderViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                    this.salesReturnDetailViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;

                    // var salesReturn = SalesReturn.GetByDocumentId(DocumentId);
                    DocumentInfoView rrDocLog = DocumentInfoView.GetByDocumentId(DocumentId);

                    this.documentInfoViewTableAdapter.FillByDocumentId(localInventoryDataset.DocumentInfoView, Convert.ToInt32(DocumentId));

                    DocumentInfoView docInfoRow = DocumentInfoView.GetByDocumentId(DocumentId);
                    localInventoryDataset.SalesReturnDetailView.Clear();
                    this.salesReturnHeaderViewTableAdapter.FillByDocumentId(localInventoryDataset.SalesReturnHeaderView, DocumentId);

                    DataRow rrHeader = null;
                    if (localInventoryDataset.SalesReturnHeaderView.Rows.Count == 1)
                        rrHeader = localInventoryDataset.SalesReturnHeaderView.Rows[0] as DataRow;

                    // this.stockIssuanceHeaderViewTableAdapter.FillByDocumentId(localInventoryDataset.StockIssuanceHeaderView, DocumentId);
                    this.salesReturnDetailViewTableAdapter.FillByDocumentId(localInventoryDataset.SalesReturnDetailView, DocumentId);

                    foreach (DataRow row in localInventoryDataset.SalesReturnDetailView.Rows)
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

                    Enterprise.Reports.xrptSalesReturn2 rpt = new Reports.xrptSalesReturn2();// XtraReportSalesReturn();

                    bool IsExistCustommizedRpt = McREAD.Utilities.CFunctions.RestoreReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

                    rpt.BindLoadedReport();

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
                        if (localInventoryDataset.SalesReturnDetailView.Count > 5)
                            rpt.PageSize = new Size(850, 1100);
                        else
                            rpt.PageSize = new Size(850, 550);
                    }

                    rpt.DataSource = localInventoryDataset;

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
                            printTool.ShowRibbonPreviewDialog();
                        else
                            printTool.Print();
                    }
                    else
                    {
                        ReportDesignTool designTool = new ReportDesignTool(rpt);
                        designTool.ShowRibbonDesignerDialog();
                        if (MessageBox.Show("Do you want to save the Report Template?", "Save Report Template", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                            McREAD.Utilities.CFunctions.SaveReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
                    }

                });
                thread.SetApartmentState(ApartmentState.STA);
                thread.Name = $"PrintRR-{DocumentId}";
                threads.Add(thread);
                thread.Start();

                //ReportDesignTool designTool = new ReportDesignTool(rpt);
                //designTool.ShowDesignerDialog();

            }
        }

        public async Task DesignDeliveryReceipt(int DocumentId)
        {
            if (!McREAD.Utilities.MoreFunctions.IsInDesignMode())
            {
                var localInventoryDataset = new InventoryDataset();


                using (UnitOfWork uow = new UnitOfWork())
                {
                    await Enterprise.Controls.Globals.CopyToDataSetAsync<InventoryDataset>(viewName: "DocumentInfoView", whereClause: $"DocumentId={DocumentId}", dataSet: localInventoryDataset, session: uow);

                    await Enterprise.Controls.Globals.CopyToDataSetAsync<InventoryDataset>(viewName: "DRHeaderEntityView", whereClause: $"DocumentId={DocumentId}", dataSet: localInventoryDataset, session: uow);

                    await Enterprise.Controls.Globals.CopyToDataSetAsync<InventoryDataset>(viewName: "DeliveryDetailView", whereClause: $"DocumentId={DocumentId}", dataSet: localInventoryDataset, session: uow);

                }


                //this.dRHeaderEntityViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                //this.deliveryDetailViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                //this.documentInfoViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;

                //this.dRHeaderEntityViewTableAdapter.FillByDocumentId(localInventoryDataset.DRHeaderEntityView, DocumentId);
                //// this.stockIssuanceHeaderViewTableAdapter.FillByDocumentId(localInventoryDataset.StockIssuanceHeaderView, DocumentId);
                //this.deliveryDetailViewTableAdapter.FillByDocumentId(localInventoryDataset.DeliveryDetailView, DocumentId);
                //this.documentInfoViewTableAdapter.FillByDocumentId(localInventoryDataset.DocumentInfoView, Convert.ToInt32(DocumentId));

                foreach (DataRow row in localInventoryDataset.DeliveryDetailView.Rows)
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
                Enterprise.Reports.xrptCommercialStockDelivery rpt = new Enterprise.Reports.xrptCommercialStockDelivery();
                McREAD.Utilities.CFunctions.RestoreReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

                rpt.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Letter;
                //if (localInventoryDataset.StockReceiptDetailView.Count > 5)
                //    rpt.PageSize = new Size(850, 1100);
                //else
                //    rpt.PageSize = new Size(850, 550);
                rpt.DataSource = localInventoryDataset;

                ReportPrintTool printTool = new ReportPrintTool(rpt);

                ReportDesignTool designTool = new ReportDesignTool(rpt);
                designTool.ShowRibbonDesignerDialog();
                if (MessageBox.Show("Do you want to save the Report Template?", "Save Report Template", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    McREAD.Utilities.CFunctions.SaveReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

            }
        }

        public async Task DesignIssuance(int DocumentId)
        {
            if (!McREAD.Utilities.MoreFunctions.IsInDesignMode())
            {
                var localInventoryDataset = new InventoryDataset();

                using (UnitOfWork uow = new UnitOfWork())
                {
                    await Enterprise.Controls.Globals.CopyToDataSetAsync<InventoryDataset>(viewName: "DocumentInfoView", whereClause: $"DocumentId={DocumentId}", dataSet: localInventoryDataset, session: uow);

                    await Enterprise.Controls.Globals.CopyToDataSetAsync<InventoryDataset>(viewName: "StockIssuance", whereClause: $"DocumentId={DocumentId}", dataSet: localInventoryDataset, session: uow);

                    await Enterprise.Controls.Globals.CopyToDataSetAsync<InventoryDataset>(viewName: "StockIssuanceHeaderView", whereClause: $"DocumentId={DocumentId}", dataSet: localInventoryDataset, session: uow);

                    await Enterprise.Controls.Globals.CopyToDataSetAsync<InventoryDataset>(viewName: "StockIssuanceDetailView", whereClause: $"DocumentId={DocumentId}", dataSet: localInventoryDataset, session: uow);

                }

                //this.documentInfoViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                //this.stockIssuanceTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                //this.stockIssuanceHeaderViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                //this.stockIssuanceDetailViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;



                //this.stockIssuanceTableAdapter.FillByDocumentId(localInventoryDataset.StockIssuance, DocumentId);
                //this.stockIssuanceHeaderViewTableAdapter.FillByDocumentId(localInventoryDataset.StockIssuanceHeaderView, DocumentId);
                //this.stockIssuanceDetailViewTableAdapter.FillByDocumentId(localInventoryDataset.StockIssuanceDetailView, DocumentId);
                //this.documentInfoViewTableAdapter.FillByDocumentId(localInventoryDataset.DocumentInfoView, Convert.ToInt32(DocumentId));

                Enterprise.Reports.XtraReportWithdrawal rpt = new Enterprise.Reports.XtraReportWithdrawal();
                McREAD.Utilities.CFunctions.RestoreReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

                rpt.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Custom;
                rpt.PageSize = new Size(850, 550);
                rpt.DataSource = localInventoryDataset;

                // ReportPrintTool printTool = new ReportPrintTool(rpt);
                //printTool.ShowPreviewDialog();
                ReportDesignTool designTool = new ReportDesignTool(rpt);
                designTool.ShowRibbonDesignerDialog();
                if (MessageBox.Show("Do you want to save the Report Template?", "Save Report Template", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)

                    McREAD.Utilities.CFunctions.SaveReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

            }
        }

        public async Task DesignStockReceipt(int DocumentId)
        {
            var localInventoryDataset = new InventoryDataset();

            using (UnitOfWork uow = new UnitOfWork())
            {
                await Enterprise.Controls.Globals.CopyToDataSetAsync<InventoryDataset>(viewName: "DocumentInfoView", whereClause: $"DocumentId={DocumentId}", dataSet: localInventoryDataset, session: uow);

                await Enterprise.Controls.Globals.CopyToDataSetAsync<InventoryDataset>(viewName: "StockReceiptHeaderView", whereClause: $"DocumentId={DocumentId}", dataSet: localInventoryDataset, session: uow);

                await Enterprise.Controls.Globals.CopyToDataSetAsync<InventoryDataset>(viewName: "StockReceiptDetailView", whereClause: $"DocumentId={DocumentId}", dataSet: localInventoryDataset, session: uow);
            }

            //this.documentInfoViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
            //this.stockReceiptHeaderViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
            //this.stockReceiptDetailViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;



            //this.documentInfoViewTableAdapter.FillByDocumentId(localInventoryDataset.DocumentInfoView, Convert.ToInt32(DocumentId));
            //this.stockReceiptHeaderViewTableAdapter.FillByDocumentId(localInventoryDataset.StockReceiptHeaderView, DocumentId);
            //// this.stockIssuanceHeaderViewTableAdapter.FillByDocumentId(localInventoryDataset.StockIssuanceHeaderView, DocumentId);
            //this.stockReceiptDetailViewTableAdapter.FillByDocumentId(localInventoryDataset.StockReceiptDetailView, DocumentId);

            Enterprise.Reports.xrptStockReceipt rpt = new xrptStockReceipt();// XtraReportStockReceipt();
            McREAD.Utilities.CFunctions.RestoreReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

            rpt.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Custom;
            if (localInventoryDataset.StockReceiptDetailView.Count > 5)
                rpt.PageSize = new Size(850, 1100);
            else
                rpt.PageSize = new Size(850, 550);
            rpt.DataSource = localInventoryDataset;

            // ReportPrintTool printTool = new ReportPrintTool(rpt);
            // printTool.ShowPreviewDialog();
            ReportDesignTool designTool = new ReportDesignTool(rpt);
            //designTool.ShowDesignerDialog();

            designTool.ShowRibbonDesignerDialog();
            if (MessageBox.Show("Do you want to save the Report Template?", "Save Report Template", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)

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
                    var localInventoryDataset = new InventoryDataset();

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

                    this.dRHeaderEntityViewTableAdapter.FillByDocumentId(localInventoryDataset.DRHeaderEntityView, DocumentId);
                    // this.stockIssuanceHeaderViewTableAdapter.FillByDocumentId(localInventoryDataset.StockIssuanceHeaderView, DocumentId);
                    this.deliveryDetailViewTableAdapter.FillByDocumentId(localInventoryDataset.DeliveryDetailView, DocumentId);
                    this.documentInfoViewTableAdapter.FillByDocumentId(localInventoryDataset.DocumentInfoView, Convert.ToInt32(DocumentId));

                    var docInfoRow = localInventoryDataset.DocumentInfoView.Rows[0];


                    foreach (DataRow row in localInventoryDataset.DeliveryDetailView.Rows)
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



                    //   Enterprise.Reports.xrptStockDelivery rpt = new Enterprise.Reports.xrptStockDelivery();
                    Enterprise.Reports.xrptDR rpt = new Reports.xrptDR();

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
                    //if (localInventoryDataset.StockReceiptDetailView.Count > 5)
                    //    rpt.PageSize = new Size(850, 1100);
                    //else
                    //    rpt.PageSize = new Size(850, 550);
                    rpt.DataSource = localInventoryDataset;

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

                            printTool.ShowRibbonPreviewDialog();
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
                        designTool.ShowRibbonDesignerDialog();
                        if (MessageBox.Show("Do you want to save the Report Template?", "Save Report Template", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                            McREAD.Utilities.CFunctions.SaveReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
                    }

                }
            );
                thread.SetApartmentState(ApartmentState.STA);
                thread.Name = $"PrintDeliveryReceipt-{DocumentId.ToString()}";
                threads.Add(thread);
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
         //   rpt.Load(global::Enterprise.Reports.Properties.Settings.Default.ReportPath + "crStockRequest.rpt");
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


        #endregion "Print Report"

        #region "Generate Report"      

        public void GenerateReportDocument(McREAD.Interfaces.ReportData reportData)
        {
            if (!McREAD.Utilities.MoreFunctions.IsInDesignMode())
            {
                try
                {

                    if (reportData.DocumentType.IsVoucher)
                    {


                    }
                    else
                    {
                        if (reportData.DocumentType.DocCode == Enterprise.Controls.DocumentTypeCodes.ChargeSalesInvoiceDocumentCode.ToUpper())
                        {
                            PrintChargeInvoice(reportData.Parameters);
                        }
                        else if (reportData.DocumentType.DocCode == Enterprise.Controls.DocumentTypeCodes.SalesOrderDocumentCode.ToUpper())
                        {
                            PrintSalesOrder(reportData.Parameters);
                        }
                        else if (reportData.DocumentType.DocCode == Enterprise.Controls.DocumentTypeCodes.StockReceivingDocumentCode)
                        {
                            PrintStockReceipt(reportData.Parameters);
                        }
                        else if (reportData.DocumentType.DocCode == Enterprise.Controls.DocumentTypeCodes.DeliveryReceiptDocumentCode.ToUpper())
                        {
                            PrintDeliveryReceipt(reportData.Parameters);
                        }
                        else if (reportData.DocumentType.DocCode == Enterprise.Controls.DocumentTypeCodes.CommercialDeliveryReceiptDocumentCode.ToUpper())
                        {
                            PrintCommercialDeliveryReceipt(reportData.Parameters);
                        }
                        else if (reportData.DocumentType.DocCode == Enterprise.Controls.DocumentTypeCodes.PurchaseOrderDocumentCode.ToUpper())
                        {
                            PrintPurchaseOrder(reportData.Parameters);
                        }
                        else if (reportData.DocumentType.DocCode == Enterprise.Controls.DocumentTypeCodes.PurchaseRequestDocumentCode.ToUpper())
                        {
                            PrintPurchaseRequest(reportData.Parameters);
                        }
                        else if (reportData.DocumentType.DocCode == Enterprise.Controls.DocumentTypeCodes.SalesReturnDocumentCode.ToUpper())
                        {
                            PrintSalesReturn(reportData.Parameters);
                        }
                        else if (reportData.DocumentType.DocCode == Enterprise.Controls.DocumentTypeCodes.CashSalesInvoiceDocumentCode.ToUpper())
                        {
                            PrintCashSalesInvoice(reportData.Parameters);
                        }
                        else if (reportData.DocumentType.DocCode == Enterprise.Controls.DocumentTypeCodes.WithdrawalSlipDocumentCode.ToUpper())
                        {
                            PrintStockIssuance(reportData.Parameters);
                        }
                    }
                }
                catch (Exception err)
                {
                    Enterprise.Controls.Globals.LogError(err);
                    MessageBox.Show(err.Message);
                }
            }
        }

        public async Task GenerateReportDocumentAsync(McREAD.Interfaces.ReportData reportData, TaskCompletionSource<bool> previewShownTcs = null)
        {
            if (!McREAD.Utilities.MoreFunctions.IsInDesignMode())
            {
                try
                {
                    if (reportData.DocumentType.IsVoucher)
                    {


                    }
                    else
                    {
                        if (reportData.DocumentType.DocCode == Enterprise.Controls.DocumentTypeCodes.ChargeSalesInvoiceDocumentCode.ToUpper())
                        {
                            PrintChargeInvoice(reportData.Parameters);
                        }
                        else if (reportData.DocumentType.DocCode == Enterprise.Controls.DocumentTypeCodes.SalesOrderDocumentCode.ToUpper())
                        {
                            PrintSalesOrder(reportData.Parameters);
                        }
                        else if (reportData.DocumentType.DocCode == Enterprise.Controls.DocumentTypeCodes.StockReceivingDocumentCode)
                        {
                            PrintStockReceipt(reportData.Parameters);
                        }
                        else if (reportData.DocumentType.DocCode == Enterprise.Controls.DocumentTypeCodes.DeliveryReceiptDocumentCode.ToUpper())
                        {
                            PrintDeliveryReceipt(reportData.Parameters);
                        }
                        else if (reportData.DocumentType.DocCode == Enterprise.Controls.DocumentTypeCodes.CommercialDeliveryReceiptDocumentCode.ToUpper())
                        {
                            PrintCommercialDeliveryReceipt(reportData.Parameters);
                        }
                        else if (reportData.DocumentType.DocCode == Enterprise.Controls.DocumentTypeCodes.PurchaseOrderDocumentCode.ToUpper())
                        {
                            PrintPurchaseOrder(reportData.Parameters);
                        }
                        else if (reportData.DocumentType.DocCode == Enterprise.Controls.DocumentTypeCodes.PurchaseRequestDocumentCode.ToUpper())
                        {
                            PrintPurchaseRequest(reportData.Parameters);
                        }
                        else if (reportData.DocumentType.DocCode == Enterprise.Controls.DocumentTypeCodes.SalesReturnDocumentCode.ToUpper())
                        {
                            PrintSalesReturn(reportData.Parameters);
                        }
                        else if (reportData.DocumentType.DocCode == Enterprise.Controls.DocumentTypeCodes.CashSalesInvoiceDocumentCode.ToUpper())
                        {
                            PrintCashSalesInvoice(reportData.Parameters);
                        }
                        else if (reportData.DocumentType.DocCode == Enterprise.Controls.DocumentTypeCodes.WithdrawalSlipDocumentCode.ToUpper())
                        {
                            PrintStockIssuance(reportData.Parameters);
                        }
                    }
                }
                catch (Exception err)
                {
                    throw err;
                }
            }
        }



        public void PrintChargeInvoice(Dictionary<string, object> parameters)

        // int DocumentId, bool IsPreview, bool IsDesign = false, ArrayList preApprovePersonnelIds = null, bool IsSendAsEmail = false, bool IsRemovePictureWaterMark = true)
        {
            if (!McREAD.Utilities.MoreFunctions.IsInDesignMode())
            {
                int DocumentId = Convert.ToInt32(parameters["DocumentId"]);
                bool IsPreview = parameters.ContainsKey("IsPreview") ? Convert.ToBoolean(parameters["IsPreview"]) : false;

                bool IsDesign = parameters.ContainsKey("IsDesign") ? Convert.ToBoolean(parameters["IsDesign"]) : false;
                bool IsSendAsEmail = parameters.ContainsKey("IsSendAsEmail") ? Convert.ToBoolean(parameters["IsSendAsEmail"]) : false;
                bool IsRemovePictureWaterMark = parameters.ContainsKey("IsRemovePictureWaterMark") ? Convert.ToBoolean(parameters["IsRemovePictureWaterMark"]) : false;
                ArrayList preApprovePersonnelIds = parameters.ContainsKey("preApprovePersonnelIds") ? (ArrayList)parameters["preApprovePersonnelIds"] : null;
                int? preparedByPersonnelId;
                //if (parameters.ContainsKey("preparedByPersonnelId"))
                //{
                //    preparedByPersonnelId = Convert.ToInt32(parameters["preparedByPersonnelId"]);
                //}
                //else
                //{
                //    preparedByPersonnelId = null;
                //}

                // bool IsSuppressedCheckInfo = parameters.ContainsKey("IsSuppressedCheckInfo") ? Convert.ToBoolean(parameters["IsSuppressedCheckInfo"]) : false;
                // string reportName = parameters.ContainsKey("ReportName") ? Convert.ToString(parameters["ReportName"]) : null;

                Thread thread = new Thread(() =>
                {
                    try
                    {

                        XtraReport rpt = BuildChargeInvoiceReport(parameters: parameters);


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
                            if (MessageBox.Show("Do you want to save the Report Template?", "Save Report Template", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                                McREAD.Utilities.CFunctions.SaveReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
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
                threads.Add(thread);
                thread.Start();
            }
        }

      
        public void PrintSalesOrder(Dictionary<string, object> parameters) //int DocumentId, bool IsPreview, bool IsDesign = false, ArrayList preApprovePersonnelIds = null, bool IsSendAsEmail = false, bool IsRemovePictureWaterMark = true)
        {
            if (!McREAD.Utilities.MoreFunctions.IsInDesignMode())
            {
                int DocumentId = Convert.ToInt32(parameters["DocumentId"]);
                bool IsPreview = parameters.ContainsKey("IsPreview") ? Convert.ToBoolean(parameters["IsPreview"]) : false;

                bool IsDesign = parameters.ContainsKey("IsDesign") ? Convert.ToBoolean(parameters["IsDesign"]) : false;
                bool IsSendAsEmail = parameters.ContainsKey("IsSendAsEmail") ? Convert.ToBoolean(parameters["IsSendAsEmail"]) : false;
                bool IsRemovePictureWaterMark = parameters.ContainsKey("IsRemovePictureWaterMark") ? Convert.ToBoolean(parameters["IsRemovePictureWaterMark"]) : false;
                ArrayList preApprovePersonnelIds = parameters.ContainsKey("preApprovePersonnelIds") ? (ArrayList)parameters["preApprovePersonnelIds"] : null;
                int? preparedByPersonnelId;
                //if (parameters.ContainsKey("preparedByPersonnelId"))
                //{
                //    preparedByPersonnelId = Convert.ToInt32(parameters["preparedByPersonnelId"]);
                //}
                //else
                //{
                //    preparedByPersonnelId = null;
                //}

                // bool IsSuppressedCheckInfo = parameters.ContainsKey("IsSuppressedCheckInfo") ? Convert.ToBoolean(parameters["IsSuppressedCheckInfo"]) : false;
                // string reportName = parameters.ContainsKey("ReportName") ? Convert.ToString(parameters["ReportName"]) : null;

                Thread thread = new Thread(async () =>
                {
                    try
                    {

                      XtraReport rpt = BuildSalesOrderReport(parameters: parameters);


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
                            if (MessageBox.Show("Do you want to save the Report Template?", "Save Report Template", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                                McREAD.Utilities.CFunctions.SaveReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
                        }
                        //ReportDesignTool designTool = new ReportDesignTool(rpt);
                        //designTool.ShowDesignerDialog();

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
                thread.Name = $"PrintSalesOrder-{DocumentId}";
                threads.Add(thread);
                thread.Start();
            }
        }

        private XtraReport BuildSalesOrderReport(Dictionary<string, object> parameters)
        {
            int DocumentId = Convert.ToInt32(parameters["DocumentId"]);
            bool IsPreview = parameters.ContainsKey("IsPreview") ? Convert.ToBoolean(parameters["IsPreview"]) : false;

            bool IsDesign = parameters.ContainsKey("IsDesign") ? Convert.ToBoolean(parameters["IsDesign"]) : false;
            bool IsSendAsEmail = parameters.ContainsKey("IsSendAsEmail") ? Convert.ToBoolean(parameters["IsSendAsEmail"]) : false;
            bool IsRemovePictureWaterMark = parameters.ContainsKey("IsRemovePictureWaterMark") ? Convert.ToBoolean(parameters["IsRemovePictureWaterMark"]) : false;
            ArrayList preApprovePersonnelIds = parameters.ContainsKey("preApprovePersonnelIds") ? (ArrayList)parameters["preApprovePersonnelIds"] : null;
            int? preparedByPersonnelId;



            var localInventoryDataset = new InventoryDataset();

            Session session = new Session();

            using (UnitOfWork uow = new UnitOfWork())
            {
                Enterprise.Controls.Globals.CopyToDataSetAsync<InventoryDataset>(viewName: "DocumentInfoView", whereClause: $"DocumentId={DocumentId}", dataSet: localInventoryDataset, session: uow).GetAwaiter().GetResult();

                Enterprise.Controls.Globals.CopyToDataSetAsync<InventoryDataset>(viewName: "SalesOrderHeaderView", whereClause: $"DocumentId={DocumentId}", dataSet: localInventoryDataset, session: uow).GetAwaiter().GetResult();

                Enterprise.Controls.Globals.CopyToDataSetAsync<InventoryDataset>(viewName: "SalesOrderDetailView", whereClause: $"DocumentId={DocumentId}", dataSet: localInventoryDataset, session: uow).GetAwaiter().GetResult();

            }

            // if Sales doc Exist
            //if (localInventoryDataset.SalesOrderHeaderView.Rows.Count > 0)
            //{
            string strRefDoc = "";
            int lastPackageId = 0;
            PackageAlias aliasUoM = null;
            foreach (DataRow row in localInventoryDataset.SalesOrderDetailView.Rows)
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


            if (!Convert.IsDBNull(localInventoryDataset.SalesOrderHeaderView.Rows[0]["ReferenceDoc2"]))
            {
                localInventoryDataset.SalesOrderHeaderView.Rows[0]["ReferenceDoc2"] += "/" + strRefDoc;
            }
            else
            {
                localInventoryDataset.SalesOrderHeaderView.Rows[0]["ReferenceDoc2"] += strRefDoc;
            }

            Enterprise.Reports.xrptSalesOrder2 rpt = new xrptSalesOrder2();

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

                XRLabel xrAttention = rpt.FindControl("xrLabelAttention", true) as XRLabel;
                XRLabel xrContact = rpt.FindControl("xrLabelContact", true) as XRLabel;
                if (xrContact != null)
                {
                    if (entityInfo.ContactName != null)
                    {
                        xrContact.Text = entityInfo.ContactName;
                        xrAttention.Visible = true;
                    }
                    else
                        xrAttention.Visible = false;

                }

            }
            // rpt.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Letter;
            //if (localInventoryDataset.StockReceiptDetailView.Count > 5)
            //    rpt.PageSize = new Size(850, 1100);
            //else
            //    rpt.PageSize = new Size(850, 550);

            rpt.DataSource = localInventoryDataset;

            rpt.CreateDocument();

            return rpt;
            // }

        }

        public void PrintCommercialDeliveryReceipt(Dictionary<string, object> parameters)//int DocumentId, bool IsPreview, bool IsDesign = false, ArrayList preApprovePersonnelIds = null, bool IsSendAsEmail = false, bool IsRemovePictureWaterMark = true, bool IsPrintPriceInfo = true)
        {
            if (!McREAD.Utilities.MoreFunctions.IsInDesignMode())
            {
                int DocumentId = Convert.ToInt32(parameters["DocumentId"]);
                bool IsPreview = parameters.ContainsKey("IsPreview") ? Convert.ToBoolean(parameters["IsPreview"]) : false;

                bool IsDesign = parameters.ContainsKey("IsDesign") ? Convert.ToBoolean(parameters["IsDesign"]) : false;
                //bool IsSendAsEmail = parameters.ContainsKey("IsSendAsEmail") ? Convert.ToBoolean(parameters["IsSendAsEmail"]) : false;
                //bool IsRemovePictureWaterMark = parameters.ContainsKey("IsRemovePictureWaterMark") ? Convert.ToBoolean(parameters["IsRemovePictureWaterMark"]) : false;
                //bool IsPrintPriceInfo = parameters.ContainsKey("IsPrintPriceInfo") ? Convert.ToBoolean(parameters["IsPrintPriceInfo"]) : false;
                //ArrayList preApprovePersonnelIds = parameters.ContainsKey("preApprovePersonnelIds") ? (ArrayList)parameters["preApprovePersonnelIds"] : null;
                //int? preparedByPersonnelId;
                //if (parameters.ContainsKey("preparedByPersonnelId"))
                //{
                //    preparedByPersonnelId = Convert.ToInt32(parameters["preparedByPersonnelId"]);
                //}
                //else
                //{
                //    preparedByPersonnelId = null;
                //}

                // bool IsSuppressedCheckInfo = parameters.ContainsKey("IsSuppressedCheckInfo") ? Convert.ToBoolean(parameters["IsSuppressedCheckInfo"]) : false;
                // string reportName = parameters.ContainsKey("ReportName") ? Convert.ToString(parameters["ReportName"]) : null;


                Thread thread = new Thread(() =>
                {

                    try
                    {
                        XtraReport rpt = BuildCommercialDeliveryReceiptReport(parameters: parameters);                 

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
                            if (MessageBox.Show("Do you want to save the Report Template?", "Save Report Template", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)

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
                threads.Add(thread);
                thread.Start();
            }
        }

        public void PrintDeliveryReceipt(Dictionary<string, object> parameters)//int DocumentId, bool IsPreview, bool IsDesign = false, ArrayList preApprovePersonnelIds = null, bool IsSendAsEmail = false, Session session = null)
        {
            if (!McREAD.Utilities.MoreFunctions.IsInDesignMode())
            {
                int DocumentId = Convert.ToInt32(parameters["DocumentId"]);
                bool IsPreview = parameters.ContainsKey("IsPreview") ? Convert.ToBoolean(parameters["IsPreview"]) : false;

                bool IsDesign = parameters.ContainsKey("IsDesign") ? Convert.ToBoolean(parameters["IsDesign"]) : false;
                bool IsSendAsEmail = parameters.ContainsKey("IsSendAsEmail") ? Convert.ToBoolean(parameters["IsSendAsEmail"]) : false;
                bool IsRemovePictureWaterMark = parameters.ContainsKey("IsRemovePictureWaterMark") ? Convert.ToBoolean(parameters["IsRemovePictureWaterMark"]) : false;

                Session session = parameters.ContainsKey("session") ? (Session)parameters["session"] : null;


                // bool IsPrintPriceInfo = parameters.ContainsKey("IsPrintPriceInfo") ? Convert.ToBoolean(parameters["IsPrintPriceInfo"]) : false;
                ArrayList preApprovePersonnelIds = parameters.ContainsKey("preApprovePersonnelIds") ? (ArrayList)parameters["preApprovePersonnelIds"] : null;
                int? preparedByPersonnelId;
                //if (parameters.ContainsKey("preparedByPersonnelId"))
                //{
                //    preparedByPersonnelId = Convert.ToInt32(parameters["preparedByPersonnelId"]);
                //}
                //else
                //{
                //    preparedByPersonnelId = null;
                //}

                // bool IsSuppressedCheckInfo = parameters.ContainsKey("IsSuppressedCheckInfo") ? Convert.ToBoolean(parameters["IsSuppressedCheckInfo"]) : false;
                // string reportName = parameters.ContainsKey("ReportName") ? Convert.ToString(parameters["ReportName"]) : null;



                Thread thread = new Thread(async () =>
                {

                    DocumentInfoView drDocLog = DocumentInfoView.GetByDocumentId(DocumentId, session: session);

                    XtraReport rpt = BuildDeliveryReceiptReport(parameters: parameters);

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

                            printTool.ShowRibbonPreviewDialog();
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
                        designTool.ShowRibbonDesignerDialog();
                        if (MessageBox.Show("Do you want to save the Report Template?", "Save Report Template", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)

                            McREAD.Utilities.CFunctions.SaveReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
                    }

                }
            );
                thread.SetApartmentState(ApartmentState.STA);
                thread.Name = $"PrintDeliveryReceipt-{DocumentId.ToString()}";
                threads.Add(thread);
                thread.Start();

            }
        }

        /*
        public void PrintStockReceipt(Dictionary<string, object> parameters)//int DocumentId)
        {
            if (!McREAD.Utilities.MoreFunctions.IsInDesignMode())
            {
                int DocumentId = Convert.ToInt32(parameters["DocumentId"]);
                bool IsPreview = parameters.ContainsKey("IsPreview") ? Convert.ToBoolean(parameters["IsPreview"]) : false;

                bool IsDesign = parameters.ContainsKey("IsDesign") ? Convert.ToBoolean(parameters["IsDesign"]) : false;
                bool IsSendAsEmail = parameters.ContainsKey("IsSendAsEmail") ? Convert.ToBoolean(parameters["IsSendAsEmail"]) : false;
                bool IsRemovePictureWaterMark = parameters.ContainsKey("IsRemovePictureWaterMark") ? Convert.ToBoolean(parameters["IsRemovePictureWaterMark"]) : false;

                Thread thread = new Thread(() =>
                {
                    this.stockReceiptHeaderViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                    this.stockReceiptDetailViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                    this.documentInfoViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;

                    this.stockReceiptHeaderViewTableAdapter.FillByDocumentId(localInventoryDataset.StockReceiptHeaderView, DocumentId);
                    // this.stockIssuanceHeaderViewTableAdapter.FillByDocumentId(localInventoryDataset.StockIssuanceHeaderView, DocumentId);
                    this.stockReceiptDetailViewTableAdapter.FillByDocumentId(localInventoryDataset.StockReceiptDetailView, DocumentId);
                    this.documentInfoViewTableAdapter.FillByDocumentId(localInventoryDataset.DocumentInfoView, Convert.ToInt32(DocumentId));

                    foreach (DataRow row in localInventoryDataset.StockReceiptDetailView.Rows)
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
                    Enterprise.Reports.xrptStockReceipt rpt = new Enterprise.Reports.xrptStockReceipt();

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
                    if (localInventoryDataset.StockReceiptDetailView.Count > 5)
                        rpt.PageSize = new Size(850, 1100);
                    else
                        rpt.PageSize = new Size(850, 550);
                    rpt.DataSource = localInventoryDataset;

                    ReportPrintTool printTool = new ReportPrintTool(rpt);
                    printTool.Print();
                    //ReportDesignTool designTool = new ReportDesignTool(rpt);
                    //designTool.ShowDesignerDialog();
                }
            );
                thread.SetApartmentState(ApartmentState.STA);
                thread.Name = $"PrintStockReceipt-{DocumentId.ToString()}";
                threads.Add(thread);
                thread.Start();

            }
        }
        */
        public void PrintStockReceipt(Dictionary<string, object> parameters)
        {
            if (!McREAD.Utilities.MoreFunctions.IsInDesignMode())
            {
                int DocumentId = Convert.ToInt32(parameters["DocumentId"]);
                bool IsPreview = parameters.ContainsKey("IsPreview") ? Convert.ToBoolean(parameters["IsPreview"]) : false;

                bool IsDesign = parameters.ContainsKey("IsDesign") ? Convert.ToBoolean(parameters["IsDesign"]) : false;
                bool IsSendAsEmail = parameters.ContainsKey("IsSendAsEmail") ? Convert.ToBoolean(parameters["IsSendAsEmail"]) : false;
                bool IsRemovePictureWaterMark = parameters.ContainsKey("IsRemovePictureWaterMark") ? Convert.ToBoolean(parameters["IsRemovePictureWaterMark"]) : false;


                Thread thread = new Thread(async () =>
                {
                    /*
                    var localInventoryDataset = new InventoryDataset();

                    using (UnitOfWork uow = new UnitOfWork())
                    {
                        await Enterprise.Controls.Globals.CopyToDataSetAsync<InventoryDataset>(viewName: "DocumentInfoView", whereClause: $"DocumentId={DocumentId}", dataSet: localInventoryDataset, session: uow);

                        await Enterprise.Controls.Globals.CopyToDataSetAsync<InventoryDataset>(viewName: "StockReceiptHeaderView", whereClause: $"DocumentId={DocumentId}", dataSet: localInventoryDataset, session: uow);

                        await Enterprise.Controls.Globals.CopyToDataSetAsync<InventoryDataset>(viewName: "StockReceiptDetailView", whereClause: $"DocumentId={DocumentId}", dataSet: localInventoryDataset, session: uow);
                    }

                    DocumentInfoView rrDocLog = DocumentInfoView.GetByDocumentId(DocumentId);
       

                    DocumentInfoView docInfoRow = DocumentInfoView.GetByDocumentId(DocumentId);

                    DataRow rrHeader = null;
                    if (localInventoryDataset.StockReceiptHeaderView.Rows.Count == 1)
                        rrHeader = localInventoryDataset.StockReceiptHeaderView.Rows[0] as DataRow;
             
                    foreach (DataRow row in localInventoryDataset.StockReceiptDetailView.Rows)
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

                    Enterprise.Reports.xrptStockReceipt rpt = new xrptStockReceipt();// XtraReportStockReceipt();

                    bool IsExistCustommizedRpt = McREAD.Utilities.CFunctions.RestoreReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

                    rpt.BindLoadedReport();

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
                  
                    var preparedByPersonnel = Personnel.GetByPersonnelId((int)rrDocLog.CreatedBy);


                    rpt.preparedBy = preparedByPersonnel;

                    rpt.receivedBy = Personnel.GetByPersonnelId(stockReceipt.StockReceivedBy);

                    if (!IsExistCustommizedRpt)
                    {
                        rpt.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Custom;
                        if (localInventoryDataset.StockReceiptDetailView.Count > 5)
                            rpt.PageSize = new Size(850, 1100);
                        else
                            rpt.PageSize = new Size(850, 550);
                    }

                    rpt.DataSource = localInventoryDataset;

                    */


                    DocumentInfoView rrDocLog = DocumentInfoView.GetByDocumentId(DocumentId);


                    XtraReport rpt = BuildStockReceiptReport(DocumentId);

                    if (!IsDesign)
                    {
                        ReportPrintTool printTool = new ReportPrintTool(rpt);
                        printTool.PreviewForm.Tag = rrDocLog.DocNo;
                        printTool.PreviewForm.Text = rrDocLog.DocNo;
                        printTool.PreviewForm.FormClosed += new FormClosedEventHandler(PreviewForm_FormClosed);

                        // Override the Send Pdf command.
                        var commHandler = new Enterprise.Controls.Reports.MyCommandHandler();

                        commHandler.DocLog = rrDocLog;
                        commHandler.contactName = string.Empty;
                        printTool.PrintingSystem.AddCommandHandler(commHandler);

                        if (IsPreview)
                            printTool.ShowRibbonPreviewDialog();
                        else
                            printTool.Print();
                    }
                    else
                    {
                        ReportDesignTool designTool = new ReportDesignTool(rpt);

                        designTool.ShowRibbonDesignerDialog();
                        if (MessageBox.Show("Do you want to save the Report Template?", "Save Report Template", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                            McREAD.Utilities.CFunctions.SaveReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
                    }

                });

                thread.SetApartmentState(ApartmentState.STA);
                thread.Name = $"PrintRR-{DocumentId}";
                threads.Add(thread);
                thread.Start();

                //ReportDesignTool designTool = new ReportDesignTool(rpt);
                //designTool.ShowDesignerDialog();

            }
        }



        public void PrintPurchaseRequest(Dictionary<string, object> parameters) //int DocumentId, bool IsPreview, bool IsDesign = false, ArrayList preApprovePersonnelIds = null, bool IsSendAsEmail = false, bool IsSuppressPreparedBySignature = false, bool IsSuppressApprovedBySignature = false, Session session = null)
        {
            if (!McREAD.Utilities.MoreFunctions.IsInDesignMode())
            {
                int DocumentId = Convert.ToInt32(parameters["DocumentId"]);
                bool IsPreview = parameters.ContainsKey("IsPreview") ? Convert.ToBoolean(parameters["IsPreview"]) : false;

                bool IsDesign = parameters.ContainsKey("IsDesign") ? Convert.ToBoolean(parameters["IsDesign"]) : false;
                bool IsSendAsEmail = parameters.ContainsKey("IsSendAsEmail") ? Convert.ToBoolean(parameters["IsSendAsEmail"]) : false;
                bool IsRemovePictureWaterMark = parameters.ContainsKey("IsRemovePictureWaterMark") ? Convert.ToBoolean(parameters["IsRemovePictureWaterMark"]) : false;
                bool IsSuppressPreparedBySignature = parameters.ContainsKey("IsSuppressPreparedBySignature") ? Convert.ToBoolean(parameters["IsSuppressPreparedBySignature"]) : false;
                bool IsSuppressApprovedBySignature = parameters.ContainsKey("IsSuppressApprovedBySignature") ? Convert.ToBoolean(parameters["IsSuppressApprovedBySignature"]) : false;

                ArrayList preApprovePersonnelIds = parameters.ContainsKey("preApprovePersonnelIds") ? (ArrayList)parameters["preApprovePersonnelIds"] : null;
                Session session = parameters.ContainsKey("session") ? (Session)parameters["session"] : null;



                int? preparedByPersonnelId;


                Thread thread = new Thread(async () =>
                {

                    var localInventoryDataset = new InventoryDataset();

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
                            //this.pRHeaderViewTableAdapter.Connection = connection;
                            //this.pRStockDetailsViewTableAdapter.Connection = connection;
                            //this.documentInfoViewTableAdapter.Connection = connection;
                        }
                    }
                    else
                    {
                        //this.pRHeaderViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                        //this.pRStockDetailsViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                        //this.documentInfoViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;

                    }

                    //this.pRHeaderViewTableAdapter.FillByDocumentId(localInventoryDataset.PRHeaderView, DocumentId);
                    //// this.stockIssuanceHeaderViewTableAdapter.FillByDocumentId(localInventoryDataset.StockIssuanceHeaderView, DocumentId);
                    //this.pRStockDetailsViewTableAdapter.FillByDocumentId(localInventoryDataset.PRStockDetailsView, DocumentId);
                    //this.documentInfoViewTableAdapter.FillByDocumentId(localInventoryDataset.DocumentInfoView, Convert.ToInt32(DocumentId));

                    using (UnitOfWork uow = new UnitOfWork())
                    {
                        await Enterprise.Controls.Globals.CopyToDataSetAsync<InventoryDataset>(viewName: "DocumentInfoView", whereClause: $"DocumentId={DocumentId}", dataSet: localInventoryDataset, session: uow);

                        await Enterprise.Controls.Globals.CopyToDataSetAsync<InventoryDataset>(viewName: "PRHeaderView", whereClause: $"DocumentId={DocumentId}", dataSet: localInventoryDataset, session: uow);

                        await Enterprise.Controls.Globals.CopyToDataSetAsync<InventoryDataset>(viewName: "PRStockDetailsView", whereClause: $"DocumentId={DocumentId}", dataSet: localInventoryDataset, session: uow);

                    }


                    var docInfoRow = localInventoryDataset.DocumentInfoView.Rows[0];

                    var headerRow = localInventoryDataset.PRHeaderView.Rows[0];

                    PurchaseRequest purchaseRequest = PurchaseRequest.GetByPurchaseRequestId(Convert.ToInt32(headerRow["PurchaseRequestId"]));

                    foreach (DataRow row in localInventoryDataset.PRStockDetailsView.Rows)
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



                    //   Enterprise.Reports.xrptStockDelivery rpt = new Enterprise.Reports.xrptStockDelivery();
                    Enterprise.Reports.xrptPurchaseRequest rpt = new Reports.xrptPurchaseRequest();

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
                    //if (localInventoryDataset.StockReceiptDetailView.Count > 5)
                    //    rpt.PageSize = new Size(850, 1100);
                    //else
                    //    rpt.PageSize = new Size(850, 550);

                    rpt.DataSource = localInventoryDataset;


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

                            printTool.ShowRibbonPreviewDialog();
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
                        designTool.ShowRibbonDesignerDialog();
                        if (MessageBox.Show("Do you want to save the Report Template?", "Save Report Template", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)

                            McREAD.Utilities.CFunctions.SaveReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
                    }

                }
            );
                thread.SetApartmentState(ApartmentState.STA);
                thread.Name = $"PrintPurchaseRequest-{DocumentId.ToString()}";
                threads.Add(thread);
                thread.Start();

            }
        }

        public void PrintStockRequest(Dictionary<string, object> parameters) //int DocumentId, bool IsPreview, bool IsDesign = false, ArrayList preApprovePersonnelIds = null, bool IsSendAsEmail = false, Session session = null)
        {
            if (!McREAD.Utilities.MoreFunctions.IsInDesignMode())
            {
                int DocumentId = Convert.ToInt32(parameters["DocumentId"]);
                bool IsPreview = parameters.ContainsKey("IsPreview") ? Convert.ToBoolean(parameters["IsPreview"]) : false;

                bool IsDesign = parameters.ContainsKey("IsDesign") ? Convert.ToBoolean(parameters["IsDesign"]) : false;
                bool IsSendAsEmail = parameters.ContainsKey("IsSendAsEmail") ? Convert.ToBoolean(parameters["IsSendAsEmail"]) : false;
                bool IsRemovePictureWaterMark = parameters.ContainsKey("IsRemovePictureWaterMark") ? Convert.ToBoolean(parameters["IsRemovePictureWaterMark"]) : false;
                bool IsSuppressPreparedBySignature = parameters.ContainsKey("IsSuppressPreparedBySignature") ? Convert.ToBoolean(parameters["IsSuppressPreparedBySignature"]) : false;
                bool IsSuppressApprovedBySignature = parameters.ContainsKey("IsSuppressApprovedBySignature") ? Convert.ToBoolean(parameters["IsSuppressApprovedBySignature"]) : false;

                ArrayList preApprovePersonnelIds = parameters.ContainsKey("preApprovePersonnelIds") ? (ArrayList)parameters["preApprovePersonnelIds"] : null;
                Session session = parameters.ContainsKey("session") ? (Session)parameters["session"] : null;



                Thread thread = new Thread(async () =>
                {

                    var localInventoryDataset = new InventoryDataset();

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
                            //this.dRHeaderEntityViewTableAdapter.Connection = connection;
                            //this.deliveryDetailViewTableAdapter.Connection = connection;
                            //this.documentInfoViewTableAdapter.Connection = connection;

                            //Enterprise.Types.GeneratedTypes.XPO.StockRequest stockRequest = new Types.GeneratedTypes.XPO.StockRequest();
                            //stockRequest = stockRequest.Load(stockRequestId);
                            //this.documentInfoViewTableAdapter.FillByDocumentId(this.enterpriseReportsDataset1.DocumentInfoView, Convert.ToInt32(stockRequest.DocumentId));
                            //this.srHeaderViewTableAdapter.FillByStockRequestId(this.enterpriseReportsDataset1.SRHeaderView, stockRequestId);
                            //this.stockRequestDetailViewTableAdapter.FillByStockRequestId(this.enterpriseReportsDataset1.StockRequestDetailView, stockRequestId);

                        }
                    }
                    else
                    {
                        //this.dRHeaderEntityViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                        //this.deliveryDetailViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                        //this.documentInfoViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;

                    }

                    //this.dRHeaderEntityViewTableAdapter.FillByDocumentId(localInventoryDataset.DRHeaderEntityView, DocumentId);
                    //// this.stockIssuanceHeaderViewTableAdapter.FillByDocumentId(localInventoryDataset.StockIssuanceHeaderView, DocumentId);
                    //this.deliveryDetailViewTableAdapter.FillByDocumentId(localInventoryDataset.DeliveryDetailView, DocumentId);
                    //this.documentInfoViewTableAdapter.FillByDocumentId(localInventoryDataset.DocumentInfoView, Convert.ToInt32(DocumentId));

                    using (UnitOfWork uow = new UnitOfWork())
                    {
                        await Enterprise.Controls.Globals.CopyToDataSetAsync<InventoryDataset>(viewName: "DocumentInfoView", whereClause: $"DocumentId={DocumentId}", dataSet: localInventoryDataset, session: uow);

                        await Enterprise.Controls.Globals.CopyToDataSetAsync<InventoryDataset>(viewName: "DRHeaderEntityView", whereClause: $"DocumentId={DocumentId}", dataSet: localInventoryDataset, session: uow);

                        await Enterprise.Controls.Globals.CopyToDataSetAsync<InventoryDataset>(viewName: "DeliveryDetailView", whereClause: $"DocumentId={DocumentId}", dataSet: localInventoryDataset, session: uow);

                    }



                    var docInfoRow = localInventoryDataset.DocumentInfoView.Rows[0];


                    foreach (DataRow row in localInventoryDataset.DeliveryDetailView.Rows)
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



                    //   Enterprise.Reports.xrptStockDelivery rpt = new Enterprise.Reports.xrptStockDelivery();
                    Enterprise.Reports.xrptDR rpt = new Reports.xrptDR();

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
                    //if (localInventoryDataset.StockReceiptDetailView.Count > 5)
                    //    rpt.PageSize = new Size(850, 1100);
                    //else
                    //    rpt.PageSize = new Size(850, 550);
                    rpt.DataSource = localInventoryDataset;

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
                        printTool.PreviewForm.Text = drDocLog.DocNo;
                        printTool.PreviewForm.FormClosed += new FormClosedEventHandler(PreviewForm_FormClosed);

                        if (IsPreview && !IsSendAsEmail)
                        {
                            // Override the Send Pdf command.
                            var commHandler = new Enterprise.Controls.Reports.MyCommandHandler();
                            commHandler.DocLog = drDocLog as DocumentInfoView;
                            commHandler.contactName = string.Empty;
                            printTool.PrintingSystem.AddCommandHandler(commHandler);

                            printTool.ShowRibbonPreviewDialog();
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
                        designTool.ShowRibbonDesignerDialog();
                        if (MessageBox.Show("Do you want to save the Report Template?", "Save Report Template", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)

                            McREAD.Utilities.CFunctions.SaveReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
                    }

                }
            );
                thread.SetApartmentState(ApartmentState.STA);
                thread.Name = $"PrintDeliveryReceipt-{DocumentId.ToString()}";
                threads.Add(thread);
                thread.Start();

            }
        }

        public void PrintPurchaseOrder(Dictionary<string, object> parameters) //int purchaseOrderId, bool IsViewOnly = true, bool IsDesign = false, ArrayList preApprovePersonnelIds = null, bool IsSendAsEmail = false)
        {
            if (!McREAD.Utilities.MoreFunctions.IsInDesignMode())
            {
                int purchaseOrderId = Convert.ToInt32(parameters["PurchaseOrderId"]);
                bool IsPreview = parameters.ContainsKey("IsPreview") ? Convert.ToBoolean(parameters["IsPreview"]) : false;

                bool IsDesign = parameters.ContainsKey("IsDesign") ? Convert.ToBoolean(parameters["IsDesign"]) : false;
                bool IsSendAsEmail = parameters.ContainsKey("IsSendAsEmail") ? Convert.ToBoolean(parameters["IsSendAsEmail"]) : false;
                bool IsRemovePictureWaterMark = parameters.ContainsKey("IsRemovePictureWaterMark") ? Convert.ToBoolean(parameters["IsRemovePictureWaterMark"]) : false;
                bool IsSuppressPreparedBySignature = parameters.ContainsKey("IsSuppressPreparedBySignature") ? Convert.ToBoolean(parameters["IsSuppressPreparedBySignature"]) : false;
                bool IsSuppressApprovedBySignature = parameters.ContainsKey("IsSuppressApprovedBySignature") ? Convert.ToBoolean(parameters["IsSuppressApprovedBySignature"]) : false;

                ArrayList preApprovePersonnelIds = parameters.ContainsKey("preApprovePersonnelIds") ? (ArrayList)parameters["preApprovePersonnelIds"] : null;

                Session session = parameters.ContainsKey("session") ? (Session)parameters["session"] : null;

                Thread thread = new Thread(async () =>
                {

                    PurchaseOrder po = new PurchaseOrder();
                    po = po.Load(purchaseOrderId);

                    // 1. Create a NEW dataset for EACH voucher
                    var localInventoryDataset = new InventoryDataset();

                    //var localInventoryDataset = new DataSet("LocalInventoryDataset");

                    //this.documentInfoViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                    //this.pOHeaderViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                    //this.purchaseOrderDetailforStockViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;

                    //this.documentInfoViewTableAdapter.FillByDocumentId(localInventoryDataset.DocumentInfoView, Convert.ToInt32(po.DocumentId));
                    //this.pOHeaderViewTableAdapter.FillByPurchaseOrderId(localInventoryDataset.POHeaderView, purchaseOrderId);
                    //this.purchaseOrderDetailforStockViewTableAdapter.FillByPurchaseOrderId(localInventoryDataset.PurchaseOrderDetailforStockView, purchaseOrderId);


                    using (UnitOfWork uow = new UnitOfWork())
                    {
                        await Enterprise.Controls.Globals.CopyToDataSetAsync<InventoryDataset>(viewName: "DocumentInfoView", whereClause: $"DocumentId={po.DocumentId}", dataSet: localInventoryDataset, session: uow);

                        await Enterprise.Controls.Globals.CopyToDataSetAsync<InventoryDataset>(viewName: "POHeaderView", whereClause: $"PurchaseOrderId={po.PurchaseOrderId}", dataSet: localInventoryDataset, session: uow);

                        await Enterprise.Controls.Globals.CopyToDataSetAsync<InventoryDataset>(viewName: "PurchaseOrderDetailforStockView", whereClause: $"PurchaseOrderId={po.PurchaseOrderId}", dataSet: localInventoryDataset, session: uow);

                    }

                    //using (UnitOfWork uow = new UnitOfWork())
                    //{




                    //    this.xpDataViewDocumentInfoView.session = uow;
                    //    this.xpDataViewPOHeaderView.session = uow;
                    //    this.xpDataViewPurchaseOrderDetailforStockView.session = uow;


                    //    this.xpDataViewDocumentInfoView.WhereClause = $"DocumentId={po.DocumentId}";
                    //    this.xpDataViewDocumentInfoView.PopulateProperties(IsLoadData:false);
                    //    this.xpDataViewDocumentInfoView.LoadData();
                    //    DataTable DocumentInfoViewTable = localInventoryDataset.Tables["DocumentInfoView"];

                    //    //DocumentInfoViewTable = xpDataViewDocumentInfoView.ToDataTable <DataTable>(DocumentInfoViewTable );
                    //    xpDataViewDocumentInfoView.ToDataTable<DataTable>(DocumentInfoViewTable);

                    //    this.xpDataViewPOHeaderView.WhereClause = $"PurchaseOrderId={purchaseOrderId}";
                    //    await this.xpDataViewPOHeaderView.PopulatePropertiesAsync(IsLoadData: false);
                    //    await this.xpDataViewPOHeaderView.LoadDataAsync();
                    //    DataTable POHeaderViewTable = localInventoryDataset.Tables["POHeaderView"];

                    //    //POHeaderViewTable = xpDataViewPOHeaderView.ToDataTable<DataTable>(POHeaderViewTable);
                    //    xpDataViewPOHeaderView.ToDataTable<DataTable>(POHeaderViewTable);

                    //    this.xpDataViewPurchaseOrderDetailforStockView.WhereClause = $"PurchaseOrderId={purchaseOrderId}";
                    //    this.xpDataViewPurchaseOrderDetailforStockView.LoadData();
                    //    DataTable PurchaseOrderDetailforStockViewTable = localInventoryDataset.Tables["PurchaseOrderDetailforStockView"];

                    //    //PurchaseOrderDetailforStockViewTable = xpDataViewPurchaseOrderDetailforStockView.ToDataTable<DataTable>(PurchaseOrderDetailforStockViewTable);
                    //    xpDataViewPurchaseOrderDetailforStockView.ToDataTable<DataTable>(PurchaseOrderDetailforStockViewTable);

                    //}


                    //// Create relations if needed
                    //localInventoryDataset.Relations.Add("PurchaseOrders",
                    //    localInventoryDataset.Tables["POHeaderView"].Columns["PurchaseOrderId"],
                    //    localInventoryDataset.Tables["PurchaseOrderDetailforStockView"].Columns["PurchaseOrderId"]);
                    //localInventoryDataset.Relations.Add("DocumentInfo",
                    //                      localInventoryDataset.Tables["POHeaderView"].Columns["DocumentId"],
                    //                      localInventoryDataset.Tables["DocumentInfoView"].Columns["DocumentId"]);



                    // 2. Create a new report instance
                    // Enterprise.Reports.xrptPurchaseOrder rpt = new Enterprise.Reports.xrptPurchaseOrder();

                    XPCollection listOfPersonnelApproved = null;

                    foreach (DataRow drv in localInventoryDataset.PurchaseOrderDetailforStockView.Rows)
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

                    Enterprise.Reports.xrptPurchaseOrder rpt = new Reports.xrptPurchaseOrder();

                    McREAD.Utilities.CFunctions.RestoreReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);


                    rpt.BindLoadedReport();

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

                    if (IsPrintSignature || po.IsApproved || po.POStatus == Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.PartiallyApproved))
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
                    // if (localInventoryDataset.StockReceiptDetailView.Count > 5)
                    rpt.PageSize = new Size(850, 1100);

                    // else
                    //     rpt.PageSize = new Size(850, 550);
                    rpt.DataSource = localInventoryDataset;

                    if (!IsDesign)
                    {

                        ReportPrintTool printTool = new ReportPrintTool(rpt);
                        printTool.PreviewForm.Tag = poDocLog.DocNo;
                        printTool.PreviewForm.FormClosed += new FormClosedEventHandler(PreviewForm_FormClosed);
                        if (IsPreview && !IsSendAsEmail)
                        {
                            // Override the Send Pdf command.
                            var commHandler = new Enterprise.Controls.Reports.MyCommandHandler();
                            commHandler.DocLog = poDocLog;
                            commHandler.contactName = contactName.Text;

                            printTool.PrintingSystem.AddCommandHandler(commHandler);

                            //printTool.ShowPreviewDialog();
                            printTool.ShowRibbonPreviewDialog();
                        }
                        if (!IsPreview && !IsSendAsEmail)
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
                        designTool.ShowRibbonDesignerDialog();
                        if (MessageBox.Show("Do you want to save the Report Template?", "Save Report Template", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)

                            McREAD.Utilities.CFunctions.SaveReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
                    }
                });
                thread.SetApartmentState(ApartmentState.STA);
                thread.Name = $"PrintPO-{purchaseOrderId}";
                thread.IsBackground = true;
                threads.Add(thread);
                thread.Start();
            }
        }

        public void PrintStockIssuance(Dictionary<string, object> parameters)
        {
            if (!McREAD.Utilities.MoreFunctions.IsInDesignMode())
            {
                int DocumentId = Convert.ToInt32(parameters["DocumentId"]);
                bool IsPreview = parameters.ContainsKey("IsPreview") ? Convert.ToBoolean(parameters["IsPreview"]) : false;

                bool IsDesign = parameters.ContainsKey("IsDesign") ? Convert.ToBoolean(parameters["IsDesign"]) : false;
                bool IsSendAsEmail = parameters.ContainsKey("IsSendAsEmail") ? Convert.ToBoolean(parameters["IsSendAsEmail"]) : false;
                bool IsRemovePictureWaterMark = parameters.ContainsKey("IsRemovePictureWaterMark") ? Convert.ToBoolean(parameters["IsRemovePictureWaterMark"]) : false;
                bool IsSuppressPreparedBySignature = parameters.ContainsKey("IsSuppressPreparedBySignature") ? Convert.ToBoolean(parameters["IsSuppressPreparedBySignature"]) : false;
                bool IsSuppressApprovedBySignature = parameters.ContainsKey("IsSuppressApprovedBySignature") ? Convert.ToBoolean(parameters["IsSuppressApprovedBySignature"]) : false;

                ArrayList preApprovePersonnelIds = parameters.ContainsKey("preApprovePersonnelIds") ? (ArrayList)parameters["preApprovePersonnelIds"] : null;
                Session session = parameters.ContainsKey("session") ? (Session)parameters["session"] : null;

                Thread thread = new Thread(async () =>
                {
                    var localInventoryDataset = new InventoryDataset();

                    using (UnitOfWork uow = new UnitOfWork())
                    {
                        await Enterprise.Controls.Globals.CopyToDataSetAsync<InventoryDataset>(viewName: "DocumentInfoView", whereClause: $"DocumentId={DocumentId}", dataSet: localInventoryDataset, session: uow);

                        await Enterprise.Controls.Globals.CopyToDataSetAsync<InventoryDataset>(viewName: "StockIssuance", whereClause: $"DocumentId={DocumentId}", dataSet: localInventoryDataset, session: uow);

                        await Enterprise.Controls.Globals.CopyToDataSetAsync<InventoryDataset>(viewName: "StockIssuanceHeaderView", whereClause: $"DocumentId={DocumentId}", dataSet: localInventoryDataset, session: uow);

                        await Enterprise.Controls.Globals.CopyToDataSetAsync<InventoryDataset>(viewName: "StockIssuanceDetailView", whereClause: $"DocumentId={DocumentId}", dataSet: localInventoryDataset, session: uow);

                    }


                    foreach (DataRow row in localInventoryDataset.StockIssuanceDetailView.Rows)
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

                    Enterprise.Reports.XtraReportWithdrawal rpt = new Enterprise.Reports.XtraReportWithdrawal();
                    // rpt.RestoreReportLayout(rpt.Name);
                    McREAD.Utilities.CFunctions.RestoreReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

                    rpt.BindLoadedReport();
                    rpt.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Custom;
                    //if (localInventoryDataset.StockIssuanceDetailView.Count > 5)
                    //    rpt.PageSize = new Size(850, 1100);
                    //else
                    rpt.PageSize = new Size(850, 550);
                    rpt.DataSource = localInventoryDataset;

                    ReportPrintTool printTool = new ReportPrintTool(rpt);
                    printTool.Print();
                    //printTool.ShowPreviewDialog();
                    //ReportDesignTool designTool = new ReportDesignTool(rpt);
                    //designTool();


                }
               );

                thread.SetApartmentState(ApartmentState.STA);
                thread.Name = $"PrintIssuance-{DocumentId.ToString()}";
                threads.Add(thread);
                thread.Start();

            }
        }

        public void PrintCashSalesInvoice(Dictionary<string, object> parameters) //int DocumentId, bool IsPreview, bool IsDesign = false, ArrayList preApprovePersonnelIds = null, bool IsSendAsEmail = false, bool IsRemovePictureWaterMark = false)
        {
            if (!McREAD.Utilities.MoreFunctions.IsInDesignMode())
            {
                int DocumentId = Convert.ToInt32(parameters["DocumentId"]);
                bool IsPreview = parameters.ContainsKey("IsPreview") ? Convert.ToBoolean(parameters["IsPreview"]) : false;

                bool IsDesign = parameters.ContainsKey("IsDesign") ? Convert.ToBoolean(parameters["IsDesign"]) : false;
                bool IsSendAsEmail = parameters.ContainsKey("IsSendAsEmail") ? Convert.ToBoolean(parameters["IsSendAsEmail"]) : false;
                bool IsRemovePictureWaterMark = parameters.ContainsKey("IsRemovePictureWaterMark") ? Convert.ToBoolean(parameters["IsRemovePictureWaterMark"]) : false;
                bool IsSuppressPreparedBySignature = parameters.ContainsKey("IsSuppressPreparedBySignature") ? Convert.ToBoolean(parameters["IsSuppressPreparedBySignature"]) : false;
                bool IsSuppressApprovedBySignature = parameters.ContainsKey("IsSuppressApprovedBySignature") ? Convert.ToBoolean(parameters["IsSuppressApprovedBySignature"]) : false;

                ArrayList preApprovePersonnelIds = parameters.ContainsKey("preApprovePersonnelIds") ? (ArrayList)parameters["preApprovePersonnelIds"] : null;
                Session session = parameters.ContainsKey("session") ? (Session)parameters["session"] : null;

                Thread thread = new Thread(async () =>
                {
                    var localInventoryDataset = new InventoryDataset();

                    //this.salesHeaderViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                    //this.salesViewByStockItemTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                    //this.documentInfoViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;


                    //this.salesHeaderViewTableAdapter.FillByDocumentId(localInventoryDataset.SalesHeaderView, DocumentId);
                    //// this.stockIssuanceHeaderViewTableAdapter.FillByDocumentId(localInventoryDataset.StockIssuanceHeaderView, DocumentId);
                    //this.salesViewByStockItemTableAdapter.FillByDocumentId(localInventoryDataset.SalesViewByStockItem, DocumentId);
                    //this.documentInfoViewTableAdapter.FillByDocumentId(localInventoryDataset.DocumentInfoView, Convert.ToInt32(DocumentId));


                    using (UnitOfWork uow = new UnitOfWork())
                    {
                        await Enterprise.Controls.Globals.CopyToDataSetAsync<InventoryDataset>(viewName: "DocumentInfoView", whereClause: $"DocumentId={DocumentId}", dataSet: localInventoryDataset, session: uow);

                        await Enterprise.Controls.Globals.CopyToDataSetAsync<InventoryDataset>(viewName: "SalesHeaderView", whereClause: $"DocumentId={DocumentId}", dataSet: localInventoryDataset, session: uow);

                        await Enterprise.Controls.Globals.CopyToDataSetAsync<InventoryDataset>(viewName: "SalesViewByStockItem", whereClause: $"DocumentId={DocumentId}", dataSet: localInventoryDataset, session: uow);

                    }


                    foreach (DataRow row in localInventoryDataset.SalesViewByStockItem.Rows)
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
                    Enterprise.Reports.xrptCashSalesInvoice rpt = new xrptCashSalesInvoice();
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
                    //if (localInventoryDataset.StockReceiptDetailView.Count > 5)
                    //    rpt.PageSize = new Size(850, 1100);
                    //else
                    //    rpt.PageSize = new Size(850, 550);
                    rpt.DataSource = localInventoryDataset;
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
                        if (MessageBox.Show("Do you want to save the Report Template?", "Save Report Template", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)

                            McREAD.Utilities.CFunctions.SaveReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
                    }
                    //ReportDesignTool designTool = new ReportDesignTool(rpt);
                    //designTool.ShowDesignerDialog();
                }
            );
                thread.SetApartmentState(ApartmentState.STA);
                thread.Name = $"PrintCSI-{DocumentId}";
                threads.Add(thread);
                thread.Start();
            }
        }

        public void PrintSalesReturn(Dictionary<string, object> parameters) //int DocumentId, bool IsPrint = false, bool IsDesign = false)
        {
            if (!McREAD.Utilities.MoreFunctions.IsInDesignMode())
            {
                int DocumentId = Convert.ToInt32(parameters["DocumentId"]);
                bool IsPreview = parameters.ContainsKey("IsPreview") ? Convert.ToBoolean(parameters["IsPreview"]) : false;


                bool IsPrint = parameters.ContainsKey("IsPrint") ? Convert.ToBoolean(parameters["IsPrint"]) : false;


                bool IsDesign = parameters.ContainsKey("IsDesign") ? Convert.ToBoolean(parameters["IsDesign"]) : false;
                bool IsSendAsEmail = parameters.ContainsKey("IsSendAsEmail") ? Convert.ToBoolean(parameters["IsSendAsEmail"]) : false;
                bool IsRemovePictureWaterMark = parameters.ContainsKey("IsRemovePictureWaterMark") ? Convert.ToBoolean(parameters["IsRemovePictureWaterMark"]) : false;
                bool IsSuppressPreparedBySignature = parameters.ContainsKey("IsSuppressPreparedBySignature") ? Convert.ToBoolean(parameters["IsSuppressPreparedBySignature"]) : false;
                bool IsSuppressApprovedBySignature = parameters.ContainsKey("IsSuppressApprovedBySignature") ? Convert.ToBoolean(parameters["IsSuppressApprovedBySignature"]) : false;

                ArrayList preApprovePersonnelIds = parameters.ContainsKey("preApprovePersonnelIds") ? (ArrayList)parameters["preApprovePersonnelIds"] : null;
                Session session = parameters.ContainsKey("session") ? (Session)parameters["session"] : null;

                Thread thread = new Thread(async () =>
                {
                    var localInventoryDataset = new InventoryDataset();

                    //this.documentInfoViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                    //this.salesReturnHeaderViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                    //this.salesReturnDetailViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;

                    // var salesReturn = SalesReturn.GetByDocumentId(DocumentId);
                    DocumentInfoView rrDocLog = DocumentInfoView.GetByDocumentId(DocumentId);

                    //this.documentInfoViewTableAdapter.FillByDocumentId(localInventoryDataset.DocumentInfoView, Convert.ToInt32(DocumentId));

                    //DocumentInfoView docInfoRow = DocumentInfoView.GetByDocumentId(DocumentId);
                    //localInventoryDataset.SalesReturnDetailView.Clear();
                    //this.salesReturnHeaderViewTableAdapter.FillByDocumentId(localInventoryDataset.SalesReturnHeaderView, DocumentId);

                    using (UnitOfWork uow = new UnitOfWork())
                    {
                        await Enterprise.Controls.Globals.CopyToDataSetAsync<InventoryDataset>(viewName: "DocumentInfoView", whereClause: $"DocumentId={DocumentId}", dataSet: localInventoryDataset, session: uow);

                        await Enterprise.Controls.Globals.CopyToDataSetAsync<InventoryDataset>(viewName: "SalesReturnHeaderView", whereClause: $"DocumentId={DocumentId}", dataSet: localInventoryDataset, session: uow);

                        await Enterprise.Controls.Globals.CopyToDataSetAsync<InventoryDataset>(viewName: "SalesReturnDetailView", whereClause: $"DocumentId={DocumentId}", dataSet: localInventoryDataset, session: uow);

                    }


                    DataRow rrHeader = null;
                    if (localInventoryDataset.SalesReturnHeaderView.Rows.Count == 1)
                        rrHeader = localInventoryDataset.SalesReturnHeaderView.Rows[0] as DataRow;

                    // this.stockIssuanceHeaderViewTableAdapter.FillByDocumentId(localInventoryDataset.StockIssuanceHeaderView, DocumentId);
                    //this.salesReturnDetailViewTableAdapter.FillByDocumentId(localInventoryDataset.SalesReturnDetailView, DocumentId);


                    foreach (DataRow row in localInventoryDataset.SalesReturnDetailView.Rows)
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

                    Enterprise.Reports.xrptSalesReturn2 rpt = new Reports.xrptSalesReturn2();// XtraReportSalesReturn();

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
                        if (localInventoryDataset.SalesReturnDetailView.Count > 5)
                            rpt.PageSize = new Size(850, 1100);
                        else
                            rpt.PageSize = new Size(850, 550);
                    }

                    rpt.DataSource = localInventoryDataset;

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
                            printTool.ShowRibbonPreviewDialog();
                        else
                            printTool.Print();
                    }
                    else
                    {
                        ReportDesignTool designTool = new ReportDesignTool(rpt);
                        designTool.ShowRibbonDesignerDialog();
                        if (MessageBox.Show("Do you want to save the Report Template?", "Save Report Template", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                            McREAD.Utilities.CFunctions.SaveReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
                    }

                });
                thread.SetApartmentState(ApartmentState.STA);
                thread.Name = $"PrintSalesReturn-{DocumentId}";
                threads.Add(thread);
                thread.Start();

                //ReportDesignTool designTool = new ReportDesignTool(rpt);
                //designTool.ShowDesignerDialog();

            }
        }

        public void PrintStatementOfAccount(Dictionary<string, object> parameters)  //int DocumentId, bool IsPreview = true, bool IsDesign = false, ArrayList preApprovePersonnelIds = null, bool IsSendAsEmail = false)
        {
            if (!McREAD.Utilities.MoreFunctions.IsInDesignMode())
            {
                int DocumentId = Convert.ToInt32(parameters["DocumentId"]);
                bool IsPreview = parameters.ContainsKey("IsPreview") ? Convert.ToBoolean(parameters["IsPreview"]) : false;

                bool IsDesign = parameters.ContainsKey("IsDesign") ? Convert.ToBoolean(parameters["IsDesign"]) : false;
                bool IsSendAsEmail = parameters.ContainsKey("IsSendAsEmail") ? Convert.ToBoolean(parameters["IsSendAsEmail"]) : false;
                bool IsRemovePictureWaterMark = parameters.ContainsKey("IsRemovePictureWaterMark") ? Convert.ToBoolean(parameters["IsRemovePictureWaterMark"]) : false;
                bool IsSuppressPreparedBySignature = parameters.ContainsKey("IsSuppressPreparedBySignature") ? Convert.ToBoolean(parameters["IsSuppressPreparedBySignature"]) : false;
                bool IsSuppressApprovedBySignature = parameters.ContainsKey("IsSuppressApprovedBySignature") ? Convert.ToBoolean(parameters["IsSuppressApprovedBySignature"]) : false;

                ArrayList preApprovePersonnelIds = parameters.ContainsKey("preApprovePersonnelIds") ? (ArrayList)parameters["preApprovePersonnelIds"] : null;
                Session session = parameters.ContainsKey("session") ? (Session)parameters["session"] : null;

                Thread thread = new Thread(async () =>
                {
                    var localInventoryDataset = new InventoryDataset();

                    using (UnitOfWork uow = new UnitOfWork())
                    {
                        await Enterprise.Controls.Globals.CopyToDataSetAsync<InventoryDataset>(viewName: "DocumentInfoView", whereClause: $"DocumentId={DocumentId}", dataSet: localInventoryDataset, session: uow);

                        await Enterprise.Controls.Globals.CopyToDataSetAsync<InventoryDataset>(viewName: "SOAHeaderView", whereClause: $"DocumentId={DocumentId}", dataSet: localInventoryDataset, session: uow);

                        await Enterprise.Controls.Globals.CopyToDataSetAsync<InventoryDataset>(viewName: "SOADetailView", whereClause: $"DocumentId={DocumentId}", dataSet: localInventoryDataset, session: uow);

                    }


                    //this.sOAHeaderViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                    //this.sOADetailViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                    //this.documentInfoViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;


                    //this.sOAHeaderViewTableAdapter.FillByDocumentId(localInventoryDataset.SOAHeaderView, DocumentId);
                    var SOAId = localInventoryDataset.SOAHeaderView.Rows[0]["StatementOfAccountId"];

                    DocumentInfoView docLog = DocumentInfoView.GetByDocumentId(DocumentId);

                    //this.sOADetailViewTableAdapter.FillBySOAId(localInventoryDataset.SOADetailView, Convert.ToInt32(SOAId));
                    //this.documentInfoViewTableAdapter.FillByDocumentId(localInventoryDataset.DocumentInfoView, Convert.ToInt32(DocumentId));
                    DataRowView SOADocNo = localInventoryDataset.DocumentInfoView.Rows[0]["BranchDocNo"] as DataRowView;
                    ////foreach (DataRow row in localInventoryDataset.StockIssuanceDetailView.Rows)
                    ////{
                    ////    row.BeginEdit();
                    ////    string desc = row["Description"].ToString();
                    ////    desc = desc.Replace("¾", " 3/4");
                    ////    desc = desc.Replace("¼", " 1/4");
                    ////    row["Description"] = desc.Replace("½", " 1/2");
                    ////    row.EndEdit();
                    ////}


                    Enterprise.Reports.xrptSOA rpt = new Reports.xrptSOA();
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
                    //if (localInventoryDataset.StockIssuanceDetailView.Count > 5)
                    //    rpt.PageSize = new Size(850, 1100);
                    //else
                    //  rpt.PageSize = new Size(850, 550);
                    rpt.DataSource = localInventoryDataset;

                    ReportPrintTool printTool = new ReportPrintTool(rpt);
                    if (IsPreview & !IsDesign)
                    {
                        // Override the Send Pdf command.
                        var commHandler = new Enterprise.Controls.Reports.MyCommandHandler();
                        commHandler.DocLog = docLog;
                        printTool.PreviewForm.Text = docLog.DocNo;
                        commHandler.contactName = string.Empty;
                        printTool.PrintingSystem.AddCommandHandler(commHandler);

                        printTool.ShowRibbonPreviewDialog();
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
                thread.Name = $"PreviewSOA-{DocumentId.ToString()}";
                threads.Add(thread);
                thread.Start();

            }

        }



        #endregion "Generate Report"

        #region "BuildReport"


        public XtraReport BuildStockReceiptReport(int DocumentId)
        {

            var localInventoryDataset = new InventoryDataset();

            using (UnitOfWork uow = new UnitOfWork())
            {
                Enterprise.Controls.Globals.CopyToDataSetAsync<InventoryDataset>(viewName: "DocumentInfoView", whereClause: $"DocumentId={DocumentId}", dataSet: localInventoryDataset, session: uow).GetAwaiter().GetResult();

                Enterprise.Controls.Globals.CopyToDataSetAsync<InventoryDataset>(viewName: "StockReceiptHeaderView", whereClause: $"DocumentId={DocumentId}", dataSet: localInventoryDataset, session: uow).GetAwaiter().GetResult();

                Enterprise.Controls.Globals.CopyToDataSetAsync<InventoryDataset>(viewName: "StockReceiptDetailView", whereClause: $"DocumentId={DocumentId}", dataSet: localInventoryDataset, session: uow).GetAwaiter().GetResult();

            }

            DocumentInfoView rrDocLog = DocumentInfoView.GetByDocumentId(DocumentId);

            DocumentInfoView docInfoRow = DocumentInfoView.GetByDocumentId(DocumentId);

            DataRow rrHeader = null;
            if (localInventoryDataset.StockReceiptHeaderView.Rows.Count == 1)
                rrHeader = localInventoryDataset.StockReceiptHeaderView.Rows[0] as DataRow;

            foreach (DataRow row in localInventoryDataset.StockReceiptDetailView.Rows)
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

            Enterprise.Reports.xrptStockReceipt rpt = new xrptStockReceipt();// XtraReportStockReceipt();

            bool IsExistCustommizedRpt = McREAD.Utilities.CFunctions.RestoreReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

            rpt.BindLoadedReport();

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
                    APref.Text = "A/P Reference: ";
                    if (stockReceipt.AP_VoucherIds != null)
                    {

                         int[] voucherIds = stockReceipt.AP_VoucherIds.Trim().GetIDsOnly();

                        for (int i = 0; i < voucherIds.Length; i++)
                        {
                            var vHeader = VoucherHeader.GetByVoucherId(voucherIds[i]);
                            string label = DocumentInfoView.GetByDocumentId(vHeader.DocumentId).DocNo;
                            if (vHeader.IsCancelled)
                            {
                                label = $"<s>{label}</s>";
                            }
                            else
                                label = $"<u>{label}</u>";

                            APref.Text += (i == 0 ? "" : ", ") + label;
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
                                string label = DocumentInfoView.GetByDocumentId(apInfo.DocumentId).DocNo;
                                if (apInfo.IsCancelled)
                                {
                                    label = $"<s>{label}</s>";
                                }
                                else
                                    label = $"<u>{label}</u>";
                                if (apInfo != null)
                                    APref.Text += label;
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
                            string labelJV = DocumentInfoView.GetByDocumentId(jvVoucher.DocumentId).DocNo;
                            string labelCV = DocumentInfoView.GetByDocumentId(motherVoucher.DocumentId).DocNo;   
                            if (jvVoucher.IsCancelled)
                            {
                                labelJV = $"<s>{labelJV}</s>";
                            }
                            else
                                labelJV = $"<u>{labelJV}</u>";
                            if (motherVoucher.IsCancelled)
                                {
                                labelCV = $"<s>{labelCV}</s>";
                            }
                            else
                                labelCV = $"<u>{labelCV}</u>";
                            JVref.Text += (i == 0 ? "" : ", ") + labelJV;
                            JVref.Text += $" > Pp {labelCV}";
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

            var preparedByPersonnel = Personnel.GetByPersonnelId((int)rrDocLog.CreatedBy);


            rpt.preparedBy = preparedByPersonnel;

            rpt.receivedBy = Personnel.GetByPersonnelId(stockReceipt.StockReceivedBy);

            if (!IsExistCustommizedRpt)
            {
                rpt.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Custom;
                if (localInventoryDataset.StockReceiptDetailView.Count > 5)
                    rpt.PageSize = new Size(850, 1100);
                else
                    rpt.PageSize = new Size(850, 550);
            }

            rpt.DataSource = localInventoryDataset;


            rpt.CreateDocumentAsync().Wait();

            return rpt;

        }

        public XtraReport BuildDeliveryReceiptReport(Dictionary<string, object> parameters)
        {

            int DocumentId = Convert.ToInt32(parameters["DocumentId"]);
            bool IsPreview = parameters.ContainsKey("IsPreview") ? Convert.ToBoolean(parameters["IsPreview"]) : false;

            bool IsDesign = parameters.ContainsKey("IsDesign") ? Convert.ToBoolean(parameters["IsDesign"]) : false;
            bool IsSendAsEmail = parameters.ContainsKey("IsSendAsEmail") ? Convert.ToBoolean(parameters["IsSendAsEmail"]) : false;
            bool IsRemovePictureWaterMark = parameters.ContainsKey("IsRemovePictureWaterMark") ? Convert.ToBoolean(parameters["IsRemovePictureWaterMark"]) : false;

            Session session = parameters.ContainsKey("session") ? (Session)parameters["session"] : null;



            var localInventoryDataset = new InventoryDataset();

            XPCollection listOfPersonnelApproved = null;

            using (UnitOfWork uow = new UnitOfWork())
            {
                Enterprise.Controls.Globals.CopyToDataSetAsync<InventoryDataset>(viewName: "DocumentInfoView", whereClause: $"DocumentId={DocumentId}", dataSet: localInventoryDataset, session: uow).GetAwaiter().GetResult();

                Enterprise.Controls.Globals.CopyToDataSetAsync<InventoryDataset>(viewName: "DRHeaderEntityView", whereClause: $"DocumentId={DocumentId}", dataSet: localInventoryDataset, session: uow).GetAwaiter().GetResult();

                Enterprise.Controls.Globals.CopyToDataSetAsync<InventoryDataset>(viewName: "DeliveryDetailView", whereClause: $"DocumentId={DocumentId}", dataSet: localInventoryDataset, session: uow).GetAwaiter().GetResult();

            }

            var docInfoRow = localInventoryDataset.DocumentInfoView.Rows[0];

            foreach (DataRow row in localInventoryDataset.DeliveryDetailView.Rows)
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

            Enterprise.Reports.xrptDR rpt = new Reports.xrptDR();

            McREAD.Utilities.CFunctions.RestoreReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            var rrNo = rpt.Report.FindControl("xrBarCodeDrNo", true);
            if (rrNo != null)
                rrNo.Text = docInfoRow["DocNo"].ToString().Contains(docInfoRow["OfficeCode"].ToString()) ? docInfoRow["DocNo"].ToString() : docInfoRow["OfficeCode"].ToString() + "-" + docInfoRow["DocNo"].ToString();

            DocumentInfoView drDocLog = DocumentInfoView.GetByDocumentId(DocumentId, session: session);
            var preparedByPersonnel = Personnel.GetByPersonnelId((int)drDocLog.CreatedBy, session: session);
            // var receivedByPersonnel = Personnel.GetByPersonnelId((int)drHeader.StockReceivedBy);
            XRLabel preparedByName = rpt.FindControl("xrLabelPreparedBy", true) as XRLabel;
            if (preparedByName != null)
                preparedByName.Text = preparedByPersonnel.FullNameWithMiddleInitial();
            rpt.preparedBy = preparedByPersonnel;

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
                    i++;
                }

                // BlobFieldObject signature = rpt.ReportDefinition.ReportObjects["PictureSignature"] as BlobFieldObject;
                //signature.ObjectFormat.
                //   signature.ObjectFormat.EnableSuppress = signature.ObjectFormat.EnableSuppress = Enterprise.Controls.Globals.IsSuppressShowingOfVoucherSignature;
            }


            rpt.PaperKind = DevExpress.Drawing.Printing.DXPaperKind.Letter;

            //if (localInventoryDataset.StockReceiptDetailView.Count > 5)
            //    rpt.PageSize = new Size(850, 1100);
            //else
            //    rpt.PageSize = new Size(850, 550);
            rpt.DataSource = localInventoryDataset;

            //ReportPrintTool printTool = new ReportPrintTool(rpt);
            //if (IsPreview)
            //    printTool.ShowRibbonPreviewDialog();
            //else
            //    printTool.Print();
            //ReportDesignTool designTool = new ReportDesignTool(rpt);
            //designTool.ShowDesignerDialog();

            rpt.CreateDocument();

            return rpt;

        }


        public XtraReport BuildCommercialDeliveryReceiptReport(Dictionary<string, object> parameters)
        {
            int DocumentId = Convert.ToInt32(parameters["DocumentId"]);
            bool IsPreview = parameters.ContainsKey("IsPreview") ? Convert.ToBoolean(parameters["IsPreview"]) : false;

            bool IsDesign = parameters.ContainsKey("IsDesign") ? Convert.ToBoolean(parameters["IsDesign"]) : false;
            bool IsSendAsEmail = parameters.ContainsKey("IsSendAsEmail") ? Convert.ToBoolean(parameters["IsSendAsEmail"]) : false;
            bool IsRemovePictureWaterMark = parameters.ContainsKey("IsRemovePictureWaterMark") ? Convert.ToBoolean(parameters["IsRemovePictureWaterMark"]) : false;
            bool IsPrintPriceInfo = parameters.ContainsKey("IsPrintPriceInfo") ? Convert.ToBoolean(parameters["IsPrintPriceInfo"]) : false;
            ArrayList preApprovePersonnelIds = parameters.ContainsKey("preApprovePersonnelIds") ? (ArrayList)parameters["preApprovePersonnelIds"] : null;

            var localInventoryDataset = new InventoryDataset();

            Session session = new Session();

            this.dRHeaderEntityViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
            this.deliveryDetailViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
            this.documentInfoViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;


            this.dRHeaderEntityViewTableAdapter.FillByDocumentId(localInventoryDataset.DRHeaderEntityView, DocumentId);
            // this.stockIssuanceHeaderViewTableAdapter.FillByDocumentId(localInventoryDataset.StockIssuanceHeaderView, DocumentId);
            this.deliveryDetailViewTableAdapter.FillByDocumentId(localInventoryDataset.DeliveryDetailView, DocumentId);
            this.documentInfoViewTableAdapter.FillByDocumentId(localInventoryDataset.DocumentInfoView, Convert.ToInt32(DocumentId));
            int lastPackageId = 0;
            PackageAlias aliasUoM = null;

            foreach (DataRow row in localInventoryDataset.DeliveryDetailView.Rows)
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

            Enterprise.Reports.xrptCommercialStockDelivery rpt = new Enterprise.Reports.xrptCommercialStockDelivery();
            McREAD.Utilities.CFunctions.RestoreReportLayout(this.Name, rpt, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

            XRLabel consigneeAddress = rpt.FindControl("xrLabelConsigneeAddress", true) as XRLabel;

            if (consigneeAddress != null)
            {
                DataRow drHeaderRow = localInventoryDataset.DRHeaderEntityView[0] as DataRow;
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


            rpt.ScriptsSource = string.Empty;
            rpt.DataSource = localInventoryDataset;


            int pageCount = 0;
            for (int i = 0; i < rpt.PrintingSystem.Pages.Count; i++)
            {
                if (i > 0) // page index is zero-based, so 1 = 2nd page
                    rpt.PrintingSystem.Pages[i].AssignWatermark(new PageWatermark
                    {
                        Image = Image.FromFile(rpt.GetPictureWatermarkPath(imageName: "CommercialDR.jpg", isNew: true, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, NetworkFolder: Enterprise.Controls.Globals.NetworkFolder)),
                        ImageTransparency = 0,
                        ShowBehind = true,
                        ImageAlign = ContentAlignment.BottomCenter,
                        ImageTiling = false,
                        ImageViewMode = ImageViewMode.Stretch,
                        ImagePosition = WatermarkPosition.Behind
                    });
            }

            rpt.CreateDocument();

            return rpt;
        }


        private XtraReport BuildChargeInvoiceReport(Dictionary<string, object> parameters)
        {

            int DocumentId = Convert.ToInt32(parameters["DocumentId"]);
            bool IsPreview = parameters.ContainsKey("IsPreview") ? Convert.ToBoolean(parameters["IsPreview"]) : false;

            bool IsDesign = parameters.ContainsKey("IsDesign") ? Convert.ToBoolean(parameters["IsDesign"]) : false;
            bool IsSendAsEmail = parameters.ContainsKey("IsSendAsEmail") ? Convert.ToBoolean(parameters["IsSendAsEmail"]) : false;
            bool IsRemovePictureWaterMark = parameters.ContainsKey("IsRemovePictureWaterMark") ? Convert.ToBoolean(parameters["IsRemovePictureWaterMark"]) : false;
            ArrayList preApprovePersonnelIds = parameters.ContainsKey("preApprovePersonnelIds") ? (ArrayList)parameters["preApprovePersonnelIds"] : null;

            Session session = new Session();

            var localInventoryDataset = new InventoryDataset();

            this.salesHeaderViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
            this.salesViewByStockItemTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
            this.documentInfoViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;

            this.salesHeaderViewTableAdapter.FillByDocumentId(localInventoryDataset.SalesHeaderView, DocumentId);
            // this.stockIssuanceHeaderViewTableAdapter.FillByDocumentId(localInventoryDataset.StockIssuanceHeaderView, DocumentId);
            this.salesViewByStockItemTableAdapter.FillByDocumentId(localInventoryDataset.SalesViewByStockItem, DocumentId);
            this.documentInfoViewTableAdapter.FillByDocumentId(localInventoryDataset.DocumentInfoView, Convert.ToInt32(DocumentId));
            // if Sales doc Exist
            //if (localInventoryDataset.SalesHeaderView.Rows.Count > 0)
            //{
            string strRefDoc = "";
            int lastPackageId = 0;
            PackageAlias aliasUoM = null;
            foreach (DataRow row in localInventoryDataset.SalesViewByStockItem.Rows)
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


            if (!Convert.IsDBNull(localInventoryDataset.SalesHeaderView.Rows[0]["ReferenceDoc2"]))
            {
                localInventoryDataset.SalesHeaderView.Rows[0]["ReferenceDoc2"] += "/" + strRefDoc;
            }
            else
            {
                localInventoryDataset.SalesHeaderView.Rows[0]["ReferenceDoc2"] += strRefDoc;
            }

            Enterprise.Reports.xrptChargeInvoice rpt = new xrptChargeInvoice();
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

                if (entityInfo.ContactInfo != null)
                    if (xrBuyerAddress != null)
                    {
                        if (entityInfo.ContactInfo.Address1 != null)
                            xrBuyerAddress.Text = entityInfo.ContactInfo.Address1;
                    }

                if (entityInfo.BusinessStyle != null)
                    if (xrBusinessStyle != null)
                        xrBusinessStyle.Text = entityInfo.BusinessStyle;

                if (entityInfo.TIN != null)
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
            //if (localInventoryDataset.StockReceiptDetailView.Count > 5)
            //    rpt.PageSize = new Size(850, 1100);
            //else
            //    rpt.PageSize = new Size(850, 550);
            rpt.ScriptsSource = string.Empty;
            rpt.DataSource = localInventoryDataset;

            for (int i = 0; i < rpt.PrintingSystem.Pages.Count; i++)
            {
                if (i > 0) // page index is zero-based, so 1 = 2nd page
                    rpt.PrintingSystem.Pages[i].AssignWatermark(new PageWatermark
                    {
                        Image = Image.FromFile(rpt.GetPictureWatermarkPath(imageName: "ChargeInvoice.jpg", isNew: true, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, NetworkFolder: Enterprise.Controls.Globals.NetworkFolder)),
                        ImageTransparency = 0,
                        ShowBehind = true,
                        ImageAlign = ContentAlignment.BottomCenter,
                        ImageTiling = false,
                        ImageViewMode = ImageViewMode.Stretch,
                        ImagePosition = WatermarkPosition.Behind
                    });
            }


            rpt.CreateDocument();

            return rpt;

        }


        #endregion "BuildReport"

    }

}
