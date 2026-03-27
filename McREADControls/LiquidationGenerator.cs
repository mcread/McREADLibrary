using DevExpress.CodeParser.Diagnostics;
using DevExpress.Map.Native;
using DevExpress.Xpf.Layout.Core;
using DevExpress.Xpo;
using DevExpress.XtraDiagram.Base;
using DevExpress.XtraSpreadsheet.TileLayout;
using Enterprise.Controls.Resolver;
using Enterprise.Types;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.Generated.XPO.HelperClasses;
using Enterprise.Types.GeneratedTypes.XPO;
using McREAD.GlobalClasses;
using McREAD.Utilities;
using McREAD.Utilities.GlobalClasses;
using McREAD.Utilities.Helpers;
using Microsoft.Office.Interop.Outlook;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using static Enterprise.Controls.Globals;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using IEntity = McREAD.GlobalClasses.IEntity;
using IEntityReadOnly = McREAD.GlobalClasses.IEntityReadOnly;
using VoucherDetail = Enterprise.Types.GeneratedTypes.XPO.VoucherDetail;

namespace Enterprise.Controls
{
    public class LiquidationVoucherDetailService
    {
        #region helper DTO

        private class TriggerAccount
        {
            public int AccountId;
            public string Rule;
        }

        #endregion

        #region public API
        /*
        public void RebuildVoucherDetails(
            IList<LiquidationRecord> liquidationRecords,
            IEnumerable<LiquidationTemplate> templates,
            IEnumerable<LiquidationTemplateDetail> templateDetails,
            IList<cVoucherDetail> existingVoucherDetails)
        {
            var generated = Generate(liquidationRecords, templates, templateDetails);

            ApplyDetailDiff(existingVoucherDetails, generated);
        }

        */

        public List<Liquidation.LiquidationVoucher> BuildVouchers(
       IList<IVoucherContext> contexts,
       IEnumerable<VoucherTemplate> templates,
       IEnumerable<VoucherTemplateDetail> templateDetails)
        {   
               return contexts
                 .Select(r => BuildVoucher(r, templates, templateDetails))
                 .ToList();                               
        }    




        public async void PostVoucher(List<Liquidation.LiquidationVoucher> liquidationVoucherList, Session session = null)
        {
            if (session == null)
                session = new Session();


            bool hasCancelledItems = false;

            foreach (var liqVoucher in liquidationVoucherList)
            {
                if (liqVoucher != null)
                {
                    if (liqVoucher.LiquidationInfo != null)
                    {
                        foreach (Liquidation.LiquidationRecord liqRec in liqVoucher.LiquidationInfo)
                        {
                            if (liqRec.LinkedPrepayment != null)
                            {
                                //if prepayment voucher checked or already paid and check number is assigned
                                if (liqRec.LinkedPrepayment.IsToBeValidated)
                                {
                                    liqRec.PPHeader.MarkValidated(Enterprise.Controls.Globals.LoggedPersonnel);
                                    liqRec.PPHeader.Reload();

                                    Globals.UpdateSubsidiaryLedgers(liqRec.LinkedPrepayment.PrepaymentVoucher.VoucherId, Enterprise.Controls.Globals.LoggedPersonnel, IsForced: true);

                                    TransactionLog transLog = new TransactionLog();
                                    // transLog.GetTransactionLogId(Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId), DateTime.Now, description: String.Format("{0}  {1}", Convert.ToString(Convert.ToString(DocInfo.DocNo)), Convert.ToString(VoucherHead.Name), "Confirmed " + DocInfo.DocCode), action: "Confirm " + DocInfo.DocCode, hostBranch: Enterprise.Controls.Globals.DefaultBranch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: VoucherHead.DocumentId);

                                }
                                //Cancel the prepayment voucher if no check number assigned and not yet cancelled already
                                else
                                {
                                    if (liqRec.LinkedPrepayment.IsToBeCancelled)
                                    {
                                        //cancel the prepayment voucher
                                        Enterprise.Controls.xfrmVoucher.CancelVoucher(liqRec.LinkedPrepayment.PrepaymentVoucher, $"Prepayment voucher was cancelled reason: {liqRec.LinkedPrepayment.Explanation}");
                                        liqRec.PPHeader.Reload();
                                        liqRec.LinkedPrepayment.PrepaymentVoucher.Reload();
                                        liqVoucher.VoucherInfo.DocCode = Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.AccountsPayableDocumentCode;
                                    }
                                }
                            }

                            if (liqRec.LinkedLiquidation != null)
                            {
                                if (liqRec.LinkedLiquidation.IsToBeCancelled)
                                {
                                    //cancel the liquidation voucher
                                    VoucherHeader liquidatedVoucher = VoucherHeader.GetByVoucherId(liqRec.LinkedLiquidation.LiquidationVoucher.VoucherId, session: session);
                                    if (liquidatedVoucher != null)
                                    {
                                        Enterprise.Controls.xfrmVoucher.CancelVoucher(liquidatedVoucher, $"AP voucher was cancelled reason: {liqRec.LinkedLiquidation.Explanation}");
                                        liquidatedVoucher.Reload();
                                        continue;
                                    }
                                }
                            }
                        
                        }
                    }

                    if (liqVoucher.VoucherInfo.TotalAmount == 0)
                    {
                        hasCancelledItems = true;
                        continue;
                    }

                    var refs = liqVoucher.VoucherInfo.GetEntityRefs();

                    var refReceiptDetailIds = liqVoucher.VoucherInfo.GetEntityRefs(entityName:"StockReceiptDetail");

                    EntityRef refVoucherTobeLiquidated = refs.FirstOrDefault(x => x.Entity == "MotherVoucher");

                    EntityRef refPO = refs.FirstOrDefault(x => x.Entity == "PurchaseOrder");


                    XpoEntityResolver resolver = new XpoEntityResolver(session);


                    if (refVoucherTobeLiquidated != null)
                    {

                        VoucherHeader voucherTobeLiquidated = resolver.Resolve<VoucherHeader>((int)refVoucherTobeLiquidated.Id);
                        if (voucherTobeLiquidated != null)
                        {
                            if (voucherTobeLiquidated.IsCancelled)
                            {

                                DocumentInfoView voucherToBeLiquidatedDocInfo = DocumentInfoView.GetByDocumentId(voucherTobeLiquidated.DocumentId, session: session);

                                var liquidations = JV_Liquidation.GetByMotherVoucherId(voucherTobeLiquidated.VoucherId, session: session);

                                foreach (VoucherHeader LiqJV in liquidations)
                                {
                                    if (!LiqJV.IsCancelled)
                                    {
                                        Enterprise.Controls.xfrmVoucher.CancelVoucher(LiqJV, $"{voucherToBeLiquidatedDocInfo.DocNo} was cancelled, hence source reference {voucherToBeLiquidatedDocInfo.DocNo} is also cancelled");
                                        LiqJV.Reload();
                                    }
                                }

                            }

                        }

                    }

                    VoucherHeader liquidationVoucher = Globals.GenerateVoucher(voucherStruct: liqVoucher.VoucherInfo, session: session);

                    foreach (var rcptdtlId in refReceiptDetailIds)
                    {
                        if (rcptdtlId == null) continue;

                        StockReceiptDetail rrDetail = resolver.Resolve<StockReceiptDetail>(rcptdtlId.Id);
                        StockReceipt rrDoc = resolver.Resolve<StockReceipt>((int)rrDetail.StockReceiptId);
                        PurchaseOrder PO = null;
                        
                        if (refPO != null)
                            PO = resolver.Resolve<PurchaseOrder>((int)refPO.Id);

                        VoucherHeader voucherToBeLiquidated = null;

                        if (refVoucherTobeLiquidated != null)
                        {

                            voucherToBeLiquidated = resolver.Resolve<VoucherHeader>((int)refVoucherTobeLiquidated.Id);

                            if (voucherToBeLiquidated != null)
                                if (!voucherToBeLiquidated.IsCancelled)
                                {
                                    //Save JVLiquadation
                                    JV_Liquidation jvLiquidation = JV_Liquidation.GetByLiquidationVoucherId(liquidationVoucherId: liquidationVoucher.VoucherId, session: session);

                                    if (jvLiquidation == null)
                                        jvLiquidation = new JV_Liquidation(session);

                                    jvLiquidation.ReferenceDocumentId = PO.DocumentId; //PO that contains the voucher number of supplier advance
                                    jvLiquidation.ReferenceServiceDocumentId = rrDoc.DocumentId;
                                    jvLiquidation.Mother_VoucherId = refVoucherTobeLiquidated.Id; //supplier advance voucher
                                    jvLiquidation.LiquidationAmount = liquidationVoucher.TotalAmount;
                                    jvLiquidation.Liquidation_VoucherId = (liquidationVoucher != null ? liquidationVoucher.VoucherId : 0); //liquidation voucher
                                    jvLiquidation.ReferenceServiceDetailId = rrDetail.StockReceiptDetailId;
                                    jvLiquidation.UpdateReferenceServiceDetailIds(rrDetail.StockReceiptDetailId);

                                    jvLiquidation.Save();
                                    jvLiquidation.Reload();
                                }
                        }
                        //var rrDetail = StockReceiptDetail.GetByStockReceiptDetailId(Convert.ToInt32(stockReceiptDetailId));
                        if (rrDetail != null)
                        {

                            if (liqVoucher.VoucherInfo.DocCode == Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.GeneralJournalDocumentCode)
                            {
                                //for liquidation of prepayment to supplier
                                rrDetail.UpdateLiquidationDocumentIds(liquidationVoucher.DocumentId);
                                if (voucherToBeLiquidated != null)
                                {
                                    if (!voucherToBeLiquidated.IsCancelled)
                                    {
                                        rrDetail.UpdatePrepaymentDocumentIds(voucherToBeLiquidated.DocumentId);
                                    }
                                }
                            }
                            else if (liqVoucher.VoucherInfo.DocCode == Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.AccountsPayableDocumentCode)
                            {
                                //for liquidation of accounts payable
                                // rrDetail.UpdateAPDocumentIds(liquidationVoucher.DocumentId);
                                rrDetail.UpdateAPDocumentIds(liquidationVoucher.DocumentId);
                                //rrDoc.UpdateIDWithValue(IDField: "AP_VoucherIds", id: liquidationVoucher.VoucherId, value: Convert.ToDecimal(liquidationVoucher.TotalAmount));
                                rrDoc.UpdateAP_VoucherIds(liquidationVoucher.VoucherId);
                                //if (rrDetail.PurchaseOrderStockId != null)
                                //{
                                //    PurchaseOrderDetailForStock poDtl = resolver.Resolve<PurchaseOrderDetailForStock>((int)rrDetail.PurchaseOrderStockId);
                                //    if (poDtl!=null)
                                //    {
                                //        poDtl.UpdatePrepaymentDocumentIds(liquidationVoucher.DocumentId);
                                //    }
                                //}
                            }

                        }

                    }


                    /*
                                   var reportData = new McREAD.Interfaces.ReportData();
                                   reportData.Parameters = new System.Collections.Generic.Dictionary<string, object>();

                                   VoucherHeader voucherHeader = VoucherHeader.GetByVoucherId(Convert.ToInt32(liquidationVoucher.VoucherId));
                                   if (voucherHeader != null)
                                   {
                                       DocumentLog docLog = DocumentLog.GetByDocumentId(Convert.ToInt32(voucherHeader.DocumentId));

                                       if (docLog != null)
                                       {
                                           reportData.DocumentType = DocumentType.GetByDocCode(docLog.DocCode);

                                           reportData.Parameters.Add("VoucherId", Convert.ToInt32(voucherHeader.VoucherId));
                                           reportData.Parameters.Add("IsSuppressedCheckInfo", true);
                                           reportData.Parameters.Add("IsPrint", false);
                                           reportData.Parameters.Add("ReportName", Enterprise.Controls.Globals.CV_Filename);
                                           reportData.Parameters.Add("IsPrintSignature", false);
                                           await Enterprise.Controls.Tools.ReportService.GenerateAccountingReportsAsync(reportData);
                                       }
                                   }
                                   */


                }



            }
        }

