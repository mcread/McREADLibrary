using DevExpress.Office.Utils;
using DevExpress.Xpo;
using DevExpress.XtraRichEdit.Fields;
using Enterprise.Types;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.Generated.XPO.HelperClasses;
using Enterprise.Types.GeneratedTypes.XPO;
using McREAD.GlobalClasses;
using McREAD.Interfaces;
using McREAD.Utilities;
using Microsoft.Office.Interop.Excel;
using Microsoft.Office.Interop.Word;
using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using static Enterprise.Controls.Globals;

namespace Enterprise.Controls
{
    public class LiquidationVoucher
    {
       
        public LiquidationVoucher(cVoucher voucher, IEnumerable<List<Liquidation.LiquidationRecord>> liquidationRecord)
        {
            this.VoucherInfo = voucher;
            this.LiquidationInfo = liquidationRecord;
        }     

        public cVoucher VoucherInfo
        { get; set; }
        public IEnumerable<List<Liquidation.LiquidationRecord>> LiquidationInfo
        { get; set; }
    }


    public class SupplierAdvanceState
    {     
        //public PurchaseOrder PurchaseOrder;
        public decimal TotalAdvance;
        public decimal AlreadyLiquidated;
        public List<PurchaseOrderAdvanceState> POWithAdvancesList = new List<PurchaseOrderAdvanceState>();
        public decimal Available => TotalAdvance - AlreadyLiquidated;
    }

    public class PurchaseOrderAdvanceState
    {
        public StockReceivingCostingInfo StockReceiptCostingInfo;
        public decimal TotalAdvance;
        public decimal AlreadyLiquidated;
        public List<PrepaymentState> Prepayments = new List<PrepaymentState>();
        public decimal TotalAvailable => TotalAdvance - AlreadyLiquidated;
    }

    public class PrepaymentState
    {
        public VoucherHeader PrepaymentVoucher;
        public CheckRegister PrepaymentCheck;
        public bool IsToBeCancelled; // Flag to indicate if the linked prepayment is marked for cancellation in the modification scenario
        public bool IsToBeValidated; // Flag to indicate if the linked prepayment is marked for validation in the modification scenario
        public decimal TotalPrepayment;
        public decimal AlreadyApplied;
        public List<LiquidationState> Liquidations = new List<LiquidationState>();
        public decimal Available => TotalPrepayment - AlreadyApplied;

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
        public VoucherHeader LiquidationVoucher;
        public int StockReceiptDetailId;
        public decimal Amount;
  
