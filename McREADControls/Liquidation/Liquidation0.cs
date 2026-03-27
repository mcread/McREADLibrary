using DevExpress.Charts.Native;
using DevExpress.Data.Filtering;
using DevExpress.Xpo;
using Enterprise.Controls.Liquidation;
using Enterprise.Types;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.Generated.XPO.HelperClasses;
using Enterprise.Types.GeneratedTypes.XPO;
using McREAD.Utilities;
using McREAD.Utilities.GlobalClasses;
using McREAD.Classes;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Enterprise.Controls.Liquidation
{
    public class PrepaymentState //holds prepayment info including the list of liquidations
    {
        public VoucherHeader PrepaymentVoucher { get; set; }
        public CheckRegister PrepaymentCheck { get; set; }
        public bool IsToBeCancelled { get; set; } // Flag to indicate if the linked prepayment is marked for cancellation in the modification scenario
        public bool IsToBeValidated { get; set; } // Flag to indicate if the linked prepayment is marked for validation in the modification scenario
        public decimal TotalPrepayment { get; set; }
        public decimal TotalChange { get; set; }

        public decimal AlreadyApplied { get; set; }
        public List<LiquidationState> Liquidations { get; set; } = new List<LiquidationState>();
        public decimal Available => TotalPrepayment - AlreadyApplied;

        // Track which RR details this prepayment is linked to
        public HashSet<int> LinkedRRDetailIds { get; set; } = new HashSet<int>();

        // Modification tracking
        public decimal OriginalTotalPrepayment { get; set; }
        public decimal OriginalAlreadyApplied { get; set; }
        public bool IsModified => TotalPrepayment != OriginalTotalPrepayment;

        public void InitializeForModification()
        {
            OriginalTotalPrepayment = TotalPrepayment;
            OriginalAlreadyApplied = AlreadyApplied;
        }

        public void ResetToOriginal()
        {
            TotalPrepayment = OriginalTotalPrepayment;
            AlreadyApplied = OriginalAlreadyApplied;
        }


        public string Explanation { get; set; } // To hold the explanation text for this prepayment, especially useful in modification scenario to explain why a prepayment is being cancelled or validated
        public static void AddOrUpdatePrepayments(ref List<PrepaymentState> linkedPrepayments,
    VoucherHeader ppVoucher,
    List<LiquidationState> liquidations,
    decimal total_Liquidated)
        {
            var existing = linkedPrepayments
                .FirstOrDefault(x =>
                    x.PrepaymentVoucher.VoucherId == ppVoucher.VoucherId);

            if (existing != null)
            {
                // Update existing
                //existing.PrepaymentVoucher = ppVoucher;
                //existing.TotalPrepayment = ppVoucher.TotalAmount;
                //existing.AlreadyApplied = total_Liquidated;
                //existing.Liquidations = liquidations;
            }
            else
            {
                // Create new
                linkedPrepayments.Add(new PrepaymentState
                {
                    PrepaymentVoucher = ppVoucher,
                    PrepaymentCheck = CheckRegister.GetByVoucherId(ppVoucher.VoucherId),
                    TotalPrepayment = ppVoucher.TotalAmount,
                    AlreadyApplied = total_Liquidated,
                    Liquidations = liquidations
                });
            }
        }



    }

    public class LiquidationState
    {
        public VoucherHeader LiquidationVoucher { get; set; }
        public int StockReceiptDetailId { get; set; }
        public decimal Amount { get; set; }
        public DateTime LiquidationDate { get; set; }
        public int? ReferenceDocumentId { get; set; } // The document that triggered this liquidation
        public string DocCode { get; set; } // "JV" or "APV"

        // For modification tracking
        public decimal OriginalAmount { get; set; }
        public bool IsModified => Amount != OriginalAmount;

        public bool IsToBeCancelled { get; set; }


        public string Explanation { get; set; } // To hold the explanation text for this liquidation, especially useful in modification scenario to explain why a liquidation is being cancelled or created
        public void InitializeForModification()
        {
            OriginalAmount = Amount;
        }
    }


    public class LiquidationRecord
    {
        public int PurchaseOrderId { get; set; }
        public int PurchaseOrderStockId { get; set; }
        public int StockReceiptId { get; set; }
        public int StockReceiptDetailId { get; set; }
        public int? MotherVoucherId { get; set; } // NULL = A/P
        public int? LiquidationVoucherId { get; set; } // To link to the JV liquidation voucher if this is from a prepayment liquidation
        public int? APVoucherID { get; set; } // To link to the A/P voucher if this is an A/P liquidation
        public decimal NetAmount { get; set; }
        public decimal VatAmount { get; set; }

        public DateTime CreatedAt { get; set; }
        public PrepaymentState LinkedPrepayment { get; set; }

        public LiquidationState LinkedLiquidation { get; set; }


        public StockReceivingCostingInfo RRLineInfo { get; set; }
        public int NetAmountAccountId { get; set; }
        public int VatAmountAccountId { get; set; }
        public int DiscountAmountAccountId { get; set; }
        public int DiscountAmount { get; set; }
        public int? PODocumentId { get; set; }
        public int? StockReceiptDocumentId { get; set; }
        public DocumentInfoView RRDocInfo { get; set; }
        public DocumentInfoView PODocInfo { get; set; }
        public DocumentInfoView PPDocInfo { get; set; }
        public CheckRegister PPCheck { get; set; }
        public StockReceipt RRDoc { get; set; }
        public StockReceiptDetail RRDetail { get; set; }
        public VoucherHeader PPHeader { get; set; }
        public string Explanation { get; set; }

        public static void AddOrUpdateLiquidation(
        List<LiquidationRecord> liquidations, PrepaymentState linkedPrepayment, LiquidationState linkedLiquidation, StockReceivingCostingInfo RRLineInfo,
        int rrDetailId,
        int? motherVoucherId,
        decimal addNet,
        decimal addVat, CompanyAccountingSetup accSetup, decimal amountChanged = 0, int? liquidationVoucherId = null, Session session = null)
        {
            if (session == null)
                session = new Session();

            var existing = liquidations
                .FirstOrDefault(x =>
                    x.StockReceiptDetailId == rrDetailId &&
                    x.MotherVoucherId == motherVoucherId && x.LinkedPrepayment.Available >= (addNet + addVat));

            if (existing != null)
            {
                // Update existing
                existing.NetAmount += addNet;
                existing.VatAmount += addVat;
                existing.LinkedPrepayment.AlreadyApplied += (addNet + addVat);
            }
            else
            {

                VoucherHeader ppHeader = VoucherHeader.GetByVoucherId((int)motherVoucherId, session: session);

                CheckRegister prePaymentChk = CheckRegister.GetByVoucherId((int)ppHeader.VoucherId, session: session);

                StockReceiptDetail stockReceiptDetail = StockReceiptDetail.GetByStockReceiptDetailId(rrDetailId, session: session);

                StockReceipt stockReceipt = StockReceipt.GetByStockReceiptId((int)stockReceiptDetail.StockReceiptId, session: session);

                PurchaseOrder po = PurchaseOrder.GetByPurchaseOrderId((int)RRLineInfo.PurchaseOrderId, session: session);

                DocumentInfoView poDocInfo = null;
                if (po != null)
                {
                    poDocInfo = DocumentInfoView.GetByDocumentId((int)po.DocumentId, session: session);
                }
                DocumentInfoView rrDocInfo = DocumentInfoView.GetByDocumentId(stockReceipt.DocumentId, session: session);

                DocumentInfoView ppDocInfo = null;
                if (ppHeader != null)
                {
                    ppDocInfo = DocumentInfoView.GetByDocumentId((int)ppHeader.DocumentId, session: session);
                }
                //CompanyAccountingSetup accSetup = CompanyAccountingSetup.GetByBranchId(ppDocInfo.HostBranchId);

                //get the list of previous liquidations, if there are any
                XPCollection jvLiquidationList = JV_Liquidation.GetByMotherVoucherId(ppHeader.VoucherId);

                //totalLiquidation = 0;
                decimal totalLiquidatedExcludingCurrentServiceDocument = 0;

                string explanation = string.Empty;

                //if there are previous liquidations, cancel those liquidation if the this current prepayment voucher is cancelled, if not get the total liquidation
                if (jvLiquidationList.Count > 0)
                {

                    foreach (JV_Liquidation JVLiquidation in jvLiquidationList)
                    {
                        var jvHeader = VoucherHeader.GetByVoucherId((int)JVLiquidation.Liquidation_VoucherId, session);

                        if (jvHeader != null)
                        {

                            // Using expression-based mapper (compile once, use many times)
                            var jvHeaderPoco = XpoMapper<VoucherHeader, McREAD.GlobalClasses.cVoucher>.Map(source: jvHeader);
                            var jvDocInfo = DocumentInfoView.GetByDocumentId((int)jvHeader.DocumentId, session);
                            var serviceDocInfo = DocumentInfoView.GetByDocumentId((int)JVLiquidation.ReferenceServiceDocumentId, session);

                            if (!jvHeader.IsCancelled)
                            {
                                if (JVLiquidation.ReferenceServiceDocumentId != stockReceipt.DocumentId)
                                {

                                    XPCollection jvDetails = VoucherDetail.GetByVoucherId((int)jvHeader.VoucherId, session);

                                    if (jvDetails.Count > 0)
                                    {
                                        foreach (VoucherDetail jvDetail in jvDetails)
                                        {
                                            //if account is cash advance to supplier
                                            if (jvDetail.AccountId == accSetup.AdvancesToSupplierId)
                                            {
                                                totalLiquidatedExcludingCurrentServiceDocument += jvDetail.Credit;
                                                explanation += $"{jvDocInfo.DocNo} for {serviceDocInfo.DocNo} Amount: {string.Format("{0:n2}", jvDetail.Credit)} Trans Date:{jvHeaderPoco.TransactionDate.ToShortDateString()} (VDetail#:{jvDetail.VoucherDetailId}); ";
                                                continue;
                                            }

                                        }
                                    }
                                }
                            }
                        }



                    }




                    //explanation += $"{jvDocInfo.DocNo} for {serviceDocInfo.DocNo} Amount: {string.Format("{0:n2}", jvDetail.Credit)} Trans Date:{jvHeaderPoco.TransactionDate.ToShortDateString()} (VDetail#:{jvDetail.VoucherDetailId}); ";

                }

                //linkedPrepayment.AlreadyApplied += (addNet + addVat);
                // Create new
                LiquidationRecord liquidationRecord = new LiquidationRecord()
                {
                    PurchaseOrderId = RRLineInfo.PurchaseOrderId,
                    PurchaseOrderStockId = RRLineInfo.PurchaseOrderStockId,
                    StockReceiptId = RRLineInfo.StockReceiptId,
                    StockReceiptDetailId = rrDetailId,
                    MotherVoucherId = motherVoucherId,
                    LiquidationVoucherId = liquidationVoucherId,
                    APVoucherID = null,
                    NetAmount = addNet,
                    VatAmount = addVat,
                    CreatedAt = DateTime.Now,
                    LinkedPrepayment = linkedPrepayment,
                    LinkedLiquidation = linkedLiquidation,
                    RRLineInfo = RRLineInfo,
                    NetAmountAccountId = accSetup.PurchasesTradeId,
                    VatAmountAccountId = (int)accSetup.VAT_InputId,
                    DiscountAmountAccountId = (int)accSetup.PurchaseDiscountsId,
                    RRDocInfo = rrDocInfo,
                    PODocInfo = poDocInfo,
                    PPDocInfo = ppDocInfo,
                    PPCheck = prePaymentChk,
                    RRDoc = stockReceipt,
                    RRDetail = stockReceiptDetail,
                    PPHeader = ppHeader,
                    Explanation = explanation,

                };



                liquidations.Add(liquidationRecord);
            }
        }




    }



    public class PrepaymentLiquidationService0
    {
        private readonly Session _session;
        private readonly CompanyAccountingSetup _accSetup;

        public PrepaymentLiquidationService0(Session session, CompanyAccountingSetup accSetup)
        {
            _session = session;
            _accSetup = accSetup;
            InitDocCodes();
        }

        public static void InitDocCodes()
        {
            #region "Init DocCodes"
            if (ConfigurationManager.AppSettings["ChargeSalesInvoiceDocumentCode"] != null)
            {
                string ChargeSalesInvoiceDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["ChargeSalesInvoiceDocumentCode"]);
                Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.ChargeSalesInvoiceDocumentCode = ChargeSalesInvoiceDocumentCode;
            }
            else
                Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.ChargeSalesInvoiceDocumentCode = "ChI";

            if (ConfigurationManager.AppSettings["AcknowledgementReceiptDocumentCode"] != null)
            {
                string AcknowledgementReceiptDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["AcknowledgementReceiptDocumentCode"]);
                Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.AcknowledgementReceiptDocumentCode = AcknowledgementReceiptDocumentCode;
            }
            else
                Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.AcknowledgementReceiptDocumentCode = "CR";

            if (ConfigurationManager.AppSettings["CashSalesInvoiceDocumentCode"] != null)
            {
                string CashSalesInvoiceDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["CashSalesInvoiceDocumentCode"]);
                Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.CashSalesInvoiceDocumentCode = CashSalesInvoiceDocumentCode;
            }
            else
                Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.CashSalesInvoiceDocumentCode = "CI";

            if (ConfigurationManager.AppSettings["DeliveryReceiptDocumentCode"] != null)
            {
                string DeliveryReceiptDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["DeliveryReceiptDocumentCode"]);
                Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.DeliveryReceiptDocumentCode = DeliveryReceiptDocumentCode;
            }
            else
                Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.DeliveryReceiptDocumentCode = "DR";


            if (ConfigurationManager.AppSettings["SalesOrderDocumentCode"] != null)
            {
                string SalesOrderDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["SalesOrderDocumentCode"]);
                Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.SalesOrderDocumentCode = SalesOrderDocumentCode;
            }
            else
                Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.SalesOrderDocumentCode = "SO";



            if (ConfigurationManager.AppSettings["PurchaseOrderDocumentCode"] != null)
            {
                string PurchaseOrderDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["PurchaseOrderDocumentCode"]);
                Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.PurchaseOrderDocumentCode = PurchaseOrderDocumentCode;
            }
            else
                Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.PurchaseOrderDocumentCode = "PO";



            if (ConfigurationManager.AppSettings["PurchaseReturnDocumentCode"] != null)
            {
                string PurchaseReturnDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["PurchaseReturnDocumentCode"]);
                Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.PurchaseReturnDocumentCode = PurchaseReturnDocumentCode;
            }
            else
                Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.PurchaseReturnDocumentCode = "SPR";

            if (ConfigurationManager.AppSettings["SalesReturnDocumentCode"] != null)
            {
                string SalesReturnDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["SalesReturnDocumentCode"]);
                Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.SalesReturnDocumentCode = SalesReturnDocumentCode;
            }
            else
                Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.SalesReturnDocumentCode = "SSR";


            if (ConfigurationManager.AppSettings["StockReturnDocumentCode"] != null)
            {
                string StockReturnDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["StockReturnDocumentCode"]);
                Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.StockReturnDocumentCode = StockReturnDocumentCode;
            }
            else
                Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.StockReturnDocumentCode = "ISR";


            if (ConfigurationManager.AppSettings["PurchaseRequestDocumentCode"] != null)
            {
                string PurchaseRequestDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["PurchaseRequestDocumentCode"]);
                Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.PurchaseRequestDocumentCode = PurchaseRequestDocumentCode;
            }
            else
                Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.PurchaseRequestDocumentCode = "PR";


            if (ConfigurationManager.AppSettings["CheckVoucherDocumentCode"] != null)
            {
                string CheckVoucherDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["CheckVoucherDocumentCode"]);
                Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.CheckVoucherDocumentCode = CheckVoucherDocumentCode;
            }
            else
                Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.CheckVoucherDocumentCode = "CV";

            if (ConfigurationManager.AppSettings["DailyCashPositionDocumentCode"] != null)
            {
                string DailyCashPositionDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["DailyCashPositionDocumentCode"]);
                Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.DailyCashPositionDocumentCode = DailyCashPositionDocumentCode;
            }
            else
                Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.DailyCashPositionDocumentCode = "DCPR";

            if (ConfigurationManager.AppSettings["PettyCashVoucherDocumentCode"] != null)
            {
                string PettyCashVoucherDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["PettyCashVoucherDocumentCode"]);
                Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.PettyCashVoucherDocumentCode = PettyCashVoucherDocumentCode;
            }
            else
                Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.PettyCashVoucherDocumentCode = "PCV";

            if (ConfigurationManager.AppSettings["CashVoucherDocumentCode"] != null)
            {
                string CashVoucherDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["CashVoucherDocumentCode"]);
                Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.CashVoucherDocumentCode = CashVoucherDocumentCode;
            }
            else
                Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.CashVoucherDocumentCode = "CAV";

            if (ConfigurationManager.AppSettings["WithdrawalSlipDocumentCode"] != null)
            {
                string WithdrawalSlipDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["WithdrawalSlipDocumentCode"]);
                Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.WithdrawalSlipDocumentCode = WithdrawalSlipDocumentCode;
            }
            else
                Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.WithdrawalSlipDocumentCode = "WS";


            if (ConfigurationManager.AppSettings["FundTransferDocumentCode"] != null)
            {
                string FundTransferDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["FundTransferDocumentCode"]);
                Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.FundTransferDocumentCode = FundTransferDocumentCode;
            }
            else
                Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.FundTransferDocumentCode = "FT";

            if (ConfigurationManager.AppSettings["AccountsPayableDocumentCode"] != null)
            {
                string AccountsPayableDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["AccountsPayableDocumentCode"]);
                Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.AccountsPayableDocumentCode = AccountsPayableDocumentCode;
            }
            else
                Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.AccountsPayableDocumentCode = "APV";

            if (ConfigurationManager.AppSettings["AccountsReceivableDocumentCode"] != null)
            {
                string AccountsReceivableDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["AccountsReceivableDocumentCode"]);
                Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.AccountsReceivableDocumentCode = AccountsReceivableDocumentCode;
            }
            else
                Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.AccountsReceivableDocumentCode = "ARV";

            if (ConfigurationManager.AppSettings["DebitMemoDocumentCode"] != null)
            {
                string DebitMemoDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["DebitMemoDocumentCode"]);
                Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.DebitMemoDocumentCode = DebitMemoDocumentCode;
            }
            else
                Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.DebitMemoDocumentCode = "DM";

            if (ConfigurationManager.AppSettings["CreditMemoDocumentCode"] != null)
            {
                string CreditMemoDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["CreditMemoDocumentCode"]);
                Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.CreditMemoDocumentCode = CreditMemoDocumentCode;
            }
            else
                Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.CreditMemoDocumentCode = "CM";

            if (ConfigurationManager.AppSettings["CommercialDeliveryReceiptDocumentCode"] != null)
            {
                string CommercialDeliveryReceiptDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["CommercialDeliveryReceiptDocumentCode"]);
                Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.CommercialDeliveryReceiptDocumentCode = CommercialDeliveryReceiptDocumentCode;
            }
            else
                Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.CommercialDeliveryReceiptDocumentCode = "CDR";

            if (ConfigurationManager.AppSettings["OfficialReceiptDocumentCode"] != null)
            {
                string OfficialReceiptDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["OfficialReceiptDocumentCode"]);
                Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.OfficialReceiptDocumentCode = OfficialReceiptDocumentCode;
            }
            else
                Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.OfficialReceiptDocumentCode = "OR";


            if (ConfigurationManager.AppSettings["CollectionReceiptDocumentCode"] != null)
            {
                string CollectionReceiptDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["CollectionReceiptDocumentCode"]);
                Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.CollectionReceiptDocumentCode = CollectionReceiptDocumentCode;
            }
            else
                Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.CollectionReceiptDocumentCode = "CR";

            if (ConfigurationManager.AppSettings["GeneralJournalDocumentCode"] != null)
            {
                string GeneralJournalDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["GeneralJournalDocumentCode"]);
                Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.GeneralJournalDocumentCode = GeneralJournalDocumentCode;
            }
            else
                Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.GeneralJournalDocumentCode = "JV";

            if (ConfigurationManager.AppSettings["StockReceivingDocumentCode"] != null)
            {
                string StockReceivingDocumentCode = Convert.ToString(ConfigurationManager.AppSettings["StockReceivingDocumentCode"]);
                Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.StockReceivingDocumentCode = StockReceivingDocumentCode;
            }
            else
                Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.StockReceivingDocumentCode = "RR";

            #endregion "Init DocCodes"



        }



        public static bool IsVoucherBalanced(int voucherId, Session session = null)
        {

            if (session == null)
            {
                session = new Session();
            }

            var result =
                (from h in new XPQuery<VoucherHeader>(session)
                 join d in new XPQuery<Enterprise.Types.GeneratedTypes.XPO.VoucherDetail>(session)
                     on h.VoucherId equals d.VoucherId
                 where h.VoucherId == voucherId
                 group d by h.TotalAmount into g
                 select new
                 {
                     HeaderTotal = g.Key,
                     DebitTotal = g.Sum(x => x.Debit),
                     CreditTotal = g.Sum(x => x.Credit)
                 })
                .FirstOrDefault();

            if (result == null)
                return false; // no header or no details

            return result.HeaderTotal == result.DebitTotal &&
                   result.DebitTotal == result.CreditTotal;
        }



        public decimal GetAdvanceRecognizedAmount(StockReceivingCostingInfo poItem, ref List<PrepaymentState> prepayments, bool isEdit = false)
        {
            decimal totalAdvance = 0;

            int[] ppDocIds = poItem.PrepaymentDocumentIds.GetIDsOnly();

            foreach (int docId in ppDocIds)
            {
                if (docId <= 0)
                    continue;
                var ppDoc = DocumentInfoView.GetByDocumentId(docId);
                var ppVoucher = VoucherHeader.GetByDocumentId(ppDoc.DocumentId);

                if (ppVoucher == null || ppVoucher.IsCancelled)
                    continue;

                totalAdvance += ppVoucher.TotalAmount;

                List<LiquidationState> liquidations;

                decimal total_Liquidated = GetTotalLiquidatedAmount(ppVoucher, out liquidations);

                PrepaymentState.AddOrUpdatePrepayments(linkedPrepayments: ref prepayments, ppVoucher: ppVoucher, liquidations: liquidations, total_Liquidated: total_Liquidated);

            }

            return totalAdvance;
        }

        public decimal GetTotalLiquidatedAmount(VoucherHeader ppHeader, out List<LiquidationState> liquidations, Session session = null)
        {
            liquidations = new List<LiquidationState>();

            if (session == null)
            {
                session = new Session();
            }

            decimal totalLiquidation = 0;

            if (ppHeader != null)
            {
                // Using expression-based mapper (compile once, use many times)
                var jvHeaderPoco = XpoMapper<VoucherHeader, McREAD.GlobalClasses.cVoucher>.Map(source: ppHeader);
                var jvDocInfo = DocumentInfoView.GetByDocumentId((int)ppHeader.DocumentId, session);
                //var serviceDocInfo = DocumentInfoView.GetByDocumentId((int)JVLiquidation.ReferenceServiceDocumentId, session);

                if (!ppHeader.IsCancelled)
                {
                    //get the list of previous liquidations, if there are any
                    XPCollection jvLiquidationList = JV_Liquidation.GetByMotherVoucherId(ppHeader.VoucherId, session: session);

                    foreach (JV_Liquidation JVLiquidation in jvLiquidationList)
                    {

                        decimal liquidationAmount = 0;
                        VoucherHeader jvHeader = VoucherHeader.GetByVoucherId((int)JVLiquidation.Liquidation_VoucherId, session);

                        if (jvHeader == null || jvHeader.IsCancelled)
                            continue;
      
                        /*
                                                XPCollection jvDetails = VoucherDetail.GetByVoucherId((int)ppHeader.VoucherId, session);


                                                if (jvDetails.Count > 0)
                                                {
                                                    foreach (VoucherDetail jvDetail in jvDetails)
                                                    {
                                                        //if account is cash advance to supplier
                                                        if (jvDetail.AccountId == Enterprise.Controls.Globals.CompanyAccountSetup.AdvancesToSupplierId)
                                                        {
                                                            totalLiquidation += jvDetail.Credit;
                                                            liquidationAmount += jvDetail.Credit;
                                                            //explanation += $"{jvDocInfo.DocNo} for {serviceDocInfo.DocNo} Amount: {string.Format("{0:n2}", jvDetail.Credit)} Trans Date:{jvHeaderPoco.TransactionDate.ToShortDateString()} (VDetail#:{jvDetail.VoucherDetailId}); ";
                                                            continue;
                                                        }

                                                    }
                                                }
                                        */

                        if (IsVoucherBalanced(jvHeader.VoucherId))
                        {

                            var srvcDoc = DocumentInfoView.GetByDocumentId((int)JVLiquidation.ReferenceServiceDocumentId);
                            liquidations.Add(new LiquidationState
                            {
                                LiquidationVoucher = jvHeader,
                                Amount = jvHeader.TotalAmount,
                                StockReceiptDetailId = srvcDoc.DocCode == Enterprise.Controls.DocumentTypeCodes.StockReceivingDocumentCode ? JVLiquidation.ReferenceServiceDetailId : 0
                            });
                            totalLiquidation += jvHeader.TotalAmount;
                        }




                    }
                }

            }

            return totalLiquidation;
        }



        /// <summary>
        /// Main method to process liquidations for stock receipt details
        /// </summary>
        public List<LiquidationRecord> ProcessLiquidations(
            List<StockReceivingCostingInfo> rrLineItems,
            List<PrepaymentState> existingPrepayments = null,
            bool isModification = false)
        {
            var liquidationRecords = new List<LiquidationRecord>();

            // Group RR line items by document for efficient processing
            var rrLinesByDocument = rrLineItems.GroupBy(x => x.PurchaseOrderId);

            foreach (var documentGroup in rrLinesByDocument)
            {
                foreach (var rrLine in documentGroup)
                {
                    var lineLiquidations = ProcessRRLineItem(
                        rrLine,
                        existingPrepayments,
                        isModification);

                    liquidationRecords.AddRange(lineLiquidations);
                }
            }

            foreach (StockReceivingCostingInfo rrLine in rrLineItems)
            {
                var lineLiquidations = ProcessRRLineItem(
                       rrLine,
                       existingPrepayments,
                       isModification);

                liquidationRecords.AddRange(lineLiquidations);
            }


            return liquidationRecords;
        }


        public List<LiquidationRecord> LiquidateRRLine(
StockReceivingCostingInfo rrLine,
ref List<PrepaymentState> prepaymentsInPriorityOrder,
List<LiquidationRecord> liquidationRecords,
Session session = null,
bool isWithPO = true,
decimal alreadyLiquidatedAmount = 0)  // Add this parameter for existing liquidations
        {
            var liquidationStates = new List<LiquidationState>();

            if (session == null)
            {
                session = new Session();
            }

            StockReceiptDetail stockReceiptDetail = StockReceiptDetail.GetByStockReceiptDetailId(rrLine.StockReceiptDetailId, session: session);
            StockReceipt stockReceipt = StockReceipt.GetByStockReceiptId((int)stockReceiptDetail.StockReceiptId, session: session);

            DocumentInfoView rrDocInfo = DocumentInfoView.GetByDocumentId(stockReceipt.DocumentId, session: session);
            DocumentInfoView poDocInfo = null;

            
            // Calculate total already applied from existing liquidations
            // This is the key fix for modification scenario
            decimal totalAlreadyApplied = liquidationRecords
                .Where(r => r.StockReceiptDetailId == rrLine.StockReceiptDetailId)
                .Sum(r => r.NetAmount + r.VatAmount);

            // Also include the alreadyLiquidatedAmount parameter if provided
            totalAlreadyApplied += alreadyLiquidatedAmount;

            // Start with the total cost that needs to be liquidated
            decimal totalNetToLiquidate = rrLine.TotalCostTaxIncluded - totalAlreadyApplied;

            // If there's nothing left to liquidate, return early
            if (totalNetToLiquidate <= 0)
                return liquidationRecords;

            // Now apply prepayments in priority order
            decimal remainingNet = totalNetToLiquidate;

            foreach (var prepay in prepaymentsInPriorityOrder)
            {
                //prepay.AlreadyApplied = 0;

                bool isLiqFound = false;
                foreach (var liq in prepay.Liquidations)
                {

                    if (liq.StockReceiptDetailId == rrLine.StockReceiptDetailId)
                    {
                        isLiqFound = true;

                        prepay.AlreadyApplied = 0;
                        if (remainingNet <= 0)
                        {
                            if (!liq.IsToBeCancelled)
                            {
                                // Cancel the linked liquidation
                                liq.IsToBeCancelled = true;
                                liq.Explanation = $"Cancelled because remaining amount to liquidate is zero. RemainingNet: {remainingNet}";
                                LiquidationRecord.AddOrUpdateLiquidation(
                                    liquidations: liquidationRecords,
                                    linkedPrepayment: prepay,
                                    linkedLiquidation: liq,
                                    liquidationVoucherId: liq.LiquidationVoucher.VoucherId,
                                    rrDetailId: rrLine.StockReceiptDetailId,
                                    motherVoucherId: prepay.PrepaymentVoucher.VoucherId,
                                    addNet: 0,
                                    addVat: 0,
                                    RRLineInfo: rrLine,
                                    accSetup: Enterprise.Controls.Globals.CompanyAccountSetup,
                                    session: session);
                                continue;
                            }
                            break;
                        }

                        if (prepay.Available <= 0)
                            continue;

                        decimal lappliedNet = Math.Min(remainingNet, prepay.Available);

                        liq.Amount = lappliedNet;
                        //decimal lappliedNet = rrLine.TotalCostTaxIncluded; //, liq.LiquidationVoucher.TotalAmount);

                        decimal lamountVAT = 0;

                        if (rrLine.VAT_InputAmount > 0 && rrLine.TotalCostTaxIncluded > 0)
                        {
                            lamountVAT = CalculateVatPortion(
                                rrLine.TotalCostTaxExcluded,
                                rrLine.VAT_InputAmount,
                                lappliedNet);
                        }

                        var lamountTaxExcluded = lappliedNet - lamountVAT;

                        // Check if this liquidation already exists
                        var lexistingLiquidation = liquidationRecords
                            .FirstOrDefault(r =>
                                r.StockReceiptDetailId == rrLine.StockReceiptDetailId &&
                                r.MotherVoucherId == prepay.PrepaymentVoucher.VoucherId);

                        if (lexistingLiquidation != null)
                        {
                            // Update existing liquidation
                            lexistingLiquidation.NetAmount += lamountTaxExcluded;
                            lexistingLiquidation.VatAmount += lamountVAT;
                        }
                        else
                        {
                            // Add new liquidation
                            LiquidationRecord.AddOrUpdateLiquidation(
                                liquidations: liquidationRecords,
                                linkedPrepayment: prepay,
                                linkedLiquidation: liq,
                                liquidationVoucherId: liq.LiquidationVoucher.VoucherId,
                                rrDetailId: rrLine.StockReceiptDetailId,
                                motherVoucherId: prepay.PrepaymentVoucher.VoucherId,
                                addNet: lamountTaxExcluded,
                                addVat: lamountVAT,
                                RRLineInfo: rrLine,
                                accSetup: Enterprise.Controls.Globals.CompanyAccountSetup,
                                session: session);
                        }

                        // Update prepayment state
                        prepay.AlreadyApplied += lappliedNet;
                        remainingNet -= (lamountTaxExcluded + lamountVAT);


                        // This liquidation is already committed for this RR line, so we need to skip it in terms of applying new amounts
                        // But we should still consider it for validation/cancellation logic
                        // continue;
                    }
                    if (!isLiqFound)
                        continue;
                }
                
         
              

                //if (prepay.IsToBeCancelled)
                //    continue;

                if (remainingNet <= 0 )
                    break;
              

                if (prepay.Available <= 0)
                    continue;

                //assigned empty value to checknumber
                if (prepay.PrepaymentCheck != null)
                    if (prepay.PrepaymentCheck.CheckNumber == null)
                        prepay.PrepaymentCheck.CheckNumber = string.Empty;

                //if prepayment voucher checked or already paid and check number is assigned
                if (!prepay.PrepaymentVoucher.IsValidated && (!prepay.PrepaymentVoucher.IsApproved && !prepay.PrepaymentVoucher.IsChecked && !prepay.PrepaymentVoucher.IsPaid))
                {
                    if (prepay.PrepaymentCheck != null && prepay.PrepaymentCheck.CheckNumber != string.Empty && prepay.PrepaymentCheck.CheckDate != DateTime.MinValue)
                    {
                        prepay.IsToBeValidated = true;
                        //prepay.PrepaymentVoucher.MarkValidated(Enterprise.Controls.Globals.LoggedPersonnel);
                        prepay.IsToBeCancelled = false;
                    }
                    else
                    {
                        prepay.IsToBeCancelled = true;
                        //prepay.PrepaymentVoucher.Cancel(Enterprise.Controls.Globals.LoggedPersonnel);
                        prepay.IsToBeValidated = false;
                    }
                }
          
                decimal appliedNet = Math.Min(remainingNet, prepay.Available);

                decimal amountVAT = 0;

                if (rrLine.VAT_InputAmount > 0 && rrLine.TotalCostTaxIncluded > 0)
                {
                    amountVAT = CalculateVatPortion(
                        rrLine.TotalCostTaxExcluded,
                        rrLine.VAT_InputAmount,
                        appliedNet);
                }
                var amountTaxExcluded = appliedNet - amountVAT;

                var jvState = new LiquidationState
                {
                    StockReceiptDetailId = rrLine.StockReceiptDetailId,
                    Amount = appliedNet,
                    LiquidationDate = DateTime.Now,
                    ReferenceDocumentId = stockReceipt.DocumentId,
                    DocCode = Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.GeneralJournalDocumentCode
                };

                // Check if this liquidation already exists
                var existingLiquidation = liquidationRecords
                    .FirstOrDefault(r =>
                        r.StockReceiptDetailId == rrLine.StockReceiptDetailId &&
                        r.MotherVoucherId == prepay.PrepaymentVoucher.VoucherId);

                if (existingLiquidation != null)
                {
                    // Update existing liquidation
                    existingLiquidation.NetAmount += amountTaxExcluded;
                    existingLiquidation.VatAmount += amountVAT;
                }
                else
                {
                    // Add new liquidation
                    LiquidationRecord.AddOrUpdateLiquidation(
                        liquidations: liquidationRecords,
                        linkedPrepayment: prepay, linkedLiquidation: jvState,
                        rrDetailId: rrLine.StockReceiptDetailId,
                        motherVoucherId: prepay.PrepaymentVoucher.VoucherId,
                        addNet: amountTaxExcluded,
                        addVat: amountVAT,
                        RRLineInfo: rrLine,
                        accSetup: Enterprise.Controls.Globals.CompanyAccountSetup,
                        session: session);
                }

                // Update prepayment state
                prepay.AlreadyApplied += appliedNet;
                remainingNet -= (amountTaxExcluded + amountVAT);
            }

            
            int[] apDocIds = rrLine.APDocumentIds.GetIDsOnly();

            foreach (int apDocId in apDocIds)
            {
                var APVoucher = VoucherHeader.GetByDocumentId(apDocId, session: session);
                var apState = new LiquidationState()
                {
                    LiquidationVoucher = APVoucher,
                    StockReceiptDetailId = rrLine.StockReceiptDetailId,
                    Amount = APVoucher.TotalAmount,
                    LiquidationDate = APVoucher.TransactionDate,
                    ReferenceDocumentId = stockReceipt.DocumentId,
                    DocCode = Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.AccountsPayableDocumentCode
                };
                apState.InitializeForModification();
                // liquidationStates.Add(apState);
                //assigned empty value to checknumber
                //if (prepay.PrepaymentCheck != null)
                //if (prepay.PrepaymentCheck.CheckNumber == null)
                //    prepay.PrepaymentCheck.CheckNumber = string.Empty;

                ////if prepayment voucher checked or already paid and check number is assigned
                //if (prepay.PrepaymentVoucher.IsChecked || prepay.PrepaymentVoucher.IsPaid || prepay.PrepaymentVoucher.IsValidated )
                //{
                if (!APVoucher.IsValidated && (!APVoucher.IsApproved && !APVoucher.IsChecked && !APVoucher.IsPaid))
                {

                }
                //}

                //if (prepay.IsToBeCancelled)
                //    continue;

                if (remainingNet <= 0)
                {
                    apState.IsToBeCancelled = true;
                    apState.Explanation = $"Cancelled because remaining amount is zero. Original Amount:{apState.OriginalAmount} RemainingNet: {remainingNet}";
                    // Add new liquidation
                    LiquidationRecord liqRecord = new LiquidationRecord()
                    {
                        StockReceiptDetailId = rrLine.StockReceiptDetailId,
                        MotherVoucherId = null, // A/P
                        APVoucherID = APVoucher.VoucherId,
                        NetAmount = 0,
                        VatAmount = 0,
                        CreatedAt = DateTime.Now,
                        StockReceiptId = rrLine.StockReceiptId,
                        LinkedPrepayment = null,
                        LinkedLiquidation = apState,
                        RRLineInfo = rrLine,
                        NetAmountAccountId = (int)Enterprise.Controls.Globals.CompanyAccountSetup.PurchasesTradeId,
                        VatAmountAccountId = (int)Enterprise.Controls.Globals.CompanyAccountSetup.VAT_InputId,
                        DiscountAmountAccountId = (int)Enterprise.Controls.Globals.CompanyAccountSetup.PurchaseDiscountsId,
                        PurchaseOrderId = rrLine.PurchaseOrderId,
                        PurchaseOrderStockId = rrLine.PurchaseOrderStockId,
                        RRDocInfo = rrDocInfo,
                        PODocInfo = poDocInfo,
                        PPDocInfo = null,
                        PPHeader = null,
                        PPCheck = null,
                        RRDoc = stockReceipt,
                        RRDetail = stockReceiptDetail
                    };

                    liquidationRecords.Add(liqRecord);
                    continue;
                }

                apState.Amount = remainingNet;
                //if (prepay.Available <= 0)
                //    continue;

                decimal appliedNet = remainingNet;//, APVoucher.TotalAmount);

                decimal amountVAT = 0;

                if (rrLine.VAT_InputAmount > 0 && rrLine.TotalCostTaxIncluded > 0)
                {
                    amountVAT = CalculateVatPortion(
                        rrLine.TotalCostTaxExcluded,
                        rrLine.VAT_InputAmount,
                        appliedNet);
                }

                var amountTaxExcluded = appliedNet - amountVAT;

                //// Check if this liquidation already exists
                //var existingLiquidation = liquidationRecords
                //    .FirstOrDefault(r =>
                //        r.StockReceiptDetailId == rrLine.StockReceiptDetailId &&
                //        r.MotherVoucherId == prepay.PrepaymentVoucher.VoucherId);

                //if (existingLiquidation != null)
                //{
                //    // Update existing liquidation
                //    existingLiquidation.NetAmount += amountTaxExcluded;
                //    existingLiquidation.VatAmount += amountVAT;
                //}
                //else
                //{
                // Add new AP liquidation

                if (isWithPO)
                {
                    var po = PurchaseOrder.GetByPurchaseOrderId((int)rrLine.PurchaseOrderId, session: session);
                    if (po != null && po.DocumentId > 0)
                    {
                        poDocInfo = DocumentInfoView.GetByDocumentId((int)po.DocumentId, session: session);
                    }
                }

                // Add new liquidation
                LiquidationRecord liquidationRecord = new LiquidationRecord()
                {
                    StockReceiptDetailId = rrLine.StockReceiptDetailId,
                    MotherVoucherId = null, // A/P
                    APVoucherID = APVoucher.VoucherId,
                    NetAmount = amountTaxExcluded,
                    VatAmount = amountVAT,
                    CreatedAt = DateTime.Now,
                    StockReceiptId = rrLine.StockReceiptId,
                    LinkedPrepayment = null,
                    LinkedLiquidation = apState,
                    RRLineInfo = rrLine,
                    NetAmountAccountId = (int)Enterprise.Controls.Globals.CompanyAccountSetup.PurchasesTradeId,
                    VatAmountAccountId = (int)Enterprise.Controls.Globals.CompanyAccountSetup.VAT_InputId,
                    DiscountAmountAccountId = (int)Enterprise.Controls.Globals.CompanyAccountSetup.PurchaseDiscountsId,
                    PurchaseOrderId = rrLine.PurchaseOrderId,
                    PurchaseOrderStockId = rrLine.PurchaseOrderStockId,
                    RRDocInfo = rrDocInfo,
                    PODocInfo = poDocInfo,
                    PPDocInfo = null,
                    PPHeader = null,
                    PPCheck = null,
                    RRDoc = stockReceipt,
                    RRDetail = stockReceiptDetail
                };

                liquidationRecords.Add(liquidationRecord);
                // }

                // Update prepayment state
                // prepay.AlreadyApplied += appliedNet;
                remainingNet -= (amountTaxExcluded + amountVAT);
            }
            

            // Spill to Accounts Payable (only if there's remaining amount)
            if (remainingNet > 0)
            {

                decimal vatSpill = 0;

                if (rrLine.VAT_InputAmount > 0 && rrLine.TotalCostTaxIncluded > 0)
                {
                    vatSpill = CalculateVatPortion(
                        rrLine.TotalCostTaxExcluded,
                        rrLine.VAT_InputAmount,
                        remainingNet);
                }

                var amountTaxExcluded = remainingNet - vatSpill;


                var apState = new LiquidationState()
                {
                    StockReceiptDetailId = rrLine.StockReceiptDetailId,
                    Amount = remainingNet,
                    LiquidationDate = DateTime.Now,
                    ReferenceDocumentId = stockReceipt.DocumentId,
                    DocCode = Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.AccountsPayableDocumentCode
                };

                // Check if AP liquidation already exists
                var existingAPLiquidation = liquidationRecords
                    .FirstOrDefault(r =>
                        r.StockReceiptDetailId == rrLine.StockReceiptDetailId &&
                        r.MotherVoucherId == null);

                if (existingAPLiquidation != null)
                {
                    // Update existing AP liquidation
                    existingAPLiquidation.NetAmount += amountTaxExcluded;
                    existingAPLiquidation.VatAmount += vatSpill;
                }
                else
                {
                    // Add new AP liquidation

                    if (isWithPO)
                    {
                        var po = PurchaseOrder.GetByPurchaseOrderId((int)rrLine.PurchaseOrderId, session: session);
                        if (po != null && po.DocumentId > 0)
                        {
                            poDocInfo = DocumentInfoView.GetByDocumentId((int)po.DocumentId, session: session);
                        }
                    }

                    LiquidationRecord liquidationRecord = new LiquidationRecord()
                    {
                        StockReceiptDetailId = rrLine.StockReceiptDetailId,
                        MotherVoucherId = null, // A/P
                        NetAmount = amountTaxExcluded,
                        VatAmount = vatSpill,
                        CreatedAt = DateTime.Now,
                        StockReceiptId = rrLine.StockReceiptId,
                        LinkedPrepayment = null,
                        LinkedLiquidation = apState,
                        RRLineInfo = rrLine,
                        NetAmountAccountId = (int)Enterprise.Controls.Globals.CompanyAccountSetup.PurchasesTradeId,
                        VatAmountAccountId = (int)Enterprise.Controls.Globals.CompanyAccountSetup.VAT_InputId,
                        DiscountAmountAccountId = (int)Enterprise.Controls.Globals.CompanyAccountSetup.PurchaseDiscountsId,
                        PurchaseOrderId = rrLine.PurchaseOrderId,
                        PurchaseOrderStockId = rrLine.PurchaseOrderStockId,
                        RRDocInfo = rrDocInfo,
                        PODocInfo = poDocInfo,
                        PPDocInfo = null,
                        PPHeader = null,
                        PPCheck = null,
                        RRDoc = stockReceipt,
                        RRDetail = stockReceiptDetail
                    };

                    liquidationRecords.Add(liquidationRecord);
                }
            }

            return liquidationRecords;
        }


        private List<LiquidationRecord> ProcessRRLineItem(
            StockReceivingCostingInfo rrLine,
            List<PrepaymentState> existingPrepayments,
            bool isModification)
        {
            var liquidations = new List<LiquidationRecord>();

            // Get existing liquidations for this RR detail
            var existingLiquidations = GetExistingLiquidations(rrLine.StockReceiptDetailId);

            // Calculate total amount to be liquidated (including VAT)
            decimal totalAmountToLiquidate = rrLine.TotalCostTaxIncluded;

            // If modification, adjust for existing liquidations
            if (isModification)
            {
                totalAmountToLiquidate = CalculateModifiedAmount(
                    rrLine,
                    existingLiquidations);
            }

            if (totalAmountToLiquidate <= 0)
                return liquidations;

            // Get available prepayments (sorted by date)
            var availablePrepayments = GetAvailablePrepayments(
                rrLine,
                existingPrepayments,
                isModification);

            decimal remainingAmount = totalAmountToLiquidate;
            decimal netAmount = rrLine.TotalCostTaxExcluded;
            decimal vatAmount = rrLine.VAT_InputAmount;


            // First, apply prepayments in order
            foreach (var prepayment in availablePrepayments)
            {
                if (prepayment.IsToBeCancelled)
                {
                    // If prepayment is marked for cancellation, skip it
                    continue;
                }

                if (remainingAmount <= 0) break;

                // Calculate how much to take from this prepayment
                decimal amountFromPrepayment = Math.Min(prepayment.Available, remainingAmount);

                //appliedNet = Math.Min(remainingNet, prepay.Available);

                decimal amountVAT = 0;

                if (rrLine.VAT_InputAmount > 0 && rrLine.TotalCostTaxIncluded > 0)
                {
                    amountVAT = CalculateVatPortion(
                        rrLine.TotalCostTaxExcluded,
                        rrLine.VAT_InputAmount,
                        amountFromPrepayment);

                }

                var amountTaxExcluded = amountFromPrepayment - amountVAT;



                // Calculate proportional net and vat
                //decimal proportion = amountFromPrepayment / totalAmountToLiquidate;
                decimal netPortion = amountTaxExcluded;
                decimal vatPortion = amountVAT;

                // Create JV liquidation record
                var liquidation = CreateLiquidationRecord(
                    rrLine,
                    prepayment,
                    netPortion,
                    vatPortion,
                    "JV"); // Prepayment liquidations use Journal Voucher
                           //existingLiquidations.FirstOrDefault(x =>
                           //    x.LinkedPrepayment?.PrepaymentVoucher.VoucherId ==
                           //    prepayment.PrepaymentVoucher.VoucherId));

                if (liquidation != null)
                {
                    liquidations.Add(liquidation);
                    remainingAmount -= amountFromPrepayment;

                    // Update prepayment applied amount
                    prepayment.AlreadyApplied += amountFromPrepayment;
                    prepayment.LinkedRRDetailIds.Add(rrLine.StockReceiptDetailId);
                }
            }

            // If remaining amount, create APV liquidation
            if (remainingAmount > 0)
            {

                decimal vatSpill = 0;

                if (rrLine.VAT_InputAmount > 0 && rrLine.TotalCostTaxIncluded > 0)
                {
                    vatSpill = CalculateVatPortion(
                        rrLine.TotalCostTaxExcluded,
                        rrLine.VAT_InputAmount,
                        remainingAmount);
                }

                var amountTaxExcluded = remainingAmount - vatSpill;

                decimal remainingProportion = remainingAmount / totalAmountToLiquidate;
                decimal remainingNet = amountTaxExcluded;
                decimal remainingVat = vatSpill;

                var apLiquidation = CreateAPLiquidationRecord(
                    rrLine,
                    remainingNet,
                    remainingVat);//,
                                  //existingLiquidations.FirstOrDefault(x =>
                                  //    x.MotherVoucherId == null)); // AP liquidations have null MotherVoucherId

                if (availablePrepayments.Count == 1)
                    if (availablePrepayments[0].IsToBeCancelled || availablePrepayments[0].IsToBeValidated)
                    {
                        apLiquidation.LinkedPrepayment = availablePrepayments[0];
                    }

                if (apLiquidation != null)
                {
                    liquidations.Add(apLiquidation);
                }
            }

            return liquidations;
        }


        public static decimal CalculateVatPortion(
  decimal totalNet,
  decimal totalVat,
  decimal liquidatedNet)
        {
            if (totalVat == 0 || totalNet == 0)
                return 0;

            var unitCostTaxExcluded = ((decimal)liquidatedNet / (1 + ((decimal)Enterprise.Controls.Globals.VAT_InputRate)));

            var unitCostTax = (decimal)liquidatedNet - ((decimal)liquidatedNet / (1 + ((decimal)Enterprise.Controls.Globals.VAT_InputRate)));

            var VAT_InputAmount = (decimal)liquidatedNet - unitCostTaxExcluded;
            var unitCostTaxIncluded = (decimal)liquidatedNet;

            //return VAT_InputAmount;
            return Math.Round(
             VAT_InputAmount,
           2, MidpointRounding.AwayFromZero);
            //return Math.Round(
            //  liquidatedNet / totalNet * totalVat,
            //2, MidpointRounding.AwayFromZero);
        }



        private List<PrepaymentState> GetAvailablePrepayments(
            StockReceivingCostingInfo rrLine,
            List<PrepaymentState> existingPrepayments,
            bool isModification)
        {
            var availablePrepayments = new List<PrepaymentState>();

            // Parse prepayment document IDs from RR line
            var prepaymentDocIds = ParseDocumentIds(rrLine.PrepaymentDocumentIds);

            foreach (var prepaymentDocId in prepaymentDocIds)
            {
                PrepaymentState prepayment;

                if (existingPrepayments != null)
                {
                    // Use existing prepayment state (for modifications)
                    prepayment = existingPrepayments
                        .FirstOrDefault(x => x.PrepaymentVoucher.DocumentId == prepaymentDocId);

                    if (prepayment != null && !prepayment.IsToBeCancelled)
                    {
                        availablePrepayments.Add(prepayment);
                    }
                }
                else
                {
                    // Create new prepayment state
                    prepayment = LoadPrepaymentState(prepaymentDocId, rrLine, isModification);
                    if (prepayment != null)
                    {
                        // prepayment.PrepaymentVoucher = VoucherHeader.GetByDocumentId(prepaymentDocId, session: _session);
                        if (!prepayment.PrepaymentVoucher.IsValidated && (!prepayment.PrepaymentVoucher.IsApproved && !prepayment.PrepaymentVoucher.IsChecked && !prepayment.PrepaymentVoucher.IsPaid))
                        {
                            if (prepayment.PrepaymentCheck != null && prepayment.PrepaymentCheck.CheckNumber != string.Empty && prepayment.PrepaymentCheck.CheckDate != DateTime.MinValue)
                            {
                                prepayment.IsToBeValidated = true;
                                //prepayment.PrepaymentVoucher.MarkValidated(Enterprise.Controls.Globals.LoggedPersonnel);
                                prepayment.IsToBeCancelled = false;
                            }
                            else
                            {
                                prepayment.IsToBeCancelled = true;
                                //prepayment.PrepaymentVoucher.Cancel(Enterprise.Controls.Globals.LoggedPersonnel);
                                prepayment.IsToBeValidated = false;
                                prepayment.Explanation = "Marked for cancellation because check information is missing.";

                            }
                        }

                        availablePrepayments.Add(prepayment);
                    }
                }
            }

            // Sort prepayments by date (oldest first)
            return availablePrepayments
                .OrderBy(x => x.PrepaymentVoucher.TransactionDate)
                .ToList();
        }

        private PrepaymentState LoadPrepaymentState(
            int prepaymentDocumentId,
            StockReceivingCostingInfo rrLine,
            bool isModification)
        {
            var ppVoucher = VoucherHeader.GetByDocumentId(prepaymentDocumentId, session: _session);
            if (ppVoucher == null) return null;

            // Get all liquidations for this prepayment
            var liquidations = GetLiquidationsForPrepayment(prepaymentDocumentId);

            // Calculate total already applied
            decimal alreadyApplied = liquidations.Sum(x => x.Amount);

            var prepayment = new PrepaymentState
            {
                PrepaymentVoucher = ppVoucher,
                PrepaymentCheck = CheckRegister.GetByVoucherId(ppVoucher.VoucherId, session: _session),
                TotalPrepayment = ppVoucher.TotalAmount,
                AlreadyApplied = alreadyApplied,
                Liquidations = liquidations
            };

            if (isModification)
            {
                prepayment.InitializeForModification();
            }

            return prepayment;
        }

        private List<LiquidationState> GetLiquidationsForPrepayment(int prepaymentDocumentId)
        {
            var liquidations = new List<LiquidationState>();

            var ppVoucher = VoucherHeader.GetByDocumentId(prepaymentDocumentId, session: _session);

            if (ppVoucher == null) return liquidations;

            var jvLiquidations = JV_Liquidation.GetByMotherVoucherId(ppVoucher.VoucherId);

            foreach (JV_Liquidation jvLiquidation in jvLiquidations)
            {
                var jvHeader = VoucherHeader.GetByVoucherId(
                    (int)jvLiquidation.Liquidation_VoucherId,
                    session: _session);

                if (jvHeader != null && !jvHeader.IsCancelled)
                {
                    // Get the RR detail ID from the liquidation
                    var rrDetailId = GetRRDetailIdFromLiquidation(jvLiquidation);

                    var liqState = new LiquidationState
                    {
                        LiquidationVoucher = jvHeader,
                        StockReceiptDetailId = rrDetailId,
                        Amount = GetLiquidationAmount(jvLiquidation),
                        LiquidationDate = jvHeader.TransactionDate,
                        ReferenceDocumentId = jvLiquidation.ReferenceServiceDocumentId,
                        DocCode = Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.GeneralJournalDocumentCode
                    };
                    liqState.InitializeForModification();
                    liquidations.Add(liqState);
                }
            }

            return liquidations;
        }

        private LiquidationRecord CreateLiquidationRecord(
            StockReceivingCostingInfo rrLine,
            PrepaymentState prepayment,
            decimal netAmount,
            decimal vatAmount,
            string liquidationType,
            LiquidationState existingLiquidation = null)
        {
            // Check if this liquidation already exists (for modifications)
            if (existingLiquidation != null)
            {
                // Update existing record
                return UpdateExistingLiquidation(
                    existingLiquidation,
                    rrLine,
                    prepayment,
                    netAmount,
                    vatAmount);
            }

            // Load all required data
            var ppHeader = prepayment.PrepaymentVoucher;
            var ppDocInfo = DocumentInfoView.GetByDocumentId(
                (int)ppHeader.DocumentId,
                session: _session);

            var rrDetail = StockReceiptDetail.GetByStockReceiptDetailId(
                rrLine.StockReceiptDetailId,
                session: _session);

            var rrDoc = StockReceipt.GetByStockReceiptId(
                (int)rrLine.StockReceiptId,
                session: _session);

            var rrDocInfo = DocumentInfoView.GetByDocumentId(
                rrDoc.DocumentId,
                session: _session);

            var po = PurchaseOrder.GetByPurchaseOrderId(
                rrLine.PurchaseOrderId,
                session: _session);

            DocumentInfoView poDocInfo = null;
            if (po != null)
            {
                poDocInfo = DocumentInfoView.GetByDocumentId(
                    (int)po.DocumentId,
                    session: _session);
            }

            // Build explanation
            string explanation = BuildLiquidationExplanation(
                prepayment,
                rrDocInfo,
                netAmount + vatAmount);

            return new LiquidationRecord
            {
                PurchaseOrderId = rrLine.PurchaseOrderId,
                PurchaseOrderStockId = rrLine.PurchaseOrderStockId,
                StockReceiptId = rrLine.StockReceiptId,
                StockReceiptDetailId = rrLine.StockReceiptDetailId,
                MotherVoucherId = ppHeader.VoucherId,
                NetAmount = netAmount,
                VatAmount = vatAmount,
                CreatedAt = DateTime.Now,
                LinkedPrepayment = prepayment,
                RRLineInfo = rrLine,
                NetAmountAccountId = _accSetup.PurchasesTradeId,
                VatAmountAccountId = (int)_accSetup.VAT_InputId,
                DiscountAmountAccountId = (int)_accSetup.PurchaseDiscountsId,
                RRDocInfo = rrDocInfo,
                PODocInfo = poDocInfo,
                PPDocInfo = ppDocInfo,
                PPCheck = prepayment.PrepaymentCheck,
                RRDoc = rrDoc,
                RRDetail = rrDetail,
                PPHeader = ppHeader,
                Explanation = explanation
            };
        }

        private LiquidationRecord CreateAPLiquidationRecord(
            StockReceivingCostingInfo rrLine,
            decimal netAmount,
            decimal vatAmount,
            LiquidationState existingLiquidation = null)
        {
            if (existingLiquidation != null)
            {
                // Update existing AP liquidation
                existingLiquidation.Amount = netAmount + vatAmount;
                return null; // Return null as we're updating in place
            }

            // Load required data
            var rrDetail = StockReceiptDetail.GetByStockReceiptDetailId(
                rrLine.StockReceiptDetailId,
                session: _session);

            var rrDoc = StockReceipt.GetByStockReceiptId(
                (int)rrLine.StockReceiptId,
                session: _session);

            var rrDocInfo = DocumentInfoView.GetByDocumentId(
                rrDoc.DocumentId,
                session: _session);

            var po = PurchaseOrder.GetByPurchaseOrderId(
                rrLine.PurchaseOrderId,
                session: _session);

            DocumentInfoView poDocInfo = null;
            if (po != null)
            {
                poDocInfo = DocumentInfoView.GetByDocumentId(
                    (int)po.DocumentId,
                    session: _session);
            }

            return new LiquidationRecord
            {
                PurchaseOrderId = rrLine.PurchaseOrderId,
                PurchaseOrderStockId = rrLine.PurchaseOrderStockId,
                StockReceiptId = rrLine.StockReceiptId,
                StockReceiptDetailId = rrLine.StockReceiptDetailId,
                MotherVoucherId = null, // Null indicates AP
                NetAmount = netAmount,
                VatAmount = vatAmount,
                CreatedAt = DateTime.Now,
                LinkedPrepayment = null,
                RRLineInfo = rrLine,
                NetAmountAccountId = _accSetup.PurchasesTradeId,
                VatAmountAccountId = (int)_accSetup.VAT_InputId,
                DiscountAmountAccountId = (int)_accSetup.PurchaseDiscountsId,
                RRDocInfo = rrDocInfo,
                PODocInfo = poDocInfo,
                PPDocInfo = null,
                PPCheck = null,
                RRDoc = rrDoc,
                RRDetail = rrDetail,
                PPHeader = null,
                Explanation = $"AP for {rrDocInfo.DocNo}"
            };
        }

        private LiquidationRecord UpdateExistingLiquidation(
            LiquidationState existingLiquidation,
            StockReceivingCostingInfo rrLine,
            PrepaymentState prepayment,
            decimal netAmount,
            decimal vatAmount)
        {
            // Update the existing liquidation record
            existingLiquidation.Amount = netAmount + vatAmount;
            existingLiquidation.LiquidationDate = DateTime.Now;

            // Return null as we're updating in place
            return null;
        }

        private decimal CalculateModifiedAmount(
            StockReceivingCostingInfo rrLine,
            List<LiquidationRecord> existingLiquidations)
        {
            decimal newTotal = rrLine.TotalCostTaxIncluded;
            decimal existingTotal = existingLiquidations.Sum(x => x.NetAmount + x.VatAmount);

            return newTotal - existingTotal;
        }

        private List<LiquidationRecord> GetExistingLiquidations(int rrDetailId)
        {
            var liquidations = new List<LiquidationRecord>();

            // This would query the database for existing liquidation records
            // For now, return empty list - implement based on your data access pattern

            return liquidations;
        }

        private List<int> ParseDocumentIds(string documentIds)
        {
            if (string.IsNullOrEmpty(documentIds))
                return new List<int>();

            return documentIds
                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(id => int.Parse(id.Trim()))
                .ToList();
        }

        private int GetRRDetailIdFromLiquidation(JV_Liquidation liquidation)
        {
            // Parse RR detail ID from liquidation data
            // Implement based on your data structure
            return liquidation.ReferenceServiceDetailId;
        }

        private decimal GetLiquidationAmount(JV_Liquidation liquidation)
        {
            // Get the actual liquidation amount
            // Implement based on your data structure
            return liquidation.LiquidationAmount;
        }

        private string BuildLiquidationExplanation(
            PrepaymentState prepayment,
            DocumentInfoView rrDocInfo,
            decimal amount)
        {
            return $"Liquidation of prepayment {prepayment.PrepaymentVoucher.VoucherNumber} " +
                   $"for RR {rrDocInfo.DocNo} Amount: {amount:C2}";
        }
    }

    public static class PrepaymentValidationHelper
    {
        /// <summary>
        /// Validate that prepayment amounts don't exceed available balance
        /// </summary>
        public static bool ValidatePrepaymentAvailability(
            List<LiquidationRecord> liquidations,
            out List<string> errors)
        {
            errors = new List<string>();
            var prepaymentUsage = new Dictionary<int, decimal>();

            foreach (var liquidation in liquidations.Where(x => x.MotherVoucherId.HasValue))
            {
                int prepaymentId = liquidation.MotherVoucherId.Value;
                decimal amount = liquidation.NetAmount + liquidation.VatAmount;

                if (!prepaymentUsage.ContainsKey(prepaymentId))
                {
                    prepaymentUsage[prepaymentId] = 0;
                }

                prepaymentUsage[prepaymentId] += amount;
            }

            foreach (var usage in prepaymentUsage)
            {
                var prepayment = LoadPrepayment(usage.Key);
                if (prepayment != null && usage.Value > prepayment.Available)
                {
                    errors.Add($"Prepayment {prepayment.PrepaymentVoucher.VoucherNumber} " +
                              $"exceeds available balance. Available: {prepayment.Available:C2}, " +
                              $"Requested: {usage.Value:C2}");
                }
            }

            return errors.Count == 0;
        }

        /// <summary>
        /// Validate that no duplicate liquidations exist
        /// </summary>
        public static bool ValidateNoDuplicateLiquidations(
            List<LiquidationRecord> liquidations,
            out List<string> errors)
        {
            errors = new List<string>();
            var liquidationKeys = new HashSet<string>();

            foreach (var liquidation in liquidations)
            {
                string key = $"{liquidation.StockReceiptDetailId}|{liquidation.MotherVoucherId}";

                if (liquidationKeys.Contains(key))
                {
                    errors.Add($"Duplicate liquidation for RR Detail {liquidation.StockReceiptDetailId} " +
                              $"and Prepayment {liquidation.MotherVoucherId}");
                }

                liquidationKeys.Add(key);
            }

            return errors.Count == 0;
        }

        private static PrepaymentState LoadPrepayment(int prepaymentVoucherId)
        {
            // Load prepayment from database
            var session = new Session();
            var ppVoucher = VoucherHeader.GetByVoucherId(prepaymentVoucherId, session: session);

            if (ppVoucher == null) return null;

            return new PrepaymentState
            {
                PrepaymentVoucher = ppVoucher,
                TotalPrepayment = ppVoucher.TotalAmount,
                AlreadyApplied = GetAlreadyApplied(prepaymentVoucherId, session)
            };
        }

        private static decimal GetAlreadyApplied(int prepaymentVoucherId, Session session)
        {
            decimal applied = 0;
            var jvLiquidations = JV_Liquidation.GetByMotherVoucherId(prepaymentVoucherId);

            foreach (JV_Liquidation jvLiquidation in jvLiquidations)
            {
                var jvHeader = VoucherHeader.GetByVoucherId(
                    (int)jvLiquidation.Liquidation_VoucherId,
                    session: session);

                if (jvHeader != null && !jvHeader.IsCancelled)
                {
                    applied += GetLiquidationAmount(jvLiquidation);
                }
            }

            return applied;
        }

        private static decimal GetLiquidationAmount(JV_Liquidation liquidation)
        {
            // Implement based on your data structure
            return 0;
        }
    }

    public class PrepaymentModificationHandler
    {
        private readonly PrepaymentLiquidationService _liquidationService;
        private readonly Session _session;

        public PrepaymentModificationHandler(Session session, CompanyAccountingSetup accSetup)
        {
            _session = session;
            _liquidationService = new PrepaymentLiquidationService(session, accSetup);
        }

        /// <summary>
        /// Handle modifications to existing RR lines
        /// </summary>
        public ModificationResult HandleModification(
            List<StockReceivingCostingInfo> originalRRLineItems,
            List<StockReceivingCostingInfo> modifiedRRLineItems)
        {
            var result = new ModificationResult();

            // Load existing prepayment states
            var existingPrepayments = LoadExistingPrepayments(originalRRLineItems);

            // Mark prepayments for validation/cancellation based on changes
            AnalyzeChanges(originalRRLineItems, modifiedRRLineItems, existingPrepayments);

            // Process modifications
            var newLiquidations = _liquidationService.ProcessLiquidations(
                modifiedRRLineItems,
                existingPrepayments,
                true);

            // Create reversal records for removed items
            var reversalRecords = CreateReversalRecords(
                originalRRLineItems,
                modifiedRRLineItems,
                existingPrepayments);

            result.NewLiquidations = newLiquidations;
            result.ReversalLiquidations = reversalRecords;
            result.ModifiedPrepayments = existingPrepayments;

            return result;
        }

        private List<PrepaymentState> LoadExistingPrepayments(
            List<StockReceivingCostingInfo> rrLineItems)
        {
            var prepaymentStates = new List<PrepaymentState>();
            var processedPrepayments = new HashSet<int>();

            foreach (var rrLine in rrLineItems)
            {
                var prepaymentIds = ParseDocumentIds(rrLine.PrepaymentDocumentIds);

                foreach (var prepaymentId in prepaymentIds)
                {
                    if (!processedPrepayments.Contains(prepaymentId))
                    {
                        var prepayment = LoadPrepaymentState(prepaymentId);
                        if (prepayment != null)
                        {
                            prepaymentStates.Add(prepayment);
                            processedPrepayments.Add(prepaymentId);
                        }
                    }
                }
            }

            return prepaymentStates;
        }

        private PrepaymentState LoadPrepaymentState(int prepaymentVoucherId)
        {
            var ppVoucher = VoucherHeader.GetByVoucherId(prepaymentVoucherId, session: _session);
            if (ppVoucher == null) return null;

            var liquidations = GetLiquidationsForPrepayment(prepaymentVoucherId);
            decimal alreadyApplied = liquidations.Sum(x => x.Amount);

            return new PrepaymentState
            {
                PrepaymentVoucher = ppVoucher,
                PrepaymentCheck = CheckRegister.GetByVoucherId(prepaymentVoucherId, session: _session),
                TotalPrepayment = ppVoucher.TotalAmount,
                AlreadyApplied = alreadyApplied,
                Liquidations = liquidations,
                OriginalTotalPrepayment = ppVoucher.TotalAmount,
                OriginalAlreadyApplied = alreadyApplied
            };
        }

        private void AnalyzeChanges(
            List<StockReceivingCostingInfo> original,
            List<StockReceivingCostingInfo> modified,
            List<PrepaymentState> existingPrepayments)
        {
            // Find removed items
            var originalIds = new HashSet<int>(original.Select(x => x.StockReceiptDetailId));
            var modifiedIds = new HashSet<int>(modified.Select(x => x.StockReceiptDetailId));

            var removedIds = originalIds.Except(modifiedIds).ToList();

            // Mark prepayments for removed items
            foreach (var removedId in removedIds)
            {
                var removedItem = original.First(x => x.StockReceiptDetailId == removedId);
                var prepaymentIds = ParseDocumentIds(removedItem.PrepaymentDocumentIds);

                foreach (var prepaymentId in prepaymentIds)
                {
                    var prepayment = existingPrepayments
                        .FirstOrDefault(x => x.PrepaymentVoucher.VoucherId == prepaymentId);

                    if (prepayment != null)
                    {
                        // This prepayment needs adjustment
                        prepayment.IsToBeValidated = true;

                        // Find liquidation for this removed item
                        var liquidation = prepayment.Liquidations
                            .FirstOrDefault(x => x.StockReceiptDetailId == removedId);

                        if (liquidation != null)
                        {
                            // Reverse this liquidation
                            prepayment.AlreadyApplied -= liquidation.Amount;
                        }
                    }
                }
            }

            // Check for amount changes in existing items
            foreach (var modifiedItem in modified)
            {
                var originalItem = original
                    .FirstOrDefault(x => x.StockReceiptDetailId == modifiedItem.StockReceiptDetailId);

                if (originalItem != null &&
                    originalItem.TotalCostTaxIncluded != modifiedItem.TotalCostTaxIncluded)
                {
                    // Amount changed - need to adjust prepayments
                    var prepaymentIds = ParseDocumentIds(modifiedItem.PrepaymentDocumentIds);

                    foreach (var prepaymentId in prepaymentIds)
                    {
                        var prepayment = existingPrepayments
                            .FirstOrDefault(x => x.PrepaymentVoucher.VoucherId == prepaymentId);

                        if (prepayment != null)
                        {
                            prepayment.IsToBeValidated = true;
                        }
                    }
                }
            }
        }

        private List<LiquidationRecord> CreateReversalRecords(
            List<StockReceivingCostingInfo> original,
            List<StockReceivingCostingInfo> modified,
            List<PrepaymentState> existingPrepayments)
        {
            var reversals = new List<LiquidationRecord>();

            // Find items that were completely removed
            var originalIds = new HashSet<int>(original.Select(x => x.StockReceiptDetailId));
            var modifiedIds = new HashSet<int>(modified.Select(x => x.StockReceiptDetailId));
            var removedIds = originalIds.Except(modifiedIds).ToList();

            foreach (var removedId in removedIds)
            {
                var removedItem = original.First(x => x.StockReceiptDetailId == removedId);

                // Find existing liquidations for this removed item
                foreach (var prepayment in existingPrepayments)
                {
                    var liquidation = prepayment.Liquidations
                        .FirstOrDefault(x => x.StockReceiptDetailId == removedId);

                    if (liquidation != null)
                    {
                        // Create reversal record
                        reversals.Add(new LiquidationRecord
                        {
                            PurchaseOrderId = removedItem.PurchaseOrderId,
                            PurchaseOrderStockId = removedItem.PurchaseOrderStockId,
                            StockReceiptId = removedItem.StockReceiptId,
                            StockReceiptDetailId = removedItem.StockReceiptDetailId,
                            MotherVoucherId = prepayment.PrepaymentVoucher.VoucherId,
                            NetAmount = -liquidation.Amount, // Negative for reversal
                            VatAmount = 0,
                            CreatedAt = DateTime.Now,
                            LinkedPrepayment = prepayment,
                            Explanation = $"Reversal of liquidation for removed item"
                        });
                    }
                }
            }

            return reversals;
        }

        private List<int> ParseDocumentIds(string documentIds)
        {
            if (string.IsNullOrEmpty(documentIds))
                return new List<int>();

            return documentIds
                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(id => int.Parse(id.Trim()))
                .ToList();
        }

        private List<LiquidationState> GetLiquidationsForPrepayment(int prepaymentVoucherId)
        {
            var liquidations = new List<LiquidationState>();

            var jvLiquidations = JV_Liquidation.GetByMotherVoucherId(prepaymentVoucherId);

            foreach (JV_Liquidation jvLiquidation in jvLiquidations)
            {
                var jvHeader = VoucherHeader.GetByVoucherId(
                    (int)jvLiquidation.Liquidation_VoucherId,
                    session: _session);

                if (jvHeader != null && !jvHeader.IsCancelled)
                {
                    liquidations.Add(new LiquidationState
                    {
                        LiquidationVoucher = jvHeader,
                        StockReceiptDetailId = GetRRDetailIdFromLiquidation(jvLiquidation),
                        Amount = GetLiquidationAmount(jvLiquidation)
                    });
                }
            }

            return liquidations;
        }

        private int GetRRDetailIdFromLiquidation(JV_Liquidation liquidation)
        {
            // Implement based on your data structure
            return 0;
        }

        private decimal GetLiquidationAmount(JV_Liquidation liquidation)
        {
            // Implement based on your data structure
            return 0;
        }
    }

    public class ModificationResult
    {
        public List<LiquidationRecord> NewLiquidations { get; set; }
        public List<LiquidationRecord> ReversalLiquidations { get; set; }
        public List<PrepaymentState> ModifiedPrepayments { get; set; }

        public bool HasChanges =>
            (NewLiquidations?.Any() ?? false) ||
            (ReversalLiquidations?.Any() ?? false);
    }

    public class PrepaymentLiquidationService
    {
        private readonly Session _session;
        private readonly CompanyAccountingSetup _accSetup;

        public PrepaymentLiquidationService(Session session, CompanyAccountingSetup accSetup)
        {
            _session = session;
            _accSetup = accSetup;
        }

        /// <summary>
        /// Main method to process liquidations for stock receipt details
        /// </summary>
        public List<LiquidationRecord> ProcessLiquidations(
            List<StockReceivingCostingInfo> rrLineItems,
            List<PrepaymentState> existingPrepayments = null,
            bool isModification = false)
        {
            var liquidationRecords = new List<LiquidationRecord>();

            // Group RR line items by document for efficient processing
            //var rrLinesByDocument = rrLineItems.GroupBy(x => x.StockReceiptId);

            //foreach (var documentGroup in rrLinesByDocument)
            //{
            foreach (var rrLine in rrLineItems)
            {
                var lineLiquidations = ProcessRRLineItem(
                    rrLine,
                    existingPrepayments,
                    isModification);

                liquidationRecords.AddRange(lineLiquidations);
            }
            //}

            return liquidationRecords;
        }

        private List<LiquidationRecord> ProcessRRLineItem(
            StockReceivingCostingInfo rrLine,
            List<PrepaymentState> existingPrepayments,
            bool isModification)
        {
            var liquidations = new List<LiquidationRecord>();

            // Get existing liquidations for this RR detail
            var existingLiquidations = GetExistingLiquidations(rrLine.StockReceiptDetailId);

            // Calculate total amount to be liquidated (including VAT)
            decimal totalAmountToLiquidate = rrLine.TotalCostTaxIncluded;

            // If modification, adjust for existing liquidations
            if (isModification)
            {
                totalAmountToLiquidate = CalculateModifiedAmount(
                    rrLine,
                    existingLiquidations);
            }

            if (totalAmountToLiquidate <= 0)
                return liquidations;

            // Get available prepayments (sorted by date)
            var availablePrepayments = GetAvailablePrepayments(
                rrLine,
                existingPrepayments,
                isModification);

            decimal remainingAmount = totalAmountToLiquidate;
            decimal netAmount = rrLine.TotalCostTaxExcluded;
            decimal vatAmount = rrLine.VAT_InputAmount;

            // First, apply prepayments in order
            foreach (var prepayment in availablePrepayments)
            {
                if (remainingAmount <= 0) break;

                // Calculate how much to take from this prepayment
                decimal amountFromPrepayment = Math.Min(prepayment.Available, remainingAmount);

                // Calculate proportional net and vat
                decimal proportion = amountFromPrepayment / totalAmountToLiquidate;
                decimal netPortion = netAmount * proportion;
                decimal vatPortion = vatAmount * proportion;

                // Create JV liquidation record
                var liquidation = CreateLiquidationRecord(
                    rrLine,
                    prepayment,
                    netPortion,
                    vatPortion,
                    "JV");//, // Prepayment liquidations use Journal Voucher
                          //existingLiquidations.FirstOrDefault(x =>
                          //    x.LinkedPrepayment?.PrepaymentVoucher.VoucherId ==
                          //    prepayment.PrepaymentVoucher.VoucherId));

                if (liquidation != null)
                {
                    liquidations.Add(liquidation);
                    remainingAmount -= amountFromPrepayment;

                    // Update prepayment applied amount
                    prepayment.AlreadyApplied += amountFromPrepayment;
                    prepayment.LinkedRRDetailIds.Add(rrLine.StockReceiptDetailId);
                }
            }

            // If remaining amount, create APV liquidation
            if (remainingAmount > 0)
            {
                decimal remainingProportion = remainingAmount / totalAmountToLiquidate;
                decimal remainingNet = netAmount * remainingProportion;
                decimal remainingVat = vatAmount * remainingProportion;

                var apLiquidation = CreateAPLiquidationRecord(
                    rrLine,
                    remainingNet,
                    remainingVat,
                    existingLiquidations.FirstOrDefault(x =>
                        x.MotherVoucherId == null)); // AP liquidations have null MotherVoucherId

                if (apLiquidation != null)
                {
                    liquidations.Add(apLiquidation);
                }
            }

            return liquidations;
        }

        private List<LiquidationRecord> GetExistingLiquidations(int rrDetailId)
        {
            var liquidations = new List<LiquidationRecord>();

            try
            {
                // Query existing liquidation records from database
                // This assumes you have a way to track liquidations per RR detail
                // You might need to adjust based on your actual data structure

                // Option 1: If you have a LiquidationRecord table/collection
                // var existingRecords = new XPCollection<LiquidationRecord>(_session);
                // existingRecords.Filter = new BinaryOperator("StockReceiptDetailId", rrDetailId);
                // liquidations = existingRecords.ToList();

                // Option 2: If you need to build from JV_Liquidation
                var jvLiquidations = new XPCollection<JV_Liquidation>(_session);
                // Add filter based on your relationship - you may need to join with VoucherDetail
                // to find liquidations for this specific RR detail

                foreach (JV_Liquidation jvLiquidation in jvLiquidations)
                {
                    var liquidation = BuildLiquidationRecordFromJV(jvLiquidation);
                    if (liquidation != null && liquidation.StockReceiptDetailId == rrDetailId)
                    {
                        liquidations.Add(liquidation);
                    }
                }
            }
            catch (Exception ex)
            {
                // Log error
                Console.WriteLine($"Error getting existing liquidations: {ex.Message}");
            }

            return liquidations;
        }

        private LiquidationRecord BuildLiquidationRecordFromJV(JV_Liquidation jvLiquidation)
        {
            try
            {
                var jvHeader = VoucherHeader.GetByVoucherId(
                    (int)jvLiquidation.Liquidation_VoucherId,
                    session: _session);

                if (jvHeader == null || jvHeader.IsCancelled)
                    return null;

                // You need to determine how to get the RR detail ID from the liquidation
                // This might involve looking at VoucherDetail records or a custom field
                int rrDetailId = GetRRDetailIdFromLiquidation(jvLiquidation);

                // Get the prepayment if this is a prepayment liquidation
                PrepaymentState linkedPrepayment = null;
                if (jvLiquidation.Mother_VoucherId.HasValue)
                {
                    linkedPrepayment = LoadPrepaymentState((int)jvLiquidation.Mother_VoucherId);
                }

                // Get the amount from voucher details
                decimal amount = GetLiquidationAmount(jvLiquidation);

                // For simplicity, assume 50/50 split between net and vat if we don't have details
                // In reality, you'd need to store this information properly
                decimal estimatedNet = amount * 0.9m; // Example: 90% net, 10% vat
                decimal estimatedVat = amount * 0.1m;

                return new LiquidationRecord
                {
                    StockReceiptDetailId = rrDetailId,
                    MotherVoucherId = jvLiquidation.Mother_VoucherId,
                    NetAmount = estimatedNet,
                    VatAmount = estimatedVat,
                    LinkedPrepayment = linkedPrepayment,
                    // Other properties would need to be populated from related records
                    CreatedAt = jvHeader.TransactionDate
                };
            }
            catch
            {
                return null;
            }
        }

        private int GetRRDetailIdFromLiquidation(JV_Liquidation liquidation)
        {
            // Method 1: If you have a direct reference
            if (liquidation.ReferenceServiceDetailId > 0)
                return liquidation.ReferenceServiceDetailId;

            // Method 2: Look in voucher details for reference to RR detail
            try
            {
                var voucherDetails = new XPCollection<VoucherDetail>(_session);
                voucherDetails.Filter = new BinaryOperator(
                    "VoucherId", liquidation.Liquidation_VoucherId);

                foreach (VoucherDetail detail in voucherDetails)
                {
                    // Check if this detail references an RR detail
                    // This depends on how you store references in your system
                    //if (detail.ReferenceId.HasValue &&
                    //    detail.ReferenceType == "StockReceiptDetail")
                    //{
                    //    return detail.ReferenceId.Value;
                    //}
                }
            }
            catch { }

            return 0;
        }

        private decimal GetLiquidationAmount(JV_Liquidation liquidation)
        {
            try
            {
                var voucherDetails = new XPCollection<VoucherDetail>(_session);
                voucherDetails.Filter = new BinaryOperator(
                    "VoucherId", liquidation.Liquidation_VoucherId);

                decimal total = 0;
                foreach (VoucherDetail detail in voucherDetails)
                {
                    // Sum up credits or debits depending on your accounting
                    total += detail.Credit > 0 ? detail.Credit : detail.Debit;
                }

                return total;
            }
            catch
            {
                return 0;
            }
        }

        private List<PrepaymentState> GetAvailablePrepayments(
            StockReceivingCostingInfo rrLine,
            List<PrepaymentState> existingPrepayments,
            bool isModification)
        {
            var availablePrepayments = new List<PrepaymentState>();

            // Parse prepayment document IDs from RR line
            var prepaymentIds = ParseDocumentIds(rrLine.PrepaymentDocumentIds);

            foreach (var prepaymentId in prepaymentIds)
            {
                PrepaymentState prepayment;

                if (existingPrepayments != null)
                {
                    // Use existing prepayment state (for modifications)
                    prepayment = existingPrepayments
                        .FirstOrDefault(x => x.PrepaymentVoucher.VoucherId == prepaymentId);

                    if (prepayment != null && !prepayment.IsToBeCancelled)
                    {
                        availablePrepayments.Add(prepayment);
                    }
                }
                else
                {
                    // Create new prepayment state
                    prepayment = LoadPrepaymentState(prepaymentId, rrLine, isModification);
                    if (prepayment != null)
                    {
                        availablePrepayments.Add(prepayment);
                    }
                }
            }

            // Sort prepayments by date (oldest first)
            return availablePrepayments
                .OrderBy(x => x.PrepaymentVoucher.TransactionDate)
                .ToList();
        }

        private PrepaymentState LoadPrepaymentState(
            int prepaymentVoucherId,
            StockReceivingCostingInfo rrLine = null,
            bool isModification = false)
        {
            try
            {
                var ppVoucher = VoucherHeader.GetByVoucherId(prepaymentVoucherId, session: _session);
                if (ppVoucher == null) return null;

                // Get all liquidations for this prepayment
                var liquidations = GetLiquidationsForPrepayment(prepaymentVoucherId);

                // Calculate total already applied
                decimal alreadyApplied = liquidations.Sum(x => x.Amount);

                var prepayment = new PrepaymentState
                {
                    PrepaymentVoucher = ppVoucher,
                    PrepaymentCheck = CheckRegister.GetByVoucherId(prepaymentVoucherId, session: _session),
                    TotalPrepayment = ppVoucher.TotalAmount,
                    AlreadyApplied = alreadyApplied,
                    Liquidations = liquidations
                };

                if (isModification)
                {
                    prepayment.InitializeForModification();
                }

                return prepayment;
            }
            catch
            {
                return null;
            }
        }

        private List<LiquidationState> GetLiquidationsForPrepayment(int prepaymentVoucherId)
        {
            var liquidations = new List<LiquidationState>();

            try
            {
                var jvLiquidations = JV_Liquidation.GetByMotherVoucherId(prepaymentVoucherId);

                foreach (JV_Liquidation jvLiquidation in jvLiquidations)
                {
                    var jvHeader = VoucherHeader.GetByVoucherId(
                        (int)jvLiquidation.Liquidation_VoucherId,
                        session: _session);

                    if (jvHeader != null && !jvHeader.IsCancelled)
                    {
                        // Get the RR detail ID from the liquidation
                        var rrDetailId = GetRRDetailIdFromLiquidation(jvLiquidation);

                        var liqState = new LiquidationState
                        {
                            LiquidationVoucher = jvHeader,
                            StockReceiptDetailId = rrDetailId,
                            Amount = GetLiquidationAmount(jvLiquidation),
                            LiquidationDate = jvHeader.TransactionDate,
                            ReferenceDocumentId = jvLiquidation.ReferenceServiceDocumentId,
                            DocCode = Enterprise.Types.Generated.XPO.HelperClasses.DocumentTypeCodes.GeneralJournalDocumentCode
                        };
                        liqState.InitializeForModification();
                        liquidations.Add(liqState);
                    }
                }
            }
            catch { }

            return liquidations;
        }

        private LiquidationRecord CreateLiquidationRecord(
            StockReceivingCostingInfo rrLine,
            PrepaymentState prepayment,
            decimal netAmount,
            decimal vatAmount,
            string liquidationType,
            LiquidationState existingLiquidation = null)
        {
            // Check if this liquidation already exists (for modifications)
            if (existingLiquidation != null)
            {
                // Update existing record
                return UpdateExistingLiquidation(
                    existingLiquidation,
                    rrLine,
                    prepayment,
                    netAmount,
                    vatAmount);
            }

            try
            {
                // Load all required data
                var ppHeader = prepayment.PrepaymentVoucher;

                var ppDocInfo = DocumentInfoView.GetByDocumentId(
                    (int)ppHeader.DocumentId,
                    session: _session);

                var rrDetail = StockReceiptDetail.GetByStockReceiptDetailId(
                    rrLine.StockReceiptDetailId,
                    session: _session);

                var rrDoc = StockReceipt.GetByStockReceiptId(
                    (int)rrDetail.StockReceiptId,
                    session: _session);

                var rrDocInfo = DocumentInfoView.GetByDocumentId(
                    rrDoc.DocumentId,
                    session: _session);

                var po = PurchaseOrder.GetByPurchaseOrderId(
                    rrLine.PurchaseOrderId,
                    session: _session);

                DocumentInfoView poDocInfo = null;
                if (po != null)
                {
                    poDocInfo = DocumentInfoView.GetByDocumentId(
                        (int)po.DocumentId,
                        session: _session);
                }

                // Build explanation
                string explanation = BuildLiquidationExplanation(
                    prepayment,
                    rrDocInfo,
                    netAmount + vatAmount);

                return new LiquidationRecord
                {
                    PurchaseOrderId = rrLine.PurchaseOrderId,
                    PurchaseOrderStockId = rrLine.PurchaseOrderStockId,
                    StockReceiptId = rrLine.StockReceiptId,
                    StockReceiptDetailId = rrLine.StockReceiptDetailId,
                    MotherVoucherId = ppHeader.VoucherId,
                    NetAmount = netAmount,
                    VatAmount = vatAmount,
                    CreatedAt = DateTime.Now,
                    LinkedPrepayment = prepayment,
                    RRLineInfo = rrLine,
                    NetAmountAccountId = _accSetup.PurchasesTradeId,
                    VatAmountAccountId = (int)_accSetup.VAT_InputId,
                    DiscountAmountAccountId = (int)_accSetup.PurchaseDiscountsId,
                    DiscountAmount = 0, // You might need to calculate this
                    RRDocInfo = rrDocInfo,
                    PODocInfo = poDocInfo,
                    PPDocInfo = ppDocInfo,
                    PPCheck = prepayment.PrepaymentCheck,
                    RRDoc = rrDoc,
                    RRDetail = rrDetail,
                    PPHeader = ppHeader,
                    Explanation = explanation
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating liquidation record: {ex.Message}");
                return null;
            }
        }

        private LiquidationRecord CreateAPLiquidationRecord(
            StockReceivingCostingInfo rrLine,
            decimal netAmount,
            decimal vatAmount,
            LiquidationRecord existingLiquidation = null)
        {
            if (existingLiquidation != null)
            {
                // Update existing AP liquidation
                existingLiquidation.NetAmount = netAmount;
                existingLiquidation.VatAmount = vatAmount;
                return null; // Return null as we're updating in place
            }

            try
            {
                // Load required data
                var rrDetail = StockReceiptDetail.GetByStockReceiptDetailId(
                    rrLine.StockReceiptDetailId,
                    session: _session);

                var rrDoc = StockReceipt.GetByStockReceiptId(
                    (int)rrDetail.StockReceiptId,
                    session: _session);

                var rrDocInfo = DocumentInfoView.GetByDocumentId(
                    rrDoc.DocumentId,
                    session: _session);

                var po = PurchaseOrder.GetByPurchaseOrderId(
                    rrLine.PurchaseOrderId,
                    session: _session);

                DocumentInfoView poDocInfo = null;
                if (po != null)
                {
                    poDocInfo = DocumentInfoView.GetByDocumentId(
                        (int)po.DocumentId,
                        session: _session);
                }

                return new LiquidationRecord
                {
                    PurchaseOrderId = rrLine.PurchaseOrderId,
                    PurchaseOrderStockId = rrLine.PurchaseOrderStockId,
                    StockReceiptId = rrLine.StockReceiptId,
                    StockReceiptDetailId = rrLine.StockReceiptDetailId,
                    MotherVoucherId = null, // Null indicates AP
                    NetAmount = netAmount,
                    VatAmount = vatAmount,
                    CreatedAt = DateTime.Now,
                    LinkedPrepayment = null,
                    RRLineInfo = rrLine,
                    NetAmountAccountId = _accSetup.PurchasesTradeId,
                    VatAmountAccountId = (int)_accSetup.VAT_InputId,
                    DiscountAmountAccountId = (int)_accSetup.PurchaseDiscountsId,
                    DiscountAmount = 0,
                    RRDocInfo = rrDocInfo,
                    PODocInfo = poDocInfo,
                    PPDocInfo = null,
                    PPCheck = null,
                    RRDoc = rrDoc,
                    RRDetail = rrDetail,
                    PPHeader = null,
                    Explanation = $"AP for {rrDocInfo.DocNo}"
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating AP liquidation record: {ex.Message}");
                return null;
            }
        }

        private LiquidationRecord UpdateExistingLiquidation(
            LiquidationState existingLiquidation,
            StockReceivingCostingInfo rrLine,
            PrepaymentState prepayment,
            decimal netAmount,
            decimal vatAmount)
        {
            // Update the existing liquidation record
            existingLiquidation.Amount = netAmount + vatAmount;
            existingLiquidation.LiquidationDate = DateTime.Now;

            // Return null as we're updating in place
            return null;
        }

        private decimal CalculateModifiedAmount(
            StockReceivingCostingInfo rrLine,
            List<LiquidationRecord> existingLiquidations)
        {
            decimal newTotal = rrLine.TotalCostTaxIncluded;
            decimal existingTotal = existingLiquidations.Sum(x => x.NetAmount + x.VatAmount);

            return newTotal - existingTotal;
        }

        private List<int> ParseDocumentIds(string documentIds)
        {
            if (string.IsNullOrEmpty(documentIds))
                return new List<int>();

            return documentIds
                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(id => int.Parse(id.Trim()))
                .ToList();
        }

        private string BuildLiquidationExplanation(
            PrepaymentState prepayment,
            DocumentInfoView rrDocInfo,
            decimal amount)
        {
            return $"Liquidation of prepayment {prepayment.PrepaymentVoucher.VoucherNumber} " +
                   $"for RR {rrDocInfo.DocNo} Amount: {amount:C2}";
        }
    }

    public static class StockReceiptHelper
    {
        /// <summary>
        /// Get RR line items as StockReceivingCostingInfo objects
        /// </summary>
        public static List<StockReceivingCostingInfo> GetRRLineItems(int stockReceiptId, Session session = null)
        {
            var lineItems = new List<StockReceivingCostingInfo>();
            bool disposeSession = false;

            try
            {
                if (session == null)
                {
                    session = new Session();
                    disposeSession = true;
                }

                // Get all stock receipt details for this receipt
                var details = new XPCollection<StockReceiptDetail>(session);
                details.Filter = new BinaryOperator("StockReceiptId", stockReceiptId);
                details.Filter = new GroupOperator(GroupOperatorType.And,
                    details.Filter,
                    new BinaryOperator("IsCancelled", false));

                foreach (StockReceiptDetail detail in details)
                {
                    var lineItem = BuildStockReceivingCostingInfo(detail, session);
                    if (lineItem != null)
                    {
                        lineItems.Add(lineItem);
                    }
                }
            }
            finally
            {
                if (disposeSession && session != null)
                {
                    session.Dispose();
                }
            }

            return lineItems;
        }

        /// <summary>
        /// Get RR line items for multiple stock receipts
        /// </summary>
        public static List<StockReceivingCostingInfo> GetRRLineItems(List<int> stockReceiptIds, Session session = null)
        {
            var allLineItems = new List<StockReceivingCostingInfo>();

            foreach (var receiptId in stockReceiptIds)
            {
                allLineItems.AddRange(GetRRLineItems(receiptId, session));
            }

            return allLineItems;
        }

        private static StockReceivingCostingInfo BuildStockReceivingCostingInfo(
            StockReceiptDetail detail,
            Session session)
        {
            if (detail == null) return null;

            try
            {
                // Get the purchase order info
                int purchaseOrderId = 0;
                int purchaseOrderStockId = 0;

                if (detail.PurchaseOrderStockId.HasValue)
                {
                    var poStock = PurchaseOrderDetailForStock.GetByPurchaseOrderStockId(
                        (int)detail.PurchaseOrderStockId,
                        session: session);

                    if (poStock != null)
                    {
                        purchaseOrderId = poStock.PurchaseOrderId;
                        purchaseOrderStockId = poStock.PurchaseOrderStockId;
                    }
                }

                // Get document IDs from the detail
                string prepaymentDocumentIds = detail.PrepaymentDocumentIds ?? "";
                string liquidationDocumentIds = detail.LiquidationDocumentIds ?? "";
                string apDocumentIds = detail.APDocumentIds ?? "";

                // Get item description
                string itemDescription = "";
                if (detail.StockId.HasValue)
                {
                    var stock = Stock.GetByStockId((int)detail.StockId, session: session);
                    if (stock != null)
                    {
                        itemDescription = stock.Description;
                    }
                }

                return new StockReceivingCostingInfo
                {
                    StockReceiptDetailId = detail.StockReceiptDetailId,
                    StockReceiptId = (int)detail.StockReceiptId,
                    PurchaseOrderId = purchaseOrderId,
                    PurchaseOrderStockId = purchaseOrderStockId,
                    ItemDescription = itemDescription,
                    Quantity = detail.QuantityIn,

                    // Cost calculations
                    TotalCost = detail.TotalCost,
                    TotalCostTaxExcluded = detail.TotalCostTaxExcluded ?? 0,
                    TotalCostTaxIncluded = detail.TotalCostTaxIncluded ?? 0,
                    VAT_InputAmount = detail.VATAmount ?? 0,

                    // Document tracking
                    PrepaymentDocumentIds = prepaymentDocumentIds,
                    LiquidationDocumentIds = liquidationDocumentIds,
                    APDocumentIds = apDocumentIds,

                    // Other fields
                    Discount = detail.Discount,
                    FreightIn = detail.FreightCharge,
                    FreightOut = detail.FreightOutCharge,
                    CostCenterId = detail.CostCenterId
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error building costing info: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Update RR detail with document IDs after liquidation
        /// </summary>
        public static void UpdateRRDetailWithLiquidationInfo(
            int stockReceiptDetailId,
            string prepaymentDocumentIds,
            string liquidationDocumentIds,
            string apDocumentIds,
            Session session = null)
        {
            bool disposeSession = false;

            try
            {
                if (session == null)
                {
                    session = new Session();
                    disposeSession = true;
                }

                var detail = StockReceiptDetail.GetByStockReceiptDetailId(
                    stockReceiptDetailId,
                    session: session);

                if (detail != null)
                {
                    if (!string.IsNullOrEmpty(prepaymentDocumentIds))
                        detail.PrepaymentDocumentIds = prepaymentDocumentIds;

                    if (!string.IsNullOrEmpty(liquidationDocumentIds))
                        detail.LiquidationDocumentIds = liquidationDocumentIds;

                    if (!string.IsNullOrEmpty(apDocumentIds))
                        detail.APDocumentIds = apDocumentIds;

                    detail.Save();
                }
            }
            finally
            {
                if (disposeSession && session != null)
                {
                    session.Dispose();
                }
            }
        }
    }


    public static class VoucherCreationHelper
    {
        /// <summary>
        /// Create vouchers from liquidation records
        /// </summary>
        public static void CreateVouchersFromLiquidations(
            List<LiquidationRecord> liquidationRecords,
            Session session = null)
        {
            bool disposeSession = false;

            try
            {
                if (session == null)
                {
                    session = new Session();
                    disposeSession = true;
                }

                // Group by document type and mother voucher
                var jvLiquidations = liquidationRecords
                    .Where(x => x.MotherVoucherId.HasValue)
                    .GroupBy(x => x.MotherVoucherId);

                var apLiquidations = liquidationRecords
                    .Where(x => !x.MotherVoucherId.HasValue)
                    .ToList();

                // Create JV for each prepayment liquidation group
                foreach (var prepaymentGroup in jvLiquidations)
                {
                    CreateJournalVoucher(prepaymentGroup.ToList(), session);
                }

                // Create AP vouchers
                if (apLiquidations.Any())
                {
                    CreateAccountsPayableVoucher(apLiquidations, session);
                }

                // Update RR details with document IDs
                UpdateRRDetailsWithVoucherInfo(liquidationRecords, session);
            }
            finally
            {
                if (disposeSession && session != null)
                {
                    session.Dispose();
                }
            }
        }

        private static void CreateJournalVoucher(
            List<LiquidationRecord> liquidations,
            Session session)
        {
            if (!liquidations.Any()) return;

            // Get first liquidation for common data
            var first = liquidations.First();
            var prepayment = first.LinkedPrepayment;

            // Create JV Header
            var jvHeader = new VoucherHeader(session)
            {
                //VoucherTypeId = 2, // Journal Voucher type
                DocumentId = (int)first.PPDocInfo?.DocumentId,
                BranchId = first.PPDocInfo?.HostBranchId,
                TransactionDate = DateTime.Now,
                //Explanation = $"Liquidation of Prepayment {prepayment.PrepaymentVoucher.VoucherNumber}",
                TotalAmount = liquidations.Sum(x => x.NetAmount + x.VatAmount),
                IsCancelled = false,
                //PreparedBy = CurrentUser.UserId,
                //CreatedAt = DateTime.Now
            };
            jvHeader.Save();

            // Create JV Liquidation record
            var jvLiquidation = new JV_Liquidation(session)
            {
                Mother_VoucherId = prepayment.PrepaymentVoucher.VoucherId,
                Liquidation_VoucherId = jvHeader.VoucherId,
                ReferenceServiceDocumentId = first.RRDocInfo?.DocumentId,
                //CreatedAt = DateTime.Now
            };
            jvLiquidation.Save();

            decimal totalNet = 0;
            decimal totalVat = 0;

            // Create voucher details for each liquidation
            foreach (var liquidation in liquidations)
            {
                totalNet += liquidation.NetAmount;
                totalVat += liquidation.VatAmount;

                // Debit to Purchases/Inventory
                var debitDetail = new VoucherDetail(session)
                {
                    VoucherId = jvHeader.VoucherId,
                    AccountId = liquidation.NetAmountAccountId,
                    Debit = liquidation.NetAmount,
                    Credit = 0,
                    //Explanation = $"{liquidation.RRDocInfo?.DocNo} - {liquidation.RRLineInfo?.ItemDescription}",
                    //ReferenceId = liquidation.StockReceiptDetailId,
                    //ReferenceType = "StockReceiptDetail"
                };
                debitDetail.Save();

                // Debit to VAT Input
                if (liquidation.VatAmount > 0)
                {
                    var vatDetail = new VoucherDetail(session)
                    {
                        VoucherId = jvHeader.VoucherId,
                        AccountId = liquidation.VatAmountAccountId,
                        Debit = liquidation.VatAmount,
                        Credit = 0,
                        //Explanation = $"VAT on {liquidation.RRDocInfo?.DocNo}",
                        //ReferenceId = liquidation.StockReceiptDetailId,
                        //ReferenceType = "StockReceiptDetail"
                    };
                    vatDetail.Save();
                }
            }

            // Credit to Prepayment/Advances account
            var creditDetail = new VoucherDetail(session)
            {
                VoucherId = jvHeader.VoucherId,
                AccountId = GetPrepaymentAccountId(prepayment, session), // You need to determine this
                Debit = 0,
                Credit = totalNet + totalVat,
                //Explanation = $"Liquidation of prepayment {prepayment.PrepaymentVoucher.VoucherNumber}",
                //ReferenceId = prepayment.PrepaymentVoucher.VoucherId,
                //ReferenceType = "Prepayment"
            };
            creditDetail.Save();

            // Update liquidation records with voucher IDs
            foreach (var liquidation in liquidations)
            {
                liquidation.PPHeader = jvHeader;
            }
        }

        private static void CreateAccountsPayableVoucher(
            List<LiquidationRecord> liquidations,
            Session session)
        {
            if (!liquidations.Any()) return;

            var first = liquidations.First();

            // Create AP Voucher Header
            var apHeader = new VoucherHeader(session)
            {
                //VoucherTypeId = 3, // Accounts Payable Voucher type
                DocumentId = (int)first.RRDocInfo?.DocumentId,
                BranchId = first.RRDocInfo?.HostBranchId,
                TransactionDate = DateTime.Now,
                //Explanation = $"Accounts Payable for {first.RRDocInfo?.DocNo}",
                TotalAmount = liquidations.Sum(x => x.NetAmount + x.VatAmount),
                IsCancelled = false,
                //CreatedBy = CurrentUser.UserId,
                //CreatedAt = DateTime.Now
            };
            apHeader.Save();

            decimal totalNet = 0;
            decimal totalVat = 0;

            // Create voucher details
            foreach (var liquidation in liquidations)
            {
                totalNet += liquidation.NetAmount;
                totalVat += liquidation.VatAmount;

                // Debit to Purchases/Inventory
                var debitDetail = new VoucherDetail(session)
                {
                    VoucherId = apHeader.VoucherId,
                    AccountId = liquidation.NetAmountAccountId,
                    Debit = liquidation.NetAmount,
                    Credit = 0,
                    //Explanation = $"{liquidation.RRDocInfo?.DocNo} - {liquidation.RRLineInfo?.ItemDescription}",
                    //ReferenceId = liquidation.StockReceiptDetailId,
                    //ReferenceType = "StockReceiptDetail"
                };
                debitDetail.Save();

                // Debit to VAT Input
                if (liquidation.VatAmount > 0)
                {
                    var vatDetail = new VoucherDetail(session)
                    {
                        VoucherId = apHeader.VoucherId,
                        AccountId = liquidation.VatAmountAccountId,
                        Debit = liquidation.VatAmount,
                        Credit = 0,
                        //Explanation = $"VAT on {liquidation.RRDocInfo?.DocNo}",
                        //ReferenceId = liquidation.StockReceiptDetailId,
                        //ReferenceType = "StockReceiptDetail"
                    };
                    vatDetail.Save();
                }

                // Update RR detail with AP voucher ID
                if (liquidation.RRDetail != null)
                {
                    liquidation.RRDetail.AP_VoucherId = apHeader.VoucherId;
                    liquidation.RRDetail.Save();
                }
            }

            // Credit to Accounts Payable
            var creditDetail = new VoucherDetail(session)
            {
                VoucherId = apHeader.VoucherId,
                AccountId = GetAccountsPayableAccountId(first, session), // You need to determine this
                Debit = 0,
                Credit = totalNet + totalVat,
                //Explanation = $"Accounts Payable for {first.RRDocInfo?.DocNo}",
                //ReferenceId = first.RRDocInfo?.DocumentId,
                //ReferenceType = "StockReceipt"
            };
            creditDetail.Save();

            // Update liquidation records
            foreach (var liquidation in liquidations)
            {
                liquidation.PPHeader = apHeader;
            }
        }

        private static int GetPrepaymentAccountId(PrepaymentState prepayment, Session session)
        {
            // You need to determine the correct prepayment/advances account
            // This might come from CompanyAccountingSetup based on vendor/branch

            var docInfo = DocumentInfoView.GetByDocumentId(
                (int)prepayment.PrepaymentVoucher.DocumentId,
                session: session);

            var accSetup = CompanyAccountingSetup.GetByBranchId(docInfo.HostBranchId);

            return (int)accSetup.AdvancesToSupplierId; // Or appropriate account
        }

        private static int GetAccountsPayableAccountId(LiquidationRecord liquidation, Session session)
        {
            // Get AP account from accounting setup
            var accSetup = CompanyAccountingSetup.GetByBranchId(
                liquidation.RRDocInfo.HostBranchId);

            return accSetup.AccountsPayableId; // You need this in your CompanyAccountingSetup
        }

        private static void UpdateRRDetailsWithVoucherInfo(
            List<LiquidationRecord> liquidations,
            Session session)
        {
            var rrDetailGroups = liquidations.GroupBy(x => x.StockReceiptDetailId);

            foreach (var group in rrDetailGroups)
            {
                var rrDetail = StockReceiptDetail.GetByStockReceiptDetailId(
                    group.Key,
                    session: session);

                if (rrDetail != null)
                {
                    var prepaymentIds = new List<string>();
                    var liquidationIds = new List<string>();
                    var apIds = new List<string>();

                    foreach (var liq in group)
                    {
                        if (liq.MotherVoucherId.HasValue)
                        {
                            // Prepayment liquidation
                            prepaymentIds.Add(liq.MotherVoucherId.Value.ToString());
                            liquidationIds.Add(liq.PPHeader?.VoucherId.ToString());
                        }
                        else
                        {
                            // AP liquidation
                            apIds.Add(liq.PPHeader?.VoucherId.ToString());
                        }
                    }

                    rrDetail.PrepaymentDocumentIds = string.Join(",", prepaymentIds.Distinct());
                    rrDetail.LiquidationDocumentIds = string.Join(",", liquidationIds.Distinct());
                    rrDetail.APDocumentIds = string.Join(",", apIds.Distinct());

                    rrDetail.Save();
                }
            }
        }

        /// <summary>
        /// Create reversal vouchers for cancelled/modified items
        /// </summary>
        public static void CreateReversalVouchers(
            List<LiquidationRecord> reversalRecords,
            Session session = null)
        {
            if (reversalRecords == null || !reversalRecords.Any())
                return;

            bool disposeSession = false;

            try
            {
                if (session == null)
                {
                    session = new Session();
                    disposeSession = true;
                }

                // Group by mother voucher for reversal JVs
                var reversalGroups = reversalRecords
                    .Where(x => x.MotherVoucherId.HasValue)
                    .GroupBy(x => x.MotherVoucherId);

                foreach (var group in reversalGroups)
                {
                    CreateReversalJournalVoucher(group.ToList(), session);
                }
            }
            finally
            {
                if (disposeSession && session != null)
                {
                    session.Dispose();
                }
            }
        }

        private static void CreateReversalJournalVoucher(
            List<LiquidationRecord> reversals,
            Session session)
        {
            if (!reversals.Any()) return;

            var first = reversals.First();
            var prepayment = first.LinkedPrepayment;

            // Create reversal JV Header
            var reversalHeader = new VoucherHeader(session)
            {
                //VoucherTypeId = 2, // Journal Voucher
                DocumentId = (int)first.RRDocInfo?.DocumentId,
                BranchId = first.RRDocInfo?.HostBranchId,
                TransactionDate = DateTime.Now,
                //Explanation = $"Reversal of liquidation for cancelled items - {first.RRDocInfo?.DocNo}",
                TotalAmount = Math.Abs(reversals.Sum(x => x.NetAmount + x.VatAmount)),
                IsCancelled = false,
                //CreatedBy = CurrentUser.UserId,
                //CreatedAt = DateTime.Now
            };
            reversalHeader.Save();

            decimal totalAmount = 0;

            foreach (var reversal in reversals)
            {
                decimal amount = Math.Abs(reversal.NetAmount + reversal.VatAmount);
                totalAmount += amount;

                // Credit to Purchases/Inventory (reversal)
                var creditDetail = new VoucherDetail(session)
                {
                    VoucherId = reversalHeader.VoucherId,
                    AccountId = reversal.NetAmountAccountId,
                    Debit = 0,
                    Credit = Math.Abs(reversal.NetAmount),
                    //Explanation = $"Reversal of {reversal.RRDocInfo?.DocNo} - Cancelled item",
                    //ReferenceId = reversal.StockReceiptDetailId,
                    //ReferenceType = "StockReceiptDetail"
                };
                creditDetail.Save();

                // Credit to VAT Input if applicable
                if (Math.Abs(reversal.VatAmount) > 0)
                {
                    var vatCredit = new VoucherDetail(session)
                    {
                        VoucherId = reversalHeader.VoucherId,
                        AccountId = reversal.VatAmountAccountId,
                        Debit = 0,
                        Credit = Math.Abs(reversal.VatAmount),
                        //Explanation = $"VAT reversal for cancelled item",
                        //ReferenceId = reversal.StockReceiptDetailId,
                        //ReferenceType = "StockReceiptDetail"
                    };
                    vatCredit.Save();
                }
            }

            // Debit to Prepayment (restore the amount)
            var debitDetail = new VoucherDetail(session)
            {
                VoucherId = reversalHeader.VoucherId,
                AccountId = GetPrepaymentAccountId(prepayment, session),
                Debit = totalAmount,
                Credit = 0,
                //Explanation = $"Restore prepayment amount for cancelled items",
                //ReferenceId = prepayment.PrepaymentVoucher.VoucherId,
                //ReferenceType = "Prepayment"
            };
            debitDetail.Save();

            // Update prepayment state
            prepayment.AlreadyApplied -= totalAmount;
        }
    }

    // Helper class for current user - implement based on your authentication system
    public static class CurrentUser
    {
        public static int UserId
        {
            get
            {
                // Implement based on your authentication
                return Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId; // Placeholder
            }
        }
    }

    public class LiquidationVoucher
    {

        public LiquidationVoucher(cVoucher voucher, List<Liquidation.LiquidationRecord> liquidationRecord)
        {
            this.VoucherInfo = voucher;
            this.LiquidationInfo = liquidationRecord;
        }

        public cVoucher VoucherInfo
        { get; set; }
        public List<Liquidation.LiquidationRecord> LiquidationInfo
        { get; set; }
    }

    public class VoucherLiquidationRecord : ICostInfo
    {
        public List<LiquidationRecord> LiquidationRecords = new List<LiquidationRecord>();
        public string ItemDescription { get; set; }
        public decimal UnitCost { get; set; }

        public decimal TotalCost { get; set; }

        public decimal TotalCostTaxExcluded { get; set; }

        public decimal TotalCostTaxIncluded { get; set; }

        public decimal UnitCostTax { get; set; }

        public decimal UnitCostTaxExcluded { get; set; }

        public decimal UnitCostTaxIncluded { get; set; }
        public decimal VAT_InputAmount { get; set; }
        public decimal Discount { get; set; }
        public decimal FreightIn { get; set; }
        public string StockReceiptDetailIds { get; set; }
    }



    public class VoucherLineKey
    {
        //public VoucherLineKey(object accountId, bool v)
        //{
        //    AccountId1 = accountId;
        //    V = v;
        //}

        public VoucherLineKey(int accountId, bool isDebit)
        {
            AccountId = accountId;
            IsDebit = isDebit;
        }

        public int AccountId
        {
            get; set;
        }
        public bool IsDebit
        { get; set; }

    }
    public class VoucherLine
    {

        public VoucherLine(VoucherLineKey key, decimal amount = 0)
        {
            Key = key;
            Amount = amount;
        }

        public VoucherLineKey Key
        { get; set; }

        public decimal Amount
        {
            get; set;
        }

    }


    public static class LiquidationVoucherContextFactory
    {
        public static VoucherContext Create(Liquidation.LiquidationRecord r)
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

            if (r.PPHeader != null)
                context.HostBranchId = (int)r.PPHeader.HostBranchId;

            if (r.MotherVoucherId != null)
            {
                context.Attach(new EntityRef(entity: "MotherVoucher", id: (int)r.MotherVoucherId));

                context.IsForLiquidation = true;
                context.DocCode = Enterprise.Controls.DocumentTypeCodes.GeneralJournalDocumentCode;
            }
            else
            {
                context.IsForLiquidation = true;
                context.DocCode = Enterprise.Controls.DocumentTypeCodes.AccountsPayableDocumentCode;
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
            context.TryAttach(r);

            context.TryAttach(new EntityRef(entity: "StockReceiptDetail", id: r.StockReceiptDetailId));

            return context;
        }

        public static VoucherContext Create(Liquidation.VoucherLiquidationRecord r)
        {
            if (r == null)
                throw new ArgumentNullException(nameof(r));

            var particulars = BuildParticulars(r.LiquidationRecords);
            var docReference = BuildDocReference(((LiquidationRecord)r.LiquidationRecords[0]));

            Enterprise.Types.IEntityReadOnly sourceEntity = ((LiquidationRecord)r.LiquidationRecords[0]).RRDoc as Enterprise.Types.IEntityReadOnly;
   
            string voucherDocumentIds = null;

            var context = new VoucherContext(
                transactionDate: ((LiquidationRecord)r.LiquidationRecords[0]).RRDoc.TransactionDate,
                subsidiarySource: sourceEntity,
                particulars: particulars, //particulars,
                docReference: docReference
            );

            context.Particulars = particulars;
            context.DocReference = docReference;

            if (((LiquidationRecord)r.LiquidationRecords[0]).MotherVoucherId != null)
            {
                //context.Attach(new EntityRef(entity: "MotherVoucher", id: (int)((LiquidationRecord)r.LiquidationRecords[0]).MotherVoucherId));

                context.IsForLiquidation = true;

                context.DocCode = Enterprise.Controls.DocumentTypeCodes.GeneralJournalDocumentCode;

                voucherDocumentIds = null;

                foreach (LiquidationRecord liq in r.LiquidationRecords)
                {
                    if (!string.IsNullOrEmpty(liq.RRLineInfo.LiquidationDocumentIds))
                    {
                        int[] nums = liq.RRLineInfo.LiquidationDocumentIds.GetIDsOnly().ToArray();
                        foreach (int n in nums)
                        {
                            var vh = VoucherHeader.GetByDocumentId(n);
                            if (vh != null)
                            {
                                if (!vh.IsCancelled)
                                    voucherDocumentIds = voucherDocumentIds.UpdateNumberOccurence(n);
                                vh = null;
                            }
                        }
                    }
                }
                if (!string.IsNullOrEmpty(voucherDocumentIds))
                {
                    int[] vIds = Array.ConvertAll(voucherDocumentIds.Split(','), int.Parse);
                    if (vIds.Length > 0)
                    {
                        if (vIds.Length == 1)
                            context.VoucherDocumentId = vIds[0];
                        else
                            context.VoucherDocumentIds = voucherDocumentIds;
                    }
                }

            }
            else
            {
                context.IsForLiquidation = true;
                context.DocCode = Enterprise.Controls.DocumentTypeCodes.AccountsPayableDocumentCode;

                foreach (LiquidationRecord liq in r.LiquidationRecords)
                {
                    if (!string.IsNullOrEmpty(liq.RRLineInfo.APDocumentIds))
                    {
                        int[] nums = liq.RRLineInfo.APDocumentIds.GetIDsOnly();
                        foreach (int n in nums)
                        {
                            var vh = VoucherHeader.GetByDocumentId(n);
                            if (vh != null)
                            {
                                if (!vh.IsCancelled)
                                    voucherDocumentIds = voucherDocumentIds.UpdateNumberOccurence(n);
                                vh = null;
                            }
                        }

                    }

                    StockReceiptDetail stockReceiptDetail = StockReceiptDetail.GetByStockReceiptDetailId(liq.StockReceiptDetailId);
                    if (stockReceiptDetail != null)
                    {
                        PurchaseOrderDetailForStock poItem = null;
                        if (stockReceiptDetail != null)
                            if (stockReceiptDetail.PurchaseOrderStockId != null)
                            {
                                poItem = PurchaseOrderDetailForStock.GetByPurchaseOrderStockId((int)stockReceiptDetail.PurchaseOrderStockId);
                                if (poItem != null)
                                {
                                    context.HostBranchId = poItem.PurchaseRequestBranchId != null
                                     ? (int)poItem.PurchaseRequestBranchId
                                     : (int)Globals.DefaultBranch.BranchId;
                                }
                                else
                                {            
                                    if (stockReceiptDetail.PurchaseRequestBranchId != null)
                                        context.HostBranchId = (int)stockReceiptDetail.PurchaseRequestBranchId;
                                    else
                                        context.HostBranchId = Globals.DefaultBranch.BranchId;
                                }
                            }
                            else
                                context.HostBranchId = Globals.DefaultBranch.BranchId;
                    }
                    else
                        context.HostBranchId = Globals.DefaultBranch.BranchId;

                }

                if (voucherDocumentIds != null)
                    if (!string.IsNullOrEmpty(voucherDocumentIds))
                    {
                        int[] vIds = Array.ConvertAll(voucherDocumentIds.Split(','), int.Parse);
                        if (vIds.Length > 0)
                        {
                            if (vIds.Length == 1)
                                context.VoucherDocumentId = vIds[0];
                            else
                                context.VoucherDocumentIds = voucherDocumentIds;
                        }
                    }
            }


            //Get Host Branch Id
            if (r.LiquidationRecords.Count > 0)
            {
                if (((LiquidationRecord)r.LiquidationRecords[0]).PPHeader != null || ((LiquidationRecord)r.LiquidationRecords[0]).PODocInfo != null)
                {
                    if (((LiquidationRecord)r.LiquidationRecords[0]).PPHeader != null)
                    {
                        context.HostBranchId = (int)((LiquidationRecord)r.LiquidationRecords[0]).PPHeader.HostBranchId;
                    }
                    else
                    {
                        StockReceiptDetail stockReceiptDetail = StockReceiptDetail.GetByStockReceiptDetailId(((LiquidationRecord)r.LiquidationRecords[0]).StockReceiptDetailId);
                        if (stockReceiptDetail != null)
                        {
                            PurchaseOrderDetailForStock poItem = null;
                            if (stockReceiptDetail != null && stockReceiptDetail.PurchaseOrderStockId != null)
                            {
                                poItem = PurchaseOrderDetailForStock.GetByPurchaseOrderStockId((int)stockReceiptDetail.PurchaseOrderStockId);
                                if (poItem != null)
                                {
                                    context.HostBranchId = poItem.PurchaseRequestBranchId != null
                                     ? (int)poItem.PurchaseRequestBranchId
                                     : (int)Globals.DefaultBranch.BranchId;
                                }
                                else
                                    context.HostBranchId = Globals.DefaultBranch.BranchId;
                            }
                            else
                                context.HostBranchId = Globals.DefaultBranch.BranchId;

                        }
                    }

                }
                else
                {
                    StockReceiptDetail stockReceiptDetail = StockReceiptDetail.GetByStockReceiptDetailId(((LiquidationRecord)r.LiquidationRecords[0]).StockReceiptDetailId);
                    if (stockReceiptDetail != null)
                    {
                        PurchaseOrderDetailForStock poItem = null;
                        if (stockReceiptDetail != null && stockReceiptDetail.PurchaseOrderStockId != null)
                        {
                            poItem = PurchaseOrderDetailForStock.GetByPurchaseOrderStockId((int)stockReceiptDetail.PurchaseOrderStockId);
                            if (poItem != null)
                            {
                                context.HostBranchId = poItem.PurchaseRequestBranchId != null
                                 ? (int)poItem.PurchaseRequestBranchId
                                 : (int)Globals.DefaultBranch.BranchId;
                            }
                            else
                                context.HostBranchId = Globals.DefaultBranch.BranchId;
                        }
                        else
                            context.HostBranchId = Globals.DefaultBranch.BranchId;
                    }
                    else
                        context.HostBranchId = Globals.DefaultBranch.BranchId;
                }
            }
            else
            {
                context.HostBranchId = Globals.DefaultBranch.BranchId;
            }

            // --- AMOUNT KEYS ---
            decimal netAmount = r.LiquidationRecords.Sum(x => x.NetAmount);
            decimal vatAmount = r.LiquidationRecords.Sum(x => x.VatAmount);
            context.Add("NET", netAmount);
            context.Add("VAT", vatAmount);
            context.Add("SOURCE", netAmount + vatAmount);

            //if (((LiquidationRecord)r.LiquidationRecords[0]).PPCheck != null)
            //    context.Attach(((LiquidationRecord)r.LiquidationRecords[0]).PPCheck);
            foreach (var lr in r.LiquidationRecords)
            {
               
                if (lr.MotherVoucherId != null)
                {
                    context.TryAttach(new EntityRef(entity: "MotherVoucher", id: (int)lr.MotherVoucherId));
                }
                if (lr.PurchaseOrderStockId > 0)
                {
                    context.TryAttach(new EntityRef(entity: "PurchaseOrderForStock", id: lr.PurchaseOrderStockId));
                }
                if (lr.PPCheck != null)
                {
                    context.TryAttach(lr.PPCheck);
                    context.TryAttach(new EntityRef(entity: "CheckRegister", id: lr.PPCheck.CheckRegisterId));
                }
                //context.Attach(lr.RRDetail);
                if (lr.PODocInfo != null)
                {
                    context.TryAttach(lr.PODocInfo);
                    context.TryAttach(new EntityRef(entity: "PurchaseOrder", id: lr.PurchaseOrderId));
                }

                context.TryAttach(lr.RRLineInfo);
                //context.Attach(new EntityRef(entity: "StockReceiptDetail", id: lr.StockReceiptDetailId));
                int[] IDs = Array.ConvertAll(lr.RRLineInfo.StockReceiptDetailIds.Split(','), int.Parse);
                foreach (int id in IDs)
                {
                    context.TryAttach(new EntityRef(entity: "StockReceiptDetail", id: id));
                }
            }

            //if (r.LiquidationRecords.Count > 0)
            //{
            //    //context.Attach(new EntityRef(entity: "StockReceipt", id: r.LiquidationRecords[0].StockReceiptDocumentId ?? 0));

            //}
            context.TryAttach(r.LiquidationRecords);

            return context;
        }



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
            string ppRemarks = string.Empty;
            if (r.PODocInfo != null && r.PPDocInfo != null)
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