        #endregion

        #region generation

        private List<cVoucherDetail> Generate(
            IEnumerable<LiquidationRecord> liquidationRecords,
            IEnumerable<VoucherTemplate> templates,
            IEnumerable<VoucherTemplateDetail> templateDetails)
        {
            return
            (
                from r in liquidationRecords
                from trigger in GetTriggerAccounts(r)

                join t in templates
                    on trigger.AccountId equals t.AccountId

                join td in templateDetails
                    on t.VoucherTemplateId equals td.VoucherTemplateId

                let amount = ResolveAmount(r, td.InputKey)
                where amount != 0

                select BuildDetail(r, td, amount)
            ).ToList();
        }

        #endregion

        #region builders


        /*
                private LiquidationVoucher BuildVoucher(
            LiquidationRecord record, 
            IEnumerable<VoucherTemplate> templates,
            IEnumerable<VoucherTemplateDetail> templateDetails, Session session = null)
                {
                    string explanation = string.Empty;
                    string particulars = string.Empty;
                    IList<cVoucherDetail> existingVoucherDetails = null;

                     LiquidationVoucher existingLiquidationVoucher = GetVoucher(liquidationRecord: record, voucherId: record.MotherVoucherId.HasValue ? record.MotherVoucherId.Value : 0, session: session);

                    cVoucher existingVoucher = existingLiquidationVoucher != null ? existingLiquidationVoucher.VoucherInfo: null;

                    // 1. Ensure voucher object
                    var voucher = existingVoucher ?? CreateNewVoucher(record);

                    if (voucher.Detail == null)
                        voucher.Detail = new List<cVoucherDetail>();


                    var details =
                    (
                        from trigger in GetTriggerAccounts(record)
                        join t in templates on trigger.AccountId equals t.AccountId
                        join d in templateDetails on t.LiquidationTemplateId equals d.LiquidationTemplateId
                        let amount = ResolveAmount(record, d.AmountRule)
                        where amount != 0
                        select BuildDetail(record, d, amount)
                    ).ToList();

                    foreach (var d in details)
                    {
                        d.SetSubsidiaryEntity(accountId: d.AccountId, record.RRDoc);
                    }

                    //var header = BuildHeader(record, details);

                    // 3. Reconcile details (ADD / UPDATE / CANCEL)
                    ApplyDetailDiff(voucher.Detail, details);

                    // 4. Rebuild header
                    voucher.Header = BuildOrUpdateHeader(voucher.Header, record, voucher.Detail);

                    string ppChkDetails = string.Empty;
                    if (record.PPCheck != null)
                    {
                        ppChkDetails = $"Bank: {record.PPCheck.PayingBank}, Check Amount:" + record.PPCheck.CheckAmount.ToString("N2");
                        if (record.PPCheck.CheckNumber != null)
                            ppChkDetails += " w/ CN#: " + (record.PPCheck.CheckNumber != null ? record.PPCheck.CheckNumber.Trim() : "") + record.PPCheck.CheckDate != null ? ", CheckDate: " + record.PPCheck.CheckDate.ToString("dddd, dd MMMM yyyy") : "";
                    }

                    string ppRemarks = string.Empty;
                    if (record.PPHeader != null)
                    {
                        ppRemarks = $"Liquidation to prepayment made to {record.PODocInfo.DocNo},  {record.PPDocInfo.DocNo} {ppChkDetails}";
                    }

                    particulars = $"Stock Receipt: {record.RRDocInfo.DocNo} / {record.RRDocInfo.ReferenceDoc}, {ppRemarks} ";

                    if (record.RRLineInfo != null)
                        particulars += " Details: " + record.RRLineInfo.ItemDescription;

                    if (explanation != string.Empty)
                    {
                        particulars = particulars.RemoveFrom(" | Previous Liquidations:");
                        particulars += $" | Previous Liquidations: {explanation}";
                    }

                    string docReference = string.Empty;
                    if (record.RRDoc.ReferenceDoc != null)
                        docReference = record.RRDoc.ReferenceDoc.Trim();

                    docReference += " / " + record.RRDocInfo.DocNo;


                    voucher.TransactionDate = record.RRDoc.TransactionDate;
                    //ProviderId = record.RRDoc.ProviderId;
                    // voucher.Header = header;
                    voucher.Detail = details;
                    voucher.TotalAmount = (double)details.Sum(x => x.Debit);
                    voucher.IsForLiquidation = true;
                    voucher.IsCancelled = false;
                    voucher.Particulars = particulars;
                    voucher.DocReference = docReference;

                    if (record.PPHeader != null)
                    {
                        voucher.DocCode = Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.GeneralJournalDocumentCode;
                        voucher.ReferenceDocumentId = record.PPDocInfo.DocumentId;
                        voucher.ServiceDocumentId = record.RRDoc.DocumentId;
                        voucher.HostBranchId = (int)DocumentLog.GetByDocumentId((int)record.PPDocInfo.DocumentId).HostBranchId;
                        voucher.IsValidate = record.PPHeader.IsPaid || record.PPHeader.IsChecked || record.PPHeader.IsApproved || record.PPHeader.IsValidated;
                        voucher.CostCenterId = record.PPHeader.CostCenterId;
                    }
                    else
                    {
                        voucher.DocCode = Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.AccountsPayableDocumentCode;
                        voucher.ReferenceDocumentId = record.PODocInfo.DocumentId;
                        voucher.ServiceDocumentId = record.RRDoc.DocumentId;
                        voucher.HostBranchId = (int)record.PODocInfo.HostBranchId;
                        voucher.IsValidate = true;
                        voucher.CostCenterId = record.RRLineInfo != null
                            ? record.RRLineInfo.CostCenterId
                            : null;
                    }

                    voucher.SetSubsidiaryEntity(record.RRDoc);

                    return new LiquidationVoucher(voucher: voucher, liquidationRecord: record);
                }
        */