        public static void AddOrUpdateLiquidations(ref List<LiquidationState> linkedLiquidations,
    VoucherHeader liquidationVoucher,  
    decimal total_Liquidated)
        {
            var existing = linkedLiquidations
                .FirstOrDefault(x =>
                    x.LiquidationVoucher.VoucherId == liquidationVoucher.VoucherId);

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
                linkedLiquidations.Add(new LiquidationState
                {
                    LiquidationVoucher = liquidationVoucher,
                    Amount = total_Liquidated
                });
            }
        }

    }

    public class LiquidationParameters
    {
        public AccountsPayableConfig APConfig;
        public int APDebitAccountId;
        public int APCreditAccountId;
        public int? DiscountAccountId;
        public int? VATInputAccountId;
        public decimal TotalAmount;
        public decimal Discount;
        public decimal VATInputAmount;
        public bool IsFreightOnly;
        public double FreightInAmount;
        public string AP_Remarks;        
    }

    public class LiquidationRecord
    {
        public int PurchaseOrderId { get; set; }
        public int PurchaseOrderStockId { get; set; }
        public int StockReceiptId { get; set; }
        public int StockReceiptDetailId { get; set; }
        public int? MotherVoucherId { get; set; } // NULL = A/P

        public decimal NetAmount { get; set; }
        public decimal VatAmount { get; set; }

        public DateTime CreatedAt { get; set; }
        public PrepaymentState LinkedPrepayment { get; set; }

        public StockReceivingCostingInfo RRLineInfo { get; set; }
        public int NetAmountAccountId { get; set; }
        public int VatAmountAccountId { get;  set; }
        public int DiscountAmountAccountId { get; set; }
        public int DiscountAmount { get;  set; }
        public int? PODocumentId { get;  set; }
        public int? StockReceiptDocumentId { get; set; }
        public DocumentInfoView RRDocInfo { get;  set; }
        public DocumentInfoView PODocInfo { get;  set; }
        public DocumentInfoView PPDocInfo { get;  set; }
        public CheckRegister PPCheck { get; set; }
        public StockReceipt RRDoc { get; set; }
        public StockReceiptDetail RRDetail { get; set; }
        public VoucherHeader PPHeader { get; set; }
        public string Explanation { get; set; }

        public static void AddOrUpdateLiquidation(
        List<LiquidationRecord> liquidations, PrepaymentState linkedPrepayment, StockReceivingCostingInfo RRLineInfo,
        int rrDetailId,
        int? motherVoucherId,
        decimal addNet,
        decimal addVat, CompanyAccountingSetup accSetup, Session session = null)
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
                    NetAmount = addNet,
                    VatAmount = addVat,
                    CreatedAt = DateTime.Now,
                    LinkedPrepayment = linkedPrepayment,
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
                    Explanation = explanation
                };
                

                
                liquidations.Add(liquidationRecord);
            }
        }




    }


    //public class VoucherLiquidationRecord : ICostInfo
    //{
    //    public List<Liquidation.LiquidationRecord> LiquidationRecords = new List<Liquidation.LiquidationRecord>();
    //    public string  ItemDescription { get; set; }  
    //    public decimal UnitCost { get; set; }

    //    public decimal TotalCost { get; set; }

    //    public decimal TotalCostTaxExcluded { get; set; }

    //    public decimal TotalCostTaxIncluded { get; set; }

    //    public decimal UnitCostTax { get; set; }

    //    public decimal UnitCostTaxExcluded { get; set; }

    //    public decimal UnitCostTaxIncluded { get; set; }
    //    public decimal VAT_InputAmount { get; set; }
    //    public decimal Discount { get; set; }
    //    public decimal FreightIn { get; set; }
    //    public string StockReceiptDetailIds { get; set; }
    //}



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


    public static class InventoryUtility
    {
        /*
        public List<SupplierAdvanceState> GetSupplierAdvances(List<Enterprise.Controls.Globals.StockReceivingCostingInfoByPO> po_rrItems)
        {
            decimal totalAdvance = 0;

            List<PurchaseOrderAdvanceState> result = new List<PurchaseOrderAdvanceState>();

            //iterate for each PO and get PO Numbers and update PO status
            foreach (Enterprise.Controls.Globals.StockReceivingCostingInfoByPO poEntry in po_rrItems)
            {
                PurchaseOrder po = PurchaseOrder.GetByPurchaseOrderId(poEntry.PurchaseOrderId);
                DocumentInfoView poItemLog = DocumentInfoView.GetByDocumentId((int)po.DocumentId);
             
                //iterate for each PO stock item
                foreach (Enterprise.Controls.Globals.StockReceivingCostingInfo poItem in poEntry.StockPOItems)
                {

                    DocumentInfoView ppDocInfo = null;

                    // if PO item has no prepayment Voucher and entire PO has prepayment voucher, assign prepayment
                    if (poItem.VoucherId == 0 && po.CheckVoucherDocumentId != null)
                    {
                        poItem.VoucherId = VoucherHeader.GetByDocumentId((int)po.CheckVoucherDocumentId).VoucherId;
                    }
                  

                    //VoucherDetail accountToBeLiquidated = null;

                    if (poItem.TotalCostTaxIncluded + poItem.VAT_InputAmount > 0)
                    {
                        decimal toBeLiquidatedAmount = poItem.TotalCostTaxIncluded;
                        decimal toBeLiquidatedVATAmount = poItem.VAT_InputAmount;

                        // Calculate tax and net allocation (proportional)
                        decimal taxPortion = Math.Round(poItem.TotalCostTaxIncluded * (poItem.VAT_InputAmount / poItem.TotalCostTaxIncluded), 2);
                        decimal netPortion = Math.Round(poItem.TotalCostTaxIncluded - taxPortion, 2);

                        toBeLiquidatedAmount = netPortion;
                        toBeLiquidatedVATAmount = taxPortion;


                        //if PO item has Prepayment VoucherId
                        if (poItem.VoucherId > 0)
                        {
                            prePaymentVoucher = VoucherHeader.GetByVoucherId(poItem.VoucherId);

                            ppDocInfo = DocumentInfoView.GetByDocumentId((int)prePaymentVoucher.DocumentId, session: session);

                            ProcessPrepayment(po: po, stockReceipt: stockReceipt, poItem: poItem, prePaymentVoucher: prePaymentVoucher, amountToBeLiquidated: ref toBeLiquidatedAmount, amountToBeLiquidatedVATAmount: ref toBeLiquidatedVATAmount);
                        }

                        if (!string.IsNullOrEmpty(poItem.PrepaymentDocumentIds))
                        {
                            string[] prepaymentDocumentIds = poItem.PrepaymentDocumentIds.Split(',');

                            for (int i = 0; i < prepaymentDocumentIds.Length; i++)
                            {
                                if (toBeLiquidatedAmount <= 0)
                                    break;

                                int prePaymentDocumentId = Convert.ToInt32(prepaymentDocumentIds[i].Substring(prepaymentDocumentIds[i].IndexOf(':') + 1));

                                if (prePaymentDocumentId > 0)
                                {
                                    prePaymentVoucher = VoucherHeader.GetByDocumentId(prePaymentDocumentId);
                                    if (!prePaymentVoucher.IsCancelled)
                                        ProcessPrepayment(po: po, stockReceipt: stockReceipt, poItem: poItem, prePaymentVoucher: prePaymentVoucher, amountToBeLiquidated: ref toBeLiquidatedAmount, amountToBeLiquidatedVATAmount: ref toBeLiquidatedVATAmount);

                                }
                            }
                        }



                    }


                    var advances = BuildAdvancePool(poItem);
                    result.AddRange(advances);


                }


            }

            return result
                .GroupBy(x => x.StockReceiptCostingInfo.PurchaseOrderStockIdAndPrepaymentVoucherId)
                .Select(g => new SupplierAdvanceState
                {
                    TotalAdvance = g.Sum(x => x.TotalAdvance),
                    AlreadyLiquidated = g.Sum(x => x.AlreadyLiquidated),
                    POWithAdvancesList = g.ToList()
                })
                .Where(x => x.Available > 0)
                .ToList();
        }


       public List<PurchaseOrderAdvanceState> BuildAdvancePool(StockReceivingCostingInfo poItem)
        {
            var advances = new List<PurchaseOrderAdvanceState>();

            foreach (var docId in poItem.PrepaymentDocumentIds.Split(','))
            {
                var ppDoc = DocumentInfoView.GetByDocumentId(int.Parse(docId));
                var ppVoucher = VoucherHeader.GetByDocumentId(ppDoc.DocumentId);

                if (ppVoucher == null || ppVoucher.IsCancelled)
                    continue;

                List<PrepaymentState> prepayments;
                List<LiquidationState> liquidations = new List<LiquidationState>();

                decimal totalAdvance = GetAdvanceRecognizedAmount(poItem: poItem, out prepayments);
                decimal alreadyLiquidated = GetTotalLiquidatedAmount(ppVoucher, out liquidations);

                advances.Add(new PurchaseOrderAdvanceState
                {
                    StockReceiptCostingInfo = poItem,
                    Prepayments = prepayments,
                    TotalAdvance = totalAdvance,
                    AlreadyLiquidated = alreadyLiquidated
                });
            }

            return advances
                .Where(x => x.TotalAvailable > 0)                
                .ToList();
        }

        */

        public static decimal GetAdvanceRecognizedAmount(StockReceivingCostingInfo poItem, ref List<PrepaymentState> prepayments)
        {        
            decimal totalAdvance = 0;

            foreach (var docId in poItem.PrepaymentDocumentIds.Split(','))
            {
                if (string.IsNullOrEmpty(docId))
                    continue;
                var ppDoc = DocumentInfoView.GetByDocumentId(int.Parse(docId));
                var ppVoucher = VoucherHeader.GetByDocumentId(ppDoc.DocumentId);

                if (ppVoucher == null || ppVoucher.IsCancelled)
                    continue;

                totalAdvance += ppVoucher.TotalAmount;

                List<LiquidationState> liquidations;

                decimal total_Liquidated = GetTotalLiquidatedAmount(ppVoucher, stockReceiptDetailId: poItem.StockReceiptDetailId, out liquidations);

                PrepaymentState.AddOrUpdatePrepayments(linkedPrepayments: ref prepayments, ppVoucher: ppVoucher, liquidations: liquidations, total_Liquidated: total_Liquidated);

            }

            return totalAdvance;
        }

        public  static decimal GetTotalLiquidatedAmount(VoucherHeader ppHeader, int stockReceiptDetailId, out List<LiquidationState> liquidations, Session session = null)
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

                            liquidations.Add(new LiquidationState
                            {
                                LiquidationVoucher = jvHeader,
                                Amount = jvHeader.TotalAmount,
                                StockReceiptDetailId = stockReceiptDetailId
                            });
                            totalLiquidation += jvHeader.TotalAmount;
                        }




                    }
                }
        
            }

            return totalLiquidation;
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

        /*
        public static List<LiquidationRecord> LiquidateRRLine(
       Enterprise.Controls.Globals.StockReceivingCostingInfo rrLine, ref
       List<PrepaymentState> prepaymentsInPriorityOrder, List<LiquidationRecord> results, Session session = null, bool isWithPO = true)
        {
            if (session == null)
            {
                session = new Session();
            }

            //var results = new List<LiquidationRecord>();

            decimal totalApplied = prepaymentsInPriorityOrder.Where(z => z.PrepaymentVoucher== rrLine.Sum(x => x.Liquidations.Sum(y => y.Amount));
            
            decimal remainingNet = rrLine.TotalCostTaxIncluded - totalApplied;

            foreach (var prepay in prepaymentsInPriorityOrder)
            {
                if (remainingNet <= 0)
                    break;

                if (prepay.Available <= 0)
                    continue;

                decimal appliedNet = Math.Min(remainingNet, prepay.Available);

                decimal amountVAT = 0;

                if (rrLine.VAT_InputAmount > 0)
                {
                    amountVAT = CalculateVatPortion(
                        rrLine.TotalCostTaxExcluded,
                        rrLine.VAT_InputAmount,
                        appliedNet);
                }
                var amountTaxExcluded = appliedNet - amountVAT;

                LiquidationRecord.AddOrUpdateLiquidation(liquidations: results, linkedPrepayment: prepay, rrDetailId: rrLine.StockReceiptDetailId, motherVoucherId: prepay.PrepaymentVoucher.VoucherId,
                    addNet: amountTaxExcluded, addVat: amountVAT, RRLineInfo: rrLine, accSetup: Enterprise.Controls.Globals.CompanyAccountSetup, session: session);

                // prepay.AlreadyApplied += appliedNet;
                remainingNet -= (amountTaxExcluded + amountVAT);
            }

            // Spill to Accounts Payable
            if (remainingNet > 0)
            {
                decimal vatSpill= 0;

                if (rrLine.VAT_InputAmount > 0)
                {
                    vatSpill = CalculateVatPortion(
                        rrLine.TotalCostTaxExcluded,
                        rrLine.VAT_InputAmount,
                        remainingNet);
                }

                var amountTaxExcluded = remainingNet - vatSpill;

                VoucherHeader ppHeader = null;

                CheckRegister prePaymentChk = null;

                StockReceiptDetail stockReceiptDetail = StockReceiptDetail.GetByStockReceiptDetailId(rrLine.StockReceiptDetailId, session: session);

                StockReceipt stockReceipt = StockReceipt.GetByStockReceiptId((int)stockReceiptDetail.StockReceiptId, session: session);
                DocumentInfoView poDocInfo = null;
                PurchaseOrder po = null;
                DocumentInfoView ppDocInfo = null;

                if (isWithPO)
                {
                    po = PurchaseOrder.GetByPurchaseOrderId((int)rrLine.PurchaseOrderId, session: session);

                    poDocInfo = DocumentInfoView.GetByDocumentId((int)po.DocumentId, session: session);
                }
               
                DocumentInfoView rrDocInfo = DocumentInfoView.GetByDocumentId(stockReceipt.DocumentId, session: session);

             
                //CompanyAccountingSetup accSetup = CompanyAccountingSetup.GetByBranchId(ppDocInfo.HostBranchId);
                LiquidationRecord liquidationRecord = new LiquidationRecord()
                {
                    StockReceiptDetailId = rrLine.StockReceiptDetailId,
                    MotherVoucherId = null, // A/P
                    NetAmount = amountTaxExcluded,
                    VatAmount = vatSpill,
                    CreatedAt = DateTime.Now,
                    StockReceiptId = rrLine.StockReceiptId,
                    LinkedPrepayment = null,
                    RRLineInfo = rrLine,
                    NetAmountAccountId = (int)Enterprise.Controls.Globals.CompanyAccountSetup.PurchasesTradeId,
                    VatAmountAccountId = (int)Enterprise.Controls.Globals.CompanyAccountSetup.VAT_InputId,
                    DiscountAmountAccountId = (int)Enterprise.Controls.Globals.CompanyAccountSetup.PurchaseDiscountsId,
                    PurchaseOrderId = rrLine.PurchaseOrderId,
                    PurchaseOrderStockId = rrLine.PurchaseOrderStockId,
                    RRDocInfo = rrDocInfo,
                 
                };

                liquidationRecord.PODocInfo = poDocInfo;
                liquidationRecord.PPDocInfo = ppDocInfo;
                liquidationRecord.PPHeader = ppHeader;

                liquidationRecord.PPCheck = prePaymentChk;
                liquidationRecord.RRDoc = stockReceipt;
                liquidationRecord.RRDetail = stockReceiptDetail;

                results.Add(liquidationRecord
                );
            }

            return results;
        }
        */

        public static List<LiquidationRecord> LiquidateRRLine0(
    StockReceivingCostingInfo rrLine,
    ref List<PrepaymentState> prepaymentsInPriorityOrder,
    List<LiquidationRecord> liquidationRecords,
    Session session = null,
    bool isWithPO = true,
    decimal alreadyLiquidatedAmount = 0)  // Add this parameter for existing liquidations
        {
            if (session == null)
            {
                session = new Session();
            }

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
            if (totalNetToLiquidate == 0)
                return liquidationRecords;

            // Now apply prepayments in priority order
            decimal remainingNet = totalNetToLiquidate;

            foreach (var prepay in prepaymentsInPriorityOrder)
            {

                if (prepay.Liquidations.Count == 0)
                {
                    //assigned empty value to checknumber
                    if (prepay.PrepaymentCheck != null)
                        if (prepay.PrepaymentCheck.CheckNumber == null)
                            prepay.PrepaymentCheck.CheckNumber = string.Empty;

                    ////if prepayment voucher checked or already paid and check number is assigned
                    //if (prepay.PrepaymentVoucher.IsChecked || prepay.PrepaymentVoucher.IsPaid || prepay.PrepaymentVoucher.IsValidated )
                    //{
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
                    //}

                    //if (prepay.IsToBeCancelled)
                    //    continue;

                    if (remainingNet <= 0 && prepay.Liquidations.Count == 0)
                        break;

                    if (prepay.Available <= 0 || prepay.IsToBeCancelled)
                        continue;

                    decimal appliedNet = 0;

                    //if (prepay.Liquidations.Count > 0)
                    //{
                    //    // If there are existing liquidations, we need to consider them in the available amount
                    //    decimal totalLiquidatedForThisPrepayment = prepay.Liquidations.Sum(l => l.Amount);
                    //    decimal effectiveAvailable = prepay.PrepaymentVoucher.TotalAmount - totalLiquidatedForThisPrepayment;
                    //    appliedNet = Math.Min(remainingNet, effectiveAvailable);
                    //}
                    //else
                    //{
                    //    appliedNet = Math.Min(remainingNet, prepay.Available);
                    //}
                    appliedNet = Math.Min(remainingNet, prepay.Available);

                    decimal amountVAT = 0;

                    if (rrLine.VAT_InputAmount > 0 && rrLine.TotalCostTaxIncluded > 0)
                    {
                        amountVAT = CalculateVatPortion(
                            rrLine.TotalCostTaxExcluded,
                            rrLine.VAT_InputAmount,
                            appliedNet);
                    }
                    var amountTaxExcluded = appliedNet - amountVAT;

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
                            linkedPrepayment: prepay,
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

                else
                {
                    foreach (var liquidation in prepay.Liquidations)
                    {

                        if (remainingNet <= 0 && prepay.Liquidations.Count == 0)
                            break;

                        if (prepay.Available <= 0 && prepay.Liquidations.Count == 0)
                            continue;

                        decimal appliedNet = 0;

                        //if (prepay.Liquidations.Count > 0)
                        //{
                        //    // If there are existing liquidations, we need to consider them in the available amount
                        //    decimal totalLiquidatedForThisPrepayment = prepay.Liquidations.Sum(l => l.Amount);
                        //    decimal effectiveAvailable = prepay.PrepaymentVoucher.TotalAmount - totalLiquidatedForThisPrepayment;
                        //    appliedNet = Math.Min(remainingNet, effectiveAvailable);
                        //}
                        //else
                        //{
                         appliedNet = rrLine.TotalCostTaxIncluded;// Math.Min(remainingNet, prepay.Available);
                        //}
                        //appliedNet = Math.Min(remainingNet, prepay.Available);

                        decimal amountVAT = 0;

                        if (rrLine.VAT_InputAmount > 0 && rrLine.TotalCostTaxIncluded > 0)
                        {
                            amountVAT = CalculateVatPortion(
                                rrLine.TotalCostTaxExcluded,
                                rrLine.VAT_InputAmount,
                                appliedNet);
                        }

                        var amountTaxExcluded = appliedNet - amountVAT;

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
                                linkedPrepayment: prepay,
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

                }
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
                    StockReceiptDetail stockReceiptDetail = StockReceiptDetail.GetByStockReceiptDetailId(rrLine.StockReceiptDetailId, session: session);
                    StockReceipt stockReceipt = StockReceipt.GetByStockReceiptId((int)stockReceiptDetail.StockReceiptId, session: session);

                    DocumentInfoView rrDocInfo = DocumentInfoView.GetByDocumentId(stockReceipt.DocumentId, session: session);
                    DocumentInfoView poDocInfo = null;

                    if (isWithPO)
                    {
                        var po = PurchaseOrder.GetByPurchaseOrderId((int)rrLine.PurchaseOrderId, session: session);
                        if (po != null && po.DocumentId >0 )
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

        public static List<LiquidationRecord> LiquidateRRLine(
            StockReceivingCostingInfo rrLine,
            ref List<PrepaymentState> prepaymentsInPriorityOrder,
            List<LiquidationRecord> liquidationRecords,  // In-memory liquidations being built
            Session session = null,
            bool isWithPO = true,
            decimal alreadyLiquidatedAmount = 0)
        {
            if (session == null)
            {
                session = new Session();
            }

            // STEP 1: Get committed liquidations from prepayment states
            var committedLiquidationsByPrepayment = new Dictionary<int?, (decimal net, decimal vat)>();


            foreach (var prepay in prepaymentsInPriorityOrder)
            {
                foreach (var liq in prepay.Liquidations)
                {
                    if (liq.StockReceiptDetailId == rrLine.StockReceiptDetailId)
                    {
                        // Store committed liquidation amounts
                        committedLiquidationsByPrepayment[prepay.PrepaymentVoucher.VoucherId] =
                            (liq.Amount, 0); // You might need to split net/vat if available
                    }
                }
            }

            // STEP 2: Calculate target total (full RR line amount)
            decimal targetTotalLiquidation = rrLine.TotalCostTaxIncluded;

            // STEP 3: Calculate total committed from database
            decimal totalCommitted = committedLiquidationsByPrepayment.Sum(x => x.Value.net + x.Value.vat);
            totalCommitted += alreadyLiquidatedAmount;

            // STEP 4: Calculate what we currently have in memory
            decimal currentInMemoryTotal = liquidationRecords
                .Where(r => r.StockReceiptDetailId == rrLine.StockReceiptDetailId)
                .Sum(r => r.NetAmount + r.VatAmount);

            // STEP 5: If we're already at target in memory, nothing to do
            if (currentInMemoryTotal >= targetTotalLiquidation)
                return liquidationRecords;

            // STEP 6: Calculate remaining amount to process
            // We need to consider both committed and in-memory
            decimal remainingNet = targetTotalLiquidation - currentInMemoryTotal;

            // STEP 7: Group in-memory liquidations by prepayment for easy access
            var inMemoryLiquidationsByPrepayment = liquidationRecords
                .Where(r => r.StockReceiptDetailId == rrLine.StockReceiptDetailId)
                .ToDictionary(
                    r => r.MotherVoucherId,
                    r => r);

            // STEP 8: Process each prepayment
            foreach (var prepay in prepaymentsInPriorityOrder)
            {
                if (remainingNet <= 0)
                    break;

                // Handle prepayment validation logic
                if (prepay.Liquidations.Count == 0)
                {
                    if (prepay.PrepaymentCheck != null && prepay.PrepaymentCheck.CheckNumber == null)
                        prepay.PrepaymentCheck.CheckNumber = string.Empty;

                    if (!prepay.PrepaymentVoucher.IsValidated &&
                        !prepay.PrepaymentVoucher.IsApproved &&
                        !prepay.PrepaymentVoucher.IsChecked &&
                        !prepay.PrepaymentVoucher.IsPaid)
                    {
                        if (prepay.PrepaymentCheck != null &&
                            prepay.PrepaymentCheck.CheckNumber != string.Empty &&
                            prepay.PrepaymentCheck.CheckDate != DateTime.MinValue)
                        {
                            prepay.IsToBeValidated = true;
                            prepay.IsToBeCancelled = false;
                        }
                        else
                        {
                            prepay.IsToBeCancelled = true;
                            prepay.IsToBeValidated = false;
                        }
                    }
                }

                if (prepay.Available <= 0 || prepay.IsToBeCancelled)
                    continue;

                // Get committed amount for this prepayment
                decimal committedAmount = 0;
                if (committedLiquidationsByPrepayment.TryGetValueSafe(prepay.PrepaymentVoucher.VoucherId, out var committed) )
                {
                    committedAmount = committed.net + committed.vat;
                }

                // Get in-memory amount for this prepayment
                decimal inMemoryAmount = 0;
                if (inMemoryLiquidationsByPrepayment.TryGetValueSafe(prepay.PrepaymentVoucher.VoucherId, out var inMemory))
                {
                    inMemoryAmount = inMemory.NetAmount + inMemory.VatAmount;
                }

                // Calculate how much we can still apply from this prepayment
                // Available = TotalPrepayment - AlreadyApplied (committed)
                // But we also need to consider what we've already added in memory
                decimal prepaymentTotal = prepay.TotalPrepayment;
                decimal alreadyCommitted = prepay.AlreadyApplied; // This is from database
                decimal alreadyInMemory = inMemoryAmount;

                // Effective available = Total - (Committed + InMemory)
                decimal effectiveAvailable = prepaymentTotal - (alreadyCommitted + alreadyInMemory);

                if (effectiveAvailable <= 0)
                    continue;

                // Calculate how much to apply from this prepayment
                decimal applyAmount = Math.Min(remainingNet, effectiveAvailable);

                // Calculate VAT portion
                decimal amountVAT = 0;
                if (rrLine.VAT_InputAmount > 0 && rrLine.TotalCostTaxIncluded > 0)
                {
                    amountVAT = CalculateVatPortion(
                        rrLine.TotalCostTaxExcluded,
                        rrLine.VAT_InputAmount,
                        applyAmount);
                }

                decimal amountNet = applyAmount - amountVAT;

                // Update or create in-memory liquidation
                if (inMemoryLiquidationsByPrepayment.TryGetValueSafe(prepay.PrepaymentVoucher.VoucherId, out var existingLiquidation))
                {
                    // Update existing in-memory liquidation
                    existingLiquidation.NetAmount += amountNet;
                    existingLiquidation.VatAmount += amountVAT;
                }
                else
                {
                    // Create new liquidation in memory
                    LiquidationRecord.AddOrUpdateLiquidation(
                        liquidations: liquidationRecords,
                        linkedPrepayment: prepay,
                        rrDetailId: rrLine.StockReceiptDetailId,
                        motherVoucherId: prepay.PrepaymentVoucher.VoucherId,
                        addNet: amountNet,
                        addVat: amountVAT,
                        RRLineInfo: rrLine,
                        accSetup: Enterprise.Controls.Globals.CompanyAccountSetup,
                        session: session);
                }

                remainingNet -= applyAmount;
            }

            // STEP 9: Handle spill to Accounts Payable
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

                decimal amountNet = remainingNet - vatSpill;

                // Check if AP liquidation exists in memory
                if (inMemoryLiquidationsByPrepayment.TryGetValueSafe(null, out var existingAPLiquidation) )
                {
                    // Update existing AP liquidation
                    existingAPLiquidation.NetAmount += amountNet;
                    existingAPLiquidation.VatAmount += vatSpill;
                }
                else
                {
                    // Create new AP liquidation
                    StockReceiptDetail stockReceiptDetail = StockReceiptDetail.GetByStockReceiptDetailId(
                        rrLine.StockReceiptDetailId, session: session);
                    StockReceipt stockReceipt = StockReceipt.GetByStockReceiptId(
                        (int)stockReceiptDetail.StockReceiptId, session: session);

                    DocumentInfoView rrDocInfo = DocumentInfoView.GetByDocumentId(
                        stockReceipt.DocumentId, session: session);
                    DocumentInfoView poDocInfo = null;

                    if (isWithPO)
                    {
                        var po = PurchaseOrder.GetByPurchaseOrderId(
                            (int)rrLine.PurchaseOrderId, session: session);
                        if (po != null && po.DocumentId > 0)
                        {
                            poDocInfo = DocumentInfoView.GetByDocumentId(
                                (int)po.DocumentId, session: session);
                        }
                    }

                    LiquidationRecord liquidationRecord = new LiquidationRecord()
                    {
                        StockReceiptDetailId = rrLine.StockReceiptDetailId,
                        MotherVoucherId = null, // A/P
                        NetAmount = amountNet,
                        VatAmount = vatSpill,
                        CreatedAt = DateTime.Now,
                        StockReceiptId = rrLine.StockReceiptId,
                        LinkedPrepayment = null,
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



        public static void UpdatePrepaymentStatesForModification(
ref List<PrepaymentState> prepayments,
StockReceivingCostingInfo poItem,
List<LiquidationRecord> liquidatedRRlines,
Session session)
        {
            if (!string.IsNullOrEmpty(poItem.PrepaymentDocumentIds))
            {
                int[] ppDocIds = Array.ConvertAll(poItem.PrepaymentDocumentIds.ToString().Split(','), int.Parse);

                foreach (int ppDocId in ppDocIds)
                {
                    if (ppDocId != 0)
                    {
                        var prePaymentVoucher = VoucherHeader.GetByDocumentId(ppDocId);
                        if (prePaymentVoucher != null)
                        {
                            // Calculate total liquidated for this prepayment voucher across all RR lines
                            decimal totalLiquidatedForThisVoucher = liquidatedRRlines
                                .Where(l => l.MotherVoucherId == prePaymentVoucher.VoucherId)
                                .Sum(l => l.NetAmount + l.VatAmount);

                            // Find or create prepayment state
                            var prepaymentState = prepayments
                                .FirstOrDefault(p => p.PrepaymentVoucher.VoucherId == prePaymentVoucher.VoucherId);

                            if (prepaymentState == null)
                            {
                                prepaymentState = new PrepaymentState
                                {
                                    PrepaymentVoucher = prePaymentVoucher,
                                    TotalPrepayment = prePaymentVoucher.TotalAmount,
                                    AlreadyApplied = totalLiquidatedForThisVoucher,
                                    Liquidations = new List<LiquidationState>()
                                };
                                prepayments.Add(prepaymentState);
                            }
                            else
                            {
                                // Update the already applied amount
                                //prepaymentState.AlreadyApplied = totalLiquidatedForThisVoucher;
                                prepaymentState.AlreadyApplied = prepaymentState.Liquidations
                                    .Sum(z => z.Amount);
                            }
                        }
                    }
                }
            }
        }



        public static VoucherHeader LiquidateRRLines(LiquidationRecord liquidationRecord, bool IsEditRR = false, AccountTransactionDetails supplierAdvancePayableAccountTransactionDetails = null, Session session = null)
        {

            if (session == null)
            {
                session = new Session();
            }

            VoucherHeader liquidationVoucher = null;

            decimal amountNotLiquidated = 0;

            //initialize variables to be used
            #region
            //liquidationDocumentId = null;
            bool IsPrepaymentVoucherCancelled = false;
            bool hasPrepayment = false;
            DocumentInfoView ppDocInfo = null;
            DocumentInfoView poDocInfo = null;
            DocumentInfoView old_poLog = null;
            VoucherHeader ppHeader = null;
            //VoucherHeader voucherHeader = null;
            VoucherHeader vHeader = null;
            JV_Liquidation jvLiquidation = null;
            bool IsBypassLiquidation = false;
            decimal amountAvailableForLiquidation = 0;
            decimal totalLiquidation = 0;
            bool IsProceedLiquidation = false;
            CheckRegister prePaymentChk = null;
            decimal prepaymentBalance = 0;
            int hostBranchId = 0;

            int liquidationCreditSide = 0;
            List<McREAD.GlobalClasses.cVoucher> liquidationVoucherList = new List<McREAD.GlobalClasses.cVoucher>();
            StockReceivingCostingInfo currentLiquidation = liquidationRecord.RRLineInfo;

            VoucherHeader jvHeader = null;

            string explanation = string.Empty;

            #endregion

            ppHeader = VoucherHeader.GetByVoucherId((int)liquidationRecord.MotherVoucherId, session: session);

            PurchaseOrder po = PurchaseOrder.GetByPurchaseOrderId((int)liquidationRecord.RRLineInfo.PurchaseOrderId);

            StockReceiptDetail stockReceiptDetail = StockReceiptDetail.GetByStockReceiptDetailId(liquidationRecord.StockReceiptDetailId);

            StockReceipt stockReceipt = StockReceipt.GetByStockReceiptId((int)stockReceiptDetail.StockReceiptId);

            poDocInfo = DocumentInfoView.GetByDocumentId((int)po.DocumentId);

            DocumentInfoView rrDocInfo = DocumentInfoView.GetByDocumentId(stockReceipt.DocumentId, session: session);

            ppDocInfo = DocumentInfoView.GetByDocumentId((int)ppHeader.DocumentId);

            CompanyAccountingSetup accSetup = CompanyAccountingSetup.GetByBranchId(ppDocInfo.HostBranchId);


            //get the accounts details of the prepayment voucher
            var prePaymentDetails = VoucherDetail.GetByVoucherId(ppHeader.VoucherId);

            //iterate through each account
            foreach (VoucherDetail ppDetail in prePaymentDetails)
            {
                //if the debit side is more than zero, get the suppllier cash advance account to be liquidated
                if (ppDetail.Debit > 0)
                {
                    liquidationCreditSide = ppDetail.AccountId;
                    break;
                }
            }


            if (!IsPrepaymentVoucherCancelled)
            {
              
                cVoucher voucherHeader = new cVoucher();

                voucherHeader.DocCode = Enterprise.Controls.DocumentTypeCodes.GeneralJournalDocumentCode;
                voucherHeader.ReferenceDocumentId = ppHeader.DocumentId;
                voucherHeader.TransactionDate = stockReceipt.TransactionDate;
                voucherHeader.ProviderId = stockReceipt.ProviderId;
                voucherHeader.TotalAmount = Convert.ToDouble(liquidationRecord.NetAmount + liquidationRecord.VatAmount); // currentLiquidation != null ? currentLiquidation.TotalCostTaxIncluded : AmountToBeLiquidated;
                voucherHeader.HostBranchId = (int)DocumentLog.GetByDocumentId((int)ppHeader.DocumentId).HostBranchId;
                voucherHeader.CostCenterId = ppHeader.CostCenterId;
                voucherHeader.IsValidate = ppHeader.IsPaid || ppHeader.IsChecked || ppHeader.IsApproved || ppHeader.IsValidated;

                string ppChkDetails = string.Empty;
                if (prePaymentChk != null)
                {
                    ppChkDetails = $"Bank: {prePaymentChk.PayingBank}, Check Amount:" + prePaymentChk.CheckAmount.ToString("N2");
                    if (prePaymentChk.CheckNumber != null)
                        ppChkDetails += " w/ CN#: " + (prePaymentChk.CheckNumber != null ? prePaymentChk.CheckNumber.Trim() : "") + ", CheckDate: " + prePaymentChk.CheckDate.ToString("dddd, dd MMMM yyyy");
                }

                voucherHeader.Particulars = $"Stock Receipt: {rrDocInfo.DocNo} / {rrDocInfo.ReferenceDoc}, Liquidation to prepayment made to {poDocInfo.DocNo}, {ppDocInfo.DocNo} {ppChkDetails}";

                if (currentLiquidation != null)
                    voucherHeader.Particulars += " Details: " + currentLiquidation.ItemDescription;

                if (explanation != string.Empty)
                {
                    voucherHeader.Particulars = voucherHeader.Particulars.RemoveFrom(" | Previous Liquidations:");
                    voucherHeader.Particulars += $" | Previous Liquidations: {explanation}";
                }

                voucherHeader.IsCancelled = false;

                if (stockReceipt.ReferenceDoc != null)
                    voucherHeader.DocReference = stockReceipt.ReferenceDoc.Trim();

                voucherHeader.DocReference += " / " + rrDocInfo.DocNo;

                var voucherDetails = new List<cVoucherDetail>();

                cVoucherDetail voucherDetailDebit = new cVoucherDetail();
                cVoucherDetail voucherDetailDebitVAT = new cVoucherDetail();
                cVoucherDetail voucherDetailCredit = new cVoucherDetail();

                //liquidate the purchases trade account
                voucherDetailDebit.VoucherId = voucherHeader.VoucherId;
                voucherDetailDebit.TransactionDate = voucherHeader.TransactionDate;
                voucherDetailDebit.ProviderId = voucherHeader.ProviderId;
                voucherDetailDebit.IsCancelled = false;
                voucherDetailDebit.Debit = liquidationRecord.NetAmount;
                voucherDetailDebit.Credit = 0;
                voucherDetailDebit.AccountId = accSetup.PurchasesTradeId;
                voucherDetailDebit.SetJournalEntity(accountId: voucherDetailDebit.AccountId, branchId: Enterprise.Controls.Globals.DefaultBranch.BranchId);
                voucherDetails.Add(voucherDetailDebit);

                if (Convert.ToDecimal(currentLiquidation != null ? currentLiquidation.VAT_InputAmount : liquidationRecord.VatAmount) > 0)
                {
                    voucherDetailDebitVAT.VoucherDetailId = 0;
                    voucherDetailDebitVAT.Credit = 0;
                    voucherDetailDebitVAT.Debit = liquidationRecord.VatAmount;

                    //voucherDetailDebitVAT.Debit = Convert.ToDecimal(currentLiquidation != null ? currentLiquidation.VAT_InputAmount : liquidationRecord.VatAmount);
                    voucherDetailDebitVAT.AccountId = (int)accSetup.VAT_InputId;
                    voucherDetailDebitVAT.ProviderId = voucherHeader.ProviderId;
                    voucherDetails.Add(voucherDetailDebitVAT);
                }

                if (liquidationCreditSide > 0)
                {
                    voucherDetailCredit.VoucherDetailId = 0;
                    voucherDetailCredit.Debit = 0;

                    voucherDetailCredit.AccountId = liquidationCreditSide;
                    voucherDetailCredit.SetJournalEntity(accountId: voucherDetailCredit.AccountId,
                         sourceEntity: (Enterprise.Types.IEntityReadOnly)voucherHeader);
               

                    voucherDetailCredit.Credit = liquidationRecord.NetAmount + liquidationRecord.VatAmount;
                    //voucherDetailCredit.Credit = Convert.ToDecimal(Math.Min(prePaymentChk.CheckAmount, currentLiquidation != null ? currentLiquidation.TotalCostTaxIncluded : liquidationRecord.NetAmount));
                    voucherDetails.Add(voucherDetailCredit);
                }

                voucherHeader.Detail = voucherDetails;

                liquidationVoucher = Globals.GenerateVoucher(voucherStruct: voucherHeader, session: session);

                //Save JVLiquadation
                jvLiquidation = JV_Liquidation.GetByLiquidationVoucherId(liquidationVoucherId: liquidationVoucher.VoucherId, session: session);

                if (jvLiquidation == null)
                    jvLiquidation = new JV_Liquidation(session);

                jvLiquidation.ReferenceDocumentId = poDocInfo.DocumentId; //PO that contains the voucher number of supplier advance
                jvLiquidation.ReferenceServiceDocumentId = stockReceipt.DocumentId;
                jvLiquidation.Mother_VoucherId = ppHeader.VoucherId; //supplier advance voucher
                jvLiquidation.LiquidationAmount = liquidationVoucher.TotalAmount;
                jvLiquidation.Liquidation_VoucherId = (liquidationVoucher != null ? liquidationVoucher.VoucherId : 0); //liquidation voucher
                jvLiquidation.ReferenceServiceDetailId = liquidationRecord.StockReceiptDetailId;
                jvLiquidation.UpdateReferenceServiceDetailIds(liquidationRecord.StockReceiptDetailId);
                             
                jvLiquidation.Save();
                jvLiquidation.Reload();
             
            }

            return liquidationVoucher;

        }

        /*
        public static VoucherHeader LiquidateRRLines1(LiquidationRecord liquidationRecord, bool IsEditRR = false, AccountTransactionDetails supplierAdvancePayableAccountTransactionDetails = null, Session session = null)
        {

            if (session == null)
            {
                session = new Session();
            }

            VoucherHeader liquidationVoucher = null;

            decimal amountNotLiquidated = 0;

            //initialize variables to be used
            #region
            //liquidationDocumentId = null;
            bool IsPrepaymentVoucherCancelled = false;
            bool hasPrepayment = false;
            DocumentInfoView ppDocInfo = null;
            DocumentInfoView poDocInfo = null;
            DocumentInfoView old_poLog = null;
            VoucherHeader ppHeader = null;
            //VoucherHeader voucherHeader = null;
            VoucherHeader vHeader = null;
            JV_Liquidation jvLiquidation = null;
            bool IsBypassLiquidation = false;
            decimal amountAvailableForLiquidation = 0;
            decimal totalLiquidation = 0;
            bool IsProceedLiquidation = false;
            decimal totalVAT_input = 0;
            CheckRegister prePaymentChk = null;
            decimal prepaymentBalance = 0;
            int hostBranchId = 0;

            int liquidationCreditSide = 0;
            List<McREAD.GlobalClasses.cVoucher> liquidationVoucherList = new List<McREAD.GlobalClasses.cVoucher>();
            StockReceivingCostingInfo currentLiquidation = liquidationRecord.RRLineInfo;

            VoucherHeader jvHeader = null;

            string explanation = string.Empty;

            #endregion

            ppHeader = VoucherHeader.GetByVoucherId((int)liquidationRecord.MotherVoucherId, session: session);

            PurchaseOrder po = PurchaseOrder.GetByPurchaseOrderId((int)liquidationRecord.RRLineInfo.PurchaseOrderId);

            StockReceiptDetail stockReceiptDetail = StockReceiptDetail.GetByStockReceiptDetailId(liquidationRecord.StockReceiptDetailId);

            StockReceipt stockReceipt = StockReceipt.GetByStockReceiptId((int)stockReceiptDetail.StockReceiptId);

            poDocInfo = DocumentInfoView.GetByDocumentId((int)po.DocumentId);

            DocumentInfoView rrDocInfo = DocumentInfoView.GetByDocumentId(stockReceipt.DocumentId, session: session);

            ppDocInfo = DocumentInfoView.GetByDocumentId((int)ppHeader.DocumentId);

            CompanyAccountingSetup accSetup = CompanyAccountingSetup.GetByBranchId(ppDocInfo.HostBranchId);


            //get the accounts details of the prepayment voucher
            var prePaymentDetails = VoucherDetail.GetByVoucherId(ppHeader.VoucherId);

            //iterate through each account
            foreach (VoucherDetail ppDetail in prePaymentDetails)
            {
                //if the debit side is more than zero, get the suppllier cash advance account to be liquidated
                if (ppDetail.Debit > 0)
                {
                    liquidationCreditSide = ppDetail.AccountId;
                    break;
                }
            }


            var templateDetails =
               from d in new XPQuery<VoucherTemplateDetail>(session)
               join h in new XPQuery<VoucherTemplate>(session)
               on d.VoucherTemplateId equals h.VoucherTemplateId
               where h.AccountId == liquidationCreditSide
               select d;

            var list = templateDetails.ToList();


           

            //get the list of previous liquidations, if there are any
            XPCollection jvLiquidationList = JV_Liquidation.GetByMotherVoucherId(ppHeader.VoucherId);

            totalLiquidation = 0;
            decimal totalLiquidatedExcludingCurrentServiceDocument = 0;

            //if there are previous liquidations, cancel those liquidation if the this current prepayment voucher is cancelled, if not get the total liquidation
            if (jvLiquidationList.Count > 0)
            {

                foreach (JV_Liquidation JVLiquidation in jvLiquidationList)
                {
                    jvHeader = VoucherHeader.GetByVoucherId((int)JVLiquidation.Liquidation_VoucherId, session);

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

                if (totalLiquidatedExcludingCurrentServiceDocument > 0)
                {
                    //determine the total amount already liquidated excluding the current stock receipt
                    totalLiquidation = totalLiquidatedExcludingCurrentServiceDocument;
                }
                //now, process the liquidation for the current stock receipt

                foreach (JV_Liquidation JVLiquidation in jvLiquidationList)
                {
                    if (JVLiquidation.ReferenceServiceDetailId == stockReceiptDetail.StockReceiptDetailId)
                    {
                        jvHeader = VoucherHeader.GetByVoucherId((int)JVLiquidation.Liquidation_VoucherId, session);

                        // Using expression-based mapper (compile once, use many times)

                        if (jvHeader != null)
                        {
                            var jvHeaderPoco = XpoMapper<VoucherHeader, McREAD.GlobalClasses.cVoucher>.Map(source: jvHeader);
                            jvHeaderPoco.Detail = new List<McREAD.GlobalClasses.IVoucherDetail>();

                            if (jvHeaderPoco.Particulars == null)
                                jvHeaderPoco.Particulars = string.Empty;

                            if (explanation != string.Empty)
                            {
                                jvHeaderPoco.Particulars = jvHeaderPoco.Particulars.RemoveFrom(" | Previous Liquidations:");
                                jvHeaderPoco.Particulars += $" | Previous Liquidations: {explanation}";
                            }
                            //if prepayment voucher is cancelled, cancel the liquidation
                            if (ppHeader.IsCancelled)
                            {
                                Enterprise.Controls.xfrmVoucher.CancelVoucher(jvHeader, $"Prepayment voucher {ppHeader.DocNo} was cancelled");
                                jvHeader.Reload();
                            }
                            //if not cancelled, get the total liquidation amount 
                            else
                            {
                                if (!jvHeader.IsCancelled)
                                {
                                    XPCollection jvDetails = VoucherDetail.GetByVoucherId((int)jvHeader.VoucherId, session);
                                    if (jvDetails.Count > 0)
                                    {
                                        foreach (VoucherDetail jvDetail in jvDetails)
                                        {
                                            if (jvDetail.AccountId == accSetup.VAT_InputId)
                                            {
                                                totalVAT_input += jvDetail.Debit;
                                                continue;
                                            }
                                        }
                                        foreach (VoucherDetail jvDetail in jvDetails)
                                        {

                                            var jvDetailPoco = XpoMapper<VoucherDetail, McREAD.GlobalClasses.cVoucherDetail>.Map(source: jvDetail);

                                            //var jvDet = Globals.CopyToPoco<VoucherDetail>(jvDetail);

                                            //if account is cash advance to supplier
                                            if (jvDetail.AccountId == accSetup.AdvancesToSupplierId)
                                            {
                                                if (prePaymentChk != null)
                                                    //totalLiquidation += prePaymentChk.CheckAmount != jvDetail.Credit ? prePaymentChk.CheckAmount : jvDetail.Credit;
                                                    totalLiquidation += liquidationRecord.NetAmount > prePaymentChk.CheckAmount - totalLiquidatedExcludingCurrentServiceDocument ? prePaymentChk.CheckAmount - totalLiquidatedExcludingCurrentServiceDocument : liquidationRecord.NetAmount;
                                                else
                                                    // totalLiquidation +=  jvDetail.Credit;
                                                    totalLiquidation += liquidationRecord.NetAmount > ppHeader.TotalAmount - totalLiquidatedExcludingCurrentServiceDocument ? ppHeader.TotalAmount - totalLiquidatedExcludingCurrentServiceDocument : liquidationRecord.NetAmount;

                                                jvDetailPoco.Credit = totalLiquidation;
                                                jvDetailPoco.Debit = 0;
                                                //jvDetail.Save();
                                                //jvDetail.Reload();

                                                jvHeaderPoco.TotalAmount = Convert.ToDouble(totalLiquidation);
                                                // jvHeader.Save();
                                                // jvHeader.Reload();
                                                // continue;
                                            }
                                            //if accounts is VAT input account
                                            if (jvDetail.AccountId == accSetup.VAT_InputId)
                                            {
                                                // totalVAT_input += jvDetailPoco.Debit;
                                                //continue;
                                            }
                                            //if accounts is  Purchases Trade account
                                            if (jvDetail.AccountId == accSetup.PurchasesTradeId)
                                            {
                                                //check if check amount is less than total purchases amount                                                
                                                if (prePaymentChk != null)
                                                {
                                                    var testAmount = prePaymentChk.CheckAmount + (ppHeader.TotalAmount - (prepaymentBalance + prePaymentChk.CheckAmount));
                                                    if (testAmount < jvDetailPoco.Debit)
                                                    {
                                                        //set the liquidation amount to the check amount, if the check amount was changed
                                                        jvDetailPoco.Debit = prePaymentChk.CheckAmount - totalVAT_input;
                                                        //jvDetail.Save();
                                                        //jvDetail.Reload();
                                                    }
                                                    else
                                                    {
                                                        // set to actual liquidation amount which does not exceed the check amount
                                                        jvDetailPoco.Debit = liquidationRecord.NetAmount > prePaymentChk.CheckAmount - totalLiquidatedExcludingCurrentServiceDocument ? prePaymentChk.CheckAmount - totalLiquidatedExcludingCurrentServiceDocument : liquidationRecord.NetAmount;
                                                        jvDetailPoco.Debit -= totalVAT_input;
                                                        //jvDetail.Save();
                                                        //jvDetail.Reload();
                                                    }
                                                }
                                                else // means the prepayment voucher was not paid by check, and is probably a cash payment voucher (Cash Advance / fund Transfer)
                                                {
                                                    // set to actual liquidation amount which does not exceed the total prepayment amount
                                                    jvDetailPoco.Debit = liquidationRecord.NetAmount > ppHeader.TotalAmount - totalLiquidatedExcludingCurrentServiceDocument ? ppHeader.TotalAmount - totalLiquidatedExcludingCurrentServiceDocument : liquidationRecord.NetAmount;
                                                    //jvDetail.Save();
                                                    //jvDetail.Reload();
                                                }
                                                //continue;
                                            }

                                            jvHeaderPoco.Detail.Add(jvDetailPoco);

                                        }

                                    }
                                    jvDetails.Dispose();
                                    jvDetails = null;
                                    //jvHeader = null;

                                }
                            }


                            var updatedJVHeader = Globals.GenerateVoucher(jvHeaderPoco, session);

                        }

                    }
                }

            }



            if (!IsPrepaymentVoucherCancelled)     
            {
                cVoucher voucherHeader = new cVoucher();

                voucherHeader.DocCode = Enterprise.Controls.DocumentTypeCodes.GeneralJournalDocumentCode;
                voucherHeader.ReferenceDocumentId = ppHeader.DocumentId;
                voucherHeader.TransactionDate = stockReceipt.TransactionDate;
                voucherHeader.ProviderId = stockReceipt.ProviderId;
                voucherHeader.TotalAmount = Convert.ToDouble(liquidationRecord.NetAmount + liquidationRecord.VatAmount); // currentLiquidation != null ? currentLiquidation.TotalCostTaxIncluded : AmountToBeLiquidated;
                voucherHeader.HostBranchId = (int)DocumentLog.GetByDocumentId((int)ppHeader.DocumentId).HostBranchId;
                voucherHeader.CostCenterId = ppHeader.CostCenterId;
                voucherHeader.IsValidate = ppHeader.IsPaid || ppHeader.IsChecked || ppHeader.IsApproved || ppHeader.IsValidated;

                string ppChkDetails = string.Empty;
                if (prePaymentChk != null)
                {
                    ppChkDetails = $"Bank: {prePaymentChk.PayingBank}, Check Amount:" + prePaymentChk.CheckAmount.ToString("N2");
                    if (prePaymentChk.CheckNumber != null)
                        ppChkDetails += " w/ CN#: " + (prePaymentChk.CheckNumber != null ? prePaymentChk.CheckNumber.Trim() : "") + ", CheckDate: " + prePaymentChk.CheckDate.ToString("dddd, dd MMMM yyyy");
                }

                voucherHeader.Particulars = $"Stock Receipt: {rrDocInfo.DocNo} / {rrDocInfo.ReferenceDoc}, Liquidation to prepayment made to {poDocInfo.DocNo}, {ppDocInfo.DocNo} {ppChkDetails}";

                if (currentLiquidation != null)
                    voucherHeader.Particulars += " Details: " + currentLiquidation.ItemDescription;

                if (explanation != string.Empty)
                {
                    voucherHeader.Particulars = voucherHeader.Particulars.RemoveFrom(" | Previous Liquidations:");
                    voucherHeader.Particulars += $" | Previous Liquidations: {explanation}";
                }

                voucherHeader.IsCancelled = false;

                if (stockReceipt.ReferenceDoc != null)
                    voucherHeader.DocReference = stockReceipt.ReferenceDoc.Trim();

                voucherHeader.DocReference += " / " + rrDocInfo.DocNo;

                var voucherDetails = new List<cVoucherDetail>();

                cVoucherDetail voucherDetailDebit = new cVoucherDetail();
                cVoucherDetail voucherDetailDebitVAT = new cVoucherDetail();
                cVoucherDetail voucherDetailCredit = new cVoucherDetail();

                //liquidate the purchases trade account
                voucherDetailDebit.VoucherId = voucherHeader.VoucherId;
                voucherDetailDebit.TransactionDate = voucherHeader.TransactionDate;
                voucherDetailDebit.ProviderId = voucherHeader.ProviderId;
                voucherDetailDebit.IsCancelled = false;
                voucherDetailDebit.Debit = liquidationRecord.NetAmount;
                voucherDetailDebit.Credit = 0;
                voucherDetailDebit.AccountId = accSetup.PurchasesTradeId;
                voucherDetailDebit.SetJournalEntity(accountId: voucherDetailDebit.AccountId, branchId: Enterprise.Controls.Globals.DefaultBranch.BranchId);
                voucherDetails.Add(voucherDetailDebit);

                if (Convert.ToDecimal(currentLiquidation != null ? currentLiquidation.VAT_InputAmount : liquidationRecord.VatAmount) > 0)
                {
                    voucherDetailDebitVAT.VoucherDetailId = 0;
                    voucherDetailDebitVAT.Credit = 0;
                    voucherDetailDebitVAT.Debit = liquidationRecord.VatAmount;

                    //voucherDetailDebitVAT.Debit = Convert.ToDecimal(currentLiquidation != null ? currentLiquidation.VAT_InputAmount : liquidationRecord.VatAmount);
                    voucherDetailDebitVAT.AccountId = (int)accSetup.VAT_InputId;
                    voucherDetailDebitVAT.ProviderId = voucherHeader.ProviderId;
                    voucherDetails.Add(voucherDetailDebitVAT);
                }

                if (liquidationCreditSide > 0)
                {
                    voucherDetailCredit.VoucherDetailId = 0;
                    voucherDetailCredit.Debit = 0;

                    voucherDetailCredit.AccountId = liquidationCreditSide;
                    voucherDetailCredit.SetJournalEntity(accountId: voucherDetailCredit.AccountId,
                         sourceEntity: (McREAD.GlobalClasses.IEntityReadOnly)voucherHeader);

                    voucherDetailCredit.Credit = liquidationRecord.NetAmount + liquidationRecord.VatAmount;
                    //voucherDetailCredit.Credit = Convert.ToDecimal(Math.Min(prePaymentChk.CheckAmount, currentLiquidation != null ? currentLiquidation.TotalCostTaxIncluded : liquidationRecord.NetAmount));
                    voucherDetails.Add(voucherDetailCredit);
                }

                voucherHeader.Detail = voucherDetails;

                liquidationVoucher = Globals.GenerateVoucher(voucherStruct: voucherHeader, session: session);

                //Save JVLiquadation
                jvLiquidation = JV_Liquidation.GetByLiquidationVoucherId(liquidationVoucherId: liquidationVoucher.VoucherId, session: session);

                if (jvLiquidation == null)
                    jvLiquidation = new JV_Liquidation(session);

                jvLiquidation.ReferenceDocumentId = poDocInfo.DocumentId; //PO that contains the voucher number of supplier advance
                jvLiquidation.ReferenceServiceDocumentId = stockReceipt.DocumentId;
                jvLiquidation.Mother_VoucherId = ppHeader.VoucherId; //supplier advance voucher

                jvLiquidation.Liquidation_VoucherId = (liquidationVoucher != null ? liquidationVoucher.VoucherId : 0); //liquidation voucher

                jvLiquidation.UpdateReferenceServiceDetailIds(liquidationRecord.StockReceiptDetailId);

                jvLiquidation.Save();
                jvLiquidation.Reload();


            }

            return liquidationVoucher;

        }
        */
        public static IEnumerable<(int AccountId, string Rule)> GetTriggerAccounts(LiquidationRecord r)
        {
            if (r.NetAmount != 0)
                yield return (r.NetAmountAccountId, "NET");

            if (r.VatAmount != 0)
                yield return (r.VatAmountAccountId, "VAT");

            if (r.DiscountAmount != 0)
                yield return (r.DiscountAmountAccountId, "DISCOUNT");
        }

        public static void LiquidateRRLines2(IEnumerable<LiquidationRecord> liquidationRecords)
        {

            decimal ResolveAmount(LiquidationRecord r, string rule)
            {
                switch (rule)
                {
                    case "NET":
                        return r.NetAmount;

                    case "VAT":
                        return r.VatAmount;

                    case "DISCOUNT":
                        return r.DiscountAmount;

                    default:
                        return 0m;
                }
            }

            var templates = new XPCollection<VoucherTemplate>();

            var templateDetails = new XPCollection<VoucherTemplateDetail>();

            var existingDetails = new List<cVoucherDetail>();

            var generatedDetails =
           (
               from r in liquidationRecords
               from trigger in GetTriggerAccounts(r)

               join t in templates
                   on trigger.AccountId equals t.AccountId

               join td in templateDetails
                   on t.VoucherTemplateId equals td.VoucherTemplateId

               let amount = ResolveAmount(r, td.InputKey)
               where amount != 0

               select new cVoucherDetail
               {
                   AccountId = td.AccountId,
                   TransactionDate = DateTime.Today,

                   Debit = td.DebitCredit == "DEBIT" ? amount : 0m,
                   Credit = td.DebitCredit == "CREDIT" ? amount : 0m,

                   AccountsPayableId =
                       (td.DebitCredit == "CREDIT" && r.MotherVoucherId == null)
                           ? r.PurchaseOrderId
                           : (int?)null,

                   AccountsPayableNonTradeId =
                       (td.DebitCredit == "CREDIT" && r.MotherVoucherId != null)
                           ? r.MotherVoucherId
                           : (int?)null,

                   CostCenterId = r.RRLineInfo != null
                       ? r.RRLineInfo.CostCenterId
                       : null,

                   Remarks = "Liquidation SRD#" + r.StockReceiptDetailId
               }
           ).ToList();


        }



        /*
      public static void LiquidateServiceDocument(LiquidationRecord liquidationRecord, bool IsEditRR = false, Globals.AccountTransactionDetails supplierAdvancePayableAccountTransactionDetails = null, Session session = null)
      {
          var templateDetails =
             from d in new XPQuery<LiquidationTemplateDetail>(session)
             join h in new XPQuery<LiquidationTemplate>(session)
             on d.LiquidationTemplateId equals h.LiquidationTemplateId
             where h.DocCode == Enterprise.Controls.DocumentTypeCodes.StockReceivingDocumentCode
             select d;

          var list = templateDetails.ToList();

          IEnumerable<LiquidationTemplateDetail> expectedLines =
  list;




      }


      public static VoucherHeader LiquidatePrepayment(zctlStockTransactionDetails ctlStockTransDetails, LiquidationRecord liquidationRecord, bool IsEditRR = false, Globals.AccountTransactionDetails supplierAdvancePayableAccountTransactionDetails = null, Session session = null)
      {

          if (session == null)
          {
              session = new Session();
          }

          decimal amountNotLiquidated = 0;

          //initialize variables to be used
          #region
          //liquidationDocumentId = null;
          bool IsPrepaymentVoucherCancelled = false;
          bool hasPrepayment = false;
          DocumentInfoView ppDocInfo = null;
          DocumentInfoView poDocInfo = null;
          DocumentInfoView old_poLog = null;
          VoucherHeader prePaymentVoucher = null;
          //VoucherHeader voucherHeader = null;
          VoucherHeader vHeader = null;
          JV_Liquidation jvLiquidation = null;
          bool IsBypassLiquidation = false;
          decimal amountAvailableForLiquidation = 0;
          decimal totalLiquidation = 0;
          bool IsProceedLiquidation = false;
          CheckRegister prePaymentChk = null;
          decimal prepaymentBalance = 0;
          int hostBranchId = 0;
          List<McREAD.GlobalClasses.cVoucher> liquidationVoucherList = new List<McREAD.GlobalClasses.cVoucher>();
          Enterprise.Controls.Globals.StockReceivingCostingInfo currentLiquidation = null;

          VoucherHeader jvHeader = null;

          string explanation = string.Empty;

          #endregion

          VoucherHeader ppHeader = VoucherHeader.GetByVoucherId((int)liquidationRecord.MotherVoucherId, session: session);

          PurchaseOrder po = PurchaseOrder.GetByPurchaseOrderId((int)liquidationRecord.RRLineInfo.PurchaseOrderId);

          StockReceiptDetail stockReceiptDetail = StockReceiptDetail.GetByStockReceiptDetailId(liquidationRecord.StockReceiptDetailId);

          StockReceipt stockReceipt = StockReceipt.GetByStockReceiptId((int)stockReceiptDetail.StockReceiptId);

          poDocInfo = DocumentInfoView.GetByDocumentId((int)po.DocumentId);

          DocumentInfoView rrDocInfo = DocumentInfoView.GetByDocumentId(stockReceipt.DocumentId, session: session);

          ppDocInfo = DocumentInfoView.GetByDocumentId((int)ppHeader.DocumentId);

          CompanyAccountingSetup accSetup = CompanyAccountingSetup.GetByBranchId(ppDocInfo.HostBranchId);

          //hostBranchId = ppDocInfo.HostBranchId;

          //if the stock receipt is in edit, get the old PO and cancel the previously performed liquidation
          if (IsEditRR)
          {
              // if Purchase Order was replaced by new Purchase Order then cancel the liquidation vouchers associated with the old PO
              if (ctlStockTransDetails.OldPurchaseOrdersList.Count > 0)
              {
                  // iterate through each old PO list
                  foreach (int poId in ctlStockTransDetails.OldPurchaseOrdersList)
                  {
                      //get the old PO
                      var oldPO = PurchaseOrder.GetByPurchaseOrderId((int)poId);
                      old_poLog = DocumentInfoView.GetByDocumentId((int)oldPO.DocumentId);

                      //cancel the liquidation if there is a liquidation to that old PO
                      if (oldPO != null)
                      {
                          //determine if there is a prepayment voucher field entry
                          if (oldPO.CheckVoucherDocumentId != null)
                          {
                              //get document info for the prepayment voucher
                              ppDocInfo = DocumentInfoView.GetByDocumentId((int)oldPO.CheckVoucherDocumentId);
                              //get the old PO prepayment voucher
                              VoucherHeader oldPrePaymentVoucher = VoucherHeader.GetByDocumentId(ppDocInfo.DocumentId);

                              //get the liquidation info
                              jvLiquidation = JV_Liquidation.GetByReferenceDocumentIdAndServiceDocumentId(oldPO.DocumentId, stockReceipt.DocumentId, session);

                              //if there is already a liquidation performed in the past
                              if (jvLiquidation != null)
                              {
                                  //get the liquidation voucher
                                  var liquidationJV = VoucherHeader.GetByVoucherId((int)jvLiquidation.Liquidation_VoucherId, session);

                                  //if liquidation not cancelled
                                  if (!liquidationJV.IsCancelled)
                                      //cancel the liquidation for reason that PO was replaced by a new one
                                      Enterprise.Controls.xfrmVoucher.CancelVoucher(liquidationJV, $"Liquidation voucher was cancelled reason: PO# {old_poLog.DocNo} was replaced by {poDocInfo.DocNo}"); //cancel the liquidation JV

                                  jvLiquidation.IsCancelled = true;
                                  jvLiquidation.Save();
                                  jvLiquidation.Reload();
                              }
                          }

                      }
                  }
              }

          }

          int liquidationCreditSide = 0;

          decimal totalVAT_input = 0;

          //get the prepayment voucher

          prePaymentVoucher = VoucherHeader.GetByDocumentId(ppDocInfo.DocumentId);

          if (prePaymentVoucher != null)
          {
              hasPrepayment = true;

              ////if PO has prepayments from the requesting branches
              //if (po.CheckVoucherDocumentIds != null)
              //    //get the prepayment amount not yet paid for all PR branches
              //    prepaymentBalance = Enterprise.Controls.Globals.GetBalanceAmount(po.CheckVoucherDocumentIds.Split(','), session: new Session());

              //Get amount not yet settled
              //prepaymentBalance = prePaymentVoucher.GetBalanceAmount(session: session).ARBalanceAmount;


              //get info for the current liquidation transaction
              currentLiquidation = ctlStockTransDetails.GetCurrentLiquidation(prePaymentVoucher);

              //get the accounts details of the prepayment voucher
              var prePaymentDetails = VoucherDetail.GetByVoucherId(prePaymentVoucher.VoucherId);

              //iterate through each account
              foreach (VoucherDetail ppDetail in prePaymentDetails)
              {
                  //if the debit side is more than zero, get the suppllier cash advance account to be liquidated
                  if (ppDetail.Debit > 0)
                  {
                      liquidationCreditSide = ppDetail.AccountId;
                      break;
                  }
              }

              //get the check register account 
              prePaymentChk = CheckRegister.GetByVoucherId(prePaymentVoucher.VoucherId);

              //get the list of previous liquidations, if there are any
              XPCollection jvLiquidationList = JV_Liquidation.GetByMotherVoucherId(prePaymentVoucher.VoucherId);

              totalLiquidation = 0;
              decimal totalLiquidatedExcludingCurrentServiceDocument = 0;

              //if there are previous liquidations, cancel those liquidation if the this current prepayment voucher is cancelled, if not get the total liquidation
              if (jvLiquidationList.Count > 0)
              {

                  foreach (JV_Liquidation JVLiquidation in jvLiquidationList)
                  {
                      jvHeader = VoucherHeader.GetByVoucherId((int)JVLiquidation.Liquidation_VoucherId, session);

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

                  if (totalLiquidatedExcludingCurrentServiceDocument > 0)
                  {
                      //determine the total amount already liquidated excluding the current stock receipt
                      totalLiquidation = totalLiquidatedExcludingCurrentServiceDocument;
                  }
                  //now, process the liquidation for the current stock receipt

                  foreach (JV_Liquidation JVLiquidation in jvLiquidationList)
                  {
                      if (JVLiquidation.ReferenceServiceDocumentId == stockReceipt.DocumentId)
                      {
                          jvHeader = VoucherHeader.GetByVoucherId((int)JVLiquidation.Liquidation_VoucherId, session);

                          // Using expression-based mapper (compile once, use many times)

                          if (jvHeader != null)
                          {
                              var jvHeaderPoco = XpoMapper<VoucherHeader, McREAD.GlobalClasses.cVoucher>.Map(source: jvHeader);
                              jvHeaderPoco.Detail = new List<McREAD.GlobalClasses.cVoucherDetail>();

                              if (jvHeaderPoco.Particulars == null)
                                  jvHeaderPoco.Particulars = string.Empty;

                              if (explanation != string.Empty)
                              {
                                  jvHeaderPoco.Particulars = jvHeaderPoco.Particulars.RemoveFrom(" | Previous Liquidations:");
                                  jvHeaderPoco.Particulars += $" | Previous Liquidations: {explanation}";
                              }
                              //if prepayment voucher is cancelled, cancel the liquidation
                              if (prePaymentVoucher.IsCancelled)
                              {
                                  Enterprise.Controls.xfrmVoucher.CancelVoucher(jvHeader, $"Prepayment voucher {prePaymentVoucher.DocNo} was cancelled");
                                  jvHeader.Reload();
                              }
                              //if not cancelled, get the total liquidation amount 
                              else
                              {
                                  if (!jvHeader.IsCancelled)
                                  {
                                      XPCollection jvDetails = VoucherDetail.GetByVoucherId((int)jvHeader.VoucherId, session);
                                      if (jvDetails.Count > 0)
                                      {
                                          foreach (VoucherDetail jvDetail in jvDetails)
                                          {
                                              if (jvDetail.AccountId == accSetup.VAT_InputId)
                                              {
                                                  totalVAT_input += jvDetail.Debit;
                                                  continue;
                                              }
                                          }
                                          foreach (VoucherDetail jvDetail in jvDetails)
                                          {

                                              var jvDetailPoco = XpoMapper<VoucherDetail, McREAD.GlobalClasses.cVoucherDetail>.Map(source: jvDetail);

                                              //var jvDet = Globals.CopyToPoco<VoucherDetail>(jvDetail);

                                              //if account is cash advance to supplier
                                              if (jvDetail.AccountId == accSetup.AdvancesToSupplierId)
                                              {
                                                  if (prePaymentChk != null)
                                                      //totalLiquidation += prePaymentChk.CheckAmount != jvDetail.Credit ? prePaymentChk.CheckAmount : jvDetail.Credit;
                                                      totalLiquidation += liquidationRecord.NetAmount > prePaymentChk.CheckAmount - totalLiquidatedExcludingCurrentServiceDocument ? prePaymentChk.CheckAmount - totalLiquidatedExcludingCurrentServiceDocument : liquidationRecord.NetAmount;
                                                  else
                                                      // totalLiquidation +=  jvDetail.Credit;
                                                      totalLiquidation += liquidationRecord.NetAmount > prePaymentVoucher.TotalAmount - totalLiquidatedExcludingCurrentServiceDocument ? prePaymentVoucher.TotalAmount - totalLiquidatedExcludingCurrentServiceDocument : liquidationRecord.NetAmount;

                                                  jvDetailPoco.Credit = totalLiquidation;
                                                  jvDetailPoco.Debit = 0;
                                                  //jvDetail.Save();
                                                  //jvDetail.Reload();

                                                  jvHeaderPoco.TotalAmount = Convert.ToDouble(totalLiquidation);
                                                  // jvHeader.Save();
                                                  // jvHeader.Reload();
                                                  // continue;
                                              }
                                              //if accounts is VAT input account
                                              if (jvDetail.AccountId == accSetup.VAT_InputId)
                                              {
                                                  // totalVAT_input += jvDetailPoco.Debit;
                                                  //continue;
                                              }
                                              //if accounts is  Purchases Trade account
                                              if (jvDetail.AccountId == accSetup.PurchasesTradeId)
                                              {
                                                  //check if check amount is less than total purchases amount                                                
                                                  if (prePaymentChk != null)
                                                  {
                                                      var testAmount = prePaymentChk.CheckAmount + (prePaymentVoucher.TotalAmount - (prepaymentBalance + prePaymentChk.CheckAmount));
                                                      if (testAmount < jvDetailPoco.Debit)
                                                      {
                                                          //set the liquidation amount to the check amount, if the check amount was changed
                                                          jvDetailPoco.Debit = prePaymentChk.CheckAmount - totalVAT_input;
                                                          //jvDetail.Save();
                                                          //jvDetail.Reload();
                                                      }
                                                      else
                                                      {
                                                          // set to actual liquidation amount which does not exceed the check amount
                                                          jvDetailPoco.Debit = liquidationRecord.NetAmount > prePaymentChk.CheckAmount - totalLiquidatedExcludingCurrentServiceDocument ? prePaymentChk.CheckAmount - totalLiquidatedExcludingCurrentServiceDocument : liquidationRecord.NetAmount;
                                                          jvDetailPoco.Debit -= totalVAT_input;
                                                          //jvDetail.Save();
                                                          //jvDetail.Reload();
                                                      }
                                                  }
                                                  else // means the prepayment voucher was not paid by check, and is probably a cash payment voucher (Cash Advance / fund Transfer)
                                                  {
                                                      // set to actual liquidation amount which does not exceed the total prepayment amount
                                                      jvDetailPoco.Debit = liquidationRecord.NetAmount > prePaymentVoucher.TotalAmount - totalLiquidatedExcludingCurrentServiceDocument ? prePaymentVoucher.TotalAmount - totalLiquidatedExcludingCurrentServiceDocument : liquidationRecord.NetAmount;
                                                      //jvDetail.Save();
                                                      //jvDetail.Reload();
                                                  }
                                                  //continue;
                                              }

                                              jvHeaderPoco.Detail.Add(jvDetailPoco);

                                          }

                                      }
                                      jvDetails.Dispose();
                                      jvDetails = null;
                                      //jvHeader = null;

                                  }
                              }


                              var updatedJVHeader = Globals.GenerateVoucher(jvHeaderPoco, session);

                          }

                      }
                  }

              }

              amountAvailableForLiquidation = prePaymentVoucher.TotalAmount - totalLiquidatedExcludingCurrentServiceDocument;

              //Get total prepayment amount paid
              if (prePaymentChk != null)
              {
                  amountAvailableForLiquidation = prePaymentChk.CheckAmount == prePaymentVoucher.TotalAmount ? prePaymentChk.CheckAmount - totalLiquidatedExcludingCurrentServiceDocument : prePaymentVoucher.TotalAmount - totalLiquidatedExcludingCurrentServiceDocument;

                  //assigned empty value to checknumber
                  if (prePaymentChk.CheckNumber == null)
                      prePaymentChk.CheckNumber = string.Empty;


                  //if prepayment voucher checked or already paid and check number is assigned
                  if (prePaymentVoucher.IsChecked || prePaymentVoucher.IsPaid || prePaymentVoucher.IsValidated || prePaymentChk.CheckNumber != string.Empty)
                  {
                      //excess of liquidation will be charged as A/P and bypass the liquidation
                      if (amountAvailableForLiquidation <= totalLiquidation && liquidationRecord.NetAmount > amountAvailableForLiquidation)
                      {
                          liquidationRecord.NetAmount -= totalLiquidation;
                          liquidationRecord.VatAmount -= totalVAT_input;
                          IsProceedLiquidation = false;
                          IsBypassLiquidation = true;
                          amountNotLiquidated = liquidationRecord.NetAmount - totalLiquidatedExcludingCurrentServiceDocument;
                          //MessageBox.Show("Amount for liquidation is greater than the check amount, excess will be charge to A / P");
                      }

                      else
                      {
                          //if total liquidation equals totalprepayment Paid...bypass the liquidation
                          if (totalLiquidation >= amountAvailableForLiquidation && totalLiquidation == (currentLiquidation == null ? liquidationRecord.NetAmount : currentLiquidation.TotalCostTaxIncluded))
                          {

                              liquidationRecord.NetAmount = 0;
                              IsProceedLiquidation = false;
                              IsBypassLiquidation = true;
                          }
                          //Proceed to Liquidation
                          else
                          {
                              IsProceedLiquidation = true;
                              IsBypassLiquidation = false;
                          }
                      }
                  }

                  //Cancel the prepayment voucher if no check number assigned and not yet cancelled already
                  else
                  {
                      if (!prePaymentVoucher.IsCancelled)
                      {
                          //cancel the prepayment voucher
                          Enterprise.Controls.xfrmVoucher.CancelVoucher(prePaymentVoucher, "Prepayment voucher was cancelled reason: not processed");
                          prePaymentVoucher.Reload();
                          IsPrepaymentVoucherCancelled = true;
                      }
                  }
              }
              //if not paid by check
              else
              {
                  //excess of liquidation will be charged as A/P and bypass the liquidation
                  if (amountAvailableForLiquidation <= totalLiquidation && liquidationRecord.NetAmount > amountAvailableForLiquidation)
                  {
                      liquidationRecord.NetAmount -= totalLiquidation;
                      liquidationRecord.VatAmount -= totalVAT_input;
                      IsProceedLiquidation = false;
                      IsBypassLiquidation = true;
                      //MessageBox.Show("Amount for liquidation is greater than the check amount, excess will be charge to A / P");
                  }

                  else
                  {
                      //if total liquidation equals totalprepayment Paid...bypass the liquidation
                      if (totalLiquidation >= amountAvailableForLiquidation && totalLiquidation == (currentLiquidation == null ? liquidationRecord.NetAmount : currentLiquidation.TotalCostTaxIncluded))
                      {
                          liquidationRecord.NetAmount = 0;
                          IsProceedLiquidation = false;
                          IsBypassLiquidation = true;
                      }
                      //Proceed to Liquidation
                      else
                      {
                          IsProceedLiquidation = true;
                          IsBypassLiquidation = false;
                      }
                  }
              }

              IsPrepaymentVoucherCancelled = prePaymentVoucher.IsCancelled;

          }

          //if proceed to Liquidation
          if (IsProceedLiquidation)
          {
              decimal totalCostTaxIncluded = Convert.ToDecimal(liquidationRecord.NetAmount) + Convert.ToDecimal(liquidationRecord.VatAmount);

              string apRemarks = string.Empty;

              if (totalCostTaxIncluded > 0)
                  if (apRemarks == string.Empty)
                      apRemarks = poDocInfo.DocNo + ": " + string.Format("{0:n2}", totalCostTaxIncluded);

              XPCollection vDetails = null;

              var docLog = new DocumentLog(session);

              decimal liquidationAmount = 0;

              if (currentLiquidation != null)
              {
                  if (!string.IsNullOrEmpty(currentLiquidation.LiquidationVoucherIds))
                  {
                      int[] liquidationVoucherIds = Array.ConvertAll(currentLiquidation.LiquidationVoucherIds.Split(','), int.Parse);
                      if (liquidationVoucherIds.Length > 0)
                      {
                          //      liquidationVoucherIds = liquidationVoucherIds.removeDuplicate();
                          //   if (liquidationVoucherIds.Length == 1)
                          var id = liquidationVoucherIds[0];
                          if (Convert.ToInt32(id) > 0)
                              vHeader = VoucherHeader.GetByVoucherId(Convert.ToInt32(id), session);
                      }
                  }

                  if (jvHeader != null && vHeader == null)
                  {
                      vHeader = jvHeader;
                  }
              }
              else
              {

                  //get liquidation by PO DoumentId and Stock Receipt DocumentId
                  jvLiquidation = JV_Liquidation.GetByReferenceDocumentIdAndServiceDocumentId(poDocInfo.DocumentId, stockReceipt.DocumentId, session);

                  if (jvLiquidation != null)
                      vHeader = VoucherHeader.GetByVoucherId((int)jvLiquidation.Liquidation_VoucherId, session);

              }

              //if liquidation voucher exists
              if (vHeader != null)
              {
                  var vHeaderPoco = XpoMapper<VoucherHeader, McREAD.GlobalClasses.cVoucher>.Map(source: vHeader);

                  vHeaderPoco.Detail = new List<McREAD.GlobalClasses.cVoucherDetail>();


                  //liquidationDocumentId = vHeader.DocumentId;

                  docLog = DocumentLog.GetByDocumentId(vHeader.DocumentId, session);

                  vDetails = VoucherDetail.GetByVoucherId(vHeader.VoucherId, session);

                  IsProceedLiquidation = true;
                  IsBypassLiquidation = false;

                  liquidationAmount = 0;

                  //total amount to be liquidated
                  for (int i = 0; i < vDetails.Count; i++)
                  {
                      VoucherDetail vdtl = vDetails[i] as VoucherDetail;

                      if (vdtl.AccountId == liquidationCreditSide)
                      {
                          liquidationAmount += vdtl.Credit;
                      }
                  }

                  if (totalLiquidation <= liquidationAmount || IsEditRR)
                  {

                  }
                  else
                  {
                      Enterprise.Controls.xfrmVoucher.CancelVoucher(vHeader, "Liquidation voucher exceeded Prepayment amount");
                      IsProceedLiquidation = false;
                  }


                  if (!prePaymentVoucher.IsCancelled && IsProceedLiquidation)
                  {
                      vHeaderPoco.TransactionId = liquidationRecord.RRLineInfo.TransactionId;
                      vHeaderPoco.TransactionDate = stockReceipt.TransactionDate;
                      vHeaderPoco.ProviderId = stockReceipt.ProviderId;
                      vHeaderPoco.Name = Provider.GetByProviderId((int)stockReceipt.ProviderId).ProviderName;
                      vHeaderPoco.DatePrepared = DateTime.Now;
                      vHeaderPoco.TotalAmount = Convert.ToDouble(currentLiquidation != null ? currentLiquidation.TotalCostTaxIncluded : liquidationRecord.NetAmount);
                      vHeaderPoco.HostBranchId = Convert.ToInt32(docLog.HostBranchId);
                      vHeaderPoco.IsValidated = prePaymentVoucher.IsApproved || prePaymentVoucher.IsChecked || prePaymentVoucher.IsPaid;
                      vHeaderPoco.CostCenterId = prePaymentVoucher.CostCenterId;                     
                  }
                  else
                  {
                      if (!vHeader.IsCancelled)
                      {
                          Enterprise.Controls.xfrmVoucher.CancelVoucher(vHeader, "Liquidation JV was cancelled because the prepayment voucher was cancelled");
                          vHeader.Reload();
                      }
                      if (!IsProceedLiquidation && !vHeader.IsCancelled)
                      {
                          Enterprise.Controls.xfrmVoucher.CancelVoucher(vHeader, "Liquidation JV was cancelled because the prepayment amount was exceeded");
                          vHeader.Reload();
                      }
                  }

                  if (prePaymentChk != null)
                  {
                      if (prePaymentChk.CheckNumber == null)
                          prePaymentChk.CheckNumber = string.Empty;

                      if (!prePaymentVoucher.IsCancelled || prePaymentChk.CheckNumber != string.Empty)
                      {
                          vHeader.Particulars = "Stock Receipt: " + rrDocInfo.DocNo + "/" + rrDocInfo.ReferenceDoc + ", Liquidation to prepayment made to " + poDocInfo.DocNo + ", " + ppDocInfo.DocNo + " Bank: " + prePaymentChk.PayingBank + ", Check Amount: " + prePaymentChk.CheckAmount.ToString("N2");
                          if (prePaymentChk.CheckNumber != null)
                              vHeader.Particulars += " w/ CN#: " + (prePaymentChk.CheckNumber != null ? prePaymentChk.CheckNumber.Trim() : "") + ", CheckDate: " + prePaymentChk.CheckDate.ToString("dddd, dd MMMM yyyy");
                          if (currentLiquidation != null)
                              vHeader.Particulars += " Details: " + currentLiquidation.ItemDescription;
                      }
                      else
                      {
                          IsPrepaymentVoucherCancelled = true;
                          vHeader.Particulars = "Stock Receipt:" + rrDocInfo.DocNo + "/" + rrDocInfo.ReferenceDoc;
                      }
                  }
                  else
                  {
                      IsPrepaymentVoucherCancelled = true;
                      vHeader.Particulars = "Stock Receipt:" + rrDocInfo.DocNo + "/" + rrDocInfo.ReferenceDoc;
                  }
                  //   }
                  //  else
                  //      vHeader.Particulars = "Stock Receipt:" + rrDocLog.DocNo + "/" + rrDocLog.ReferenceDoc;


                  decimal LiquidationVATAmount = 0;
                  if (!IsPrepaymentVoucherCancelled && IsProceedLiquidation)
                  {
                      // vHeader.IsValidated = vHeader.IsApproved;
                      vHeader.IsCancelled = false;
                      vHeader.PreparedBy = Enterprise.Controls.Globals.LoggedPersonnel.Fullname;
                      if (stockReceipt.ReferenceDoc != null)
                          vHeader.DocReference = stockReceipt.ReferenceDoc.Trim();

                      vHeaderPoco.DocReference += (vHeader.DocReference == string.Empty ? "" : " / ") + rrDocInfo.DocNo;
                      //vHeader.Save();
                      //vHeader.Reload();

                      vDetails = VoucherDetail.GetByVoucherId(vHeader.VoucherId, session);
                      decimal vat_Input = liquidationRecord.VatAmount;

                      bool isNoVAT = true;
                      foreach (VoucherDetail voucherDetail in vDetails)
                      {

                          var vDetailPoco = XpoMapper<VoucherDetail, McREAD.GlobalClasses.cVoucherDetail>.Map(source: voucherDetail);

                          if (voucherDetail.AccountId == accSetup.PurchasesTradeId)
                          {
                              vDetailPoco.TransactionDate = vHeader.TransactionDate;
                              vDetailPoco.ProviderId = vHeader.ProviderId;
                              vDetailPoco.IsCancelled = false;
                              vDetailPoco.Debit = Convert.ToDecimal(currentLiquidation != null ? currentLiquidation.TotalCostTaxIncluded : liquidationRecord.NetAmount) - Convert.ToDecimal(currentLiquidation != null ? currentLiquidation.VAT_InputAmount : liquidationRecord.VatAmount);
                              vDetailPoco.Credit = 0;
                              vDetailPoco.AccountId = accSetup.PurchasesTradeId;
                              //voucherDetail.Save();
                              //voucherDetail.Reload();
                          }

                          if (voucherDetail.AccountId == accSetup.VAT_InputId)
                          {
                              isNoVAT = false;

                              vDetailPoco.Credit = 0;
                              vDetailPoco.Debit = Convert.ToDecimal(currentLiquidation != null ? currentLiquidation.VAT_InputAmount : liquidationRecord.VatAmount);
                              vDetailPoco.ProviderId = vHeader.ProviderId;
                              //voucherDetail.Save();
                              //voucherDetail.Reload();
                              liquidationRecord.VatAmount -= voucherDetail.Debit;

                              // LiquidationVATAmount = vat_Input;
                          }

                          if (voucherDetail.AccountId == liquidationCreditSide)
                          {
                              vDetailPoco.Credit = Convert.ToDecimal(Math.Min(prePaymentChk.CheckAmount, currentLiquidation != null ? currentLiquidation.TotalCostTaxIncluded : liquidationRecord.NetAmount));
                              vDetailPoco.ProviderId = vHeader.ProviderId;
                              //voucherDetail.Save();
                              //voucherDetail.Reload();

                              liquidationRecord.NetAmount -= voucherDetail.Credit;
                              // LiquidationAmount = voucherDetail.Credit;
                          }
                          vHeaderPoco.Detail.Add(vDetailPoco);
                      }

                      if (isNoVAT && vat_Input > 0)
                      {
                          McREAD.GlobalClasses.cVoucherDetail voucherDetail = new McREAD.GlobalClasses.cVoucherDetail();
                          voucherDetail.VoucherId = vHeader.VoucherId;
                          voucherDetail.AccountId = (int)accSetup.VAT_InputId;
                          voucherDetail.TransactionDate = vHeader.TransactionDate;
                          voucherDetail.Credit = 0;
                          voucherDetail.Debit = Convert.ToDecimal(currentLiquidation != null ? currentLiquidation.VAT_InputAmount : liquidationRecord.VatAmount);
                          voucherDetail.ProviderId = vHeader.ProviderId;
                          //voucherDetail.Save();
                          //voucherDetail.Reload();
                          LiquidationVATAmount = vat_Input;

                          liquidationRecord.VatAmount -= voucherDetail.Debit;
                          vHeaderPoco.Detail.Add(voucherDetail);
                      }

                      vHeader = Globals.GenerateVoucher(voucherStruct: vHeaderPoco, session: session);

                      //Globals.UpdateSubsidiaryLedgers(vHeader.VoucherId);

                  }
                  else
                  {
                      if (!vHeader.IsCancelled)
                      {
                          Enterprise.Controls.xfrmVoucher.CancelVoucher(vHeader, "Prepayment voucher was cancelled");
                          vHeader.Reload();
                          IsPrepaymentVoucherCancelled = true;
                      }
                  }
              }
              //if there is no liquidation voucher assigned and prepayment is not cancelled, liquidate
              else
              {
                  if (!IsPrepaymentVoucherCancelled)
                  {
                      VoucherHeader liquidationVoucher = null;

                      McREAD.GlobalClasses.cVoucher voucherHeader = new McREAD.GlobalClasses.cVoucher();

                      voucherHeader.DocCode = Enterprise.Controls.DocumentTypeCodes.GeneralJournalDocumentCode;

                      voucherHeader.TransactionDate = stockReceipt.TransactionDate;
                      voucherHeader.ProviderId = stockReceipt.ProviderId;
                      voucherHeader.TotalAmount = Convert.ToDouble(liquidationRecord.NetAmount + liquidationRecord.VatAmount); // currentLiquidation != null ? currentLiquidation.TotalCostTaxIncluded : AmountToBeLiquidated;
                      voucherHeader.HostBranchId = (int) DocumentLog.GetByDocumentId((int)prePaymentVoucher.DocumentId).HostBranchId;
                      voucherHeader.CostCenterId = prePaymentVoucher.CostCenterId;
                      voucherHeader.IsValidate = prePaymentVoucher.IsPaid || prePaymentVoucher.IsChecked || prePaymentVoucher.IsApproved || prePaymentVoucher.IsValidated;

                      string ppChkDetails = string.Empty;
                      if (prePaymentChk != null)
                      {
                          ppChkDetails = $"Bank: {prePaymentChk.PayingBank}, Check Amount:" + prePaymentChk.CheckAmount.ToString("N2");
                          if (prePaymentChk.CheckNumber != null)
                              ppChkDetails += " w/ CN#: " + (prePaymentChk.CheckNumber != null ? prePaymentChk.CheckNumber.Trim() : "") + ", CheckDate: " + prePaymentChk.CheckDate.ToString("dddd, dd MMMM yyyy");
                      }

                      voucherHeader.Particulars = $"Stock Receipt: {rrDocInfo.DocNo} / {rrDocInfo.ReferenceDoc}, Liquidation to prepayment made to {poDocInfo.DocNo}, {ppDocInfo.DocNo} {ppChkDetails}";

                      if (currentLiquidation != null)
                          voucherHeader.Particulars += " Details: " + currentLiquidation.ItemDescription;

                      if (explanation != string.Empty)
                      {
                          voucherHeader.Particulars = voucherHeader.Particulars.RemoveFrom(" | Previous Liquidations:");
                          voucherHeader.Particulars += $" | Previous Liquidations: {explanation}";
                      }

                      voucherHeader.IsCancelled = false;

                      if (stockReceipt.ReferenceDoc != null)
                          voucherHeader.DocReference = stockReceipt.ReferenceDoc.Trim();

                      voucherHeader.DocReference += " / " + rrDocInfo.DocNo;

                      var voucherDetails = new List<McREAD.GlobalClasses.cVoucherDetail>();

                      McREAD.GlobalClasses.cVoucherDetail voucherDetailDebit = new McREAD.GlobalClasses.cVoucherDetail();
                      McREAD.GlobalClasses.cVoucherDetail voucherDetailDebitVAT = new McREAD.GlobalClasses.cVoucherDetail();
                      McREAD.GlobalClasses.cVoucherDetail voucherDetailCredit = new McREAD.GlobalClasses.cVoucherDetail();

                      //liquidate the purchases trade account
                      voucherDetailDebit.VoucherId = voucherHeader.VoucherId;
                      voucherDetailDebit.TransactionDate = voucherHeader.TransactionDate;
                      voucherDetailDebit.ProviderId = voucherHeader.ProviderId;
                      voucherDetailDebit.IsCancelled = false;
                      voucherDetailDebit.Debit = liquidationRecord.NetAmount;
                      voucherDetailDebit.Credit = 0;
                      voucherDetailDebit.AccountId = accSetup.PurchasesTradeId;
                      voucherDetailDebit.SetSubsidiaryEntity(accountId: voucherDetailDebit.AccountId, branchId: Enterprise.Controls.Globals.DefaultBranch.BranchId);
                      voucherDetails.Add(voucherDetailDebit);

                      if (Convert.ToDecimal(currentLiquidation != null ? currentLiquidation.VAT_InputAmount : liquidationRecord.VatAmount) > 0)
                      {
                          voucherDetailDebitVAT.VoucherDetailId = 0;
                          voucherDetailDebitVAT.Credit = 0;
                          voucherDetailDebitVAT.Debit = liquidationRecord.VatAmount;

                          //voucherDetailDebitVAT.Debit = Convert.ToDecimal(currentLiquidation != null ? currentLiquidation.VAT_InputAmount : liquidationRecord.VatAmount);
                          voucherDetailDebitVAT.AccountId = (int)accSetup.VAT_InputId;
                          voucherDetailDebitVAT.ProviderId = voucherHeader.ProviderId;
                          voucherDetails.Add(voucherDetailDebitVAT);
                      }

                      if (liquidationCreditSide > 0)
                      {
                          voucherDetailCredit.VoucherDetailId = 0;
                          voucherDetailCredit.Debit = 0;

                          voucherDetailCredit.AccountId = liquidationCreditSide;
                          voucherDetailCredit.SetSubsidiaryEntity(accountId: voucherDetailCredit.AccountId,
                               contactId: voucherHeader.ContactId,
                      customerId: voucherHeader.CustomerId,
                      providerId: voucherHeader.ProviderId,
                      personnelId: voucherHeader.PersonnelId,
                      clientId: voucherHeader.ClientId,
                      branchId: voucherHeader.BranchId,
                      subsidiaryAccountId: voucherHeader.SubsidiaryAccountId,
                      memberId: voucherHeader.MemberId,
                      departmentId: voucherHeader.DepartmentId,
                      divisionId: voucherHeader.DivisionId,
                      sectionId: voucherHeader.SectionId);

                          voucherDetailCredit.Credit = liquidationRecord.NetAmount + liquidationRecord.VatAmount;
                          //voucherDetailCredit.Credit = Convert.ToDecimal(Math.Min(prePaymentChk.CheckAmount, currentLiquidation != null ? currentLiquidation.TotalCostTaxIncluded : liquidationRecord.NetAmount));
                          voucherDetails.Add(voucherDetailCredit);
                      }

                      voucherHeader.Detail = voucherDetails;

                      liquidationVoucher = Globals.GenerateVoucher(voucherStruct: voucherHeader, session: session);

                      //Save JVLiquadation
                      jvLiquidation = JV_Liquidation.GetByLiquidationVoucherId(liquidationVoucherId: liquidationVoucher.VoucherId, session: session);

                      if (jvLiquidation == null)
                          jvLiquidation = new JV_Liquidation(session);

                      jvLiquidation.ReferenceDocumentId = poDocInfo.DocumentId; //PO that contains the voucher number of supplier advance
                      jvLiquidation.ReferenceServiceDocumentId = stockReceipt.DocumentId;
                      jvLiquidation.Mother_VoucherId = prePaymentVoucher.VoucherId; //supplier advance voucher

                      jvLiquidation.Liquidation_VoucherId = (liquidationVoucher != null ? liquidationVoucher.VoucherId : 0); //liquidation voucher

                      if (currentLiquidation != null)
                      {
                          int[] Detailds = Array.ConvertAll(currentLiquidation.StockReceiptDetailIds.Split(','), int.Parse);
                          foreach (int detailId in Detailds)
                          {
                              if (detailId > 0)
                                  jvLiquidation.UpdateReferenceServiceDetailIds(detailId);
                          }
                      }

                      jvLiquidation.Save();
                      jvLiquidation.Reload();

                      //  AmountToBeLiquidated -= liquidationVoucher.TotalAmount;

                      //if (liquidationVoucher != null)
                      //    liquidationDocumentId = liquidationVoucher.DocumentId;


                  }


              }
          }

          return vHeader;
      }

      /*==========================================================================================================================
       *  Create or Update Accounts Payable Voucher for Liquidation
       *==========================================================================================================================


      public bool AddAccountsPayable(LiquidationRecord liquidationRecord, decimal VATInputAmount, decimal DiscountAmount, int hostBranchId, ref int? AP_VoucherId, ref Globals.AccountTransactionDetails liquidationTransactionAccount, string poReferenceNumbers = null, string apRemarks = null, string vAT_InputRemarks = null, string apDetails = null, int? costCenterId = null, Decimal freightInAmount = 0, Session session = null)
      {
         StockReceipt stockReceipt = StockReceipt.GetByStockReceiptId(liquidationRecord.StockReceiptId);

          DocumentInfoView rrDocLog = DocumentInfoView.GetByDocumentId(stockReceipt.DocumentId);

          DocumentInfoView poDocLog = DocumentInfoView.GetByDocumentId(liquidationRecord.PurchaseOrderId);

          CompanyAccountingSetup accSetup = CompanyAccountingSetup.GetByBranchId(hostBranchId);

          Enterprise.Controls.APParameter app = new Enterprise.Controls.APParameter();
          app.HostBranchId = hostBranchId;
          app.APAccountId = accSetup.PurchasesTradeId;
          app.APConfig = AccountsPayableConfig.GetByDebitAccountId(Convert.ToInt32(app.APAccountId), session: session);

          app.CostCenterId = costCenterId == 0 ? null : costCenterId;
          app.ServiceDocumentId = stockReceipt.DocumentId;

          if (poDocLog != null)
              if (poDocLog.DocumentId > 0)
                  app.ReferenceDocumentId = poDocLog.DocumentId;


          if (AP_VoucherId != null)
              app.DocumentId = VoucherHeader.GetByVoucherId(Convert.ToInt32(AP_VoucherId)).DocumentId;
          else
          {
              if (stockReceipt.AP_VoucherIds != null)
              {
                  int[] nums = Array.ConvertAll(stockReceipt.AP_VoucherIds.Split(','), int.Parse);
                  if (nums.Length > 0)
                  {
                      foreach (int n in nums)
                      {
                          var vHead = VoucherHeader.GetByVoucherId(Convert.ToInt32(n));
                          if (vHead != null)
                          {
                              if (!vHead.IsCancelled)
                                  if (vHead.HostBranchId == app.HostBranchId && vHead.CostCenterId == app.CostCenterId)
                                  {
                                      //if the same supplier, do not cancel
                                      if (vHead.ProviderId == app.ProviderId)
                                          app.DocumentId = vHead.DocumentId;

                                      //if different supplier, cancel existing AP voucher
                                      else
                                      {
                                          //  Enterprise.Controls.Globals.DefaultDatabaseConnectionProvider.ExplicitBeginTransaction();
                                          //  Enterprise.Controls.Globals.ExplicitTransactionIsInProgress = true;
                                          var xxfrm = new McREAD.Utilities.xtraForm();

                                          xxfrm.ShowWaitForm();
                                          xxfrm.SetWaitFormCaption("Cancelling " + vHead.VoucherNumber + "...");
                                          xxfrm.SetWaitFormDescription("Cancelling " + Convert.ToString(vHead.VoucherNumber) + " entry...");

                                          //VoucherHead.DisApprove(this.Tag as Personnel);
                                          DocumentInfoView voucherDocInfo = DocumentInfoView.GetByDocumentId(vHead.DocumentId, session);
                                          vHead.Particulars = "*** CANCELLED: Reason: supplier was changed to " + this.SourceEntityName + "..." + vHead.Particulars;
                                          vHead.CancelEntry(Enterprise.Controls.Globals.LoggedPersonnel);
                                          Globals.UpdateSubsidiaryLedgers(vHead.VoucherId);


                                          //UpdateSubsidiaryLedgers(vHead.VoucherId, Enterprise.Controls.Globals.LoggedPersonnel);
                                          // CancelSpecialSubsidiary(vHead);
                                          //vHead.Save();

                                          TransactionLog transLog = new TransactionLog();
                                          transLog.GetTransactionLogId(Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId), DateTime.Now, Convert.ToString(Convert.ToString(vHead.VoucherNumber)) + "  " + Convert.ToString(vHead.Name), "Cancelled " + voucherDocInfo.DocNo, hostBranch: Enterprise.Controls.Globals.DefaultBranch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: vHead.DocumentId);

                                          //check if voucher cancelled is prepayment
                                          var po = PurchaseOrder.GetByPrepaymentCheckVoucherDocumentId(vHead.DocumentId, session);

                                          if (po != null)
                                          {
                                              DocumentInfoView poDocInfo = DocumentInfoView.GetByDocumentId(po.DocumentId, session);
                                              po.PrepaymentAmount = 0;
                                              po.CheckVoucherDocumentId = null;
                                              po.UpdateCheckVoucherDocumentIds(voucherDocInfo.DocumentId, isRemove: true);
                                              po.Save();
                                              transLog.GetTransactionLogId(Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId), DateTime.Now, "Remove prepayment CV from " + Convert.ToString(poDocInfo.DocNo) + "  Re:" + Convert.ToString(voucherDocInfo.DocNo), "Cancelled " + voucherDocInfo.DocNo, hostBranch: Enterprise.Controls.Globals.DefaultBranch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: po.DocumentId);
                                          }
                                          // retval = true;
                                          //   Enterprise.Controls.Globals.DefaultDatabaseConnectionProvider.ExplicitCommitTransaction();
                                          //   Enterprise.Controls.Globals.ExplicitTransactionIsInProgress = false;

                                          xxfrm.CloseWaitForm();
                                          //  MessageBox.Show("Cancel Operation Completed Succesfully.");
                                          xxfrm.Dispose();
                                          xxfrm = null;
                                          app.DocumentId = null;
                                          app.IsDoNotCheckForDuplicates = true;
                                      }

                                  }
                                  else
                                  {
                                      if (vHead.Particulars.Contains(apDetails))
                                      {
                                          var xxfrm = new McREAD.Utilities.xtraForm();

                                          xxfrm.ShowWaitForm();
                                          xxfrm.SetWaitFormCaption("Cancelling " + vHead.VoucherNumber + "...");
                                          xxfrm.SetWaitFormDescription("Cancelling " + Convert.ToString(vHead.VoucherNumber) + " entry...");

                                          //VoucherHead.DisApprove(this.Tag as Personnel);
                                          DocumentInfoView voucherDocInfo = DocumentInfoView.GetByDocumentId(vHead.DocumentId, session);
                                          vHead.Particulars = "*** CANCELLED: Reason: wrong host branch or cost center " + this.SourceEntityName + "..." + vHead.Particulars;
                                          vHead.CancelEntry(Enterprise.Controls.Globals.LoggedPersonnel);
                                          Globals.UpdateSubsidiaryLedgers(vHead.VoucherId);

                                      }

                                  }
                          }
                      }
                  }

              }
          }

          if (apRemarks != string.Empty)
              app.AP_Remarks = apRemarks;

          if (vAT_InputRemarks != string.Empty)
              app.VAT_InputRemarks = vAT_InputRemarks;

          // app.ProviderId = this.ProviderId;

          if (this.ProviderId != null)
              app.ProviderId = this.ProviderId == 0 ? null : this.ProviderId;
          if (this.CustomerId != null)
              app.CustomerId = this.CustomerId;
          if (this.ContactId != null)
              app.ContactId = this.ContactId;
          if (this.PersonnelId != null)
              app.PersonnelId = this.PersonnelId;
          if (this.MemberId != null)
              app.MemberId = this.MemberId;
          if (this.Branch != null)
              app.BranchId = this.BranchId;
          if (this.DepartmentId != null)
              app.DepartmentId = this.DepartmentId;
          if (this.DivisionId != null)
              app.DivisionId = this.DivisionId;
          if (this.SectionId != null)
              app.SectionId = this.SectionId;
          if (this.SubsidiaryAccountId > 0)
              app.SubsidiaryAccountId = this.SubsidiaryAccountId;

          app.VATInputAccountId = (int)accSetup.VAT_InputId;
          if (VATInputAmount > 0)
          {
              app.VATInputAmount = VATInputAmount;
          }

          app.DiscountAccountId = (int)accSetup.PurchaseDiscountsId;
          if (DiscountAmount > 0)
          {
              app.Discount = DiscountAmount;
          }

          app.FreightInAccountId = (int)accSetup.FreightHandlingChargesId;
          app.FreightInHandlingPayableAccountId = (int)accSetup.FreightHandlingPayableId;
          if (freightInAmount > 0)
          {
              app.FreightInAmount = freightInAmount;
          }

          //if (this.POHeader != null)
          //{
          //    if (this.POHeader.CheckVoucherDocumentId != null)
          //    {
          //        app.PrePaymentVoucherId = prePaymentVoucher.VoucherId;
          //        app.PrePaymentAmount = this.POHeader.PrepaymentAmount;
          //        app.PrepaymentAccountId = accSetup.AdvancesToSupplierId;
          //    }
          //}
          //app.Provider = this.xctlSupplierHeader1.provider;

          app.IsBeginningBalance = false;

          //if (this.ReferenceDoc != null)
          //{
          //    app.ReferenceDoc = Convert.ToString(this.ReferenceDoc).Trim();
          //    app.ReferenceDoc += " / " +rrDocLog.DocNo;
          //}
          //else

          app.ReferenceDoc = rrDocLog.DocNo; // + ( poDocLog!=null ? ", " + poDocLog.DocNo: string.Empty);

          //if (poReferenceNumbers != null)
          //    app.ReferenceDoc += ", " + poReferenceNumbers;

          if (poDocLog != null)
          {
              app.ReferenceDoc2 = poDocLog.DocNo;
          }

          string sourceEntity = string.Empty;
          //  if (poReferenceNumbers != string.Empty)
          if (DRdocInfo != null)
              sourceEntity = $"{DRdocInfo.BranchCode} as per {DRdocInfo.DocNo}";

          if (!string.IsNullOrEmpty(app.AP_Remarks))
              app.Particulars = $"{app.AP_Remarks}, Stock Receipt  from {sourceEntity} {poReferenceNumbers} , {app.ReferenceDoc}";
          else
              app.Particulars = $"Stock Receipt from {sourceEntity} {poReferenceNumbers} , {app.ReferenceDoc}";
          //  else
          //     app.Particulars = "Stock Receipt " + app.ReferenceDoc + (poDocLog != null ? ", " + poDocLog.DocNo : string.Empty);

          app.Particulars += (apDetails != null ? ", Details: " + apDetails : string.Empty);

          app.TotalAmount = Convert.ToDouble(liquidationRecord.NetAmount) - Convert.ToDouble(app.VATInputAmount);
          app.DueDate = this.DueDate;
          app.TransactionDate = stockReceipt.TransactionDate;
          app.SessionUser = Enterprise.Controls.Globals.LoggedPersonnel;
          app.RRTransactionId = this.TransactionId;

          if (liquidationTransactionAccount != null)
              app.LiquidationAccountDetails = liquidationTransactionAccount;

          //  app.APTradeConfig = app.APTradeConfig.GetByDebitAccountId(Convert.ToInt32(app.APAccountId));

          Enterprise.Controls.xctlAPEntry apt = new Enterprise.Controls.xctlAPEntry();

          int? liquidationVoucherId = null;

          VoucherHeader apvHeader = apt.SaveAPTradeEntry(liquidationVoucherId: out liquidationVoucherId, app: app);

          if (app.LiquidationAccountDetails != null)
              app.LiquidationAccountDetails.LiquidationVoucherId = liquidationVoucherId;

          apt = null;
          app = null;

          //iSave.Enabled = false;
          if (apvHeader != null)
          {
              stockReceipt.AP_VoucherId = null;
              stockReceipt.UpdateAP_VoucherIds(apvHeader.VoucherId);

              AP_VoucherId = apvHeader.VoucherId;

              // stockReceipt.Save();
              // stockReceipt.Reload();
          }
          return true;
      }




      public void LiquidateReceiptAcrossAdvances( StockReceipt rr,  PurchaseOrderAdvanceState poState,  decimal netAmount,  decimal vatAmount)
      {
          decimal remaining = netAmount + vatAmount;

          var advances = poState.TotalAdvance;

          foreach (var adv in poState.Prepayments)
          {
              if (remaining <= 0)
                  break;

              decimal liquidate = Math.Min(remaining, adv.Available);

              CreateOrUpdateLiquidationJV(
                  rr,
                  poState.StockReceiptCostingInfo,
                  adv.PrepaymentVoucher,
                  liquidate,
                  vatAmount
              );

              remaining -= liquidate;
              adv.AlreadyLiquidated += liquidate;
          }

          if (remaining > 0)
          {
             // CreateAccountsPayable(rr, poState, remaining);
          }
      }

      public void LiquidateStockReceipt(
    StockReceipt rr,
    PurchaseOrderAdvanceState poState,
    decimal netAmount,
    decimal vatAmount)
      {
          decimal remainingNet = netAmount;
          decimal remainingVAT = vatAmount;

          var advances = poState.Prepayments;

          foreach (var adv in advances)
          {
              if (remainingNet <= 0)
                  break;

              decimal liquidatable = Math.Min(adv.Available, remainingNet + remainingVAT);

              CreateOrUpdateLiquidationJV(
                  rr,
                  poState.StockReceiptCostingInfo,
                  adv.PrepaymentVoucher,
                  liquidatable,
                  remainingVAT
              );

              remainingNet -= liquidatable;
              adv.AlreadyLiquidated += liquidatable;
          }

          // Anything left becomes A/P
          if (remainingNet > 0 || remainingVAT > 0)
          {
              CreateAccountsPayable(rr, poState, remainingNet, remainingVAT);
          }
      }

      public void CreateOrUpdateLiquidationJV(StockReceipt rr, PurchaseOrder po, VoucherHeader prepaymentVoucher, decimal liquidationAmount, decimal vatAmount, Session session = null)
      {
          JV_Liquidation existing = JV_Liquidation.GetByReferenceDocumentIdAndServiceDocumentId(
              po.DocumentId,
              rr.DocumentId,
              session);

          McREAD.GlobalClasses.cVoucher jv;

          if (existing != null)
          {
              var voucherHeader = VoucherHeader.GetByVoucherId(VoucherHeaderId: (int)existing.Liquidation_VoucherId, session: session);

              var voucherDetails = VoucherDetail.GetByVoucherId(voucherHeader.VoucherId, session: session);

              bool isVATInputAccountExist = false;
              bool isAPDebitAccountExist = false;
              bool isAPAccountExist = false;
              bool isDiscountAccountExist = false;
              bool isAPCreditAccountExist = false;
              bool isRetainFreight = false;
              bool isRetainVAT = false;
              bool isFreightInAccountExist = false;
              bool isFreightInAccountAPExist = false;

              if (voucherDetails != null)
              {
                  foreach (VoucherDetail vDetail in voucherDetails)
                  {
                      if (app.VATInputAccountId != null)
                      {
                          if (vDetail.AccountId == (int)app.VATInputAccountId)
                          {
                              isVATInputAccountExist = true;
                              continue;
                          }
                      }

                      if (app.APConfig != null)
                      {
                          if (vDetail.AccountId == app.APConfig.DebitAccountId)
                          {
                              isAPDebitAccountExist = true;

                              if (Enterprise.Controls.Globals.CompanyAccountSetup.FreightHandlingChargesId == app.APConfig.DebitAccountId)
                              {
                                  isFreightInAccountExist = true;
                              }

                              continue;
                          }

                          if (vDetail.AccountId == app.APConfig.CreditAccountId)
                          {
                              isAPCreditAccountExist = true;

                              if (Enterprise.Controls.Globals.CompanyAccountSetup.FreightHandlingPayableId == app.APConfig.CreditAccountId)
                                  isFreightInAccountAPExist = true;

                              continue;

                          }
                      }

                      if (app.DiscountAccountId != null)
                      {
                          if (vDetail.AccountId == app.DiscountAccountId)
                          {
                              isDiscountAccountExist = true;
                              continue;
                          }
                      }


                      if (Enterprise.Controls.Globals.CompanyAccountSetup.FreightHandlingPayableId != null)
                      {
                          if (vDetail.AccountId == Enterprise.Controls.Globals.CompanyAccountSetup.FreightHandlingPayableId)
                          {
                              isFreightInAccountAPExist = true;
                              continue;
                          }
                      }

                      if (Enterprise.Controls.Globals.CompanyAccountSetup.FreightHandlingChargesId != null)
                      {
                          if (vDetail.AccountId == Enterprise.Controls.Globals.CompanyAccountSetup.FreightHandlingChargesId)
                          {
                              isFreightInAccountExist = true;
                              continue;
                          }
                      }
                  }

                  foreach (VoucherDetail vDetail in voucherDetails)
                  {
                      vDetailPoco = XpoMapper<VoucherDetail, McREAD.GlobalClasses.cVoucherDetail>.Map(source: vDetail);


                      if (Enterprise.Controls.Globals.CompanyAccountSetup.FreightHandlingChargesId != null)
                      {
                          if (vDetail.AccountId == Enterprise.Controls.Globals.CompanyAccountSetup.FreightHandlingChargesId)
                          {
                              //vDetailPoco.VoucherId = voucherHeader.VoucherId;

                              #region "Entity Assignments"
                              if (voucher.ProviderId != null)
                                  if (voucher.ProviderId > 0)
                                  {
                                      vDetailPoco.ProviderId = voucher.ProviderId;

                                  }
                              if (voucher.CustomerId != null)
                                  if (voucher.CustomerId > 0)
                                  {
                                      vDetailPoco.CustomerId = voucher.CustomerId;
                                  }
                              if (voucher.ContactId != null)
                                  if (voucher.ContactId > 0)
                                  {
                                      vDetailPoco.ContactId = voucher.ContactId;

                                  }
                              if (voucher.ClientId != null)
                                  if (voucher.ContactId > 0)
                                  {
                                      vDetailPoco.ClientId = voucher.ClientId;
                                  }

                              if (voucher.PersonnelId != null)
                                  if (voucher.PersonnelId > 0)
                                  {
                                      vDetailPoco.PersonnelId = voucher.PersonnelId;
                                  }

                              if (voucher.MemberId != null)
                                  if (voucher.MemberId > 0)
                                  {
                                      vDetailPoco.MemberId = voucher.MemberId;
                                  }

                              if (voucher.BranchId != null)
                                  if (voucher.BranchId > 0)
                                  {
                                      vDetailPoco.BranchId = voucher.BranchId;

                                  }
                              if (voucher.SubsidiaryAccountId != null)
                                  if (voucher.SubsidiaryAccountId > 0)
                                  {
                                      vDetailPoco.SubsidiaryAccountId = (int)voucher.SubsidiaryAccountId;
                                  }

                              if (voucher.DepartmentId != null)
                                  if (voucher.DepartmentId > 0)
                                  {
                                      vDetailPoco.DepartmentId = voucher.DepartmentId;
                                  }

                              if (voucher.DivisionId != null)
                                  if (voucher.DivisionId > 0)
                                  {
                                      vDetailPoco.DivisionId = voucher.DivisionId;
                                  }
                              if (voucher.SectionId != null)
                                  if (voucher.SectionId > 0)
                                  {
                                      vDetailPoco.SectionId = voucher.SectionId;
                                  }
                              #endregion "Entity Assignments"

                              vDetailPoco.PreviousCredit = 0;
                              vDetailPoco.Credit = 0;
                              vDetailPoco.PreviousDebit = vDetail.Debit;
                              vDetailPoco.Debit = Convert.ToDecimal(app.FreightInAmount);

                              if (vDetailPoco.PreviousDebit != vDetailPoco.Debit && vDetailPoco.PreviousDebit > 0)
                              {
                                  vDetail.Remarks += $"VD#{vDetailPoco.VoucherDetailId} : (Adjusted Freight In from {vDetailPoco.PreviousDebit.ToString("N2")} to {vDetailPoco.Debit.ToString("N2")})";
                              }
                              voucher.Detail.Add(vDetailPoco);
                              continue;
                          }
                      }

                      if (app.VATInputAccountId != null)
                      {
                          if (vDetail.AccountId == (int)app.VATInputAccountId && isVATInputAccountExist)
                          {

                              #region "Entity Assignments"
                              if (voucher.ProviderId != null)
                                  if (voucher.ProviderId > 0)
                                  {
                                      vDetailPoco.ProviderId = voucher.ProviderId;

                                  }
                              if (voucher.CustomerId != null)
                                  if (voucher.CustomerId > 0)
                                  {
                                      vDetailPoco.CustomerId = voucher.CustomerId;
                                  }
                              if (voucher.ContactId != null)
                                  if (voucher.ContactId > 0)
                                  {
                                      vDetailPoco.ContactId = voucher.ContactId;

                                  }
                              if (voucher.ClientId != null)
                                  if (voucher.ContactId > 0)
                                  {
                                      vDetailPoco.ClientId = voucher.ClientId;
                                  }

                              if (voucher.PersonnelId != null)
                                  if (voucher.PersonnelId > 0)
                                  {
                                      vDetailPoco.PersonnelId = voucher.PersonnelId;
                                  }

                              if (voucher.MemberId != null)
                                  if (voucher.MemberId > 0)
                                  {
                                      vDetailPoco.MemberId = voucher.MemberId;
                                  }

                              if (voucher.BranchId != null)
                                  if (voucher.BranchId > 0)
                                  {
                                      vDetailPoco.BranchId = voucher.BranchId;

                                  }
                              if (voucher.SubsidiaryAccountId != null)
                                  if (voucher.SubsidiaryAccountId > 0)
                                  {
                                      vDetailPoco.SubsidiaryAccountId = (int)voucher.SubsidiaryAccountId;
                                  }

                              if (voucher.DepartmentId != null)
                                  if (voucher.DepartmentId > 0)
                                  {
                                      vDetailPoco.DepartmentId = voucher.DepartmentId;
                                  }

                              if (voucher.DivisionId != null)
                                  if (voucher.DivisionId > 0)
                                  {
                                      vDetailPoco.DivisionId = voucher.DivisionId;
                                  }
                              if (voucher.SectionId != null)
                                  if (voucher.SectionId > 0)
                                  {
                                      vDetailPoco.SectionId = voucher.SectionId;
                                  }
                              #endregion "Entity Assignments"


                              vDetailPoco.TransactionDate = voucherHeader.TransactionDate;
                              vDetailPoco.IsCancelled = false;

                              vDetailPoco.PreviousDebit = vDetail.Debit;
                              vDetailPoco.PreviousCredit = vDetail.Credit;
                              vDetailPoco.Debit = 0;

                              vDetailPoco.Credit = Convert.ToDecimal(app.VATInputAmount);

                              //vDetailPoco.AccountId = (int)app.VATInputAccountId;

                              if (app.AP_Remarks != null)
                                  vDetailPoco.Remarks = app.AP_Remarks;

                              if (vDetailPoco.PreviousCredit != vDetailPoco.Credit)
                              {
                                  vDetail.Remarks += $"VD#{vDetailPoco.VoucherDetailId} : (Adjusted VAT Input from {vDetailPoco.PreviousCredit.ToString("N2")} to {vDetailPoco.Credit.ToString("N2")})";
                              }

                              voucher.Detail.Add(vDetailPoco);
                              //voucher.Detail.TryAddWithoutDuplicates(creditDtl);

                              continue;

                          }
                      }

                      if (app.APConfig != null)
                      {
                          if ((vDetail.AccountId == app.APConfig.DebitAccountId && (isAPDebitAccountExist || isFreightInAccountExist)))
                          {
                              isAPAccountExist = true;

                              vDetailPoco.Debit = 0;

                              #region "Entity Assignments"
                              if (voucher.ProviderId != null)
                                  if (voucher.ProviderId > 0)
                                  {
                                      vDetailPoco.ProviderId = voucher.ProviderId;

                                  }
                              if (voucher.CustomerId != null)
                                  if (voucher.CustomerId > 0)
                                  {
                                      vDetailPoco.CustomerId = voucher.CustomerId;
                                  }
                              if (voucher.ContactId != null)
                                  if (voucher.ContactId > 0)
                                  {
                                      vDetailPoco.ContactId = voucher.ContactId;

                                  }
                              if (voucher.ClientId != null)
                                  if (voucher.ContactId > 0)
                                  {
                                      vDetailPoco.ClientId = voucher.ClientId;
                                  }

                              if (voucher.PersonnelId != null)
                                  if (voucher.PersonnelId > 0)
                                  {
                                      vDetailPoco.PersonnelId = voucher.PersonnelId;
                                  }

                              if (voucher.MemberId != null)
                                  if (voucher.MemberId > 0)
                                  {
                                      vDetailPoco.MemberId = voucher.MemberId;
                                  }

                              if (voucher.BranchId != null)
                                  if (voucher.BranchId > 0)
                                  {
                                      vDetailPoco.BranchId = voucher.BranchId;

                                  }
                              if (voucher.SubsidiaryAccountId != null)
                                  if (voucher.SubsidiaryAccountId > 0)
                                  {
                                      vDetailPoco.SubsidiaryAccountId = (int)voucher.SubsidiaryAccountId;
                                  }

                              if (voucher.DepartmentId != null)
                                  if (voucher.DepartmentId > 0)
                                  {
                                      vDetailPoco.DepartmentId = voucher.DepartmentId;
                                  }

                              if (voucher.DivisionId != null)
                                  if (voucher.DivisionId > 0)
                                  {
                                      vDetailPoco.DivisionId = voucher.DivisionId;
                                  }
                              if (voucher.SectionId != null)
                                  if (voucher.SectionId > 0)
                                  {
                                      vDetailPoco.SectionId = voucher.SectionId;
                                  }
                              #endregion "Entity Assignments"

                              vDetailPoco.TransactionDate = voucherHeader.TransactionDate;
                              vDetailPoco.IsCancelled = false;
                              vDetailPoco.PreviousDebit = vDetail.Debit;
                              vDetailPoco.PreviousCredit = vDetail.Credit;

                              vDetailPoco.Debit = Convert.ToDecimal(app.TotalAmount) + (app.IsFreightOnly ? 0 : app.VATInputAmount);
                              vDetailPoco.Credit = 0;

                              if (vDetailPoco.PreviousDebit != vDetailPoco.Debit && vDetailPoco.PreviousDebit > 0)
                              {
                                  vDetail.Remarks += $"VD#{vDetailPoco.VoucherDetailId} : (Adjusted AP Debit from {vDetailPoco.PreviousDebit.ToString("N2")} to {vDetailPoco.Debit.ToString("N2")})";
                              }

                              voucher.Detail.Add(vDetailPoco);

                              continue;
                          }
                      }

                      if (Math.Abs(vDetail.Credit) > 0)
                      {

                          if (app.DiscountAccountId != null)
                          {
                              if (vDetail.AccountId == app.DiscountAccountId && isDiscountAccountExist)
                              {
                                  vDetailPoco.Debit = 0;

                                  app.TotalAmount -= Convert.ToDouble(app.Discount);

                                  #region "Entity Assignments"
                                  if (voucher.ProviderId != null)
                                      if (voucher.ProviderId > 0)
                                      {
                                          vDetailPoco.ProviderId = voucher.ProviderId;

                                      }
                                  if (voucher.CustomerId != null)
                                      if (voucher.CustomerId > 0)
                                      {
                                          vDetailPoco.CustomerId = voucher.CustomerId;
                                      }
                                  if (voucher.ContactId != null)
                                      if (voucher.ContactId > 0)
                                      {
                                          vDetailPoco.ContactId = voucher.ContactId;

                                      }
                                  if (voucher.ClientId != null)
                                      if (voucher.ContactId > 0)
                                      {
                                          vDetailPoco.ClientId = voucher.ClientId;
                                      }

                                  if (voucher.PersonnelId != null)
                                      if (voucher.PersonnelId > 0)
                                      {
                                          vDetailPoco.PersonnelId = voucher.PersonnelId;
                                      }

                                  if (voucher.MemberId != null)
                                      if (voucher.MemberId > 0)
                                      {
                                          vDetailPoco.MemberId = voucher.MemberId;
                                      }

                                  if (voucher.BranchId != null)
                                      if (voucher.BranchId > 0)
                                      {
                                          vDetailPoco.BranchId = voucher.BranchId;

                                      }
                                  if (voucher.SubsidiaryAccountId != null)
                                      if (voucher.SubsidiaryAccountId > 0)
                                      {
                                          vDetailPoco.SubsidiaryAccountId = (int)voucher.SubsidiaryAccountId;
                                      }

                                  if (voucher.DepartmentId != null)
                                      if (voucher.DepartmentId > 0)
                                      {
                                          vDetailPoco.DepartmentId = voucher.DepartmentId;
                                      }

                                  if (voucher.DivisionId != null)
                                      if (voucher.DivisionId > 0)
                                      {
                                          vDetailPoco.DivisionId = voucher.DivisionId;
                                      }
                                  if (voucher.SectionId != null)
                                      if (voucher.SectionId > 0)
                                      {
                                          vDetailPoco.SectionId = voucher.SectionId;
                                      }
                                  #endregion "Entity Assignments"


                                  vDetailPoco.PreviousCredit = vDetail.Credit;
                                  vDetailPoco.Credit = Convert.ToDecimal(app.Discount);

                                  if (vDetailPoco.PreviousCredit != vDetailPoco.Credit && vDetailPoco.PreviousCredit > 0)
                                  {
                                      vDetail.Remarks += $"VD#{vDetailPoco.VoucherDetailId} : (Adjusted Discount from {vDetailPoco.PreviousCredit.ToString("N2")} to {vDetailPoco.Credit.ToString("N2")})";
                                  }

                                  voucher.Detail.Add(vDetailPoco);

                                  continue;
                              }
                          }

                          if (app.APConfig != null)
                          {
                              if (vDetail.AccountId == app.APConfig.CreditAccountId)
                              {
                                  // vDetailPoco = XpoMapper<VoucherDetail, McREAD.GlobalClasses.cVoucherDetail>.Map(source: vDetail);

                                  // creditDtl2.VoucherId = vDetail.VoucherId;
                                  //creditDtl2.VoucherDetailId = vDetail.VoucherDetailId;

                                  vDetailPoco.Debit = 0;

                                  #region "Entity Assignments"
                                  if (voucher.ProviderId != null)
                                      if (voucher.ProviderId > 0)
                                      {
                                          vDetailPoco.ProviderId = voucher.ProviderId;

                                      }
                                  if (voucher.CustomerId != null)
                                      if (voucher.CustomerId > 0)
                                      {
                                          vDetailPoco.CustomerId = voucher.CustomerId;
                                      }
                                  if (voucher.ContactId != null)
                                      if (voucher.ContactId > 0)
                                      {
                                          vDetailPoco.ContactId = voucher.ContactId;

                                      }
                                  if (voucher.ClientId != null)
                                      if (voucher.ContactId > 0)
                                      {
                                          vDetailPoco.ClientId = voucher.ClientId;
                                      }

                                  if (voucher.PersonnelId != null)
                                      if (voucher.PersonnelId > 0)
                                      {
                                          vDetailPoco.PersonnelId = voucher.PersonnelId;
                                      }

                                  if (voucher.MemberId != null)
                                      if (voucher.MemberId > 0)
                                      {
                                          vDetailPoco.MemberId = voucher.MemberId;
                                      }

                                  if (voucher.BranchId != null)
                                      if (voucher.BranchId > 0)
                                      {
                                          vDetailPoco.BranchId = voucher.BranchId;

                                      }
                                  if (voucher.SubsidiaryAccountId != null)
                                      if (voucher.SubsidiaryAccountId > 0)
                                      {
                                          vDetailPoco.SubsidiaryAccountId = (int)voucher.SubsidiaryAccountId;
                                      }

                                  if (voucher.DepartmentId != null)
                                      if (voucher.DepartmentId > 0)
                                      {
                                          vDetailPoco.DepartmentId = voucher.DepartmentId;
                                      }

                                  if (voucher.DivisionId != null)
                                      if (voucher.DivisionId > 0)
                                      {
                                          vDetailPoco.DivisionId = voucher.DivisionId;
                                      }
                                  if (voucher.SectionId != null)
                                      if (voucher.SectionId > 0)
                                      {
                                          vDetailPoco.SectionId = voucher.SectionId;
                                      }
                                  #endregion "Entity Assignments"


                                  vDetailPoco.TransactionDate = voucherHeader.TransactionDate;

                                  //creditDtl2.VoucherId = vDetail.VoucherId;
                                  //creditDtl2.VoucherDetailId = vDetail.VoucherDetailId;
                                  //creditDtl2.TransactionDate = voucherHeader.TransactionDate;

                                  vDetailPoco.IsCancelled = false;
                                  vDetailPoco.PreviousDebit = vDetail.Debit;
                                  vDetailPoco.PreviousCredit = vDetail.Credit;

                                  vDetailPoco.Credit = Convert.ToDecimal(app.TotalAmount);// - app.VATInputAmount;
                                  //creditDtl2.AccountId = vDetail.AccountId;

                                  if (vDetail.AccountsPayableConfigId != null)
                                      vDetailPoco.AccountsPayableConfigId = vDetail.AccountsPayableConfigId;
                                  else
                                      vDetailPoco.AccountsPayableConfigId = app.APConfig.AccountsPayableConfigId;

                                  if (vDetailPoco.PreviousCredit != vDetailPoco.Credit && vDetailPoco.PreviousCredit > 0)
                                  {
                                      vDetail.Remarks += $"VD#{vDetailPoco.VoucherDetailId} : (Adjusted AP Credit from {vDetailPoco.PreviousCredit.ToString("N2")} to {vDetailPoco.Credit.ToString("N2")})";
                                  }
                                  voucher.Detail.Add(vDetailPoco);
                                  //voucher.Detail.TryAddWithoutDuplicates(creditDtl2);

                                  continue;
                              }
                          }

                          if (app.FreightInHandlingPayableAccountId != null)
                          {
                              if (vDetail.AccountId == app.FreightInHandlingPayableAccountId && isFreightInAccountAPExist)
                              {
                                  vDetailPoco.Debit = 0;

                                  #region "Entity Assignments"
                                  if (voucher.ProviderId != null)
                                      if (voucher.ProviderId > 0)
                                      {
                                          vDetailPoco.ProviderId = voucher.ProviderId;

                                      }
                                  if (voucher.CustomerId != null)
                                      if (voucher.CustomerId > 0)
                                      {
                                          vDetailPoco.CustomerId = voucher.CustomerId;
                                      }
                                  if (voucher.ContactId != null)
                                      if (voucher.ContactId > 0)
                                      {
                                          vDetailPoco.ContactId = voucher.ContactId;

                                      }
                                  if (voucher.ClientId != null)
                                      if (voucher.ContactId > 0)
                                      {
                                          vDetailPoco.ClientId = voucher.ClientId;
                                      }

                                  if (voucher.PersonnelId != null)
                                      if (voucher.PersonnelId > 0)
                                      {
                                          vDetailPoco.PersonnelId = voucher.PersonnelId;
                                      }

                                  if (voucher.MemberId != null)
                                      if (voucher.MemberId > 0)
                                      {
                                          vDetailPoco.MemberId = voucher.MemberId;
                                      }

                                  if (voucher.BranchId != null)
                                      if (voucher.BranchId > 0)
                                      {
                                          vDetailPoco.BranchId = voucher.BranchId;

                                      }
                                  if (voucher.SubsidiaryAccountId != null)
                                      if (voucher.SubsidiaryAccountId > 0)
                                      {
                                          vDetailPoco.SubsidiaryAccountId = (int)voucher.SubsidiaryAccountId;
                                      }

                                  if (voucher.DepartmentId != null)
                                      if (voucher.DepartmentId > 0)
                                      {
                                          vDetailPoco.DepartmentId = voucher.DepartmentId;
                                      }

                                  if (voucher.DivisionId != null)
                                      if (voucher.DivisionId > 0)
                                      {
                                          vDetailPoco.DivisionId = voucher.DivisionId;
                                      }
                                  if (voucher.SectionId != null)
                                      if (voucher.SectionId > 0)
                                      {
                                          vDetailPoco.SectionId = voucher.SectionId;
                                      }
                                  #endregion "Entity Assignments"


                                  vDetailPoco.TransactionDate = voucherHeader.TransactionDate;

                                  vDetailPoco.IsCancelled = false;
                                  vDetailPoco.PreviousDebit = vDetail.Debit;
                                  vDetailPoco.PreviousCredit = vDetail.Credit;

                                  vDetailPoco.Credit = Convert.ToDecimal(app.FreightInAmount);

                                  if (vDetailPoco.PreviousCredit != vDetailPoco.Credit && vDetailPoco.PreviousCredit > 0)
                                  {
                                      vDetail.Remarks += $"VD#{vDetailPoco.VoucherDetailId} : (Adjusted Freight In AP from {vDetailPoco.PreviousCredit.ToString("N2")} to {vDetailPoco.Credit.ToString("N2")})";
                                  }

                                  voucher.Detail.Add(vDetailPoco);
                                  //voucher.Detail.TryAddWithoutDuplicates(creditDtl2);

                                  continue;

                              }
                          }

                          if (app.FreightInAccountId > 0)
                          {
                              if (vDetail.AccountId == app.FreightInAccountId)
                              {
                                  vDetailPoco.Debit = 0;

                                  #region "Entity Assignments"
                                  if (voucher.ProviderId != null)
                                      if (voucher.ProviderId > 0)
                                      {
                                          vDetailPoco.ProviderId = voucher.ProviderId;

                                      }
                                  if (voucher.CustomerId != null)
                                      if (voucher.CustomerId > 0)
                                      {
                                          vDetailPoco.CustomerId = voucher.CustomerId;
                                      }
                                  if (voucher.ContactId != null)
                                      if (voucher.ContactId > 0)
                                      {
                                          vDetailPoco.ContactId = voucher.ContactId;

                                      }
                                  if (voucher.ClientId != null)
                                      if (voucher.ContactId > 0)
                                      {
                                          vDetailPoco.ClientId = voucher.ClientId;
                                      }

                                  if (voucher.PersonnelId != null)
                                      if (voucher.PersonnelId > 0)
                                      {
                                          vDetailPoco.PersonnelId = voucher.PersonnelId;
                                      }

                                  if (voucher.MemberId != null)
                                      if (voucher.MemberId > 0)
                                      {
                                          vDetailPoco.MemberId = voucher.MemberId;
                                      }

                                  if (voucher.BranchId != null)
                                      if (voucher.BranchId > 0)
                                      {
                                          vDetailPoco.BranchId = voucher.BranchId;

                                      }
                                  if (voucher.SubsidiaryAccountId != null)
                                      if (voucher.SubsidiaryAccountId > 0)
                                      {
                                          vDetailPoco.SubsidiaryAccountId = (int)voucher.SubsidiaryAccountId;
                                      }

                                  if (voucher.DepartmentId != null)
                                      if (voucher.DepartmentId > 0)
                                      {
                                          vDetailPoco.DepartmentId = voucher.DepartmentId;
                                      }

                                  if (voucher.DivisionId != null)
                                      if (voucher.DivisionId > 0)
                                      {
                                          vDetailPoco.DivisionId = voucher.DivisionId;
                                      }
                                  if (voucher.SectionId != null)
                                      if (voucher.SectionId > 0)
                                      {
                                          vDetailPoco.SectionId = voucher.SectionId;
                                      }
                                  #endregion "Entity Assignments"


                                  vDetailPoco.TransactionDate = voucherHeader.TransactionDate;
                                  vDetailPoco.IsCancelled = false;
                                  vDetailPoco.PreviousDebit = vDetail.Debit;
                                  vDetailPoco.PreviousCredit = vDetail.Credit;

                                  vDetailPoco.PreviousCredit = vDetail.Credit;
                                  vDetailPoco.Credit = Convert.ToDecimal(app.FreightInAmount);

                                  if (vDetailPoco.PreviousCredit != vDetailPoco.Credit && vDetailPoco.PreviousCredit > 0)
                                  {
                                      vDetail.Remarks += $"VD#{vDetailPoco.VoucherDetailId} : (Adjusted Freight In from {vDetailPoco.PreviousCredit.ToString("N2")} to {vDetailPoco.Credit.ToString("N2")})";
                                  }

                                  voucher.Detail.Add(vDetailPoco);
                                  //voucher.Detail.TryAddWithoutDuplicates(creditDtl2);

                                  continue;

                              }
                          }

                      }


                  }

                  if (app.APConfig != null)
                  {
                      // Add Accounts Payable Debit Entries if not exist
                      if (isAPAccountExist && !isAPDebitAccountExist)
                      {
                          vDetailPoco = new McREAD.GlobalClasses.cVoucherDetail();

                          vDetailPoco.VoucherId = voucherHeader.VoucherId;
                          vDetailPoco.Debit = 0;

                          #region "Entity Assignments"
                          if (voucher.ProviderId != null)
                              if (voucher.ProviderId > 0)
                              {
                                  vDetailPoco.ProviderId = voucher.ProviderId;

                              }
                          if (voucher.CustomerId != null)
                              if (voucher.CustomerId > 0)
                              {
                                  vDetailPoco.CustomerId = voucher.CustomerId;
                              }
                          if (voucher.ContactId != null)
                              if (voucher.ContactId > 0)
                              {
                                  vDetailPoco.ContactId = voucher.ContactId;

                              }
                          if (voucher.ClientId != null)
                              if (voucher.ContactId > 0)
                              {
                                  vDetailPoco.ClientId = voucher.ClientId;
                              }

                          if (voucher.PersonnelId != null)
                              if (voucher.PersonnelId > 0)
                              {
                                  vDetailPoco.PersonnelId = voucher.PersonnelId;
                              }

                          if (voucher.MemberId != null)
                              if (voucher.MemberId > 0)
                              {
                                  vDetailPoco.MemberId = voucher.MemberId;
                              }

                          if (voucher.BranchId != null)
                              if (voucher.BranchId > 0)
                              {
                                  vDetailPoco.BranchId = voucher.BranchId;

                              }
                          if (voucher.SubsidiaryAccountId != null)
                              if (voucher.SubsidiaryAccountId > 0)
                              {
                                  vDetailPoco.SubsidiaryAccountId = (int)voucher.SubsidiaryAccountId;
                              }

                          if (voucher.DepartmentId != null)
                              if (voucher.DepartmentId > 0)
                              {
                                  vDetailPoco.DepartmentId = voucher.DepartmentId;
                              }

                          if (voucher.DivisionId != null)
                              if (voucher.DivisionId > 0)
                              {
                                  vDetailPoco.DivisionId = voucher.DivisionId;
                              }
                          if (voucher.SectionId != null)
                              if (voucher.SectionId > 0)
                              {
                                  vDetailPoco.SectionId = voucher.SectionId;
                              }
                          #endregion "Entity Assignments"


                          vDetailPoco.PreviousDebit = 0;
                          vDetailPoco.Debit = Convert.ToDecimal(app.TotalAmount);
                          vDetailPoco.Credit = 0;

                          vDetailPoco.AccountId = Convert.ToInt32(app.APConfig.DebitAccountId);


                          //voucher.Detail.Add(creditDtl);
                          voucher.Detail.TryAddWithoutDuplicates(vDetailPoco);

                          isAPDebitAccountExist = true;

                      }

                      // Add Accounts Payable Credit Entry if not exist
                      if (isAPAccountExist && !isAPCreditAccountExist)
                      {
                          vDetailPoco = new McREAD.GlobalClasses.cVoucherDetail();

                          vDetailPoco.VoucherId = voucherHeader.VoucherId;
                          vDetailPoco.Debit = 0;

                          #region "Entity Assignments"
                          if (voucher.ProviderId != null)
                              if (voucher.ProviderId > 0)
                              {
                                  vDetailPoco.ProviderId = voucher.ProviderId;

                              }
                          if (voucher.CustomerId != null)
                              if (voucher.CustomerId > 0)
                              {
                                  vDetailPoco.CustomerId = voucher.CustomerId;
                              }
                          if (voucher.ContactId != null)
                              if (voucher.ContactId > 0)
                              {
                                  vDetailPoco.ContactId = voucher.ContactId;

                              }
                          if (voucher.ClientId != null)
                              if (voucher.ContactId > 0)
                              {
                                  vDetailPoco.ClientId = voucher.ClientId;
                              }

                          if (voucher.PersonnelId != null)
                              if (voucher.PersonnelId > 0)
                              {
                                  vDetailPoco.PersonnelId = voucher.PersonnelId;
                              }

                          if (voucher.MemberId != null)
                              if (voucher.MemberId > 0)
                              {
                                  vDetailPoco.MemberId = voucher.MemberId;
                              }

                          if (voucher.BranchId != null)
                              if (voucher.BranchId > 0)
                              {
                                  vDetailPoco.BranchId = voucher.BranchId;

                              }
                          if (voucher.SubsidiaryAccountId != null)
                              if (voucher.SubsidiaryAccountId > 0)
                              {
                                  vDetailPoco.SubsidiaryAccountId = (int)voucher.SubsidiaryAccountId;
                              }

                          if (voucher.DepartmentId != null)
                              if (voucher.DepartmentId > 0)
                              {
                                  vDetailPoco.DepartmentId = voucher.DepartmentId;
                              }

                          if (voucher.DivisionId != null)
                              if (voucher.DivisionId > 0)
                              {
                                  vDetailPoco.DivisionId = voucher.DivisionId;
                              }
                          if (voucher.SectionId != null)
                              if (voucher.SectionId > 0)
                              {
                                  vDetailPoco.SectionId = voucher.SectionId;
                              }
                          #endregion "Entity Assignments"

                          vDetailPoco.PreviousDebit = 0;
                          vDetailPoco.Credit = Convert.ToDecimal(app.TotalAmount);
                          vDetailPoco.Debit = 0;

                          vDetailPoco.AccountId = Convert.ToInt32(app.APConfig.CreditAccountId);
                          vDetailPoco.AccountsPayableConfigId = app.APConfig.AccountsPayableConfigId;

                          //voucher.Detail.Add(creditDtl);
                          voucher.Detail.TryAddWithoutDuplicates(vDetailPoco);

                          isAPCreditAccountExist = true;

                      }

                  }

                  //add Discount entry, if not exist
                  if (app.DiscountAccountId != null)
                  {
                      if (app.Discount > 0 && !isDiscountAccountExist)
                      {
                          vDetailPoco = new McREAD.GlobalClasses.cVoucherDetail();

                          vDetailPoco.VoucherId = voucherHeader.VoucherId;

                          #region "Entity Assignments"
                          if (voucher.ProviderId != null)
                              if (voucher.ProviderId > 0)
                              {
                                  vDetailPoco.ProviderId = voucher.ProviderId;

                              }
                          if (voucher.CustomerId != null)
                              if (voucher.CustomerId > 0)
                              {
                                  vDetailPoco.CustomerId = voucher.CustomerId;
                              }
                          if (voucher.ContactId != null)
                              if (voucher.ContactId > 0)
                              {
                                  vDetailPoco.ContactId = voucher.ContactId;

                              }
                          if (voucher.ClientId != null)
                              if (voucher.ContactId > 0)
                              {
                                  vDetailPoco.ClientId = voucher.ClientId;
                              }

                          if (voucher.PersonnelId != null)
                              if (voucher.PersonnelId > 0)
                              {
                                  vDetailPoco.PersonnelId = voucher.PersonnelId;
                              }

                          if (voucher.MemberId != null)
                              if (voucher.MemberId > 0)
                              {
                                  vDetailPoco.MemberId = voucher.MemberId;
                              }

                          if (voucher.BranchId != null)
                              if (voucher.BranchId > 0)
                              {
                                  vDetailPoco.BranchId = voucher.BranchId;

                              }
                          if (voucher.SubsidiaryAccountId != null)
                              if (voucher.SubsidiaryAccountId > 0)
                              {
                                  vDetailPoco.SubsidiaryAccountId = (int)voucher.SubsidiaryAccountId;
                              }

                          if (voucher.DepartmentId != null)
                              if (voucher.DepartmentId > 0)
                              {
                                  vDetailPoco.DepartmentId = voucher.DepartmentId;
                              }

                          if (voucher.DivisionId != null)
                              if (voucher.DivisionId > 0)
                              {
                                  vDetailPoco.DivisionId = voucher.DivisionId;
                              }
                          if (voucher.SectionId != null)
                              if (voucher.SectionId > 0)
                              {
                                  vDetailPoco.SectionId = voucher.SectionId;
                              }
                          #endregion "Entity Assignments"

                          vDetailPoco.PreviousCredit = 0;

                          vDetailPoco.Debit = 0;

                          vDetailPoco.Credit = Convert.ToDecimal(app.Discount);

                          vDetailPoco.AccountId = (int)app.DiscountAccountId;

                          //voucher.Detail.Add(creditDtl2);
                          voucher.Detail.TryAddWithoutDuplicates(vDetailPoco);


                      }
                  }

                  //add Freight Handling Charges entry, if not exist
                  if (Enterprise.Controls.Globals.CompanyAccountSetup.FreightHandlingChargesId != null)
                  {
                      if (app.FreightInAmount > 0 && !isFreightInAccountExist)
                      {
                          vDetailPoco = new McREAD.GlobalClasses.cVoucherDetail();

                          vDetailPoco.VoucherId = voucherHeader.VoucherId;

                          #region "Entity Assignments"
                          if (voucher.ProviderId != null)
                              if (voucher.ProviderId > 0)
                              {
                                  vDetailPoco.ProviderId = voucher.ProviderId;

                              }
                          if (voucher.CustomerId != null)
                              if (voucher.CustomerId > 0)
                              {
                                  vDetailPoco.CustomerId = voucher.CustomerId;
                              }
                          if (voucher.ContactId != null)
                              if (voucher.ContactId > 0)
                              {
                                  vDetailPoco.ContactId = voucher.ContactId;

                              }
                          if (voucher.ClientId != null)
                              if (voucher.ContactId > 0)
                              {
                                  vDetailPoco.ClientId = voucher.ClientId;
                              }

                          if (voucher.PersonnelId != null)
                              if (voucher.PersonnelId > 0)
                              {
                                  vDetailPoco.PersonnelId = voucher.PersonnelId;
                              }

                          if (voucher.MemberId != null)
                              if (voucher.MemberId > 0)
                              {
                                  vDetailPoco.MemberId = voucher.MemberId;
                              }

                          if (voucher.BranchId != null)
                              if (voucher.BranchId > 0)
                              {
                                  vDetailPoco.BranchId = voucher.BranchId;

                              }
                          if (voucher.SubsidiaryAccountId != null)
                              if (voucher.SubsidiaryAccountId > 0)
                              {
                                  vDetailPoco.SubsidiaryAccountId = (int)voucher.SubsidiaryAccountId;
                              }

                          if (voucher.DepartmentId != null)
                              if (voucher.DepartmentId > 0)
                              {
                                  vDetailPoco.DepartmentId = voucher.DepartmentId;
                              }

                          if (voucher.DivisionId != null)
                              if (voucher.DivisionId > 0)
                              {
                                  vDetailPoco.DivisionId = voucher.DivisionId;
                              }
                          if (voucher.SectionId != null)
                              if (voucher.SectionId > 0)
                              {
                                  vDetailPoco.SectionId = voucher.SectionId;
                              }
                          #endregion "Entity Assignments"

                          vDetailPoco.PreviousCredit = 0;
                          vDetailPoco.Credit = 0;
                          vDetailPoco.Debit = Convert.ToDecimal(app.FreightInAmount);

                          vDetailPoco.AccountId = (int)Enterprise.Controls.Globals.CompanyAccountSetup.FreightHandlingChargesId;

                          voucher.Detail.TryAddWithoutDuplicates(vDetailPoco);

                      }
                  }

                  //add Freight Handling Payable entry, if not exist
                  if (Enterprise.Controls.Globals.CompanyAccountSetup.FreightHandlingPayableId != null)
                  {
                      if (app.FreightInAmount > 0 && !isFreightInAccountAPExist)
                      {
                          vDetailPoco = new McREAD.GlobalClasses.cVoucherDetail();

                          vDetailPoco.VoucherId = voucherHeader.VoucherId;

                          vDetailPoco.Debit = 0;

                          #region "Entity Assignments"
                          if (voucher.ProviderId != null)
                              if (voucher.ProviderId > 0)
                              {
                                  vDetailPoco.ProviderId = voucher.ProviderId;

                              }
                          if (voucher.CustomerId != null)
                              if (voucher.CustomerId > 0)
                              {
                                  vDetailPoco.CustomerId = voucher.CustomerId;
                              }
                          if (voucher.ContactId != null)
                              if (voucher.ContactId > 0)
                              {
                                  vDetailPoco.ContactId = voucher.ContactId;

                              }
                          if (voucher.ClientId != null)
                              if (voucher.ContactId > 0)
                              {
                                  vDetailPoco.ClientId = voucher.ClientId;
                              }

                          if (voucher.PersonnelId != null)
                              if (voucher.PersonnelId > 0)
                              {
                                  vDetailPoco.PersonnelId = voucher.PersonnelId;
                              }

                          if (voucher.MemberId != null)
                              if (voucher.MemberId > 0)
                              {
                                  vDetailPoco.MemberId = voucher.MemberId;
                              }

                          if (voucher.BranchId != null)
                              if (voucher.BranchId > 0)
                              {
                                  vDetailPoco.BranchId = voucher.BranchId;

                              }
                          if (voucher.SubsidiaryAccountId != null)
                              if (voucher.SubsidiaryAccountId > 0)
                              {
                                  vDetailPoco.SubsidiaryAccountId = (int)voucher.SubsidiaryAccountId;
                              }

                          if (voucher.DepartmentId != null)
                              if (voucher.DepartmentId > 0)
                              {
                                  vDetailPoco.DepartmentId = voucher.DepartmentId;
                              }

                          if (voucher.DivisionId != null)
                              if (voucher.DivisionId > 0)
                              {
                                  vDetailPoco.DivisionId = voucher.DivisionId;
                              }
                          if (voucher.SectionId != null)
                              if (voucher.SectionId > 0)
                              {
                                  vDetailPoco.SectionId = voucher.SectionId;
                              }
                          #endregion "Entity Assignments"

                          vDetailPoco.PreviousCredit = 0;
                          vDetailPoco.Credit = Convert.ToDecimal(app.FreightInAmount);

                          vDetailPoco.AccountId = (int)Enterprise.Controls.Globals.CompanyAccountSetup.FreightHandlingPayableId;

                          voucher.Detail.TryAddWithoutDuplicates(vDetailPoco);

                      }
                  }

              }




              jv = XpoMapper<VoucherHeader, McREAD.GlobalClasses.cVoucher>.Map(source: voucherHeader);
              jv.Detail.Clear();
          }
          else
          {
              jv = new McREAD.GlobalClasses.cVoucher
              {
                  DocCode = DocumentTypeCodes.GeneralJournalDocumentCode,
                  TransactionDate = rr.TransactionDate,
                  ProviderId = rr.ProviderId,
                  HostBranchId = Convert.ToInt32(prepaymentVoucher.HostBranchId),
                  CostCenterId = prepaymentVoucher.CostCenterId,
                  Detail = new List<McREAD.GlobalClasses.cVoucherDetail>()
              };
          }

          // Purchases
          McREAD.GlobalClasses.cVoucherDetail voucherDetailDebit = new McREAD.GlobalClasses.cVoucherDetail();
          McREAD.GlobalClasses.cVoucherDetail voucherDetailDebitVAT = new McREAD.GlobalClasses.cVoucherDetail();
          McREAD.GlobalClasses.cVoucherDetail voucherDetailCredit = new McREAD.GlobalClasses.cVoucherDetail();

          //liquidate the purchases trade account
          voucherDetailDebit.VoucherId = prepaymentVoucher.VoucherId;
          voucherDetailDebit.TransactionDate = prepaymentVoucher.TransactionDate;
          voucherDetailDebit.ProviderId = prepaymentVoucher.ProviderId;
          voucherDetailDebit.IsCancelled = false;
          voucherDetailDebit.Debit = liquidationAmount - vatAmount;
          voucherDetailDebit.Credit = 0;
          voucherDetailDebit.AccountId = Enterprise.Controls.Globals.CompanyAccountSetup.PurchasesTradeId;
          voucherDetailDebit.SetSubsidiaryEntity(accountId: voucherDetailDebit.AccountId, branchId: Enterprise.Controls.Globals.DefaultBranch.BranchId);
          jv.Detail.Add(voucherDetailDebit);


          // VAT
          if (vatAmount > 0)
          {
              voucherDetailDebitVAT.VoucherDetailId = 0;
              voucherDetailDebitVAT.Credit = 0;
              voucherDetailDebitVAT.Debit = vatAmount;

              //voucherDetailDebitVAT.Debit = Convert.ToDecimal(currentLiquidation != null ? currentLiquidation.VAT_InputAmount : liquidationRecord.VatAmount);
              voucherDetailDebitVAT.AccountId = (int)Enterprise.Controls.Globals.CompanyAccountSetup.VAT_InputId;
              voucherDetailDebitVAT.ProviderId = prepaymentVoucher.ProviderId;
              jv.Detail.Add(voucherDetailDebitVAT);
          }

          // Supplier Advance
          voucherDetailCredit.VoucherDetailId = 0;
          voucherDetailCredit.Debit = 0;

          voucherDetailCredit.AccountId = liquidationCreditSide;

          voucherDetailCredit.SetSubsidiaryEntity(accountId: voucherDetailCredit.AccountId, contactId: prepaymentVoucher.ContactId,
          customerId: prepaymentVoucher.CustomerId, providerId: prepaymentVoucher.ProviderId, personnelId: prepaymentVoucher.PersonnelId,
          clientId: prepaymentVoucher.ClientId, branchId: prepaymentVoucher.BranchId, subsidiaryAccountId: prepaymentVoucher.SubsidiaryAccountId,
          memberId: prepaymentVoucher.MemberId, departmentId: prepaymentVoucher.DepartmentId, divisionId: prepaymentVoucher.DivisionId,
          sectionId: prepaymentVoucher.SectionId);

          voucherDetailCredit.Credit = liquidationAmount;
          //voucherDetailCredit.Credit = Convert.ToDecimal(Math.Min(prePaymentChk.CheckAmount, currentLiquidation != null ? currentLiquidation.TotalCostTaxIncluded : liquidationRecord.NetAmount));
          jv.Detail.Add(voucherDetailCredit);

          var saved = Globals.GenerateVoucher(jv, session);

          SaveLiquidationLink(saved, prepaymentVoucher, rr, po);
      }


      public void CreateOrUpdateLiquidationJV(Dictionary<string, object> Parameters)
      {
          decimal liquidationAmount = 0;
          decimal vatAmount = 0;

          int liquidationCreditSide = 0;

          StockReceipt rr = Parameters.ContainsKey("StockReceipt") ? (StockReceipt)Parameters["StockReceipt"] : null;
          PurchaseOrder po = Parameters.ContainsKey("PurchaseOrder") ? (PurchaseOrder)Parameters["PurchaseOrder"] : null;
          VoucherHeader prepaymentVoucher = Parameters.ContainsKey("VoucherHeader") ? (VoucherHeader)Parameters["VoucherHeader"] : null;

          LiquidationParameters app = Parameters.ContainsKey("LiquidationParameters") ? (LiquidationParameters)Parameters["LiquidationParameters"] : null;

          if (app != null)
          {
              liquidationAmount = app.TotalAmount;
              vatAmount = app.VATInputAmount;
          }

          Session session = Parameters.ContainsKey("Session") ? (Session)Parameters["Session"] : null;

          if (session == null)
          {
              session = new Session();
          }

          //get the accounts details of the prepayment voucher
          var prePaymentDetails = VoucherDetail.GetByVoucherId(prepaymentVoucher.VoucherId);

          //iterate through each account
          foreach (VoucherDetail ppDetail in prePaymentDetails)
          {
              //if the debit side is more than zero, get the suppllier cash advance account to be liquidated
              if (ppDetail.Debit > 0)
              {
                  liquidationCreditSide = ppDetail.AccountId;
                  break;
              }
          }


          JV_Liquidation existing = JV_Liquidation.GetByReferenceDocumentIdAndServiceDocumentId(
              po.DocumentId,
              rr.DocumentId,
              session);

          McREAD.GlobalClasses.cVoucher jv;

          if (existing != null)
          {
              var voucherHeader = VoucherHeader.GetByVoucherId(VoucherHeaderId: (int)existing.Liquidation_VoucherId, session: session);

              var voucherDetails = VoucherDetail.GetByVoucherId(voucherHeader.VoucherId, session: session);

              bool isVATInputAccountExist = false;
              bool isAPDebitAccountExist = false;
              bool isAPAccountExist = false;
              bool isDiscountAccountExist = false;
              bool isAPCreditAccountExist = false;
              bool isRetainFreight = false;
              bool isRetainVAT = false;
              bool isFreightInAccountExist = false;
              bool isFreightInAccountAPExist = false;

              if (voucherDetails != null)
              {
                  foreach (VoucherDetail vDetail in voucherDetails)
                  {
                      if (app.VATInputAccountId != null)
                      {
                          if (vDetail.AccountId == (int)app.VATInputAccountId)
                          {
                              isVATInputAccountExist = true;
                              continue;
                          }
                      }

                      if (app.APConfig != null)
                      {
                          if (vDetail.AccountId == app.APConfig.DebitAccountId)
                          {
                              isAPDebitAccountExist = true;

                              if (Enterprise.Controls.Globals.CompanyAccountSetup.FreightHandlingChargesId == app.APConfig.DebitAccountId)
                              {
                                  isFreightInAccountExist = true;
                              }

                              continue;
                          }

                          if (vDetail.AccountId == app.APConfig.CreditAccountId)
                          {
                              isAPCreditAccountExist = true;

                              if (Enterprise.Controls.Globals.CompanyAccountSetup.FreightHandlingPayableId == app.APConfig.CreditAccountId)
                                  isFreightInAccountAPExist = true;

                              continue;

                          }
                      }

                      if (app.DiscountAccountId != null)
                      {
                          if (vDetail.AccountId == app.DiscountAccountId)
                          {
                              isDiscountAccountExist = true;
                              continue;
                          }
                      }


                      if (Enterprise.Controls.Globals.CompanyAccountSetup.FreightHandlingPayableId != null)
                      {
                          if (vDetail.AccountId == Enterprise.Controls.Globals.CompanyAccountSetup.FreightHandlingPayableId)
                          {
                              isFreightInAccountAPExist = true;
                              continue;
                          }
                      }

                      if (Enterprise.Controls.Globals.CompanyAccountSetup.FreightHandlingChargesId != null)
                      {
                          if (vDetail.AccountId == Enterprise.Controls.Globals.CompanyAccountSetup.FreightHandlingChargesId)
                          {
                              isFreightInAccountExist = true;
                              continue;
                          }
                      }
                  }

                  foreach (VoucherDetail vDetail in voucherDetails)
                  {
                      var vDetailPoco = XpoMapper<VoucherDetail, McREAD.GlobalClasses.cVoucherDetail>.Map(source: vDetail);


                      if (Enterprise.Controls.Globals.CompanyAccountSetup.FreightHandlingChargesId != null)
                      {
                          if (vDetail.AccountId == Enterprise.Controls.Globals.CompanyAccountSetup.FreightHandlingChargesId)
                          {
                              //vDetailPoco.VoucherId = voucherHeader.VoucherId;

                              #region "Entity Assignments"
                              if (voucher.ProviderId != null)
                                  if (voucher.ProviderId > 0)
                                  {
                                      vDetailPoco.ProviderId = voucher.ProviderId;

                                  }
                              if (voucher.CustomerId != null)
                                  if (voucher.CustomerId > 0)
                                  {
                                      vDetailPoco.CustomerId = voucher.CustomerId;
                                  }
                              if (voucher.ContactId != null)
                                  if (voucher.ContactId > 0)
                                  {
                                      vDetailPoco.ContactId = voucher.ContactId;

                                  }
                              if (voucher.ClientId != null)
                                  if (voucher.ContactId > 0)
                                  {
                                      vDetailPoco.ClientId = voucher.ClientId;
                                  }

                              if (voucher.PersonnelId != null)
                                  if (voucher.PersonnelId > 0)
                                  {
                                      vDetailPoco.PersonnelId = voucher.PersonnelId;
                                  }

                              if (voucher.MemberId != null)
                                  if (voucher.MemberId > 0)
                                  {
                                      vDetailPoco.MemberId = voucher.MemberId;
                                  }

                              if (voucher.BranchId != null)
                                  if (voucher.BranchId > 0)
                                  {
                                      vDetailPoco.BranchId = voucher.BranchId;

                                  }
                              if (voucher.SubsidiaryAccountId != null)
                                  if (voucher.SubsidiaryAccountId > 0)
                                  {
                                      vDetailPoco.SubsidiaryAccountId = (int)voucher.SubsidiaryAccountId;
                                  }

                              if (voucher.DepartmentId != null)
                                  if (voucher.DepartmentId > 0)
                                  {
                                      vDetailPoco.DepartmentId = voucher.DepartmentId;
                                  }

                              if (voucher.DivisionId != null)
                                  if (voucher.DivisionId > 0)
                                  {
                                      vDetailPoco.DivisionId = voucher.DivisionId;
                                  }
                              if (voucher.SectionId != null)
                                  if (voucher.SectionId > 0)
                                  {
                                      vDetailPoco.SectionId = voucher.SectionId;
                                  }
                              #endregion "Entity Assignments"

                              vDetailPoco.PreviousCredit = 0;
                              vDetailPoco.Credit = 0;
                              vDetailPoco.PreviousDebit = vDetail.Debit;
                              vDetailPoco.Debit = Convert.ToDecimal(app.FreightInAmount);

                              if (vDetailPoco.PreviousDebit != vDetailPoco.Debit && vDetailPoco.PreviousDebit > 0)
                              {
                                  vDetail.Remarks += $"VD#{vDetailPoco.VoucherDetailId} : (Adjusted Freight In from {vDetailPoco.PreviousDebit.ToString("N2")} to {vDetailPoco.Debit.ToString("N2")})";
                              }
                              voucher.Detail.Add(vDetailPoco);
                              continue;
                          }
                      }

                      if (app.VATInputAccountId != null)
                      {
                          if (vDetail.AccountId == (int)app.VATInputAccountId && isVATInputAccountExist)
                          {

                              #region "Entity Assignments"
                              if (voucher.ProviderId != null)
                                  if (voucher.ProviderId > 0)
                                  {
                                      vDetailPoco.ProviderId = voucher.ProviderId;

                                  }
                              if (voucher.CustomerId != null)
                                  if (voucher.CustomerId > 0)
                                  {
                                      vDetailPoco.CustomerId = voucher.CustomerId;
                                  }
                              if (voucher.ContactId != null)
                                  if (voucher.ContactId > 0)
                                  {
                                      vDetailPoco.ContactId = voucher.ContactId;

                                  }
                              if (voucher.ClientId != null)
                                  if (voucher.ContactId > 0)
                                  {
                                      vDetailPoco.ClientId = voucher.ClientId;
                                  }

                              if (voucher.PersonnelId != null)
                                  if (voucher.PersonnelId > 0)
                                  {
                                      vDetailPoco.PersonnelId = voucher.PersonnelId;
                                  }

                              if (voucher.MemberId != null)
                                  if (voucher.MemberId > 0)
                                  {
                                      vDetailPoco.MemberId = voucher.MemberId;
                                  }

                              if (voucher.BranchId != null)
                                  if (voucher.BranchId > 0)
                                  {
                                      vDetailPoco.BranchId = voucher.BranchId;

                                  }
                              if (voucher.SubsidiaryAccountId != null)
                                  if (voucher.SubsidiaryAccountId > 0)
                                  {
                                      vDetailPoco.SubsidiaryAccountId = (int)voucher.SubsidiaryAccountId;
                                  }

                              if (voucher.DepartmentId != null)
                                  if (voucher.DepartmentId > 0)
                                  {
                                      vDetailPoco.DepartmentId = voucher.DepartmentId;
                                  }

                              if (voucher.DivisionId != null)
                                  if (voucher.DivisionId > 0)
                                  {
                                      vDetailPoco.DivisionId = voucher.DivisionId;
                                  }
                              if (voucher.SectionId != null)
                                  if (voucher.SectionId > 0)
                                  {
                                      vDetailPoco.SectionId = voucher.SectionId;
                                  }
                              #endregion "Entity Assignments"


                              vDetailPoco.TransactionDate = voucherHeader.TransactionDate;
                              vDetailPoco.IsCancelled = false;

                              vDetailPoco.PreviousDebit = vDetail.Debit;
                              vDetailPoco.PreviousCredit = vDetail.Credit;
                              vDetailPoco.Debit = 0;

                              vDetailPoco.Credit = Convert.ToDecimal(app.VATInputAmount);

                              //vDetailPoco.AccountId = (int)app.VATInputAccountId;

                              if (app.AP_Remarks != null)
                                  vDetailPoco.Remarks = app.AP_Remarks;

                              if (vDetailPoco.PreviousCredit != vDetailPoco.Credit)
                              {
                                  vDetail.Remarks += $"VD#{vDetailPoco.VoucherDetailId} : (Adjusted VAT Input from {vDetailPoco.PreviousCredit.ToString("N2")} to {vDetailPoco.Credit.ToString("N2")})";
                              }

                              voucher.Detail.Add(vDetailPoco);
                              //voucher.Detail.TryAddWithoutDuplicates(creditDtl);

                              continue;

                          }
                      }

                      if (app.APConfig != null)
                      {
                          if ((vDetail.AccountId == app.APConfig.DebitAccountId && (isAPDebitAccountExist || isFreightInAccountExist)))
                          {
                              isAPAccountExist = true;

                              vDetailPoco.Debit = 0;

                              #region "Entity Assignments"
                              if (voucher.ProviderId != null)
                                  if (voucher.ProviderId > 0)
                                  {
                                      vDetailPoco.ProviderId = voucher.ProviderId;

                                  }
                              if (voucher.CustomerId != null)
                                  if (voucher.CustomerId > 0)
                                  {
                                      vDetailPoco.CustomerId = voucher.CustomerId;
                                  }
                              if (voucher.ContactId != null)
                                  if (voucher.ContactId > 0)
                                  {
                                      vDetailPoco.ContactId = voucher.ContactId;

                                  }
                              if (voucher.ClientId != null)
                                  if (voucher.ContactId > 0)
                                  {
                                      vDetailPoco.ClientId = voucher.ClientId;
                                  }

                              if (voucher.PersonnelId != null)
                                  if (voucher.PersonnelId > 0)
                                  {
                                      vDetailPoco.PersonnelId = voucher.PersonnelId;
                                  }

                              if (voucher.MemberId != null)
                                  if (voucher.MemberId > 0)
                                  {
                                      vDetailPoco.MemberId = voucher.MemberId;
                                  }

                              if (voucher.BranchId != null)
                                  if (voucher.BranchId > 0)
                                  {
                                      vDetailPoco.BranchId = voucher.BranchId;

                                  }
                              if (voucher.SubsidiaryAccountId != null)
                                  if (voucher.SubsidiaryAccountId > 0)
                                  {
                                      vDetailPoco.SubsidiaryAccountId = (int)voucher.SubsidiaryAccountId;
                                  }

                              if (voucher.DepartmentId != null)
                                  if (voucher.DepartmentId > 0)
                                  {
                                      vDetailPoco.DepartmentId = voucher.DepartmentId;
                                  }

                              if (voucher.DivisionId != null)
                                  if (voucher.DivisionId > 0)
                                  {
                                      vDetailPoco.DivisionId = voucher.DivisionId;
                                  }
                              if (voucher.SectionId != null)
                                  if (voucher.SectionId > 0)
                                  {
                                      vDetailPoco.SectionId = voucher.SectionId;
                                  }
                              #endregion "Entity Assignments"

                              vDetailPoco.TransactionDate = voucherHeader.TransactionDate;
                              vDetailPoco.IsCancelled = false;
                              vDetailPoco.PreviousDebit = vDetail.Debit;
                              vDetailPoco.PreviousCredit = vDetail.Credit;

                              vDetailPoco.Debit = Convert.ToDecimal(app.TotalAmount) + (app.IsFreightOnly ? 0 : app.VATInputAmount);
                              vDetailPoco.Credit = 0;

                              if (vDetailPoco.PreviousDebit != vDetailPoco.Debit && vDetailPoco.PreviousDebit > 0)
                              {
                                  vDetail.Remarks += $"VD#{vDetailPoco.VoucherDetailId} : (Adjusted AP Debit from {vDetailPoco.PreviousDebit.ToString("N2")} to {vDetailPoco.Debit.ToString("N2")})";
                              }

                              voucher.Detail.Add(vDetailPoco);

                              continue;
                          }
                      }

                      if (Math.Abs(vDetail.Credit) > 0)
                      {

                          if (app.DiscountAccountId != null)
                          {
                              if (vDetail.AccountId == app.DiscountAccountId && isDiscountAccountExist)
                              {
                                  vDetailPoco.Debit = 0;

                                  app.TotalAmount -= Convert.ToDouble(app.Discount);

                                  #region "Entity Assignments"
                                  if (voucher.ProviderId != null)
                                      if (voucher.ProviderId > 0)
                                      {
                                          vDetailPoco.ProviderId = voucher.ProviderId;

                                      }
                                  if (voucher.CustomerId != null)
                                      if (voucher.CustomerId > 0)
                                      {
                                          vDetailPoco.CustomerId = voucher.CustomerId;
                                      }
                                  if (voucher.ContactId != null)
                                      if (voucher.ContactId > 0)
                                      {
                                          vDetailPoco.ContactId = voucher.ContactId;

                                      }
                                  if (voucher.ClientId != null)
                                      if (voucher.ContactId > 0)
                                      {
                                          vDetailPoco.ClientId = voucher.ClientId;
                                      }

                                  if (voucher.PersonnelId != null)
                                      if (voucher.PersonnelId > 0)
                                      {
                                          vDetailPoco.PersonnelId = voucher.PersonnelId;
                                      }

                                  if (voucher.MemberId != null)
                                      if (voucher.MemberId > 0)
                                      {
                                          vDetailPoco.MemberId = voucher.MemberId;
                                      }

                                  if (voucher.BranchId != null)
                                      if (voucher.BranchId > 0)
                                      {
                                          vDetailPoco.BranchId = voucher.BranchId;

                                      }
                                  if (voucher.SubsidiaryAccountId != null)
                                      if (voucher.SubsidiaryAccountId > 0)
                                      {
                                          vDetailPoco.SubsidiaryAccountId = (int)voucher.SubsidiaryAccountId;
                                      }

                                  if (voucher.DepartmentId != null)
                                      if (voucher.DepartmentId > 0)
                                      {
                                          vDetailPoco.DepartmentId = voucher.DepartmentId;
                                      }

                                  if (voucher.DivisionId != null)
                                      if (voucher.DivisionId > 0)
                                      {
                                          vDetailPoco.DivisionId = voucher.DivisionId;
                                      }
                                  if (voucher.SectionId != null)
                                      if (voucher.SectionId > 0)
                                      {
                                          vDetailPoco.SectionId = voucher.SectionId;
                                      }
                                  #endregion "Entity Assignments"


                                  vDetailPoco.PreviousCredit = vDetail.Credit;
                                  vDetailPoco.Credit = Convert.ToDecimal(app.Discount);

                                  if (vDetailPoco.PreviousCredit != vDetailPoco.Credit && vDetailPoco.PreviousCredit > 0)
                                  {
                                      vDetail.Remarks += $"VD#{vDetailPoco.VoucherDetailId} : (Adjusted Discount from {vDetailPoco.PreviousCredit.ToString("N2")} to {vDetailPoco.Credit.ToString("N2")})";
                                  }

                                  voucher.Detail.Add(vDetailPoco);

                                  continue;
                              }
                          }

                          if (app.APConfig != null)
                          {
                              if (vDetail.AccountId == app.APConfig.CreditAccountId)
                              {
                                  // vDetailPoco = XpoMapper<VoucherDetail, McREAD.GlobalClasses.cVoucherDetail>.Map(source: vDetail);

                                  // creditDtl2.VoucherId = vDetail.VoucherId;
                                  //creditDtl2.VoucherDetailId = vDetail.VoucherDetailId;

                                  vDetailPoco.Debit = 0;

                                  #region "Entity Assignments"
                                  if (voucher.ProviderId != null)
                                      if (voucher.ProviderId > 0)
                                      {
                                          vDetailPoco.ProviderId = voucher.ProviderId;

                                      }
                                  if (voucher.CustomerId != null)
                                      if (voucher.CustomerId > 0)
                                      {
                                          vDetailPoco.CustomerId = voucher.CustomerId;
                                      }
                                  if (voucher.ContactId != null)
                                      if (voucher.ContactId > 0)
                                      {
                                          vDetailPoco.ContactId = voucher.ContactId;

                                      }
                                  if (voucher.ClientId != null)
                                      if (voucher.ContactId > 0)
                                      {
                                          vDetailPoco.ClientId = voucher.ClientId;
                                      }

                                  if (voucher.PersonnelId != null)
                                      if (voucher.PersonnelId > 0)
                                      {
                                          vDetailPoco.PersonnelId = voucher.PersonnelId;
                                      }

                                  if (voucher.MemberId != null)
                                      if (voucher.MemberId > 0)
                                      {
                                          vDetailPoco.MemberId = voucher.MemberId;
                                      }

                                  if (voucher.BranchId != null)
                                      if (voucher.BranchId > 0)
                                      {
                                          vDetailPoco.BranchId = voucher.BranchId;

                                      }
                                  if (voucher.SubsidiaryAccountId != null)
                                      if (voucher.SubsidiaryAccountId > 0)
                                      {
                                          vDetailPoco.SubsidiaryAccountId = (int)voucher.SubsidiaryAccountId;
                                      }

                                  if (voucher.DepartmentId != null)
                                      if (voucher.DepartmentId > 0)
                                      {
                                          vDetailPoco.DepartmentId = voucher.DepartmentId;
                                      }

                                  if (voucher.DivisionId != null)
                                      if (voucher.DivisionId > 0)
                                      {
                                          vDetailPoco.DivisionId = voucher.DivisionId;
                                      }
                                  if (voucher.SectionId != null)
                                      if (voucher.SectionId > 0)
                                      {
                                          vDetailPoco.SectionId = voucher.SectionId;
                                      }
                                  #endregion "Entity Assignments"


                                  vDetailPoco.TransactionDate = voucherHeader.TransactionDate;

                                  //creditDtl2.VoucherId = vDetail.VoucherId;
                                  //creditDtl2.VoucherDetailId = vDetail.VoucherDetailId;
                                  //creditDtl2.TransactionDate = voucherHeader.TransactionDate;

                                  vDetailPoco.IsCancelled = false;
                                  vDetailPoco.PreviousDebit = vDetail.Debit;
                                  vDetailPoco.PreviousCredit = vDetail.Credit;

                                  vDetailPoco.Credit = Convert.ToDecimal(app.TotalAmount);// - app.VATInputAmount;
                                  //creditDtl2.AccountId = vDetail.AccountId;

                                  if (vDetail.AccountsPayableConfigId != null)
                                      vDetailPoco.AccountsPayableConfigId = vDetail.AccountsPayableConfigId;
                                  else
                                      vDetailPoco.AccountsPayableConfigId = app.APConfig.AccountsPayableConfigId;

                                  if (vDetailPoco.PreviousCredit != vDetailPoco.Credit && vDetailPoco.PreviousCredit > 0)
                                  {
                                      vDetail.Remarks += $"VD#{vDetailPoco.VoucherDetailId} : (Adjusted AP Credit from {vDetailPoco.PreviousCredit.ToString("N2")} to {vDetailPoco.Credit.ToString("N2")})";
                                  }
                                  voucher.Detail.Add(vDetailPoco);
                                  //voucher.Detail.TryAddWithoutDuplicates(creditDtl2);

                                  continue;
                              }
                          }

                          if (app.FreightInHandlingPayableAccountId != null)
                          {
                              if (vDetail.AccountId == app.FreightInHandlingPayableAccountId && isFreightInAccountAPExist)
                              {
                                  vDetailPoco.Debit = 0;

                                  #region "Entity Assignments"
                                  if (voucher.ProviderId != null)
                                      if (voucher.ProviderId > 0)
                                      {
                                          vDetailPoco.ProviderId = voucher.ProviderId;

                                      }
                                  if (voucher.CustomerId != null)
                                      if (voucher.CustomerId > 0)
                                      {
                                          vDetailPoco.CustomerId = voucher.CustomerId;
                                      }
                                  if (voucher.ContactId != null)
                                      if (voucher.ContactId > 0)
                                      {
                                          vDetailPoco.ContactId = voucher.ContactId;

                                      }
                                  if (voucher.ClientId != null)
                                      if (voucher.ContactId > 0)
                                      {
                                          vDetailPoco.ClientId = voucher.ClientId;
                                      }

                                  if (voucher.PersonnelId != null)
                                      if (voucher.PersonnelId > 0)
                                      {
                                          vDetailPoco.PersonnelId = voucher.PersonnelId;
                                      }

                                  if (voucher.MemberId != null)
                                      if (voucher.MemberId > 0)
                                      {
                                          vDetailPoco.MemberId = voucher.MemberId;
                                      }

                                  if (voucher.BranchId != null)
                                      if (voucher.BranchId > 0)
                                      {
                                          vDetailPoco.BranchId = voucher.BranchId;

                                      }
                                  if (voucher.SubsidiaryAccountId != null)
                                      if (voucher.SubsidiaryAccountId > 0)
                                      {
                                          vDetailPoco.SubsidiaryAccountId = (int)voucher.SubsidiaryAccountId;
                                      }

                                  if (voucher.DepartmentId != null)
                                      if (voucher.DepartmentId > 0)
                                      {
                                          vDetailPoco.DepartmentId = voucher.DepartmentId;
                                      }

                                  if (voucher.DivisionId != null)
                                      if (voucher.DivisionId > 0)
                                      {
                                          vDetailPoco.DivisionId = voucher.DivisionId;
                                      }
                                  if (voucher.SectionId != null)
                                      if (voucher.SectionId > 0)
                                      {
                                          vDetailPoco.SectionId = voucher.SectionId;
                                      }
                                  #endregion "Entity Assignments"


                                  vDetailPoco.TransactionDate = voucherHeader.TransactionDate;

                                  vDetailPoco.IsCancelled = false;
                                  vDetailPoco.PreviousDebit = vDetail.Debit;
                                  vDetailPoco.PreviousCredit = vDetail.Credit;

                                  vDetailPoco.Credit = Convert.ToDecimal(app.FreightInAmount);

                                  if (vDetailPoco.PreviousCredit != vDetailPoco.Credit && vDetailPoco.PreviousCredit > 0)
                                  {
                                      vDetail.Remarks += $"VD#{vDetailPoco.VoucherDetailId} : (Adjusted Freight In AP from {vDetailPoco.PreviousCredit.ToString("N2")} to {vDetailPoco.Credit.ToString("N2")})";
                                  }

                                  voucher.Detail.Add(vDetailPoco);
                                  //voucher.Detail.TryAddWithoutDuplicates(creditDtl2);

                                  continue;

                              }
                          }

                          if (app.FreightInAccountId > 0)
                          {
                              if (vDetail.AccountId == app.FreightInAccountId)
                              {
                                  vDetailPoco.Debit = 0;

                                  #region "Entity Assignments"
                                  if (voucher.ProviderId != null)
                                      if (voucher.ProviderId > 0)
                                      {
                                          vDetailPoco.ProviderId = voucher.ProviderId;

                                      }
                                  if (voucher.CustomerId != null)
                                      if (voucher.CustomerId > 0)
                                      {
                                          vDetailPoco.CustomerId = voucher.CustomerId;
                                      }
                                  if (voucher.ContactId != null)
                                      if (voucher.ContactId > 0)
                                      {
                                          vDetailPoco.ContactId = voucher.ContactId;

                                      }
                                  if (voucher.ClientId != null)
                                      if (voucher.ContactId > 0)
                                      {
                                          vDetailPoco.ClientId = voucher.ClientId;
                                      }

                                  if (voucher.PersonnelId != null)
                                      if (voucher.PersonnelId > 0)
                                      {
                                          vDetailPoco.PersonnelId = voucher.PersonnelId;
                                      }

                                  if (voucher.MemberId != null)
                                      if (voucher.MemberId > 0)
                                      {
                                          vDetailPoco.MemberId = voucher.MemberId;
                                      }

                                  if (voucher.BranchId != null)
                                      if (voucher.BranchId > 0)
                                      {
                                          vDetailPoco.BranchId = voucher.BranchId;

                                      }
                                  if (voucher.SubsidiaryAccountId != null)
                                      if (voucher.SubsidiaryAccountId > 0)
                                      {
                                          vDetailPoco.SubsidiaryAccountId = (int)voucher.SubsidiaryAccountId;
                                      }

                                  if (voucher.DepartmentId != null)
                                      if (voucher.DepartmentId > 0)
                                      {
                                          vDetailPoco.DepartmentId = voucher.DepartmentId;
                                      }

                                  if (voucher.DivisionId != null)
                                      if (voucher.DivisionId > 0)
                                      {
                                          vDetailPoco.DivisionId = voucher.DivisionId;
                                      }
                                  if (voucher.SectionId != null)
                                      if (voucher.SectionId > 0)
                                      {
                                          vDetailPoco.SectionId = voucher.SectionId;
                                      }
                                  #endregion "Entity Assignments"


                                  vDetailPoco.TransactionDate = voucherHeader.TransactionDate;
                                  vDetailPoco.IsCancelled = false;
                                  vDetailPoco.PreviousDebit = vDetail.Debit;
                                  vDetailPoco.PreviousCredit = vDetail.Credit;

                                  vDetailPoco.PreviousCredit = vDetail.Credit;
                                  vDetailPoco.Credit = Convert.ToDecimal(app.FreightInAmount);

                                  if (vDetailPoco.PreviousCredit != vDetailPoco.Credit && vDetailPoco.PreviousCredit > 0)
                                  {
                                      vDetail.Remarks += $"VD#{vDetailPoco.VoucherDetailId} : (Adjusted Freight In from {vDetailPoco.PreviousCredit.ToString("N2")} to {vDetailPoco.Credit.ToString("N2")})";
                                  }

                                  voucher.Detail.Add(vDetailPoco);
                                  //voucher.Detail.TryAddWithoutDuplicates(creditDtl2);

                                  continue;

                              }
                          }

                      }


                  }

                  if (app.APConfig != null)
                  {
                      // Add Accounts Payable Debit Entries if not exist
                      if (isAPAccountExist && !isAPDebitAccountExist)
                      {
                          vDetailPoco = new McREAD.GlobalClasses.cVoucherDetail();

                          vDetailPoco.VoucherId = voucherHeader.VoucherId;
                          vDetailPoco.Debit = 0;

                          #region "Entity Assignments"
                          if (voucher.ProviderId != null)
                              if (voucher.ProviderId > 0)
                              {
                                  vDetailPoco.ProviderId = voucher.ProviderId;

                              }
                          if (voucher.CustomerId != null)
                              if (voucher.CustomerId > 0)
                              {
                                  vDetailPoco.CustomerId = voucher.CustomerId;
                              }
                          if (voucher.ContactId != null)
                              if (voucher.ContactId > 0)
                              {
                                  vDetailPoco.ContactId = voucher.ContactId;

                              }
                          if (voucher.ClientId != null)
                              if (voucher.ContactId > 0)
                              {
                                  vDetailPoco.ClientId = voucher.ClientId;
                              }

                          if (voucher.PersonnelId != null)
                              if (voucher.PersonnelId > 0)
                              {
                                  vDetailPoco.PersonnelId = voucher.PersonnelId;
                              }

                          if (voucher.MemberId != null)
                              if (voucher.MemberId > 0)
                              {
                                  vDetailPoco.MemberId = voucher.MemberId;
                              }

                          if (voucher.BranchId != null)
                              if (voucher.BranchId > 0)
                              {
                                  vDetailPoco.BranchId = voucher.BranchId;

                              }
                          if (voucher.SubsidiaryAccountId != null)
                              if (voucher.SubsidiaryAccountId > 0)
                              {
                                  vDetailPoco.SubsidiaryAccountId = (int)voucher.SubsidiaryAccountId;
                              }

                          if (voucher.DepartmentId != null)
                              if (voucher.DepartmentId > 0)
                              {
                                  vDetailPoco.DepartmentId = voucher.DepartmentId;
                              }

                          if (voucher.DivisionId != null)
                              if (voucher.DivisionId > 0)
                              {
                                  vDetailPoco.DivisionId = voucher.DivisionId;
                              }
                          if (voucher.SectionId != null)
                              if (voucher.SectionId > 0)
                              {
                                  vDetailPoco.SectionId = voucher.SectionId;
                              }
                          #endregion "Entity Assignments"


                          vDetailPoco.PreviousDebit = 0;
                          vDetailPoco.Debit = Convert.ToDecimal(app.TotalAmount);
                          vDetailPoco.Credit = 0;

                          vDetailPoco.AccountId = Convert.ToInt32(app.APConfig.DebitAccountId);


                          //voucher.Detail.Add(creditDtl);
                          voucher.Detail.TryAddWithoutDuplicates(vDetailPoco);

                          isAPDebitAccountExist = true;

                      }

                      // Add Accounts Payable Credit Entry if not exist
                      if (isAPAccountExist && !isAPCreditAccountExist)
                      {
                          vDetailPoco = new McREAD.GlobalClasses.cVoucherDetail();

                          vDetailPoco.VoucherId = voucherHeader.VoucherId;
                          vDetailPoco.Debit = 0;

                          #region "Entity Assignments"
                          if (voucher.ProviderId != null)
                              if (voucher.ProviderId > 0)
                              {
                                  vDetailPoco.ProviderId = voucher.ProviderId;

                              }
                          if (voucher.CustomerId != null)
                              if (voucher.CustomerId > 0)
                              {
                                  vDetailPoco.CustomerId = voucher.CustomerId;
                              }
                          if (voucher.ContactId != null)
                              if (voucher.ContactId > 0)
                              {
                                  vDetailPoco.ContactId = voucher.ContactId;

                              }
                          if (voucher.ClientId != null)
                              if (voucher.ContactId > 0)
                              {
                                  vDetailPoco.ClientId = voucher.ClientId;
                              }

                          if (voucher.PersonnelId != null)
                              if (voucher.PersonnelId > 0)
                              {
                                  vDetailPoco.PersonnelId = voucher.PersonnelId;
                              }

                          if (voucher.MemberId != null)
                              if (voucher.MemberId > 0)
                              {
                                  vDetailPoco.MemberId = voucher.MemberId;
                              }

                          if (voucher.BranchId != null)
                              if (voucher.BranchId > 0)
                              {
                                  vDetailPoco.BranchId = voucher.BranchId;

                              }
                          if (voucher.SubsidiaryAccountId != null)
                              if (voucher.SubsidiaryAccountId > 0)
                              {
                                  vDetailPoco.SubsidiaryAccountId = (int)voucher.SubsidiaryAccountId;
                              }

                          if (voucher.DepartmentId != null)
                              if (voucher.DepartmentId > 0)
                              {
                                  vDetailPoco.DepartmentId = voucher.DepartmentId;
                              }

                          if (voucher.DivisionId != null)
                              if (voucher.DivisionId > 0)
                              {
                                  vDetailPoco.DivisionId = voucher.DivisionId;
                              }
                          if (voucher.SectionId != null)
                              if (voucher.SectionId > 0)
                              {
                                  vDetailPoco.SectionId = voucher.SectionId;
                              }
                          #endregion "Entity Assignments"

                          vDetailPoco.PreviousDebit = 0;
                          vDetailPoco.Credit = Convert.ToDecimal(app.TotalAmount);
                          vDetailPoco.Debit = 0;

                          vDetailPoco.AccountId = Convert.ToInt32(app.APConfig.CreditAccountId);
                          vDetailPoco.AccountsPayableConfigId = app.APConfig.AccountsPayableConfigId;

                          //voucher.Detail.Add(creditDtl);
                          voucher.Detail.TryAddWithoutDuplicates(vDetailPoco);

                          isAPCreditAccountExist = true;

                      }

                  }

                  //add Discount entry, if not exist
                  if (app.DiscountAccountId != null)
                  {
                      if (app.Discount > 0 && !isDiscountAccountExist)
                      {
                          vDetailPoco = new McREAD.GlobalClasses.cVoucherDetail();

                          vDetailPoco.VoucherId = voucherHeader.VoucherId;

                          #region "Entity Assignments"
                          if (voucher.ProviderId != null)
                              if (voucher.ProviderId > 0)
                              {
                                  vDetailPoco.ProviderId = voucher.ProviderId;

                              }
                          if (voucher.CustomerId != null)
                              if (voucher.CustomerId > 0)
                              {
                                  vDetailPoco.CustomerId = voucher.CustomerId;
                              }
                          if (voucher.ContactId != null)
                              if (voucher.ContactId > 0)
                              {
                                  vDetailPoco.ContactId = voucher.ContactId;

                              }
                          if (voucher.ClientId != null)
                              if (voucher.ContactId > 0)
                              {
                                  vDetailPoco.ClientId = voucher.ClientId;
                              }

                          if (voucher.PersonnelId != null)
                              if (voucher.PersonnelId > 0)
                              {
                                  vDetailPoco.PersonnelId = voucher.PersonnelId;
                              }

                          if (voucher.MemberId != null)
                              if (voucher.MemberId > 0)
                              {
                                  vDetailPoco.MemberId = voucher.MemberId;
                              }

                          if (voucher.BranchId != null)
                              if (voucher.BranchId > 0)
                              {
                                  vDetailPoco.BranchId = voucher.BranchId;

                              }
                          if (voucher.SubsidiaryAccountId != null)
                              if (voucher.SubsidiaryAccountId > 0)
                              {
                                  vDetailPoco.SubsidiaryAccountId = (int)voucher.SubsidiaryAccountId;
                              }

                          if (voucher.DepartmentId != null)
                              if (voucher.DepartmentId > 0)
                              {
                                  vDetailPoco.DepartmentId = voucher.DepartmentId;
                              }

                          if (voucher.DivisionId != null)
                              if (voucher.DivisionId > 0)
                              {
                                  vDetailPoco.DivisionId = voucher.DivisionId;
                              }
                          if (voucher.SectionId != null)
                              if (voucher.SectionId > 0)
                              {
                                  vDetailPoco.SectionId = voucher.SectionId;
                              }
                          #endregion "Entity Assignments"

                          vDetailPoco.PreviousCredit = 0;

                          vDetailPoco.Debit = 0;

                          vDetailPoco.Credit = Convert.ToDecimal(app.Discount);

                          vDetailPoco.AccountId = (int)app.DiscountAccountId;

                          //voucher.Detail.Add(creditDtl2);
                          voucher.Detail.TryAddWithoutDuplicates(vDetailPoco);


                      }
                  }

                  //add Freight Handling Charges entry, if not exist
                  if (Enterprise.Controls.Globals.CompanyAccountSetup.FreightHandlingChargesId != null)
                  {
                      if (app.FreightInAmount > 0 && !isFreightInAccountExist)
                      {
                          vDetailPoco = new McREAD.GlobalClasses.cVoucherDetail();

                          vDetailPoco.VoucherId = voucherHeader.VoucherId;

                          #region "Entity Assignments"
                          if (voucher.ProviderId != null)
                              if (voucher.ProviderId > 0)
                              {
                                  vDetailPoco.ProviderId = voucher.ProviderId;

                              }
                          if (voucher.CustomerId != null)
                              if (voucher.CustomerId > 0)
                              {
                                  vDetailPoco.CustomerId = voucher.CustomerId;
                              }
                          if (voucher.ContactId != null)
                              if (voucher.ContactId > 0)
                              {
                                  vDetailPoco.ContactId = voucher.ContactId;

                              }
                          if (voucher.ClientId != null)
                              if (voucher.ContactId > 0)
                              {
                                  vDetailPoco.ClientId = voucher.ClientId;
                              }

                          if (voucher.PersonnelId != null)
                              if (voucher.PersonnelId > 0)
                              {
                                  vDetailPoco.PersonnelId = voucher.PersonnelId;
                              }

                          if (voucher.MemberId != null)
                              if (voucher.MemberId > 0)
                              {
                                  vDetailPoco.MemberId = voucher.MemberId;
                              }

                          if (voucher.BranchId != null)
                              if (voucher.BranchId > 0)
                              {
                                  vDetailPoco.BranchId = voucher.BranchId;

                              }
                          if (voucher.SubsidiaryAccountId != null)
                              if (voucher.SubsidiaryAccountId > 0)
                              {
                                  vDetailPoco.SubsidiaryAccountId = (int)voucher.SubsidiaryAccountId;
                              }

                          if (voucher.DepartmentId != null)
                              if (voucher.DepartmentId > 0)
                              {
                                  vDetailPoco.DepartmentId = voucher.DepartmentId;
                              }

                          if (voucher.DivisionId != null)
                              if (voucher.DivisionId > 0)
                              {
                                  vDetailPoco.DivisionId = voucher.DivisionId;
                              }
                          if (voucher.SectionId != null)
                              if (voucher.SectionId > 0)
                              {
                                  vDetailPoco.SectionId = voucher.SectionId;
                              }
                          #endregion "Entity Assignments"

                          vDetailPoco.PreviousCredit = 0;
                          vDetailPoco.Credit = 0;
                          vDetailPoco.Debit = Convert.ToDecimal(app.FreightInAmount);

                          vDetailPoco.AccountId = (int)Enterprise.Controls.Globals.CompanyAccountSetup.FreightHandlingChargesId;

                          voucher.Detail.TryAddWithoutDuplicates(vDetailPoco);

                      }
                  }

                  //add Freight Handling Payable entry, if not exist
                  if (Enterprise.Controls.Globals.CompanyAccountSetup.FreightHandlingPayableId != null)
                  {
                      if (app.FreightInAmount > 0 && !isFreightInAccountAPExist)
                      {
                          vDetailPoco = new McREAD.GlobalClasses.cVoucherDetail();

                          vDetailPoco.VoucherId = voucherHeader.VoucherId;

                          vDetailPoco.Debit = 0;

                          #region "Entity Assignments"
                          if (voucher.ProviderId != null)
                              if (voucher.ProviderId > 0)
                              {
                                  vDetailPoco.ProviderId = voucher.ProviderId;

                              }
                          if (voucher.CustomerId != null)
                              if (voucher.CustomerId > 0)
                              {
                                  vDetailPoco.CustomerId = voucher.CustomerId;
                              }
                          if (voucher.ContactId != null)
                              if (voucher.ContactId > 0)
                              {
                                  vDetailPoco.ContactId = voucher.ContactId;

                              }
                          if (voucher.ClientId != null)
                              if (voucher.ContactId > 0)
                              {
                                  vDetailPoco.ClientId = voucher.ClientId;
                              }

                          if (voucher.PersonnelId != null)
                              if (voucher.PersonnelId > 0)
                              {
                                  vDetailPoco.PersonnelId = voucher.PersonnelId;
                              }

                          if (voucher.MemberId != null)
                              if (voucher.MemberId > 0)
                              {
                                  vDetailPoco.MemberId = voucher.MemberId;
                              }

                          if (voucher.BranchId != null)
                              if (voucher.BranchId > 0)
                              {
                                  vDetailPoco.BranchId = voucher.BranchId;

                              }
                          if (voucher.SubsidiaryAccountId != null)
                              if (voucher.SubsidiaryAccountId > 0)
                              {
                                  vDetailPoco.SubsidiaryAccountId = (int)voucher.SubsidiaryAccountId;
                              }

                          if (voucher.DepartmentId != null)
                              if (voucher.DepartmentId > 0)
                              {
                                  vDetailPoco.DepartmentId = voucher.DepartmentId;
                              }

                          if (voucher.DivisionId != null)
                              if (voucher.DivisionId > 0)
                              {
                                  vDetailPoco.DivisionId = voucher.DivisionId;
                              }
                          if (voucher.SectionId != null)
                              if (voucher.SectionId > 0)
                              {
                                  vDetailPoco.SectionId = voucher.SectionId;
                              }
                          #endregion "Entity Assignments"

                          vDetailPoco.PreviousCredit = 0;
                          vDetailPoco.Credit = Convert.ToDecimal(app.FreightInAmount);

                          vDetailPoco.AccountId = (int)Enterprise.Controls.Globals.CompanyAccountSetup.FreightHandlingPayableId;

                          voucher.Detail.TryAddWithoutDuplicates(vDetailPoco);

                      }
                  }

              }




              jv = XpoMapper<VoucherHeader, McREAD.GlobalClasses.cVoucher>.Map(source: voucherHeader);
              jv.Detail.Clear();
          }
          else
          {
              jv = new McREAD.GlobalClasses.cVoucher
              {
                  DocCode = DocumentTypeCodes.GeneralJournalDocumentCode,
                  TransactionDate = rr.TransactionDate,
                  ProviderId = rr.ProviderId,
                  HostBranchId = Convert.ToInt32(prepaymentVoucher.HostBranchId),
                  CostCenterId = prepaymentVoucher.CostCenterId,
                  Detail = new List<McREAD.GlobalClasses.cVoucherDetail>()
              };
          }

          // Purchases
          McREAD.GlobalClasses.cVoucherDetail voucherDetailDebit = new McREAD.GlobalClasses.cVoucherDetail();
          McREAD.GlobalClasses.cVoucherDetail voucherDetailDebitVAT = new McREAD.GlobalClasses.cVoucherDetail();
          McREAD.GlobalClasses.cVoucherDetail voucherDetailCredit = new McREAD.GlobalClasses.cVoucherDetail();

          //liquidate the purchases trade account
          voucherDetailDebit.VoucherId = prepaymentVoucher.VoucherId;
          voucherDetailDebit.TransactionDate = prepaymentVoucher.TransactionDate;
          voucherDetailDebit.ProviderId = prepaymentVoucher.ProviderId;
          voucherDetailDebit.IsCancelled = false;
          voucherDetailDebit.Debit = liquidationAmount - vatAmount;
          voucherDetailDebit.Credit = 0;
          voucherDetailDebit.AccountId = Enterprise.Controls.Globals.CompanyAccountSetup.PurchasesTradeId;
          voucherDetailDebit.SetSubsidiaryEntity(accountId: voucherDetailDebit.AccountId, branchId: Enterprise.Controls.Globals.DefaultBranch.BranchId);
          jv.Detail.Add(voucherDetailDebit);


          // VAT
          if (vatAmount > 0)
          {
              voucherDetailDebitVAT.VoucherDetailId = 0;
              voucherDetailDebitVAT.Credit = 0;
              voucherDetailDebitVAT.Debit = vatAmount;

              //voucherDetailDebitVAT.Debit = Convert.ToDecimal(currentLiquidation != null ? currentLiquidation.VAT_InputAmount : liquidationRecord.VatAmount);
              voucherDetailDebitVAT.AccountId = (int)Enterprise.Controls.Globals.CompanyAccountSetup.VAT_InputId;
              voucherDetailDebitVAT.ProviderId = prepaymentVoucher.ProviderId;
              jv.Detail.Add(voucherDetailDebitVAT);
          }

          // Supplier Advance
          voucherDetailCredit.VoucherDetailId = 0;
          voucherDetailCredit.Debit = 0;

          voucherDetailCredit.AccountId = liquidationCreditSide;

          voucherDetailCredit.SetSubsidiaryEntity(accountId: voucherDetailCredit.AccountId, contactId: prepaymentVoucher.ContactId,
          customerId: prepaymentVoucher.CustomerId, providerId: prepaymentVoucher.ProviderId, personnelId: prepaymentVoucher.PersonnelId,
          clientId: prepaymentVoucher.ClientId, branchId: prepaymentVoucher.BranchId, subsidiaryAccountId: prepaymentVoucher.SubsidiaryAccountId,
          memberId: prepaymentVoucher.MemberId, departmentId: prepaymentVoucher.DepartmentId, divisionId: prepaymentVoucher.DivisionId,
          sectionId: prepaymentVoucher.SectionId);

          voucherDetailCredit.Credit = liquidationAmount;
          //voucherDetailCredit.Credit = Convert.ToDecimal(Math.Min(prePaymentChk.CheckAmount, currentLiquidation != null ? currentLiquidation.TotalCostTaxIncluded : liquidationRecord.NetAmount));
          jv.Detail.Add(voucherDetailCredit);

          var saved = Globals.GenerateVoucher(jv, session);

          SaveLiquidationLink(saved, prepaymentVoucher, rr, po);
      }

      */

    }
} 