        private Liquidation.LiquidationVoucher BuildVoucher(
    IVoucherContext context,
    IEnumerable<VoucherTemplate> templates,
    IEnumerable<VoucherTemplateDetail> templateDetails, Session session = null)
        {
            //string explanation = string.Empty;
            //string particulars = string.Empty;
            //IList<cVoucherDetail> existingVoucherDetails = null;


            var refs = context.GetEntityRefs();

            //var refReceiptDetailIds = context.GetAttachments<EntityRef>().Where(c => c.Entity == "StockReceiptDetail");

            var refReceiptDetailIds = context.GetEntityRefs(entityName: "StockReceiptDetail");

            EntityRef refVoucherTobeLiquidated = refs.FirstOrDefault(x => x.Entity == "MotherVoucher");
            EntityRef refPO = refs.FirstOrDefault(x => x.Entity == "PurchaseOrder");

            XpoEntityResolver resolver = new XpoEntityResolver(session);

            Liquidation.LiquidationRecord record = null;// context.GetSingle<LiquidationRecord>();

            List<Liquidation.LiquidationRecord> records = context
    .GetAttachments<List<Liquidation.LiquidationRecord>>()
     .FirstOrDefault();//.SelectMany(list => list)  // Flatten all inner lists
   // .ToList();// context.GetAttachments<List<Liquidation.LiquidationRecord>>();

            if (records != null)
            {
                record = records.Select(r => r).FirstOrDefault();
            }

            VoucherTemplate template = templates.SingleOrDefault(t => t.DocCode == context.DocCode);

            //VoucherTemplate template = _provider.Get(templateCode);

            //VoucherDiagnostics diag = context.GetAttachment<VoucherDiagnostics>();
            //if (diag == null)
            //{
            //    diag = new VoucherDiagnostics();
            //    context.AddAttachment(diag);
            //}

            //// Validate required attachments
            //foreach (VoucherTemplateRule rule in template.Rules)
            //{
            //    if (!context.HasAttachment(rule.RequiredAttachmentType))
            //    {
            //        diag.Errors.Add(
            //            "Missing attachment: " + rule.RequiredAttachmentType.Name +
            //            " (" + rule.Description + ")"
            //        );
            //    }
            //}

            //if (diag.HasErrors)
            //    return null;

            if (refVoucherTobeLiquidated != null)
            {
                var voucherToBeLiquidated = resolver.Resolve<VoucherHeader>((int)refVoucherTobeLiquidated.Id);

                DocumentInfoView voucherToBeLiquidatedDocInfo = DocumentInfoView.GetByDocumentId(voucherToBeLiquidated.DocumentId, session: session);

                List<LiquidationState> liquidations;

                decimal total_Liquidated = Controls.InventoryUtility.GetTotalLiquidatedAmount(voucherToBeLiquidated, stockReceiptDetailId: 0, out liquidations);
                foreach (LiquidationState JVLiquidation in liquidations)
                {
                    VoucherHeader jvHeader = JVLiquidation.LiquidationVoucher;
                    if (jvHeader != null)
                    {
                        //if prepayment voucher is cancelled, cancel the liquidation
                        if (voucherToBeLiquidated.IsCancelled)
                        {
                            Enterprise.Controls.xfrmVoucher.CancelVoucher(jvHeader, $"{voucherToBeLiquidatedDocInfo.DocNo} was cancelled");
                            jvHeader.Reload();
                        }

                    }
                }

            }

            var generatedDetails = new List<cVoucherDetail>();

            List<cVoucher> liquidationPocoVoucherList = new List<cVoucher>();

            LiquidationVoucher existingLiquidationVoucher = null;

            //if (record!=null)
            //    existingLiquidationVoucher = GetVoucher(liquidationRecord: record, voucherId: record.MotherVoucherId.HasValue ? record.MotherVoucherId.Value : 0, session: session);

            if (refVoucherTobeLiquidated != null)
                liquidationPocoVoucherList = GetVoucher(rcptDtlIds: refReceiptDetailIds, voucherId: (int)refVoucherTobeLiquidated.Id);


            //cVoucher existingVoucher = existingLiquidationVoucher != null ? existingLiquidationVoucher.VoucherInfo : null;
            cVoucher existingVoucher = liquidationPocoVoucherList.Count == 1 ? liquidationPocoVoucherList[0] : null;

            //cVoucher existingVoucher = null;

            // 1. Ensure voucher object
            var voucher = existingVoucher ?? CreateNewVoucher(context);

            if (voucher.Detail == null)
                voucher.Detail = new List<cVoucherDetail>();

            //IList<cVoucherDetail> voucherDetailList = new List<cVoucherDetail>();

            VoucherHeader vh = null;
            if (context.VoucherDocumentId > 0)
            {

                vh = VoucherHeader.GetByDocumentId(context.VoucherDocumentId);
                if (vh != null)
                {
                    if (!vh.IsCancelled)
                    {
                        voucher = XpoMapper<VoucherHeader, cVoucher>.Map(source: vh);

                        if (voucher.Detail == null)
                            voucher.Detail = new List<cVoucherDetail>();

                        var vhd = VoucherDetail.GetByVoucherId(vh.VoucherId);
                        if (vhd != null)
                        {
                            foreach (VoucherDetail vDetail in vhd)
                            {
                                var vDetailPoco = XpoMapper<VoucherDetail, cVoucherDetail>.Map(source: vDetail);
                                voucher.Detail.Add(vDetailPoco);
                            }
                        }
                    }
                }

            }


            if (voucher.Detail.Count > 0)
            {
                var query = voucher.Detail
                            .Where(vd => vd.VoucherId == vh.VoucherId)
                            .GroupJoin(
                            templateDetails.Where(vtd => vtd.VoucherTemplateId == template.VoucherTemplateId),
                            vd => vd.AccountId, vtd => vtd.AccountId, (vd, vtds) => new { VoucherDetail = vd, TemplateDetails = vtds })
                            .SelectMany(x => x.TemplateDetails.DefaultIfEmpty(), (x, vtd) => new
                            {
                                AccountId = vtd != null ? vtd.AccountId : 0,
                                AccountName = vtd != null ? vtd.AccountName : null,
                                Debit = x.VoucherDetail.Debit > 0 ? x.VoucherDetail.Debit : 0,
                                Credit = x.VoucherDetail.Credit > 0 ? x.VoucherDetail.Credit : 0,
                                VoucherTemplateId = vtd != null ? vtd.VoucherTemplateId : 0,
                                VoucherId = x.VoucherDetail.VoucherId,
                                VoucherDetailId = x.VoucherDetail.VoucherDetailId
                            });
            }


            foreach (var d in templateDetails.Where(x => x.VoucherTemplateId == template.VoucherTemplateId))
            {
                decimal amount;
                if (!context.TryGetAmount(d.InputKey, out amount))
                {
                    if (d.IsRequired)
                        throw new InvalidOperationException("Missing input: " + d.InputKey);
                    continue;
                }


                if (amount == 0)
                    continue;


                var detail = new cVoucherDetail
                {
                    AccountId = d.AccountId,
                    Debit = d.DebitCredit == EntrySide.Debit.ToString() ? amount : 0,
                    Credit = d.DebitCredit == EntrySide.Credit.ToString() ? amount : 0
                };


                detail.SetJournalEntity(d.AccountId, context.SubsidiarySource);
                generatedDetails.Add(detail);
            }

            //foreach (var d in details)
            //{
            //    d.SetSubsidiaryEntity(d.AccountId, context.SubsidiarySource);
            //}

            //var header = BuildHeader(record, details);

            // 3. Reconcile details (ADD / UPDATE / CANCEL)
            ApplyDetailDiff(voucher.Detail, generatedDetails);

            // 4. Rebuild header
            // voucher.Header = BuildOrUpdateHeader(voucher.Header, record, voucher.Detail);

            voucher.TotalAmount = generatedDetails.Sum(x => (double)x.Debit);
            voucher.SetEntity(context.SubsidiarySource);

            voucher.TransactionDate = context.TransactionDate != null ? context.TransactionDate : DateTime.Now;
            //voucher.TransactionDate = record.RRDoc.TransactionDate;
            //ProviderId = record.RRDoc.ProviderId;
            // voucher.Header = header;
            //voucher.Detail = voucher.Detail;
            voucher.TotalAmount = (double)voucher.Detail.Sum(x => x.Debit);
            voucher.IsForLiquidation = true;
            voucher.IsCancelled = false;
            voucher.Particulars = context.Particulars;
            voucher.DocReference = context.DocReference;

            if (record != null)
            {
                if (record.PPHeader != null && !record.LinkedPrepayment.IsToBeCancelled)
                {
                    voucher.DocCode = Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.GeneralJournalDocumentCode;
                    voucher.ReferenceDocumentId = record.PPDocInfo.DocumentId;
                    voucher.ServiceDocumentId = record.RRDoc.DocumentId;
                    voucher.HostBranchId = (int)DocumentLog.GetByDocumentId((int)record.PPDocInfo.DocumentId).HostBranchId;
                    voucher.IsValidate = true; // record.PPHeader.IsPaid || record.PPHeader.IsChecked || record.PPHeader.IsApproved || record.PPHeader.IsValidated;
                    voucher.CostCenterId = record.PPHeader.CostCenterId;
                }
                else
                {
                    voucher.DocCode = Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.AccountsPayableDocumentCode;
                    if (record.PODocInfo != null)
                    {
                        voucher.ReferenceDocumentId = record.PODocInfo.DocumentId;
                        voucher.HostBranchId = (int)record.PODocInfo.HostBranchId;
                    }


                    voucher.ServiceDocumentId = record.RRDoc.DocumentId;

                    voucher.IsValidate = true;
                    voucher.CostCenterId = record.RRLineInfo != null
                        ? record.RRLineInfo.CostCenterId
                        : null;
                }

                //if (record.LinkedLiquidation != null && !record.LinkedLiquidation.IsToBeCancelled)
                //{
                //    voucher.DocCode = Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.GeneralJournalDocumentCode;
                //    voucher.ReferenceDocumentId = record.PPDocInfo.DocumentId;
                //    voucher.ServiceDocumentId = record.RRDoc.DocumentId;
                //    voucher.HostBranchId = (int)DocumentLog.GetByDocumentId((int)record.PPDocInfo.DocumentId).HostBranchId;
                //    voucher.IsValidate = true; // record.PPHeader.IsPaid || record.PPHeader.IsChecked || record.PPHeader.IsApproved || record.PPHeader.IsValidated;
                //    voucher.CostCenterId = record.PPHeader.CostCenterId;
                //}
                //else
                //{
                //    voucher.DocCode = Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.AccountsPayableDocumentCode;
                //    if (record.PODocInfo != null)
                //    {
                //        voucher.ReferenceDocumentId = record.PODocInfo.DocumentId;
                //        voucher.HostBranchId = (int)record.PODocInfo.HostBranchId;
                //    }


                //    voucher.ServiceDocumentId = record.RRDoc.DocumentId;

                //    voucher.IsValidate = true;
                //    voucher.CostCenterId = record.RRLineInfo != null
                //        ? record.RRLineInfo.CostCenterId
                //        : null;
                //}




            }
            else
            {
                if (refVoucherTobeLiquidated != null)
                {
                    var voucherToBeLiquidated = resolver.Resolve<VoucherHeader>((int)refVoucherTobeLiquidated.Id);
                    EntityRef refRR = refReceiptDetailIds.FirstOrDefault(x => x.Entity == "StockReceiptDetail");
                    StockReceiptDetail RRDetail;
                    StockReceipt RRDoc = null;

                    RRDetail = resolver.Resolve<StockReceiptDetail>((int)refRR.Id);
                    if (RRDetail != null)
                    {
                        RRDoc = resolver.Resolve<StockReceipt>((int)RRDetail.StockReceiptId);
                    }

                    if (voucherToBeLiquidated != null)
                    {
                        voucher.DocCode = Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.GeneralJournalDocumentCode;
                        voucher.ReferenceDocumentId = voucherToBeLiquidated.DocumentId;
                        if (RRDoc != null)
                            voucher.ServiceDocumentId = RRDoc.DocumentId;
                        voucher.HostBranchId = (int)voucherToBeLiquidated.HostBranchId;
                        voucher.IsValidate = true;// voucherToBeLiquidated.IsPaid || voucherToBeLiquidated.IsChecked || voucherToBeLiquidated.IsApproved || voucherToBeLiquidated.IsValidated;
                        voucher.CostCenterId = voucherToBeLiquidated.CostCenterId;
                    }

                }
                else
                {
                    if (refPO != null)
                    {
                        PurchaseOrder poHeader = PurchaseOrder.GetByPurchaseOrderId(refPO.Id, session: session);
                        if (poHeader != null)
                        {
                            voucher.DocCode = Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.AccountsPayableDocumentCode;
                            voucher.ReferenceDocumentId = poHeader.DocumentId;
                            voucher.HostBranchId = (int)context.HostBranchId;
                            voucher.IsValidate = true;
                        }
                    }
                    else
                    {
                        voucher.DocCode = template.DocCode;
                        voucher.IsValidate = true;
                    }
                }
            }


            voucher.SetEntity(context.SubsidiarySource);

            foreach (var d in context.GetAttachments<object>())
            {
                voucher.TryAttach(d);
            }           

            return new Liquidation.LiquidationVoucher(voucher: voucher, liquidationRecord: records);
        }





        /*
        private LiquidationVoucher BuildVoucher(
    Enterprise.Controls.Globals.StockReceivingCostingInfoWithoutPO record,
    IEnumerable<LiquidationTemplate> templates,
    IEnumerable<LiquidationTemplateDetail> templateDetails, Session session = null)
        {
            string explanation = string.Empty;
            string particulars = string.Empty;
            IList<cVoucherDetail> existingVoucherDetails = null;

            LiquidationVoucher existingLiquidationVoucher = GetVoucher(liquidationRecord: record, voucherId: record.MotherVoucherId.HasValue ? record.MotherVoucherId.Value : 0, session: session);

            cVoucher existingVoucher = existingLiquidationVoucher != null ? existingLiquidationVoucher.VoucherInfo : null;

            // 1. Ensure voucher object
            var voucher = existingVoucher ?? CreateNewVoucher(record);

            if (voucher.Detail == null)
                voucher.Detail = new List<cVoucherDetail>();


            var details =
            (
                from trigger in GetTriggerAccounts(record)
                join t in templates on trigger.AccountId equals t.AccountId
                join d in templateDetails on t.LiquidationTemplateId equals d.LiquidationTemplateId
                let amount = ResolveAmount(record, d.AmountRule)
                where amount != 0
                select BuildDetail(record, d, amount)
            ).ToList();

            foreach (var d in details)
            {
                d.SetSubsidiaryEntity(accountId: d.AccountId, record.RRDoc);
            }

            //var header = BuildHeader(record, details);

            // 3. Reconcile details (ADD / UPDATE / CANCEL)
            ApplyDetailDiff(voucher.Detail, details);

            // 4. Rebuild header
            voucher.Header = BuildOrUpdateHeader(voucher.Header, record, voucher.Detail);


            string ppChkDetails = string.Empty;
            if (record.PPCheck != null)
            {
                ppChkDetails = $"Bank: {record.PPCheck.PayingBank}, Check Amount:" + record.PPCheck.CheckAmount.ToString("N2");
                if (record.PPCheck.CheckNumber != null)
                    ppChkDetails += " w/ CN#: " + (record.PPCheck.CheckNumber != null ? record.PPCheck.CheckNumber.Trim() : "") + record.PPCheck.CheckDate != null ? ", CheckDate: " + record.PPCheck.CheckDate.ToString("dddd, dd MMMM yyyy") : "";
            }

            string ppRemarks = string.Empty;
            if (record.PPHeader != null)
            {
                ppRemarks = $"Liquidation to prepayment made to {record.PODocInfo.DocNo},  {record.PPDocInfo.DocNo} {ppChkDetails}";
            }

            particulars = $"Stock Receipt: {record.RRDocInfo.DocNo} / {record.RRDocInfo.ReferenceDoc}, {ppRemarks} ";

            if (record.RRLineInfo != null)
                particulars += " Details: " + record.RRLineInfo.ItemDescription;

            if (explanation != string.Empty)
            {
                particulars = particulars.RemoveFrom(" | Previous Liquidations:");
                particulars += $" | Previous Liquidations: {explanation}";
            }

            string docReference = string.Empty;
            if (record.RRDoc.ReferenceDoc != null)
                docReference = record.RRDoc.ReferenceDoc.Trim();

            docReference += " / " + record.RRDocInfo.DocNo;


            voucher.TransactionDate = record.RRDoc.TransactionDate;
            //ProviderId = record.RRDoc.ProviderId;
            // voucher.Header = header;
            voucher.Detail = details;
            voucher.TotalAmount = (double)details.Sum(x => x.Debit);
            voucher.IsForLiquidation = true;
            voucher.IsCancelled = false;
            voucher.Particulars = particulars;
            voucher.DocReference = docReference;

            if (record.PPHeader != null)
            {
                voucher.DocCode = Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.GeneralJournalDocumentCode;
                voucher.ReferenceDocumentId = record.PPDocInfo.DocumentId;
                voucher.ServiceDocumentId = record.RRDoc.DocumentId;
                voucher.HostBranchId = (int)DocumentLog.GetByDocumentId((int)record.PPDocInfo.DocumentId).HostBranchId;
                voucher.IsValidate = record.PPHeader.IsPaid || record.PPHeader.IsChecked || record.PPHeader.IsApproved || record.PPHeader.IsValidated;
                voucher.CostCenterId = record.PPHeader.CostCenterId;
            }
            else
            {
                voucher.DocCode = Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.AccountsPayableDocumentCode;
                voucher.ReferenceDocumentId = record.PODocInfo.DocumentId;
                voucher.ServiceDocumentId = record.RRDoc.DocumentId;
                voucher.HostBranchId = (int)record.PODocInfo.HostBranchId;
                voucher.IsValidate = true;
                voucher.CostCenterId = record.RRLineInfo != null
                    ? record.RRLineInfo.CostCenterId
                    : null;
            }

            voucher.SetSubsidiaryEntity(record.RRDoc);

            return new LiquidationVoucher(voucher: voucher, liquidationRecord: record);
        }
        */


        public Liquidation.LiquidationVoucher GetVoucher(Liquidation.LiquidationRecord liquidationRecord, int voucherId, Session session = null)
        {

            if (session == null)
                session = new Session();
            string explanation = string.Empty;
            VoucherHeader vHeader = null;

            cVoucher jvHeaderPoco = null;

            //get the list of previous liquidations, if there are any
            XPCollection jvLiquidationList = JV_Liquidation.GetByMotherVoucherId(voucherId);

            //if there are previous liquidations, cancel those liquidation if the this current prepayment voucher is cancelled, if not get the total liquidation
            if (jvLiquidationList.Count > 0)
            {
                foreach (JV_Liquidation JVLiquidation in jvLiquidationList)
                {
                    if (JVLiquidation.ReferenceServiceDocumentId == liquidationRecord.RRDoc.DocumentId)
                    {
                        vHeader = VoucherHeader.GetByVoucherId((int)JVLiquidation.Liquidation_VoucherId, session);

                        if (vHeader != null)
                        {
                            // Using expression-based mapper (compile once, use many times)
                            jvHeaderPoco = XpoMapper<VoucherHeader, cVoucher>.Map(source: vHeader);
                            jvHeaderPoco.Detail = new List<cVoucherDetail>();
                            // var jvDocInfo = DocumentInfoView.GetByDocumentId((int)vHeader.DocumentId, session);
                            // var serviceDocInfo = DocumentInfoView.GetByDocumentId((int)JVLiquidation.ReferenceServiceDocumentId, session);

                            if (!vHeader.IsCancelled)
                            {                             
                                    XPCollection vDetails = VoucherDetail.GetByVoucherId((int)vHeader.VoucherId, session);

                                    if (vDetails.Count > 0)
                                    {
                                        foreach (VoucherDetail vDetail in vDetails)
                                        {
                                            var jvDetailPoco = XpoMapper<VoucherDetail, cVoucherDetail>.Map(source: vDetail);
                                            jvHeaderPoco.Detail.Add(jvDetailPoco);
                                        }
                                    }
                                
                            }
                        }


                    }
                }

            }
            var liq = new List<Liquidation.LiquidationRecord>();
            liq.Add(liquidationRecord);

            return new Liquidation.LiquidationVoucher(liquidationRecord:liq, voucher: jvHeaderPoco);           

        }

        public List<cVoucher>  GetVoucher(IEnumerable<EntityRef> rcptDtlIds, int voucherId, Session session = null)
        {

            if (session == null)
                session = new Session();
            string explanation = string.Empty;
            VoucherHeader vHeader = null;

            cVoucher jvHeaderPoco = null;

            //get the list of previous liquidations, if there are any
            XPCollection jvLiquidationList = JV_Liquidation.GetByMotherVoucherId(voucherId);

            //if there are previous liquidations, cancel those liquidation if the this current prepayment voucher is cancelled, if not get the total liquidation

            List<cVoucher> vHeaderList = new List<cVoucher>();

            foreach (EntityRef entityRef in rcptDtlIds)
            {
                if (entityRef.Entity == "StockReceiptDetail")
                {
                    int stockReceiptDetailId = (int)entityRef.Id;
                    StockReceiptDetail rrDetail = StockReceiptDetail.GetByStockReceiptDetailId(stockReceiptDetailId, session);
                    if (rrDetail != null)
                    {
                        var rrDoc = StockReceipt.GetByStockReceiptId((int)rrDetail.StockReceiptId, session);
                        if (jvLiquidationList.Count > 0)
                        {
                            foreach (JV_Liquidation JVLiquidation in jvLiquidationList)
                            {
                                if (JVLiquidation.ReferenceServiceDocumentId == rrDoc.DocumentId)
                                {
                                    vHeader = VoucherHeader.GetByVoucherId((int)JVLiquidation.Liquidation_VoucherId, session);
                                    var existingJv = vHeaderList.FirstOrDefault(x => x.VoucherId == vHeader.VoucherId);
                                    if (existingJv == null)
                                    {
                                        jvHeaderPoco = XpoMapper<VoucherHeader, cVoucher>.Map(source: vHeader );
                                        
                                        if (vHeader != null)
                                        {
                                            // Using expression-based mapper (compile once, use many times)
                                            jvHeaderPoco = XpoMapper<VoucherHeader, cVoucher>.Map(source: vHeader);
                                            jvHeaderPoco.Detail = new List<cVoucherDetail>();
                                            // var jvDocInfo = DocumentInfoView.GetByDocumentId((int)vHeader.DocumentId, session);
                                            // var serviceDocInfo = DocumentInfoView.GetByDocumentId((int)JVLiquidation.ReferenceServiceDocumentId, session);

                                            if (!vHeader.IsCancelled)
                                            {
                                                XPCollection vDetails = VoucherDetail.GetByVoucherId((int)vHeader.VoucherId, session);

                                                if (vDetails.Count > 0)
                                                {
                                                    foreach (VoucherDetail vDetail in vDetails)
                                                    {
                                                        var jvDetailPoco = XpoMapper<VoucherDetail, cVoucherDetail>.Map(source: vDetail);
                                                        jvHeaderPoco.Detail.Add(jvDetailPoco);
                                                    }
                                                }

                                            }
                                        } 

                                        vHeaderList.Add(jvHeaderPoco);
                                    }
                                }
                            }

                        }


                    }
                }
            }
            
            //if (jvLiquidationList.Count > 0)
            //{
            //    foreach (JV_Liquidation JVLiquidation in jvLiquidationList)
            //    {
            //        if (JVLiquidation.ReferenceServiceDocumentId == liquidationRecord.RRDoc.DocumentId)
            //        {
            //            vHeader = VoucherHeader.GetByVoucherId((int)JVLiquidation.Liquidation_VoucherId, session);
                 
            //            /*
            //            if (vHeader != null)
            //            {
            //                // Using expression-based mapper (compile once, use many times)
            //                jvHeaderPoco = XpoMapper<VoucherHeader, McREAD.GlobalClasses.cVoucher>.Map(source: vHeader);
            //                jvHeaderPoco.Detail = new List<cVoucherDetail>();
            //                // var jvDocInfo = DocumentInfoView.GetByDocumentId((int)vHeader.DocumentId, session);
            //                // var serviceDocInfo = DocumentInfoView.GetByDocumentId((int)JVLiquidation.ReferenceServiceDocumentId, session);

            //                if (!vHeader.IsCancelled)
            //                {
            //                    XPCollection vDetails = VoucherDetail.GetByVoucherId((int)vHeader.VoucherId, session);

            //                    if (vDetails.Count > 0)
            //                    {
            //                        foreach (VoucherDetail vDetail in vDetails)
            //                        {
            //                            var jvDetailPoco = XpoMapper<VoucherDetail, McREAD.GlobalClasses.cVoucherDetail>.Map(source: vDetail);
            //                            jvHeaderPoco.Detail.Add(jvDetailPoco);
            //                        }
            //                    }

            //                }
            //            }
            //            */

            //        }
            //    }

            //}
            

            return vHeaderList;

        }



        /*
        public LiquidationVoucher GetVoucher(IVoucherContext context, int voucherId, Session session = null)
        {

            if (session == null)
                session = new Session();
            string explanation = string.Empty;
            VoucherHeader vHeader = null;

            cVoucher jvHeaderPoco = null;

            //get the list of previous liquidations, if there are any
            XPCollection jvLiquidationList = JV_Liquidation.GetByMotherVoucherId(voucherId);

            //if there are previous liquidations, cancel those liquidation if the this current prepayment voucher is cancelled, if not get the total liquidation
            if (jvLiquidationList.Count > 0)
            {
                foreach (JV_Liquidation JVLiquidation in jvLiquidationList)
                {
                    if (JVLiquidation.ReferenceServiceDocumentId == context.RRDoc.DocumentId)
                    {
                        vHeader = VoucherHeader.GetByVoucherId((int)JVLiquidation.Liquidation_VoucherId, session);

                        if (vHeader != null)
                        {
                            // Using expression-based mapper (compile once, use many times)
                            jvHeaderPoco = XpoMapper<VoucherHeader, McREAD.GlobalClasses.cVoucher>.Map(source: vHeader);
                            jvHeaderPoco.Detail = new List<cVoucherDetail>();
                            // var jvDocInfo = DocumentInfoView.GetByDocumentId((int)vHeader.DocumentId, session);
                            // var serviceDocInfo = DocumentInfoView.GetByDocumentId((int)JVLiquidation.ReferenceServiceDocumentId, session);

                            if (!vHeader.IsCancelled)
                            {
                                XPCollection vDetails = VoucherDetail.GetByVoucherId((int)vHeader.VoucherId, session);

                                if (vDetails.Count > 0)
                                {
                                    foreach (VoucherDetail vDetail in vDetails)
                                    {
                                        var jvDetailPoco = XpoMapper<VoucherDetail, McREAD.GlobalClasses.cVoucherDetail>.Map(source: vDetail);
                                        jvHeaderPoco.Detail.Add(jvDetailPoco);
                                    }
                                }

                            }
                        }


                    }
                }

            }

            return new LiquidationVoucher(liquidationRecord: context, voucher: jvHeaderPoco);

        }
        */


        private cVoucher CreateNewVoucher<TRecord>(TRecord r)
        {
            var voucher = new cVoucher();


            voucher.Detail = new List<cVoucherDetail>();
            voucher.TransactionDate = DateTime.Today;
            voucher.IsForLiquidation = true;

            if (r is LiquidationRecord)
            {
                voucher.DocCode = ((LiquidationRecord)(object)r).MotherVoucherId != null
                    ? Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.GeneralJournalDocumentCode
                    : Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.AccountsPayableDocumentCode;

                voucher.ReferenceDocumentId = (r as LiquidationRecord).RRDoc.DocumentId;
            }

            return voucher;
        }



        private cVoucher CreateNewVoucher(IVoucherContext context)
        {
            var voucher = new cVoucher();
            voucher.TransactionDate = context.TransactionDate;
            voucher.Particulars = context.Particulars;
            voucher.DocReference = context.DocReference;
            voucher.Detail = new List<cVoucherDetail>();
      
            voucher.TransactionDate = DateTime.Today;
            voucher.IsForLiquidation = context.IsForLiquidation;
            voucher.DocCode = context.DocCode;

            if (context is LiquidationRecord)
            {
                voucher.DocCode = ((LiquidationRecord)(object)context).MotherVoucherId != null
                    ? Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.GeneralJournalDocumentCode
                    : Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.AccountsPayableDocumentCode;

                voucher.ReferenceDocumentId = (context as LiquidationRecord).RRDoc.DocumentId;
            }

            return voucher;
        }



        private cVoucherHeader BuildOrUpdateHeader(
    cVoucherHeader existing,
    LiquidationRecord r,
    List<cVoucherDetail> details)
        {
            var header = existing ?? new cVoucherHeader();

            header.TransactionDate = DateTime.Today;
            header.DatePrepared = DateTime.Now;

            header.Particulars =
                r.MotherVoucherId == null
                    ? "Liquidation of Accounts Payable"
                    : "Liquidation of Advances to Supplier";

            header.ReferenceDocumentId = r.MotherVoucherId;
            header.IsForLiquidation = true;
            header.TotalAmount = details.Sum(d => d.Debit);

            header.CostCenterId = r.RRLineInfo != null
                ? r.RRLineInfo.CostCenterId
                : null;

            header.IsCancelled = false;
            header.IsValidated = false;

            return header;
        }


        private cVoucherHeader BuildHeader(
    LiquidationRecord r,
    List<cVoucherDetail> details)
        {
            return new cVoucherHeader
            {
                TransactionDate = DateTime.Today,
                DatePrepared = DateTime.Now,

                Particulars = r.MotherVoucherId == null
                    ? "Liquidation of Accounts Payable"
                    : "Liquidation of Advances to Supplier",

                ReferenceDocumentId = r.MotherVoucherId,
                IsForLiquidation = true,

                CostCenterId = r.RRLineInfo != null
                    ? r.RRLineInfo.CostCenterId
                    : null,

                TotalAmount = details.Sum(d => d.Debit),
                IsValidated = false,
                IsCancelled = false
            };
        }

        private cVoucherDetail BuildDetail0(
            LiquidationRecord r,
            VoucherTemplateDetail d,
            decimal amount)
        {
            var vd = new cVoucherDetail
            {
                AccountId = d.AccountId,
                TransactionDate = DateTime.Today,

                Debit = d.DebitCredit == "DEBIT" ? amount : 0m,
                Credit = d.DebitCredit == "CREDIT" ? amount : 0m,

                CostCenterId = r.RRLineInfo != null
                    ? r.RRLineInfo.CostCenterId
                    : null,

                Remarks = "Liquidation SRD#" + r.StockReceiptDetailId
            };

            //if (d.DebitCredit == "CREDIT")
            //{
            //    if (r.MotherVoucherId == null)
            //        vd.AccountsPayableId = r.PurchaseOrderId;
            //    else
            //        vd.AccountsPayableNonTradeId = r.MotherVoucherId;
            //}

            return vd;
        }


        private cVoucherDetail BuildDetail(
            LiquidationRecord r,
            VoucherTemplateDetail td,
            decimal amount, cVoucherDetail vd = null)
        {
            if (vd == null)
                vd = new cVoucherDetail();

            vd.AccountId = td.AccountId;
            vd.TransactionDate = DateTime.Today;

            vd.Debit = td.DebitCredit.ToUpper() == "DEBIT" ? amount : 0m;
            vd.Credit = td.DebitCredit.ToUpper() == "CREDIT" ? amount : 0m;

                vd.CostCenterId = r.RRLineInfo != null
                    ? r.RRLineInfo.CostCenterId
                    : null;

            //vd.Remarks = "Liquidation SRD#" + r.StockReceiptDetailId;            

            // credit side resolution
            if (td.DebitCredit == "CREDIT")
            {
                //if (r.MotherVoucherId == null)
                //    vd.AccountsPayableId = r.PurchaseOrderId;
                //else
                //    vd.AccountsPayableNonTradeId = r.MotherVoucherId;
            }

            return vd;
        }

        #endregion

        #region diff logic

        private void ApplyDetailDiff(
            List<cVoucherDetail> existing,
            List<cVoucherDetail> generated)
        {
            // ADD or UPDATE
            foreach (var g in generated)
            {
                var e = existing.FirstOrDefault(x => x.IsAccountAndEntityExist(g));

                if (e != null)
                {
                    // UPDATE
                    e.Debit = g.Debit;
                    e.Credit = g.Credit;
                    e.Remarks = g.Remarks;
                }
                else
                {
                    // ADD
                    existing.Add(g);
                }
            }

            // DELETE (mark cancelled)
            var toCancel =
                existing
                    .Where(e => !generated.Any(g => g.IsAccountAndEntityExist(e)))
                    .ToList();

            foreach (var d in toCancel)
                d.IsToBeCancelled = true;
        }

        #endregion

        #region helpers

        private static decimal ResolveAmount<T>(T r, string rule)
        {
            if (r is LiquidationRecord)
            {
                var lr = r as LiquidationRecord;
                switch (rule)
                {
                    case "NET": return lr.NetAmount;
                    case "VAT": return lr.VatAmount;
                    case "DISCOUNT": return lr.DiscountAmount;
                    case "SOURCE": return lr.NetAmount + lr.VatAmount + lr.DiscountAmount;
                    default: return 0m;
                }
            }
            return 0m;
        }

        private decimal ResolveAmount(IVoucherContext ctx, string key)
        {
            return ctx.TryGetAmount(key, out var amt) ? amt : 0m;
        }

        private static List<TriggerAccount> GetTriggerAccounts<T>(T r)
        {
            int accountToBeLiquidated = 0;
            var list = new List<TriggerAccount>();

            if (r is LiquidationRecord)
            {
                LiquidationRecord lr = r as LiquidationRecord;

                if (lr.MotherVoucherId != null)
                {
                    //get the prepayment voucher header
                    VoucherHeader prepPaymentVoucher = VoucherHeader.GetByVoucherId((int)lr.MotherVoucherId);
                    //get the accounts details of the prepayment voucher
                    var prePaymentDetails = VoucherDetail.GetByVoucherId(prepPaymentVoucher.VoucherId);
                    //iterate through each account
                    foreach (VoucherDetail ppDetail in prePaymentDetails)
                    {
                        //if the debit side is more than zero, get the suppllier cash advance account to be liquidated
                        if (ppDetail.Debit > 0)
                        {
                            accountToBeLiquidated = ppDetail.AccountId;
                            break;
                        }
                    }
                }


                if (lr.NetAmount != 0)
                    list.Add(new TriggerAccount
                    {
                        AccountId = lr.NetAmountAccountId,
                        Rule = "NET"
                    });

                if (lr.VatAmount != 0)
                    list.Add(new TriggerAccount
                    {
                        AccountId = lr.VatAmountAccountId,
                        Rule = "VAT"
                    });

                if (lr.DiscountAmount != 0)
                    list.Add(new TriggerAccount
                    {
                        AccountId = lr.DiscountAmountAccountId,
                        Rule = "DISCOUNT"
                    });

                if (accountToBeLiquidated != 0)
                    list.Add(new TriggerAccount
                    {
                        AccountId = accountToBeLiquidated,
                        Rule = "SOURCE"
                    });
                else
                {
                    list.Add(new TriggerAccount
                    {
                        AccountId = Enterprise.Controls.Globals.CompanyAccountSetup.AccountsPayableId,
                        Rule = "SOURCE"
                    });
                }
            }
            return list;
        }

        #endregion
    }

    public enum EntrySide
    {
        Debit,
        Credit
    }

    public interface IVoucherAttachment { }

    // ---- Diagnostics attachment ----
    public class VoucherDiagnostics : IVoucherAttachment
    {
        public List<string> Errors { get; private set; }
        public List<string> Warnings { get; private set; }

        public VoucherDiagnostics()
        {
            Errors = new List<string>();
            Warnings = new List<string>();
        }

        public bool HasErrors
        {
            get { return Errors.Count > 0; }
        }
    }

    // -------------------------------------------------
    // 7. TEMPLATE RULES (ATTACHMENT-AWARE)
    // -------------------------------------------------

    public class VoucherTemplateRule
    {
        public Type RequiredAttachmentType { get; set; }
        public string Description { get; set; }
    }

    /*
    public class VoucherFactory
    {
        //private readonly IVoucherTemplateProvider _provider;

        //public VoucherFactory(IVoucherTemplateProvider provider)
        //{
        //    _provider = provider;
        //}

        public VoucherHeader Create(string templateCode, IVoucherContext context)
        {
            LiquidationTemplate template = _provider.Get(templateCode);

            VoucherDiagnostics diag = context.GetAttachment<VoucherDiagnostics>();
            if (diag == null)
            {
                diag = new VoucherDiagnostics();
                context.AddAttachment(diag);
            }

            // Validate required attachments
            foreach (VoucherTemplateRule rule in template.Rules)
            {
                if (!context.HasAttachment(rule.RequiredAttachmentType))
                {
                    diag.Errors.Add(
                        "Missing attachment: " + rule.RequiredAttachmentType.Name +
                        " (" + rule.Description + ")"
                    );
                }
            }

            if (diag.HasErrors)
                return null;

            VoucherHeader header = new VoucherHeader
            {
                VoucherDate = context.VoucherDate,
                ReferenceNo = context.ReferenceNo
            };

            foreach (VoucherTemplateDetail d in template.Details)
            {
                header.Details.Add(new VoucherDetail
                {
                    AccountId = d.AccountId,
                    Debit = d.IsDebit ? context.Amount : 0,
                    Credit = d.IsDebit ? 0 : context.Amount
                });
            }

            return header;
        }
  
    
    
    }
    */


    public interface IVoucherDecorator
    {
        void Decorate(cVoucher voucher, IVoucherContext context);
    }

    public class LiquidationVoucherDecorator : IVoucherDecorator
    {
        public void Decorate(cVoucher v, IVoucherContext ctx)
        {
            v.TransactionDate = ctx.TransactionDate;
            v.Particulars = ctx.Particulars;
            v.DocReference = ctx.DocReference;
            v.IsForLiquidation = true;
        }
    }

    public class cVoucher : McREAD.GlobalClasses.cVoucher, IEntity 
    { 
        public new List<cVoucherDetail> Detail
        { get; set; }

        public void LoadVoucherData(int voucherId)
        {         
            var voucher = VoucherHeader.GetByVoucherId(voucherId);
            this.Header = XpoMapper<VoucherHeader, cVoucherHeader>.Map(source: voucher);
            //   XpoMapper<VoucherHeader, cVoucher>.Map(source: voucher);
            var details = VoucherDetail.GetByVoucherId(voucherId);
            foreach (VoucherDetail d in details)
            {
                this.Detail.Add(XpoMapper<VoucherDetail, cVoucherDetail>.Map(source: d));
            }
            // Load header and details from database based on voucherId
            // This is a placeholder for actual data access code
        }
         public void SetEntity(object entity)
        {
            // Set the subsidiary source entity reference for the voucher
            // This is a placeholder for actual implementation
        }
    }

    public class cVoucherDetail : McREAD.GlobalClasses.cVoucherDetail, IJournalEntity
    {

    }

    public interface IVoucherContext
    {
        bool TryGetAmount(string key, out decimal amount);

        Enterprise.Types.IEntityReadOnly SubsidiarySource { get; }

        DateTime TransactionDate { get; }

        int VoucherDocumentId { get; }

        string VoucherDocumentIds { get; }

        string Particulars { get; }

        string DocReference { get; }
        bool IsForLiquidation { get;  }
        string DocCode { get;  }
        int LoggedPersonnelId { get; }

        int HostBranchId { get; }

        string SourceMACAddress { get; }

        IEnumerable<T> GetAttachments<T>();


        T GetSingle<T>() where T : class;

        // Get all EntityRef objects
        IEnumerable<EntityRef> GetEntityRefs();


        // Get EntityRefs for a specific entity type
        IEnumerable<EntityRef> GetEntityRefs(string entityName);


        // Get IDs for a specific entity type
        IEnumerable<int> GetEntityRefIds(string entityName);

        // Check if a specific EntityRef exists
        bool HasEntityRef(string entityName, int id);      


    }

    public class VoucherContext : Enterprise.Controls.IVoucherContext
    {
        private readonly Dictionary<string, decimal> _amounts;
        private readonly List<object> _attachments = new List<object>();
        private readonly Dictionary<string, HashSet<int>> _attachedEntities = new Dictionary<string, HashSet<int>>();

        public VoucherContext(
            DateTime transactionDate,
            Enterprise.Types.IEntityReadOnly subsidiarySource,
            string particulars,
            string docReference)
        {
            _amounts = new Dictionary<string, decimal>();          
            TransactionDate = transactionDate;
            SubsidiarySource = subsidiarySource;
            Particulars = particulars;
            DocReference = docReference;
            SourceMACAddress = Globals.System_MAC_Address;
        }

        public int VoucherDocumentId 
        { 
            get;
            set;
        }
        public string VoucherDocumentIds 
        { 
            get;
            set; 
        }

        public DateTime TransactionDate { get; private set; }

        Enterprise.Types.IEntityReadOnly SubsidiarySource { get; }

        public string Particulars { get; set; }

        public string DocReference { get; set; }
        public bool IsForLiquidation { get; set; }
        public string DocCode { get; set; }

        public void Add(string key, decimal amount)
        {
            _amounts[key] = amount;
        }

        public bool TryGetAmount(string key, out decimal amount)
        {
            return _amounts.TryGetValue(key, out amount);
        }

      
        public System.Collections.Generic.IReadOnlyCollection<object> Attachments
        {
            get { return _attachments.AsReadOnly(); }
        }

        public int HostBranchId { get; set; }

        public int LoggedPersonnelId { get; set; }

        public string SourceMACAddress
        {
            get; set;
        }

        Types.IEntityReadOnly IVoucherContext.SubsidiarySource => SubsidiarySource;

        //Enterprise.Types.IEntityReadOnly IVoucherContext.SubsidiarySource => throw new NotImplementedException();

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
        #region "EntityRefs"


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

        #endregion "EntityRefs"


        public VoucherContext()
        {
            _amounts = new Dictionary<string, decimal>();
            _attachments = new List<object>();
        }

       
    }

    public interface IVoucherRule
    {
        void Validate(
            IVoucherContext context,
            VoucherTemplate template,
            IEnumerable<VoucherTemplateDetail> details,
            VoucherDiagnostics diagnostics);
    }

    public class BalanceRule : IVoucherRule
    {
        public void Validate(
            IVoucherContext context,
            VoucherTemplate template,
            IEnumerable<VoucherTemplateDetail> details,
            VoucherDiagnostics diagnostics)
        {
            decimal debit = 0;
            decimal credit = 0;

            foreach (var d in details)
            {
                decimal amount;
                if (!context.TryGetAmount(d.InputKey, out amount))
                    continue;

                if (d.DebitCredit == EntrySide.Debit.ToString().ToUpper())
                    debit += amount;
                else
                    credit += amount;
            }

            if (debit != credit)
                diagnostics.Errors.Add(
                    "Voucher is not balanced. Debit: " + debit + ", Credit: " + credit);
        }
    }

    public class RequiredAttachmentRule<T> : IVoucherRule
     where T : class, IVoucherAttachment
    {
        public void Validate(
            IVoucherContext context,
            VoucherTemplate template,
            IEnumerable<VoucherTemplateDetail> details,
            VoucherDiagnostics diagnostics)
        {
            //if (context.GetAttachment<T>() == null)
            //    diagnostics.Errors.Add(
            //        "Missing required attachment: " + typeof(T).Name);
        }
    }

    public static class LiquidationVoucherContextFactory 
    {
        public static VoucherContext Create(LiquidationRecord r)
        {
            if (r == null)
                throw new ArgumentNullException(nameof(r));

            var particulars = BuildParticulars(r);
            var docReference = BuildDocReference(r);

            var context = new VoucherContext(
                transactionDate: r.RRDoc.TransactionDate,
                subsidiarySource: (Enterprise.Types.IEntityReadOnly)r.RRDoc,
                particulars: particulars,
                docReference: docReference
            );

            context.Particulars = particulars;
            context.DocReference = docReference;
            context.HostBranchId = (int)r.PPHeader.HostBranchId;

            if (r.MotherVoucherId != null)
            {
                context.Attach(new EntityRef(entity: "MotherVoucher", id: (int)r.MotherVoucherId));

                context.IsForLiquidation = true;
                context.DocCode = Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.GeneralJournalDocumentCode;
            }
            else
            {
                context.IsForLiquidation = true;
                context.DocCode = Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.AccountsPayableDocumentCode;
            }

            context.HostBranchId = r.PPHeader != null
                ? (int)r.PPHeader.HostBranchId
                : (int)r.PODocInfo.HostBranchId;

            // --- AMOUNT KEYS ---
            context.Add("NET", r.NetAmount);
            context.Add("VAT", r.VatAmount);
            context.Add("SOURCE", r.NetAmount + r.VatAmount);

            if (r.PPCheck != null)
                context.Attach(r.PPCheck);

            context.Attach(r.RRDetail);
            if (r.PODocInfo != null)
                context.Attach(r.PODocInfo);
            context.Attach(r.RRLineInfo);
            context.Attach(r);

            context.Attach(new EntityRef(entity: "StockReceiptDetail", id: r.StockReceiptDetailId));
          
            return context;
        }

        //public static VoucherContext Create(Controls.VoucherLiquidationRecord r)
        //{
        //    if (r == null)
        //        throw new ArgumentNullException(nameof(r));

        //    var particulars = BuildParticulars(r.LiquidationRecords);
        //    var docReference = BuildDocReference(((LiquidationRecord)r.LiquidationRecords[0]));

        //    Enterprise.Types.IEntityReadOnly sourceEntity = ((LiquidationRecord)r.LiquidationRecords[0]).RRDoc as Enterprise.Types.IEntityReadOnly;
        //    string voucherDocumentIds = null;

        //    var context = new VoucherContext(
        //        transactionDate: ((LiquidationRecord)r.LiquidationRecords[0]).RRDoc.TransactionDate,
        //        subsidiarySource: sourceEntity ,
        //        particulars: particulars, //particulars,
        //        docReference: docReference
        //    );

        //    context.Particulars = particulars;
        //    context.DocReference = docReference;

        //    if (((LiquidationRecord)r.LiquidationRecords[0]).MotherVoucherId != null)
        //    {
        //        context.Attach(new EntityRef(entity: "MotherVoucher", id: (int)((LiquidationRecord)r.LiquidationRecords[0]).MotherVoucherId));

        //        context.IsForLiquidation = true;

        //        context.DocCode = Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.GeneralJournalDocumentCode;

        //        voucherDocumentIds = null;

        //        foreach (LiquidationRecord liq in r.LiquidationRecords)
        //        {
        //            if (!string.IsNullOrEmpty(liq.RRLineInfo.LiquidationDocumentIds))
        //            {
        //                int[] nums = Array.ConvertAll(liq.RRLineInfo.LiquidationDocumentIds.Split(','), int.Parse);
        //                foreach (int n in nums)
        //                {
        //                    var vh = VoucherHeader.GetByDocumentId(n);
        //                    if (vh != null)
        //                    {
        //                        if (!vh.IsCancelled)
        //                            voucherDocumentIds = voucherDocumentIds.UpdateNumberOccurence(n);
        //                        vh = null;
        //                    }
        //                 }
        //            }
        //        }
        //        if (!string.IsNullOrEmpty(voucherDocumentIds))
        //        {
        //            int[] vIds = Array.ConvertAll(voucherDocumentIds.Split(','), int.Parse);
        //            if (vIds.Length > 0)
        //            {
        //                if (vIds.Length == 1)
        //                    context.VoucherDocumentId = vIds[0];
        //                else
        //                    context.VoucherDocumentIds = voucherDocumentIds;
        //            }
        //        }

        //    }
        //    else
        //    {
        //        context.IsForLiquidation = true;
        //        context.DocCode = Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.AccountsPayableDocumentCode;

        //        foreach (LiquidationRecord liq in r.LiquidationRecords)
        //        {
        //            if (!string.IsNullOrEmpty(liq.RRLineInfo.APDocumentIds))
        //            {
        //                int[] nums = Array.ConvertAll(liq.RRLineInfo.APDocumentIds.Split(','), int.Parse);
        //                foreach (int n in nums)
        //                {
        //                    var vh = VoucherHeader.GetByDocumentId(n);
        //                    if (vh != null)
        //                    {
        //                        if (!vh.IsCancelled)
        //                            voucherDocumentIds = voucherDocumentIds.UpdateNumberOccurence(n);
        //                        vh = null;
        //                    }
        //                }

        //            }

        //            StockReceiptDetail stockReceiptDetail = StockReceiptDetail.GetByStockReceiptDetailId(liq.StockReceiptDetailId);
        //            if (stockReceiptDetail != null)
        //            {
        //                context.Attach(stockReceiptDetail);
        //                PurchaseOrderDetailForStock poItem = null;
        //                if (stockReceiptDetail != null)
        //                    if (stockReceiptDetail.PurchaseOrderStockId != null)
        //                    {
        //                        poItem = PurchaseOrderDetailForStock.GetByPurchaseOrderStockId((int)stockReceiptDetail.PurchaseOrderStockId);
        //                        if (poItem != null)
        //                        {
        //                            context.HostBranchId = poItem.PurchaseRequestBranchId != null
        //                             ? (int)poItem.PurchaseRequestBranchId
        //                             : (int)Globals.DefaultBranch.BranchId;
        //                        }
        //                        else
        //                            context.HostBranchId = Globals.DefaultBranch.BranchId;
        //                    }
        //                    else
        //                        context.HostBranchId = Globals.DefaultBranch.BranchId;
        //            }
        //            else
        //                context.HostBranchId = Globals.DefaultBranch.BranchId;

        //        }

        //        if (voucherDocumentIds != null)
        //            if (!string.IsNullOrEmpty(voucherDocumentIds))
        //            {
        //                int[] vIds = Array.ConvertAll(voucherDocumentIds.Split(','), int.Parse);
        //                if (vIds.Length > 0)
        //                {
        //                    if (vIds.Length == 1)
        //                        context.VoucherDocumentId = vIds[0];
        //                    else
        //                        context.VoucherDocumentIds = voucherDocumentIds;
        //                }
        //            }
        //    }
            
        //    if (r.LiquidationRecords.Count > 0)
        //    {
        //        if (((LiquidationRecord)r.LiquidationRecords[0]).PPHeader != null || ((LiquidationRecord)r.LiquidationRecords[0]).PODocInfo != null)
        //        {
        //            if (((LiquidationRecord)r.LiquidationRecords[0]).PPHeader != null)
        //            {
        //                context.HostBranchId = (int)((LiquidationRecord)r.LiquidationRecords[0]).PPHeader.HostBranchId;
        //            }
        //            else
        //            {
        //                StockReceiptDetail stockReceiptDetail = StockReceiptDetail.GetByStockReceiptDetailId(((LiquidationRecord)r.LiquidationRecords[0]).StockReceiptDetailId);
        //                if (stockReceiptDetail != null)
        //                {
        //                    PurchaseOrderDetailForStock poItem = null;
        //                    if (stockReceiptDetail != null && stockReceiptDetail.PurchaseOrderStockId != null)
        //                    {
        //                        poItem = PurchaseOrderDetailForStock.GetByPurchaseOrderStockId((int)stockReceiptDetail.PurchaseOrderStockId);
        //                        if (poItem != null)
        //                        {
        //                            context.HostBranchId = poItem.PurchaseRequestBranchId != null
        //                             ? (int)poItem.PurchaseRequestBranchId
        //                             : (int)Globals.DefaultBranch.BranchId;
        //                        }
        //                        else
        //                            context.HostBranchId = Globals.DefaultBranch.BranchId;
        //                    }
        //                    else
        //                        context.HostBranchId = Globals.DefaultBranch.BranchId;

        //                }
        //            }

        //        }
        //        else
        //        {
        //            StockReceiptDetail stockReceiptDetail = StockReceiptDetail.GetByStockReceiptDetailId(((LiquidationRecord)r.LiquidationRecords[0]).StockReceiptDetailId);
        //            if (stockReceiptDetail != null)
        //            {                       
        //                PurchaseOrderDetailForStock poItem = null;
        //                if (stockReceiptDetail != null && stockReceiptDetail.PurchaseOrderStockId != null)
        //                {
        //                    poItem = PurchaseOrderDetailForStock.GetByPurchaseOrderStockId((int)stockReceiptDetail.PurchaseOrderStockId);
        //                    if (poItem != null)
        //                    {
        //                        context.HostBranchId = poItem.PurchaseRequestBranchId != null
        //                         ? (int)poItem.PurchaseRequestBranchId
        //                         : (int)Globals.DefaultBranch.BranchId;
        //                    }
        //                    else
        //                        context.HostBranchId = Globals.DefaultBranch.BranchId;
        //                }
        //                else
        //                    context.HostBranchId = Globals.DefaultBranch.BranchId;
        //            }
        //            else
        //               context.HostBranchId = Globals.DefaultBranch.BranchId;
        //        }
        //    }
        //    else
        //    {
        //            context.HostBranchId = Globals.DefaultBranch.BranchId;
        //    }

        //    // --- AMOUNT KEYS ---
        //    decimal netAmount = r.LiquidationRecords.Sum(x => x.NetAmount);
        //    decimal vatAmount = r.LiquidationRecords.Sum(x => x.VatAmount);
        //    context.Add("NET", netAmount);
        //    context.Add("VAT", vatAmount);
        //    context.Add("SOURCE", netAmount + vatAmount);

        //    //if (((LiquidationRecord)r.LiquidationRecords[0]).PPCheck != null)
        //    //    context.Attach(((LiquidationRecord)r.LiquidationRecords[0]).PPCheck);
        //    foreach (var lr in r.LiquidationRecords)
        //    {
        //        if (lr.PurchaseOrderStockId > 0)
        //        {
        //            context.Attach(new EntityRef(entity: "PurchaseOrderForStock", id: lr.PurchaseOrderStockId));
        //        }
        //        if (lr.PPCheck != null)
        //        {
        //            context.Attach(lr.PPCheck);
        //            context.Attach(new EntityRef(entity: "CheckRegister", id: lr.PPCheck.CheckRegisterId));
        //        }
        //        context.Attach(lr.RRDetail);
        //        if (lr.PODocInfo != null)
        //        {
        //            context.Attach(lr.PODocInfo);
        //            context.Attach(new EntityRef(entity: "PurchaseOrder", id: lr.PurchaseOrderId));
        //        }

        //        context.Attach(lr.RRLineInfo);
        //        context.Attach(new EntityRef(entity: "StockReceiptDetail", id: lr.StockReceiptDetailId));
        //    }
            
        //    //if (r.LiquidationRecords.Count > 0)
        //    //{
        //    //    //context.Attach(new EntityRef(entity: "StockReceipt", id: r.LiquidationRecords[0].StockReceiptDocumentId ?? 0));

        //    //}
        //    context.Attach(r.LiquidationRecords);

        //    return context;
        //}



        private static string BuildDocReference(LiquidationRecord r)
        {
            string docReference = string.Empty;
            if (r.RRDoc.ReferenceDoc != null)
                docReference = r.RRDoc.ReferenceDoc.Trim();

            docReference += " / " + r.RRDocInfo.DocNo;


            return docReference;
        }

        private static string BuildParticulars(LiquidationRecord r)
        {
            string explanation = string.Empty;

            var particulars = "Stock Receipt: " + r.RRDocInfo.DocNo;
            string ppChkDetails = string.Empty;
            if (r.PPCheck != null)
            {
                ppChkDetails = $"Bank: {r.PPCheck.PayingBank}, Check Amount:" + r.PPCheck.CheckAmount.ToString("N2");
                if (r.PPCheck.CheckNumber != null)
                    ppChkDetails += " w/ CN#: " + (r.PPCheck.CheckNumber != null ? r.PPCheck.CheckNumber.Trim() : "") + ", CheckDate: " + r.PPCheck.CheckDate.ToString("dddd, dd MMMM yyyy");
            }
            string  ppRemarks = string.Empty;
            if (r.PODocInfo!=null && r.PPDocInfo != null)
                 ppRemarks = $"Liquidation to prepayment made to {r.PODocInfo.DocNo}, {r.PPDocInfo.DocNo} {ppChkDetails}";

            particulars = $"Stock Receipt: {r.RRDocInfo.DocNo} / {r.RRDocInfo.ReferenceDoc} {ppRemarks}";

            if (r.RRLineInfo != null)
                particulars += " Details: " + r.RRLineInfo.ItemDescription;

            if (r.Explanation != string.Empty)
            {
                particulars = particulars.RemoveFrom(" | Previous Liquidations:");
                particulars += $" | Previous Liquidations: {r.Explanation}";
            }
            ;

            return particulars;
        }
      
        
        private static string BuildDocReference(List<LiquidationRecord> r)
        {
            string docReference = string.Empty;

            foreach (var record in r)
            {
                if (record.RRDoc.ReferenceDoc != null)
                    docReference = record.RRDoc.ReferenceDoc.Trim();

                docReference += " / " + record.RRDocInfo.DocNo;
            }

            return docReference;
        }

        private static string BuildParticulars(List<LiquidationRecord> record)
        {
            string explanation = string.Empty;
            string particulars = string.Empty;

            foreach (var r in record)
            {
                //particulars += $" {r.RRDocInfo.DocNo}";

                string ppChkDetails = string.Empty;

                if (r.PPCheck != null)
                {
                    ppChkDetails = $"Bank: {r.PPCheck.PayingBank}, Check Amount:" + r.PPCheck.CheckAmount.ToString("N2");
                    if (r.PPCheck.CheckNumber != null)
                        ppChkDetails += " w/ CN#: " + (r.PPCheck.CheckNumber != null ? r.PPCheck.CheckNumber.Trim() : "") + ", CheckDate: " + r.PPCheck.CheckDate.ToString("dddd, dd MMMM yyyy");
                }

                if (particulars.Contains(ppChkDetails))
                {
                    ppChkDetails = string.Empty;
                }

                string ppRemarks = string.Empty;

                if (r.PODocInfo != null && r.PPDocInfo != null)
                {
                    if (r.LinkedPrepayment != null)
                        if (r.LinkedPrepayment.IsToBeCancelled)
                        {
                            ppRemarks = $"Stock Receipt from {r.PODocInfo.DocNo},  Liquidation denied since {r.PPDocInfo.DocNo}, {ppChkDetails} was not processed and was cancelled. ";
                        }
                        else
                        {
                            ppRemarks = $"Liquidation to prepayment made to {r.PODocInfo.DocNo}, {r.PPDocInfo.DocNo} {ppChkDetails}";
                        }

                    if (particulars.Contains(ppRemarks))
                    {
                        ppChkDetails = string.Empty;
                    }
                }
                

                particulars += $" {r.RRDocInfo.DocNo} / {r.RRDocInfo.ReferenceDoc} {ppRemarks}";


                if (r.RRLineInfo != null)
                {
                    if (!particulars.Contains("Details"))
                    particulars += " Details: " + r.RRLineInfo.ItemDescription;
                    else
                        particulars += ", " + r.RRLineInfo.ItemDescription;

                }
                if (!string.IsNullOrEmpty(r.Explanation))
                {
                    particulars = particulars.RemoveFrom(" | Previous Liquidations:");
                    particulars += $" | Previous Liquidations: {r.Explanation}";
                }
            }

            return particulars;
        }


    }



}
