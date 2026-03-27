using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using Enterprise.Types.GeneratedTypes.XPO;
using DevExpress.XtraEditors.Controls ;
using DevExpress.XtraGrid.Views.Grid;
using Enterprise.Controls.Helpers;
using DevExpress.Xpo;
using McREAD.Utilities;
using System.Linq;
using DevExpress.Utils.Extensions;
using DevExpress.CodeParser.Diagnostics;
using Enterprise.Types.Generated.XPO.SMSMessaging;
using Enterprise.Types.Generated.XPO.Database;
using System.Collections;
using Enterprise.Controls.DerivedClasses;

namespace Enterprise.Controls
{
    public partial class xctlPOHeader : Enterprise.Controls.DerivedClasses.McControl
    {

        private bool _IsEditMode = false;
        private DocumentType docType;

        public Session session
        {
            get;
            set;
        }
        // Declare the delegate (if using non-generic pattern).
        public delegate void OnProviderSelectedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnProviderSelectedEventHandler OnProviderSelectedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnProviderSelectedEvent()
        {
            // Raise the event by using the () operator.
            if (OnProviderSelectedEvent != null)
                OnProviderSelectedEvent(this, new EventArgs());
        }
        // Declare the delegate (if using non-generic pattern).
        public delegate void OnPRNumberUpdatedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnPRNumberUpdatedEventHandler OnPRNumberUpdatedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnPRNumberUpdatedEvent()
        {
            // Raise the event by using the () operator.
            if (OnPRNumberUpdatedEvent != null)
                OnPRNumberUpdatedEvent(this, new EventArgs());
        }

        // Declare the delegate (if using non-generic pattern).
        public delegate void OnPONumberUpdatedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnPONumberUpdatedEventHandler OnPONumberUpdatedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnPONumberUpdatedEvent()
        {
            // Raise the event by using the () operator.
            if (OnPONumberUpdatedEvent != null)
                OnPONumberUpdatedEvent(this, new EventArgs());
        }

        // Declare the delegate (if using non-generic pattern).
        public delegate void OnPQNumberUpdatedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnPQNumberUpdatedEventHandler OnPQNumberUpdatedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnPQNumberUpdatedEvent()
        {
            // Raise the event by using the () operator.
            if (OnPQNumberUpdatedEvent != null)
                OnPQNumberUpdatedEvent(this, new EventArgs());
        }


        private ContactInfo supplierContactDetails;

        private DateTime _DueDate;
        public DateTime DueDate
        {
            get { return _DueDate; }
            set { _DueDate = value; }
        }

        private string _ReferenceDoc;
        public string ReferenceDoc
        {
            get { return _ReferenceDoc; }
            set
            {
                _ReferenceDoc = value;
            }
        }

        private string _PO_DocNo;
        public string PO_DocNo
        {
            get { return _PO_DocNo; }
            set
            {
                _PO_DocNo = value;
            }
        }
        private Personnel _Personnel;
        public Personnel personnel
        {
            get { return _Personnel; }
            set { _Personnel = value; }
        }

        public Provider provider;

        private int _ProviderId;
        public int ProviderId
        {
            get { return _ProviderId; }
            set
            {
                _ProviderId = value;
            }
        }

        public Provider Shipper
        {
            get; set;
        }

        public string ProviderContactIds
        {
            get;
            set;
        }
        public PurchaseOrder purchaseOrder;

        private int _PurchaseOrderId;
        public int PurchaseOrderId
        {
            get { return _PurchaseOrderId; }
            set
            {
                _PurchaseOrderId = value;
            }
        }
        private int _PurchaseRequestId;
        public int PurchaseRequestId
        {
            get { return _PurchaseRequestId; }
            set
            {
                _PurchaseRequestId = value;
            }
        }

        private int _PriceQuotationId;
        public int PriceQuotationId
        {
            get { return _PriceQuotationId; }
            set
            {
                _PriceQuotationId = value;
            }
        }

        private int _TransactionId;
        public int TransactionId
        {
            get { return _TransactionId; }
            set
            {
                _TransactionId = value;
            }
        }

        private Decimal _TotalCost;
        public Decimal TotalCost
        {
            get { return _TotalCost; }
            set
            {
                _TotalCost = value;
            }
        }


        public decimal TotalCostTaxExcluded
        {
            get;
            set;
        }
        public decimal TotalCostTaxIncluded
        {
            get;
            set;
        }

        public decimal VAT_InputAmount
        {
            get;
            set;
        }

        private Int32 _DocumentId;
        public Int32 DocumentId
        {
            get { return _DocumentId; }
            set
            {
                _DocumentId = value;
            }
        }

        private String _DocCode;
        public String DocCode
        {
            get { return _DocCode; }
            set
            {
                _DocCode = value;
            }
        }


        public bool IsEditMode
        {
            get { return _IsEditMode; }
            set
            {
                _IsEditMode = value;
            }
        }


        public bool IsPOHeaderOK()
        {
            if (this.ProviderId > 0)
            {
                if (this.radioGroupPaymentTerm.EditValue != null)
                {
                    if (this.dateEditTransactionDate.EditValue != null)
                        return true;
                    else
                        MessageBox.Show("Transaction Date Not Specified");
                }
                else
                    MessageBox.Show("No Payment Term Selected");
            }
            else
            {
                MessageBox.Show("No Provider Selected");
            }

            return false;
        }
        public xctlPOHeader()
        {
            InitializeComponent();
            if (!Enterprise.Controls.Globals.IsInDesignMode())
            {
                this.layoutControl.SetLayoutControlDefaultOptions();
                //this.layoutControl1.SetLayoutControlDefaultOptions();
            }

        }
        private void lookUpEdit1_EditValueChanged(object sender, EventArgs e)
        {
            LookUpEdit lok = sender as LookUpEdit;
            if (lok.EditValue != null)
            {
                provider = null;
                provider = new Provider();

                this.ProviderId = Convert.ToInt32(lok.EditValue);

                provider = provider.Load(Convert.ToInt32(lok.EditValue));

                supplierContactDetails = new ContactInfo();
                supplierContactDetails = supplierContactDetails.Load(Convert.ToInt32(provider.ContactInfoId));
                this.textEditAddress.Text = supplierContactDetails.Address1 + ", " + supplierContactDetails.Address2;
                //provider = null;
            }
        }


        public PurchaseOrder SavePOHeader(Session session)
        {
         
            DocumentLog docLog = new DocumentLog(session);
            //PurchaseOrder purchaseOrder;
            DocumentInfoView docLogInfoView = null;
            TransactionLog transLog;
            transLog = new TransactionLog(session);
            if (this.purchaseOrder == null)
            {
                this.purchaseOrder = new PurchaseOrder(session);
                this.purchaseOrder.DocumentId = docLog.GetNextDocNo(this.DocCode, Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(this.dateEditTransactionDate.EditValue), Convert.ToInt32(Globals.DefaultBranch.BranchId), null, currentSeries);
                docLogInfoView = DocumentInfoView.GetByDocumentId(this.purchaseOrder.DocumentId);
                docLog = docLog.Load(this.purchaseOrder.DocumentId);
               transLog.GetTransactionLogId(Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(this.dateEditTransactionDate.EditValue), docLogInfoView.DocNo +" - "+ Convert.ToString(this.provider.ProviderName) + " Amount: " + Convert.ToString(this.TotalCost), "PO-Entry", hostBranch: Globals.DefaultBranch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: purchaseOrder.DocumentId);
                //this.lookUpEditPONumber.Properties.NullText = docLog.DocNo;
                this.purchaseOrder.HostBranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
                //this.lookUpEditPONumber.Text = docLog.DocNo;
                this.purchaseOrder.ProviderId = this.provider.ProviderId;
                transLog.DocumentId = this.purchaseOrder.DocumentId;
                transLog.Save();
                transLog.Reload();
            }
            else
            {
                // purchaseOrder = this.purchaseOrder;
                docLog = docLog.Load(this.purchaseOrder.DocumentId);
                docLogInfoView = DocumentInfoView.GetByDocumentId(this.purchaseOrder.DocumentId);

                transLog.GetTransactionLogId(Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(this.dateEditTransactionDate.EditValue), docLogInfoView.DocNo + " - " + Convert.ToString(this.provider.ProviderName) + " Amount: " + Convert.ToString(this.TotalCost), "PO-Edit", hostBranch: Globals.DefaultBranch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: docLog.DocumentId);
            }
            this.TransactionId = transLog.TransactionId;
            this.purchaseOrder.TransactionId = transLog.TransactionId;
            this.purchaseOrder.ProviderId = this.ProviderId;
            if (this.Shipper != null)
            {
                this.purchaseOrder.FreightHandlerProviderId = this.Shipper.ProviderId;
            }
            this.purchaseOrder.ProviderContactIds = this.ProviderContactIds;
            this.purchaseOrder.PriceQuotationId = this.PriceQuotationId;
            this.purchaseOrder.PurchaseRequestId = this.PurchaseRequestId;

            this.purchaseOrder.OrderedBy = Convert.ToInt32(this.personnel.PersonnelId);
            this.purchaseOrder.TransactionDate = Convert.ToDateTime(this.dateEditTransactionDate.EditValue);
            this.purchaseOrder.PaymentTerm = Convert.ToInt32(this.radioGroupPaymentTerm.EditValue);
            this.purchaseOrder.IsCancelled = false;
            this.purchaseOrder.TotalAmount = this.TotalCost;
            this.purchaseOrder.TotalAmountTaxExcluded = this.TotalCostTaxExcluded;
            this.purchaseOrder.TotalAmountTaxIncluded = this.TotalCostTaxIncluded;
            this.purchaseOrder.TotalTaxAmount = this.VAT_InputAmount;
            //this.purchaseOrder.
         //   this.purchaseOrder.PrepaymentAmount = Convert.ToDecimal(calcEditPrePaymentAmount.EditValue);


            this.purchaseOrder.IsCancelled = false;
            this.purchaseOrder.POStatus = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Pending);
            if (this.textEditRemarks.EditValue != null)
                this.purchaseOrder.Remarks = textEditRemarks.EditValue.ToString();
/*

            if (this.purchaseOrder.PrepaymentAmount > 0)
            {
                int? poDocId = this.purchaseOrder.CheckVoucherDocumentId;
                DocumentLog docLogCV = new DocumentLog(session);
                VoucherHeader voucherHeader = null;
                // docLogCV = new DocumentLog(session);
                if (this.purchaseOrder.CheckVoucherDocumentId == null)
                {
                    poDocId = docLogCV.GetNextDocNo(Enterprise.Controls.DocumentTypeCodes.CheckVoucherDocumentCode, Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), this.purchaseOrder.TransactionDate, Globals.DefaultBranch.BranchId);
                    voucherHeader = new VoucherHeader(session);
                    voucherHeader.DocumentId = Convert.ToInt32(poDocId);
                    transLog.GetTransactionLogId(Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(this.dateEditTransactionDate.EditValue), Convert.ToString(this.provider.ProviderName) + " Amount: " + Convert.ToString(this.TotalCost), "CV-Entry", hostBranch: Globals.DefaultBranch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: poDocId);
                }
                else
                {
                    voucherHeader = VoucherHeader.GetByDocumentId(Convert.ToInt32(poDocId));
                    transLog.GetTransactionLogId(Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(this.dateEditTransactionDate.EditValue), Convert.ToString(this.provider.ProviderName) + " Amount: " + Convert.ToString(this.TotalCost), "CV-Edit", hostBranch: Globals.DefaultBranch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: voucherHeader.DocumentId);
                    if (voucherHeader.TotalAmount!=purchaseOrder.PrepaymentAmount)
                    {
                        var chk = CheckRegister.GetByVoucherId((int)voucherHeader.DocumentId, session);
                        if (chk != null)
                            if (chk.CheckNumber != null)
                                if (chk.CheckNumber.Trim() != string.Empty)                                    
                                {
                                    var pers = PersonnelView.GetByPersonnelId(10029);
                                    if (pers.Phone != null)
                                        if ((pers.Phone.Trim() != string.Empty))
                                        {
                                            string message = "BMIS System Generated Message: Prepayment amount was changed from " + voucherHeader.TotalAmount + " to " + purchaseOrder.PrepaymentAmount +
                                             "Ref: " + Types.Generated.XPO.Database.DocumentInfoView.GetByDocumentId((int)poDocId).DocNo + "/" +
                                                       Types.Generated.XPO.Database.DocumentInfoView.GetByDocumentId((int)voucherHeader.DocumentId).DocNo;
                                            SMS_Outbox.SendSMS(message: message, receiverPhone: pers.Phone, personnelId: Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId, hostBranchId: Enterprise.Controls.Globals.DefaultBranch.BranchId, isSystemGenerated: true, session: session);

                                        }
                                }
                    }
                }


                if (!voucherHeader.IsChecked)
                {
                    voucherHeader.Particulars = "Pre-payment for purchases with PO reference ->" + docLog.BranchDocNo;

                    docLogCV = docLogCV.Load(Convert.ToInt32(poDocId));

                    //store CV doc ID in purchase Order

                    if (purchaseOrder.CheckVoucherDocumentId == null)
                        this.purchaseOrder.CheckVoucherDocumentId = poDocId;

                    //create voucher header

                    voucherHeader.VoucherNumber = docLogCV.DocNo;
                    voucherHeader.TransactionId = transLog.TransactionId;
                    voucherHeader.TransactionDate = this.purchaseOrder.TransactionDate; //.AddDays(this.purchaseOrder.PaymentTerm);
                    voucherHeader.ProviderId = this.purchaseOrder.ProviderId;

                    voucherHeader.Name = provider.ProviderName;
                    voucherHeader.DatePrepared = DateTime.Now;
                    voucherHeader.IsValidated = false;
                    voucherHeader.IsCancelled = false;
                    voucherHeader.IsForLiquidation = true;
                    voucherHeader.HostBranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
                    voucherHeader.TotalAmount = Convert.ToDecimal(this.purchaseOrder.PrepaymentAmount);

                    // voucherHeader.PreparedBy = PurchaseOrder.OrderedBy personnel.Fullname ;
                    voucherHeader.StatusId = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Pending);

                    voucherHeader.Save();
                    voucherHeader.Reload();


                    var vDtls = VoucherDetail.GetByVoucherId(voucherHeader.VoucherId);

                    if (vDtls.Count > 0)
                    {
                        foreach (VoucherDetail vDetail in vDtls)
                        {
                            if (vDetail.Debit > 0)
                            {
                                vDetail.TransactionDate = voucherHeader.TransactionDate;
                                vDetail.ProviderId = voucherHeader.ProviderId;
                                vDetail.IsCancelled = false;
                                vDetail.Debit = Convert.ToDecimal(this.purchaseOrder.PrepaymentAmount);
                                vDetail.Credit = 0;
                                vDetail.AccountId = Convert.ToInt32(Enterprise.Controls.Globals.CompanyAccountSetup.AdvancesToSupplierId);
                                vDetail.Save();
                                vDetail.Reload();
                            }
                            if (vDetail.Credit > 0)
                            {
                                //vDetail.VoucherId = voucherHeader.VoucherId;
                                vDetail.TransactionDate = voucherHeader.TransactionDate;
                                //vDetail.ProviderId = voucherHeader.ProviderId;
                                vDetail.IsCancelled = false;
                                vDetail.Debit = 0;
                                vDetail.Credit = Convert.ToDecimal(this.purchaseOrder.PrepaymentAmount);
                                vDetail.AccountId = (int)Enterprise.Controls.Globals.CompanyAccountSetup.CashOnBankId;
                                vDetail.Save();
                                vDetail.Reload();
                            }
                        }
                    }
                    else
                    {
                        //create voucher debit detail entry
                        VoucherDetail vDtl = new VoucherDetail();
                        vDtl.VoucherId = voucherHeader.VoucherId;
                        vDtl.TransactionDate = voucherHeader.TransactionDate;
                        vDtl.ProviderId = voucherHeader.ProviderId;
                        vDtl.IsCancelled = false;
                        vDtl.Debit = Convert.ToDecimal(this.purchaseOrder.PrepaymentAmount);
                        vDtl.Credit = 0;
                        vDtl.AccountId = Convert.ToInt32(Enterprise.Controls.Globals.CompanyAccountSetup.AdvancesToSupplierId);
                        vDtl.Save();
                        vDtl.Reload();

                        //create credit voucher detail entry
                        vDtl.VoucherDetailId = 0;
                        vDtl.Debit = 0;
                        vDtl.Credit = Convert.ToDecimal(this.purchaseOrder.PrepaymentAmount);
                        //if (accSetup.IsCreditPurchasesToCV || PurchaseOrder.PaymentTerm == 0)
                        vDtl.AccountId = (int)Enterprise.Controls.Globals.CompanyAccountSetup.CashOnBankId;
                        //else
                        //    voucherDetail.AccountId = accSetup.AccountsPayableId;
                        vDtl.Save();
                        vDtl.Reload();

                    }

                    Bank bank = Bank.GetBankByAccountId(Enterprise.Controls.Globals.CompanyAccountSetup.CashOnBankId);

                    CheckRegister PaymentCheck = CheckRegister.GetByVoucherId(voucherHeader.VoucherId);
                    if (PaymentCheck == null)
                    {
                        PaymentCheck = new CheckRegister(session);
                        PaymentCheck.VoucherId = voucherHeader.VoucherId;
                    }
                    PaymentCheck.VoucherNumber = docLogCV.DocNo;
                    PaymentCheck.ProviderId = voucherHeader.ProviderId;
                    PaymentCheck.BankId = bank.BankId;
                    PaymentCheck.Payee = voucherHeader.Name;
                    PaymentCheck.PayingBank = bank.BankName;
                    if (PaymentCheck.CheckNumber == string.Empty)
                        PaymentCheck.CheckNumber = "";
                    if (PaymentCheck.CheckDate != DateTime.MinValue)
                    {

                    }
                    else
                        PaymentCheck.CheckDate = DateTime.MinValue; // this.purchaseOrder.TransactionDate.AddDays(this.purchaseOrder.PaymentTerm);
                    PaymentCheck.CheckAmount = this.purchaseOrder.PrepaymentAmount;

                    PaymentCheck.Save();
                    PaymentCheck.Reload();

                    bank = null;
                }

                voucherHeader = null;

                provider = null;
                docLogCV = null;
            }

*/

            this.purchaseOrder.Save();
            this.PurchaseOrderId = this.purchaseOrder.PurchaseOrderId;
            this.purchaseOrder.Reload();

            this.DocumentId = Convert.ToInt32(this.purchaseOrder.DocumentId);

            LoadRef();
            return this.purchaseOrder;

        }



        public PurchaseOrder SavePOHeader(DataViewRecord record, Session session, bool IsSaveSeries = true)
        {
            DocumentLog docLog = new DocumentLog(session);
            this.purchaseOrder = new PurchaseOrder(session);
            TransactionLog transLog = new TransactionLog(session);
            provider = Provider.GetByProviderId(Convert.ToInt32(record["ProviderId"]), session);
            this.TotalCost = Convert.ToDecimal(record["TotalCostTaxIncluded"]);
            string PONo = Convert.ToString(record["PONo"]);
            currentSeries = Convert.ToInt32(PONo.Substring(2));
            transLog.GetTransactionLogId(Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(record["TransactionDate"]), Convert.ToString(this.provider.ProviderName) + " Amount: " + Convert.ToString(this.TotalCost), "PO-Entry", hostBranch: Globals.DefaultBranch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address);
            this.purchaseOrder.DocumentId = docLog.GetNextDocNo(this.DocCode, Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(record["TransactionDate"]), Convert.ToInt32(Globals.DefaultBranch.BranchId), session, currentSeries, ForcedDocNo: record["PONo"].ToString(), IsSaveSeries: IsSaveSeries);
            //this.purchaseOrder.DocumentId = docLog.GetNextDocNo(this.DocCode, Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), this.TransactionDate, Convert.ToInt32(Enterprise.Controls.Globals.DefaultBranch.BranchId), session, currentSeries, ForcedDocNo: this.textEditDocNo.Properties.NullText);

            docLog = docLog.Load(this.purchaseOrder.DocumentId);
            //this.lookUpEditPONumber.Properties.NullText = docLog.DocNo;
            this.purchaseOrder.HostBranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
            //this.lookUpEditPONumber.Text = docLog.DocNo;
            this.purchaseOrder.ProviderId = this.provider.ProviderId;
            this.purchaseOrder.TransactionId = transLog.TransactionId;

            this.purchaseOrder.OrderedBy = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;
            this.purchaseOrder.TransactionDate = Convert.ToDateTime(record["TransactionDate"]);
            this.purchaseOrder.PaymentTerm = Convert.ToInt32(record["Term"]);
            this.purchaseOrder.IsCancelled = false;
            this.purchaseOrder.TotalAmount = Convert.ToDecimal(record["TotalCostTaxExcluded"]);
            this.purchaseOrder.TotalTaxAmount = Convert.ToDecimal(record["TotalTaxAmount"]);
            this.purchaseOrder.TotalAmountTaxIncluded = this.TotalCost;
            this.purchaseOrder.IsCancelled = false;
            this.purchaseOrder.TransactionStatus = Convert.ToInt32(record["Status"]);
            this.purchaseOrder.POStatus = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Pending);

            if (!Convert.IsDBNull(record["Remarks"]))
                this.purchaseOrder.Remarks = Convert.ToString(record["Remarks"]);
            this.purchaseOrder.Save();
            transLog.DocumentId = purchaseOrder.DocumentId;
            transLog.Save();
            return this.purchaseOrder;
        }



        public void GetNextDocNo()
        {
            this.docType = new DocumentType();
            string nextDocNo = docType.GetNextDocNo(this.DocCode);
            this.lookUpEditPONumber.Properties.NullText = nextDocNo;
            this.lookUpEditPONumber.Properties.ReadOnly = true;
            // this.layoutControlItemDocNo.Text = this.DocCode + " No:";
        }


        XPDataView shippers = null;// Globals.ProviderLookUp;
        InheritedControls.XPDataView xpdPQHeaderView=null;
        InheritedControls.XPDataView xpdPRHeaderView = null;

        public void LoadPQHeader()
        {
            xpdPQHeaderView = new InheritedControls.XPDataView();
            xpdPQHeaderView.ViewName = "PQHeaderView";
            xpdPQHeaderView.session = session;
            xpdPQHeaderView.PopulateProperties();
            this.lookUpEditPQNumber.Properties.DataSource = xpdPQHeaderView;
        }

        public void LoadPRHeader()
        {
            xpdPRHeaderView = new InheritedControls.XPDataView();
            xpdPRHeaderView.ViewName = "PRHeaderView";
            xpdPRHeaderView.session = session;
            xpdPRHeaderView.PopulateProperties();
            this.lookUpEditPRNumber.Properties.DataSource = xpdPRHeaderView;
        }
        public void LoadRef(Session session=null)
        {
            
            // Enterprise.Controls.Globals.ProviderClass="S";
            if (session == null)
                session = new Session();

         

            

            shippers = Globals.ProviderLookUpRefresh("S");
            this.searchLookUpEditShipper.Properties.DataSource = shippers;
            Enterprise.Controls.Globals.ProviderClass = "G";
            //  this.providerBindingSource.DataSource = Globals.ProviderLookUp;
            this.providerBindingSource.DataSource = Globals.ProviderLookUp;

            //this.providerTableAdapter.Fill(this.enterpriseDataset.Provider);
            this.personnelViewTableAdapter.Fill(this.enterpriseDataset.PersonnelView);
           // this.pQHeaderViewTableAdapter.Fill(this.enterpriseDataset.PQHeaderView);
           // this.pRHeaderViewTableAdapter.Fill(this.enterpriseDataset.PRHeaderView);
            //this.pOHeaderViewTableAdapter.Fill(this.enterpriseDataset.POHeaderView);
            this.xpDataViewPOHeader1.WhereClause = " HostBranchId=" + Enterprise.Controls.Globals.DefaultBranch.BranchId;
            this.xpDataViewPOHeader1.LoadData();
            // docType = new DocumentType();
            this.DocCode = "PO";
            this.personnel = Enterprise.Controls.Globals.LoggedPersonnel;
            this.radioGroupPaymentTerm.EditValue = 0;
            if (!this.IsEditMode)
                this.dateEditTransactionDate.EditValue = DateTime.Now;
            this.GetNextDocNo();
        }



        string oldAddress = null;
        private void lookUpEditProvider_EditValueChanged(object sender, EventArgs e)
        {
            McSearchLookUpEdit look = sender as McSearchLookUpEdit;
            if (look.EditValue != null)
            {
                this.pQHeaderViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                this.pQHeaderViewTableAdapter.FillByProviderId(this.enterpriseDataset.PQHeaderView, Convert.ToInt32(look.EditValue));
                this.provider = new Provider();
                this.provider = this.provider.Load(Convert.ToInt32(look.EditValue));
                this.ProviderId = Convert.ToInt32(this.lookUpEditProvider.EditValue);
                this.ProviderContactLoadData(this.ProviderId);
                if (this.provider.ContactInfoId != null)
                {
                    ContactInfo info = ContactInfo.GetByContactInfoId(Convert.ToInt32(this.provider.ContactInfoId));
                    if (info != null)
                    {
                        oldAddress = info.Address1;
                        this.textEditAddress.EditValue = info.Address1;
                        IsNewAddress = false;
                    }
                    else
                    {
                        oldAddress = null;
                        this.textEditAddress.EditValue = null;
                        IsNewAddress = true;
                    }
                }

                RaiseOnProviderSelectedEvent();
            }
            else
            {
                //oldAddress = info.Address1;
                this.textEditAddress.EditValue = null;
                // IsNewAddress = false;

            }
        }

        public VoucherHeader PO_Voucher
        {
            get;
            set;
        }

        private void lookUpEditPONumber_EditValueChanged(object sender, EventArgs e)
        {
            McSearchLookUpEdit look = sender as McSearchLookUpEdit;
            if (look != null)
                if (look.EditValue != null)
                {
                    purchaseOrder = new PurchaseOrder();
                    purchaseOrder = purchaseOrder.Load(Convert.ToInt32(look.EditValue));
                    Personnel pers = new Personnel();

                    if (purchaseOrder != null)
                    {
                        this.PurchaseOrderId = purchaseOrder.PurchaseOrderId;
                        pers = pers.Load(Convert.ToInt32(purchaseOrder.OrderedBy));
                        this.IsEditMode = true;
                        this.provider = new Provider();
                        // this.radiopGroupPaymentTerm.EditValue = purchaseOrder.PaymentTerm;
                        this.dateEditTransactionDate.EditValue = purchaseOrder.TransactionDate;
                        this.provider = this.provider.Load(Convert.ToInt32(purchaseOrder.ProviderId));
                        this.ProviderId = this.provider.ProviderId;
                        this.lookUpEditProvider.EditValue = this.provider.ProviderId;
                        this.lookUpEditProvider.Enabled = true;
                        this.radioGroupPaymentTerm.EditValue = purchaseOrder.PaymentTerm;

                        var item = this.radioGroupPaymentTerm.Properties.Items.GetItemByValue(Convert.ToDouble(purchaseOrder.PaymentTerm));

                        this.radioGroupPaymentTerm.SelectedIndex = this.radioGroupPaymentTerm.Properties.Items.IndexOf(item);

                        if (this.purchaseOrder.CheckVoucherDocumentId != null)
                        {
                            PO_Voucher = VoucherHeader.GetByDocumentId((int)this.purchaseOrder.CheckVoucherDocumentId);
                            if (PO_Voucher != null)
                                if (PO_Voucher.IsChecked)
                                {
                                    this.calcEditPrePaymentAmount.Enabled = false;
                                }
                        }

                        if (purchaseOrder.POStatus == Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Served)) ;
                        {

                        }
                        RaiseOnPONumberUpdatedEvent();
                    }
                }
        }

        public PurchaseRequest PurchaseRequest
        {
            get; set;   
        }

        private void lookUpEditPRNumber_EditValueChanged(object sender, EventArgs e)
        {
            McSearchLookUpEdit lok = sender as McSearchLookUpEdit;
            if (lok != null)
                if (lok.EditValue != null)
                {
                    PurchaseRequest = PurchaseRequest.GetByPurchaseRequestId(Convert.ToInt32(lok.EditValue));
                    if (PurchaseRequest != null)
                    {
                        this.PurchaseRequestId = PurchaseRequest.PurchaseRequestId;
                        this.pQHeaderViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                        this.pQHeaderViewTableAdapter.FillByPurchaseRequestId(this.enterpriseDataset.PQHeaderView, PurchaseRequest.PurchaseRequestId);

                        if (PurchaseRequest.RequestedBy > 0)
                        {
                            Personnel pers = Personnel.GetByPersonnelId(Convert.ToInt32(PurchaseRequest.RequestedBy));
                            this.comboBoxEditPurchaser.Properties.NullText = pers.Fullname;
                        }

                        RaiseOnPRNumberUpdatedEvent();
                    }
                }
        }

        private void lookUpEditPQNumber_EditValueChanged(object sender, EventArgs e)
        {
            McSearchLookUpEdit lok = sender as McSearchLookUpEdit;
            if (lok != null)
                if (lok.EditValue != null)
                {
                    PriceQuotation pq = new PriceQuotation();
                    pq = pq.Load(Convert.ToInt32(this.lookUpEditPQNumber.EditValue));
                    this.PriceQuotationId = pq.PriceQuotationId;
                    PurchaseRequest pr = new PurchaseRequest();
                    pr = pr.Load(Convert.ToInt32(pq.PurchaseRequestId));
                    this.PurchaseRequestId = pr.PurchaseRequestId;
                    Personnel pers = new Personnel();
                    pers = pers.Load(Convert.ToInt32(pr.RequestedBy));
                    this.provider = new Provider();
                    this.provider.Load(Convert.ToInt32(pq.ProviderId));
                    this.lookUpEditProvider.Properties.NullText = this.provider.ProviderName;

                    OnPQNumberUpdatedEvent(this, new EventArgs());
                }
        }

        private void xctlPOHeader_Load(object sender, EventArgs e)
        {

            if (!Enterprise.Controls.Globals.IsInDesignMode())
            {
                this.pQHeaderViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                this.pRHeaderViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                this.providerTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                purchaseRequestTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                pOHeaderViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                this.personnelViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;

                LoadRef();
            }
        }
        private int currentSeries = 0;
        private void lookUpEditPONumber_ProcessNewValue(object sender, ProcessNewValueEventArgs e)
        {
            if (e.DisplayValue.ToString().Length != 0)
                if (char.IsDigit(e.DisplayValue.ToString(), 0))
                {
                    currentSeries = Convert.ToInt32(e.DisplayValue);
                    DocumentType docType = new DocumentType();
                    string nextDocNo = docType.GetNextDocNo(this.DocCode, currentSeries);
                    this.lookUpEditPONumber.Properties.NullText = nextDocNo;
                    e.Handled = true;
                }
        }

        private void lookUpEditProvider_CloseUp(object sender, CloseUpEventArgs e)
        {
            //if (Globals.IsConfigure)
           // {
                SearchLookUpEdit searchLookup = sender as SearchLookUpEdit;
                searchLookup.SaveGridLayout(this.Name);
            //}
        }

        private void lookUpEditProvider_Popup(object sender, EventArgs e)
        {
            McSearchLookUpEdit searchLookup = sender as McSearchLookUpEdit;
            searchLookup.RestoreGridLayout(this.Name);

        }

        private void lookUpEditPRNumber_CloseUp(object sender, CloseUpEventArgs e)
        {
            //if (Globals.IsConfigure)
            //{
                McSearchLookUpEdit searchLookup = sender as McSearchLookUpEdit;
                searchLookup.SaveGridLayout(this.Name);
            //}
        }

        private void lookUpEditPRNumber_Popup(object sender, EventArgs e)
        {
            McSearchLookUpEdit searchLookup = sender as McSearchLookUpEdit;
            searchLookup.RestoreGridLayout(this.Name);
        }

        private void lookUpEditPQNumber_CloseUp(object sender, CloseUpEventArgs e)
        {
          //  if (Globals.IsConfigure)
           // {
                McSearchLookUpEdit searchLookup = sender as McSearchLookUpEdit;
                searchLookup.SaveGridLayout(this.Name);
           // }
        }

        private void lookUpEditPQNumber_Popup(object sender, EventArgs e)
        {
            McSearchLookUpEdit searchLookup = sender as McSearchLookUpEdit;
            searchLookup.RestoreGridLayout(this.Name);
        }

        private void lookUpEditPONumber_CloseUp(object sender, CloseUpEventArgs e)
        {
            //if (Globals.IsConfigure)
           // {
                McSearchLookUpEdit searchLookup = sender as McSearchLookUpEdit;
                searchLookup.SaveGridLayout(this.Name);
            //}
        }

        private void lookUpEditPONumber_Popup(object sender, EventArgs e)
        {
            McSearchLookUpEdit searchLookup = sender as McSearchLookUpEdit;
            searchLookup.RestoreGridLayout(this.Name);
        }

        private void searchLookUpEditShipper_EditValueChanged(object sender, EventArgs e)
        {
            McSearchLookUpEdit searchLookup = sender as McSearchLookUpEdit;

            this.Shipper = new Provider();
            this.Shipper = this.Shipper.Load(Convert.ToInt32(searchLookup.EditValue));
        }

        public bool IsValid()
        {
            if (this.lookUpEditProvider.EditValue != null)
                if (this.radioGroupPaymentTerm.EditValue != null)
                    if ((DateTime)dateEditTransactionDate.EditValue != DateTime.MinValue)
                        return true;
            if (this.lookUpEditProvider.EditValue == null)
                this.lookUpEditProvider.BackColor = Color.Beige;
            if (this.radioGroupPaymentTerm.EditValue == null)
                this.radioGroupPaymentTerm.BackColor = Color.Beige;
            if ((DateTime)dateEditTransactionDate.EditValue == DateTime.MinValue)
                dateEditTransactionDate.BackColor = Color.Beige;
            return false;
        }

        public void LoadControls(PurchaseOrder po)
        {
            if (po != null)
            {
                this.lookUpEditProvider.EditValue = po.ProviderId;
                this.lookUpEditProviderContact.EditValue = po.ProviderContactIds;
                this.dateEditTransactionDate.EditValue = po.TransactionDate;

                this.radioGroupPaymentTerm.EditValue = po.PaymentTerm;
                this.radioGroupPaymentTerm.Refresh();

                this.textEditRemarks.EditValue = po.Remarks;
                this.calcEditPrePaymentAmount.EditValue = po.PrepaymentAmount;
                this.ProviderContactLoadData((int)po.ProviderId);
            }
        }

        public void ClearEntries()
        {
            this.lookUpEditProvider.EditValue = null;
            this.lookUpEditProvider.Text = null;
            this.lookUpEditProvider.Properties.NullText = null;
            this.lookUpEditProvider.Refresh();
            this.lookUpEditPONumber.EditValue = null;


            this.searchLookUpEditShipper.EditValue = null;
            this.lookUpEditProviderContact.EditValue = null;
            this.lookUpEditProviderContact.Text = null;
            this.lookUpEditProviderContact.Properties.NullText = null;

            this.dateEditTransactionDate.EditValue = DateTime.Now;

            this.radioGroupPaymentTerm.EditValue = 0;
            this.radioGroupPaymentTerm.Refresh();

            this.textEditRemarks.EditValue = null;
            this.textEditRemarks.Text = null;
            this.textEditRemarks.Refresh();
            this.calcEditPrePaymentAmount.EditValue = 0;
            this.calcEditPrePaymentAmount.Refresh();

            this.provider = null;
            this.ProviderId = 0;
            this.purchaseOrder = null;
            ProviderContactIds = string.Empty;
            this.comboBoxEditPurchaser.EditValue = null;
            this.Shipper = null;
            this.searchLookUpEditShipper.EditValue = null;

        }

        private void gridView1_PopupMenuShowing(object sender, PopupMenuShowingEventArgs e)
        {
            GridView view = sender as GridView;
            view.GridView_PopupMenuShowing(sender, e);
        }

        public new void RestoreLayout(string rootLayoutControlName, bool IsRestoreFromCommon = false)
        {
            // FormHelper.RestoreChildControlSettings(this);
            RegistryTools.LoadChildSettings(Application.CompanyName + "\\" + Application.ProductName + "\\" + this.Name, this);
            base.RestoreLayout(rootLayoutControlName,IsRestoreFromCommon: IsRestoreFromCommon);
            if (this.layoutControlItemPQNumber.Visibility == DevExpress.XtraLayout.Utils.LayoutVisibility.Always)
                this.LoadPQHeader();
            if (this.layoutControlItemPRNumber.Visibility == DevExpress.XtraLayout.Utils.LayoutVisibility.Always)
                this.LoadPRHeader();

            // McREAD.Utilities.CFunctions.RestoreLayoutFromXML(rootLayoutControlName + "_" + this.Name.ToString(), ref this.layoutControl1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            // this.x.xctlEntityType1.RestoreLayout(rootLayoutControlName);
        }

        public new void SaveLayout(string rootLayoutControlName, bool IsSaveToCommon = false)
        {
            // FormHelper.SaveChildControlSettings(this);
            RegistryTools.SaveChildSettings(Application.CompanyName + "\\" + Application.ProductName + "\\" + this.Name, this);
            base.SaveLayout(rootLayoutControlName, IsSaveToCommon: IsSaveToCommon);

            //this.xctlEntityType1.SaveLayout(rootLayoutControlName);
            // McREAD.Utilities.CFunctions.SaveLayoutToXML(rootLayoutControlName + "_" + this.Name.ToString(), this.layoutControl1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
        }

        private void textEditAddress_DoubleClick(object sender, EventArgs e)
        {
            xfrmProvider xfrm = new xfrmProvider();
            xfrm.Tag = this.Tag;
            xfrm.xctlProvider1.DisplayProvider(Convert.ToInt32(this.ProviderId));
            xfrm.ShowDialog();

            if (xfrm.DialogResult == System.Windows.Forms.DialogResult.OK)
            {
                if (xfrm.Provider != null)
                {
                    Enterprise.Controls.Globals.ProviderLookUpRefresh();
                    this.lookUpEditProvider.Properties.DataSource = Enterprise.Controls.Globals.ProviderLookUp;
                    //this.xpDataViewProviders1.LoadData();
                    //this.lookUpEditProvider.Properties.DataSource = this.xpDataViewProviders1;
                    this.lookUpEditProvider.EditValue = Convert.ToInt32(xfrm.Provider.ProviderId);
                    this.lookUpEditProvider.Refresh();
                }
            }
        }

        private bool IsNewAddress = false;
        private void textEditAddress_EditValueChanged(object sender, EventArgs e)
        {
            TextEdit lok = sender as TextEdit;
            if (lok.EditValue != null)
            {
                if (oldAddress != null)
                    if (oldAddress == lok.EditValue.ToString())
                    {
                        IsNewAddress = false;
                    }
                    else
                        IsNewAddress = true;
            }
        }

        private void textEditAddress_Leave(object sender, EventArgs e)
        {
            TextEdit lok = sender as TextEdit;
            if (lok.EditValue != null)
                if (lok.EditValue.ToString() != string.Empty)

                    if (this.provider != null && IsNewAddress)
                    {
                        ContactInfo info = null;
                        if (this.provider.ContactInfoId != null)
                        {
                            info = ContactInfo.GetByContactInfoId(Convert.ToInt32(this.provider.ContactInfoId));
                            if (info != null)
                            {
                                if (info.Address1 != null)
                                    if (info.Address1 != Convert.ToString(lok.EditValue))
                                    {
                                        info.Address1 = Convert.ToString(lok.EditValue);
                                        info.Save();
                                    }
                            }

                        }
                        if (info == null)
                        {
                            info = new ContactInfo();
                            info.Address1 = Convert.ToString(lok.EditValue);
                            info.Save();
                            this.provider.ContactInfoId = info.ContactInfoId;
                            this.provider.Save();
                        }

                    }
        }

        private void lookUpEditProviderContact_DoubleClick(object sender, EventArgs e)
        {
            Enterprise.UI.Dialogs.xfrmContact xfrm = new UI.Dialogs.xfrmContact();
            xfrm.Tag = this.Tag;
            xfrm.HomeProviderId = this.ProviderId;
            xfrm.ShowDialog();
            if (xfrm.DialogResult == System.Windows.Forms.DialogResult.OK)
            {
                if (xfrm.Contact != null)
                {
                    Enterprise.Controls.Globals.ContactLookUpRefresh();
                    this.lookUpEditProviderContact.Properties.DataSource = Enterprise.Controls.Globals.ContactLookUp;
                    //this.xpDataViewProviderContactId1.LoadData();
                    //this.lookUpEditProviderContactId.Properties.DataSource = this.xpDataViewProviderContactId1;
                    this.lookUpEditProviderContact.EditValue = xfrm.Contact.ContactId;
                    this.lookUpEditProviderContact.Refresh();
                }
            }
        }

        public void ProviderContactLoadData(int providerId)
        {
            if (!this.IsInDesignMode())
            {
                string WhereClause = " ProviderId=" + providerId.ToString();
                string strSQL = "SELECT " +
McREAD.Utilities.MoreFunctions.GetFields(this.xpDataViewContacts) + " FROM ContactView ";
                if (WhereClause != null)
                    strSQL += " WHERE " + WhereClause;

                this.xpDataViewContacts.LoadData(new Session().ExecuteQuery(strSQL));
            }
        }

        private void lookUpEditProviderContact_EditValueChanged(object sender, EventArgs e)
        {
            CheckedComboBoxEdit lok = sender as CheckedComboBoxEdit;
            if (lok != null)
                if (lok.EditValue != null)
                    this.ProviderContactIds = Convert.ToString(lok.EditValue);
        }

        private void lookUpEditPONumber_DoubleClick(object sender, EventArgs e)
        {
            lookUpEditPONumber.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.Standard;
            this.lookUpEditPONumber.Properties.ReadOnly = false;
        }

        private void radiopGroupPaymentTerm_Properties_EditValueChanged(object sender, EventArgs e)
        {
            RadioGroup rd = sender as RadioGroup;


        }

        private void radioGroupPaymentTerm_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lookUpEditPRNumber_VisibleChanged(object sender, EventArgs e)
        {

        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.providerBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.enterpriseDataset = new Enterprise.Controls.EnterpriseDataset();
            this.calcEditPrePaymentAmount = new DevExpress.XtraEditors.CalcEdit();
            this.textEditRemarks = new DevExpress.XtraEditors.TextEdit();
            this.dateEditTransactionDate = new DevExpress.XtraEditors.DateEdit();
            this.comboBoxEditPurchaser = new DevExpress.XtraEditors.LookUpEdit();
            this.personnelViewBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.textEditAddress = new DevExpress.XtraEditors.TextEdit();
            this.radioGroupPaymentTerm = new DevExpress.XtraEditors.RadioGroup();
            this.lookUpEditProviderContact = new DevExpress.XtraEditors.CheckedComboBoxEdit();
            this.xpDataViewContacts = new DevExpress.Xpo.XPDataView(this.components);
            this.lookUpEditPRNumber = new Enterprise.Controls.DerivedClasses.McSearchLookUpEdit();
            this.pRHeaderViewBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.mcSearchLookUpEdit1View = new Enterprise.Controls.DerivedClasses.McGridView();
            this.colTransactionDate = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colPurchaseRequestId = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colDocumentId = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colPRNo = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.searchLookUpEditShipper = new Enterprise.Controls.DerivedClasses.McSearchLookUpEdit();
            this.mcGridView1 = new Enterprise.Controls.DerivedClasses.McGridView();
            this.mcGridColumn1 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn2 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn3 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn4 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn5 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn6 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn7 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn8 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn9 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn10 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.lookUpEditProvider = new Enterprise.Controls.DerivedClasses.McSearchLookUpEdit();
            this.mcGridView2 = new Enterprise.Controls.DerivedClasses.McGridView();
            this.mcGridColumn11 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn12 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn13 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn14 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn15 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn16 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn17 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn18 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn19 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn20 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.lookUpEditPONumber = new Enterprise.Controls.DerivedClasses.McSearchLookUpEdit();
            this.mcGridView3 = new Enterprise.Controls.DerivedClasses.McGridView();
            this.lookUpEditPQNumber = new Enterprise.Controls.DerivedClasses.McSearchLookUpEdit();
            this.pQHeaderViewBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.mcGridView4 = new Enterprise.Controls.DerivedClasses.McGridView();
            this.mcGridColumn21 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn22 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colProviderId = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colPriceQuotationId = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.mcGridColumn23 = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colTransactionId = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colPQNo = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.pOHeaderViewBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.xpDataViewPOHeader1 = new Enterprise.Controls.InheritedControls.xpDataViewPOHeader();
            this.personnelBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.personnelTableAdapter = new Enterprise.Controls.EnterpriseDatasetTableAdapters.PersonnelTableAdapter();
            this.providerTableAdapter = new Enterprise.Controls.EnterpriseDatasetTableAdapters.ProviderTableAdapter();
            this.purchaseRequestBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.purchaseRequestTableAdapter = new Enterprise.Controls.EnterpriseDatasetTableAdapters.PurchaseRequestTableAdapter();
            this.pRHeaderViewTableAdapter = new Enterprise.Controls.EnterpriseDatasetTableAdapters.PRHeaderViewTableAdapter();
            this.pOHeaderViewTableAdapter = new Enterprise.Controls.EnterpriseDatasetTableAdapters.POHeaderViewTableAdapter();
            this.pQHeaderViewTableAdapter = new Enterprise.Controls.EnterpriseDatasetTableAdapters.PQHeaderViewTableAdapter();
            this.personnelViewTableAdapter = new Enterprise.Controls.EnterpriseDatasetTableAdapters.PersonnelViewTableAdapter();
            this.bindingSourceShipper = new System.Windows.Forms.BindingSource(this.components);
            this.layoutControlItemPrePaymentAmount = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemRemarks = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemTransDate = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemPurchaser = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemAddress = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemPaymentTerm = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemContactPerson = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemPRNumber = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemShipper = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemProvider = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemPONumber = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemPQNumber = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)(this.Root)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl)).BeginInit();
            this.layoutControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.providerBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.enterpriseDataset)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.calcEditPrePaymentAmount.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditRemarks.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateEditTransactionDate.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateEditTransactionDate.Properties.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.comboBoxEditPurchaser.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.personnelViewBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditAddress.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radioGroupPaymentTerm.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditProviderContact.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewContacts)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditPRNumber.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pRHeaderViewBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mcSearchLookUpEdit1View)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.searchLookUpEditShipper.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mcGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditProvider.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mcGridView2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditPONumber.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mcGridView3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditPQNumber.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pQHeaderViewBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mcGridView4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pOHeaderViewBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewPOHeader1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.personnelBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.purchaseRequestBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSourceShipper)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemPrePaymentAmount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemRemarks)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemTransDate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemPurchaser)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemAddress)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemPaymentTerm)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemContactPerson)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemPRNumber)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemShipper)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemProvider)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemPONumber)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemPQNumber)).BeginInit();
            this.SuspendLayout();
            // 
            // Root
            // 
            this.Root.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItemPRNumber,
            this.layoutControlItemTransDate,
            this.layoutControlItemProvider,
            this.layoutControlItemShipper,
            this.layoutControlItemRemarks,
            this.layoutControlItemPrePaymentAmount,
            this.layoutControlItemPaymentTerm,
            this.layoutControlItemPONumber,
            this.layoutControlItemContactPerson,
            this.layoutControlItemAddress,
            this.layoutControlItemPQNumber});
            this.Root.Size = new System.Drawing.Size(1057, 207);
            // 
            // layoutControl
            // 
            this.layoutControl.Controls.Add(this.lookUpEditPQNumber);
            this.layoutControl.Controls.Add(this.lookUpEditPONumber);
            this.layoutControl.Controls.Add(this.lookUpEditProvider);
            this.layoutControl.Controls.Add(this.searchLookUpEditShipper);
            this.layoutControl.Controls.Add(this.lookUpEditPRNumber);
            this.layoutControl.Controls.Add(this.lookUpEditProviderContact);
            this.layoutControl.Controls.Add(this.radioGroupPaymentTerm);
            this.layoutControl.Controls.Add(this.textEditAddress);
            this.layoutControl.Controls.Add(this.comboBoxEditPurchaser);
            this.layoutControl.Controls.Add(this.dateEditTransactionDate);
            this.layoutControl.Controls.Add(this.textEditRemarks);
            this.layoutControl.Controls.Add(this.calcEditPrePaymentAmount);
            this.layoutControl.HiddenItems.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItemPurchaser});
            this.layoutControl.Margin = new System.Windows.Forms.Padding(4);
            this.layoutControl.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new System.Drawing.Rectangle(647, 304, 650, 400);
            this.layoutControl.OptionsCustomizationForm.ShowPropertyGrid = true;
            this.layoutControl.OptionsPrint.AppearanceGroupCaption.BackColor = System.Drawing.Color.LightGray;
            this.layoutControl.OptionsPrint.AppearanceGroupCaption.Font = new System.Drawing.Font("Tahoma", 10.25F);
            this.layoutControl.OptionsPrint.AppearanceGroupCaption.Options.UseBackColor = true;
            this.layoutControl.OptionsPrint.AppearanceGroupCaption.Options.UseFont = true;
            this.layoutControl.OptionsPrint.AppearanceGroupCaption.Options.UseTextOptions = true;
            this.layoutControl.OptionsPrint.AppearanceGroupCaption.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.layoutControl.OptionsPrint.AppearanceGroupCaption.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.layoutControl.OptionsSerialization.RestoreAppearanceItemCaption = true;
            this.layoutControl.OptionsSerialization.RestoreAppearanceTabPage = true;
            this.layoutControl.OptionsSerialization.RestoreGroupEnabled = true;
            this.layoutControl.OptionsSerialization.RestoreGroupPadding = true;
            this.layoutControl.OptionsSerialization.RestoreGroupSpacing = true;
            this.layoutControl.OptionsSerialization.RestoreLayoutGroupAppearanceGroup = true;
            this.layoutControl.OptionsSerialization.RestoreLayoutItemEnabled = true;
            this.layoutControl.OptionsSerialization.RestoreLayoutItemPadding = true;
            this.layoutControl.OptionsSerialization.RestoreLayoutItemSpacing = true;
            this.layoutControl.OptionsSerialization.RestoreRootGroupPadding = true;
            this.layoutControl.OptionsSerialization.RestoreRootGroupSpacing = true;
            this.layoutControl.OptionsSerialization.RestoreTabbedGroupPadding = true;
            this.layoutControl.OptionsSerialization.RestoreTabbedGroupSpacing = true;
            this.layoutControl.OptionsSerialization.RestoreTextToControlDistance = true;
            this.layoutControl.OptionsSerialization.StoreAppearance = DevExpress.Utils.DefaultBoolean.True;
            this.layoutControl.OptionsSerialization.StoreEnabledState = DevExpress.Utils.DefaultBoolean.True;
            this.layoutControl.OptionsSerialization.StorePrintOptions = DevExpress.Utils.DefaultBoolean.True;
            this.layoutControl.OptionsSerialization.StoreSpaceOptions = DevExpress.Utils.DefaultBoolean.True;
            this.layoutControl.OptionsSerialization.StoreText = DevExpress.Utils.DefaultBoolean.True;
            this.layoutControl.OptionsView.AllowGlyphSkinning = true;
            this.layoutControl.Size = new System.Drawing.Size(1057, 207);
            // 
            // providerBindingSource
            // 
            this.providerBindingSource.DataMember = "Provider";
            this.providerBindingSource.DataSource = this.enterpriseDataset;
            // 
            // enterpriseDataset
            // 
            this.enterpriseDataset.DataSetName = "EnterpriseDataset";
            this.enterpriseDataset.EnforceConstraints = false;
            this.enterpriseDataset.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // calcEditPrePaymentAmount
            // 
            this.calcEditPrePaymentAmount.Location = new System.Drawing.Point(644, 104);
            this.calcEditPrePaymentAmount.Name = "calcEditPrePaymentAmount";
            this.calcEditPrePaymentAmount.Properties.Appearance.BackColor = System.Drawing.Color.White;
            this.calcEditPrePaymentAmount.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.calcEditPrePaymentAmount.Properties.Appearance.Options.UseBackColor = true;
            this.calcEditPrePaymentAmount.Properties.Appearance.Options.UseFont = true;
            this.calcEditPrePaymentAmount.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.calcEditPrePaymentAmount.Properties.DisplayFormat.FormatString = "{0:n2}";
            this.calcEditPrePaymentAmount.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.calcEditPrePaymentAmount.Size = new System.Drawing.Size(401, 26);
            this.calcEditPrePaymentAmount.StyleController = this.layoutControl;
            this.calcEditPrePaymentAmount.TabIndex = 18;
            // 
            // textEditRemarks
            // 
            this.textEditRemarks.Location = new System.Drawing.Point(126, 162);
            this.textEditRemarks.Margin = new System.Windows.Forms.Padding(2);
            this.textEditRemarks.Name = "textEditRemarks";
            this.textEditRemarks.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditRemarks.Properties.Appearance.Options.UseFont = true;
            this.textEditRemarks.Size = new System.Drawing.Size(919, 26);
            this.textEditRemarks.StyleController = this.layoutControl;
            this.textEditRemarks.TabIndex = 17;
            // 
            // dateEditTransactionDate
            // 
            this.dateEditTransactionDate.AllowDrop = true;
            this.dateEditTransactionDate.EditValue = null;
            this.dateEditTransactionDate.Location = new System.Drawing.Point(530, 28);
            this.dateEditTransactionDate.Name = "dateEditTransactionDate";
            this.dateEditTransactionDate.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateEditTransactionDate.Properties.Appearance.Options.UseFont = true;
            this.dateEditTransactionDate.Properties.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateEditTransactionDate.Properties.AppearanceDropDown.Options.UseFont = true;
            this.dateEditTransactionDate.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dateEditTransactionDate.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.dateEditTransactionDate.Size = new System.Drawing.Size(114, 26);
            this.dateEditTransactionDate.StyleController = this.layoutControl;
            this.dateEditTransactionDate.TabIndex = 5;
            this.dateEditTransactionDate.ToolTip = "PO Date";
            // 
            // comboBoxEditPurchaser
            // 
            this.comboBoxEditPurchaser.Location = new System.Drawing.Point(126, 72);
            this.comboBoxEditPurchaser.Name = "comboBoxEditPurchaser";
            this.comboBoxEditPurchaser.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBoxEditPurchaser.Properties.Appearance.Options.UseFont = true;
            this.comboBoxEditPurchaser.Properties.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBoxEditPurchaser.Properties.AppearanceDropDown.Options.UseFont = true;
            this.comboBoxEditPurchaser.Properties.AppearanceDropDownHeader.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBoxEditPurchaser.Properties.AppearanceDropDownHeader.Options.UseFont = true;
            this.comboBoxEditPurchaser.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.comboBoxEditPurchaser.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Personnel Name", "Personnel Name", 138, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("PersonnelId", "Personnel Id", 99, DevExpress.Utils.FormatType.Numeric, "", true, DevExpress.Utils.HorzAlignment.Far, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default)});
            this.comboBoxEditPurchaser.Properties.DataSource = this.personnelViewBindingSource;
            this.comboBoxEditPurchaser.Properties.DisplayMember = "Personnel Name";
            this.comboBoxEditPurchaser.Properties.NullText = "";
            this.comboBoxEditPurchaser.Properties.PopupSizeable = false;
            this.comboBoxEditPurchaser.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.Standard;
            this.comboBoxEditPurchaser.Properties.ValueMember = "PersonnelId";
            this.comboBoxEditPurchaser.Size = new System.Drawing.Size(902, 26);
            this.comboBoxEditPurchaser.StyleController = this.layoutControl;
            this.comboBoxEditPurchaser.TabIndex = 7;
            this.comboBoxEditPurchaser.TabStop = false;
            // 
            // personnelViewBindingSource
            // 
            this.personnelViewBindingSource.DataMember = "PersonnelView";
            this.personnelViewBindingSource.DataSource = this.enterpriseDataset;
            // 
            // textEditAddress
            // 
            this.textEditAddress.Location = new System.Drawing.Point(126, 42);
            this.textEditAddress.Name = "textEditAddress";
            this.textEditAddress.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditAddress.Properties.Appearance.Options.UseFont = true;
            this.textEditAddress.Size = new System.Drawing.Size(400, 26);
            this.textEditAddress.StyleController = this.layoutControl;
            this.textEditAddress.TabIndex = 14;
            this.textEditAddress.EditValueChanged += new System.EventHandler(this.textEditAddress_EditValueChanged);
            this.textEditAddress.DoubleClick += new System.EventHandler(this.textEditAddress_DoubleClick);
            this.textEditAddress.Leave += new System.EventHandler(this.textEditAddress_Leave);
            // 
            // radioGroupPaymentTerm
            // 
            this.radioGroupPaymentTerm.EditValue = 0;
            this.radioGroupPaymentTerm.Location = new System.Drawing.Point(648, 28);
            this.radioGroupPaymentTerm.Name = "radioGroupPaymentTerm";
            this.radioGroupPaymentTerm.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radioGroupPaymentTerm.Properties.Appearance.Options.UseFont = true;
            this.radioGroupPaymentTerm.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.radioGroupPaymentTerm.Properties.Items.AddRange(new DevExpress.XtraEditors.Controls.RadioGroupItem[] {
            new DevExpress.XtraEditors.Controls.RadioGroupItem(0D, "Cash"),
            new DevExpress.XtraEditors.Controls.RadioGroupItem(3D, "3 Days"),
            new DevExpress.XtraEditors.Controls.RadioGroupItem(5D, "5 Days"),
            new DevExpress.XtraEditors.Controls.RadioGroupItem(7D, "7 Days"),
            new DevExpress.XtraEditors.Controls.RadioGroupItem(10D, "10 Days"),
            new DevExpress.XtraEditors.Controls.RadioGroupItem(15D, "15 Days"),
            new DevExpress.XtraEditors.Controls.RadioGroupItem(30D, "30 Days"),
            new DevExpress.XtraEditors.Controls.RadioGroupItem(45D, "45 Days"),
            new DevExpress.XtraEditors.Controls.RadioGroupItem(60D, "60 Days"),
            new DevExpress.XtraEditors.Controls.RadioGroupItem(90D, "90 Days")});
            this.radioGroupPaymentTerm.Properties.EditValueChanged += new System.EventHandler(this.radiopGroupPaymentTerm_Properties_EditValueChanged);
            this.radioGroupPaymentTerm.Size = new System.Drawing.Size(397, 72);
            this.radioGroupPaymentTerm.StyleController = this.layoutControl;
            this.radioGroupPaymentTerm.TabIndex = 11;
            this.radioGroupPaymentTerm.SelectedIndexChanged += new System.EventHandler(this.radioGroupPaymentTerm_SelectedIndexChanged);
            // 
            // lookUpEditProviderContact
            // 
            this.lookUpEditProviderContact.EditValue = "";
            this.lookUpEditProviderContact.Location = new System.Drawing.Point(126, 72);
            this.lookUpEditProviderContact.Name = "lookUpEditProviderContact";
            this.lookUpEditProviderContact.Properties.AllowMultiSelect = true;
            this.lookUpEditProviderContact.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lookUpEditProviderContact.Properties.Appearance.Options.UseFont = true;
            this.lookUpEditProviderContact.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lookUpEditProviderContact.Properties.DataSource = this.xpDataViewContacts;
            this.lookUpEditProviderContact.Properties.DisplayMember = "ContactName";
            this.lookUpEditProviderContact.Properties.NullText = "No Supplier Contact Selected";
            this.lookUpEditProviderContact.Properties.SelectAllItemVisible = false;
            this.lookUpEditProviderContact.Properties.ValueMember = "ContactId";
            this.lookUpEditProviderContact.Size = new System.Drawing.Size(400, 26);
            this.lookUpEditProviderContact.StyleController = this.layoutControl;
            this.lookUpEditProviderContact.TabIndex = 19;
            this.lookUpEditProviderContact.ToolTip = "Double click to add new contact";
            this.lookUpEditProviderContact.EditValueChanged += new System.EventHandler(this.lookUpEditProviderContact_EditValueChanged);
            this.lookUpEditProviderContact.DoubleClick += new System.EventHandler(this.lookUpEditProviderContact_DoubleClick);
            // 
            // xpDataViewContacts
            // 
            this.xpDataViewContacts.Properties.AddRange(new DevExpress.Xpo.DataViewProperty[] {
            new DevExpress.Xpo.DataViewProperty("ContactId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("ContactName", typeof(string))});
            // 
            // lookUpEditPRNumber
            // 
            this.lookUpEditPRNumber.Location = new System.Drawing.Point(126, 102);
            this.lookUpEditPRNumber.Name = "lookUpEditPRNumber";
            this.lookUpEditPRNumber.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lookUpEditPRNumber.Properties.Appearance.Options.UseFont = true;
            this.lookUpEditPRNumber.Properties.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lookUpEditPRNumber.Properties.AppearanceDropDown.Options.UseFont = true;
            this.lookUpEditPRNumber.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.lookUpEditPRNumber.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lookUpEditPRNumber.Properties.DataSource = this.pRHeaderViewBindingSource;
            this.lookUpEditPRNumber.Properties.DisplayMember = "PRNo";
            this.lookUpEditPRNumber.Properties.NullText = "";
            this.lookUpEditPRNumber.Properties.PopupView = this.mcSearchLookUpEdit1View;
            this.lookUpEditPRNumber.Properties.ValueMember = "PurchaseRequestId";
            this.lookUpEditPRNumber.Size = new System.Drawing.Size(146, 26);
            this.lookUpEditPRNumber.StyleController = this.layoutControl;
            this.lookUpEditPRNumber.TabIndex = 12;
            this.lookUpEditPRNumber.ToolTip = "Purchase Requisition Number";
            this.lookUpEditPRNumber.Popup += new System.EventHandler(this.lookUpEditPRNumber_Popup);
            this.lookUpEditPRNumber.CloseUp += new DevExpress.XtraEditors.Controls.CloseUpEventHandler(this.lookUpEditPRNumber_CloseUp);
            this.lookUpEditPRNumber.EditValueChanged += new System.EventHandler(this.lookUpEditPRNumber_EditValueChanged);
            this.lookUpEditPRNumber.VisibleChanged += new System.EventHandler(this.lookUpEditPRNumber_VisibleChanged);
            // 
            // pRHeaderViewBindingSource
            // 
            this.pRHeaderViewBindingSource.DataMember = "PRHeaderView";
            this.pRHeaderViewBindingSource.DataSource = this.enterpriseDataset;
            // 
            // mcSearchLookUpEdit1View
            // 
            this.mcSearchLookUpEdit1View.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colTransactionDate,
            this.colPurchaseRequestId,
            this.colDocumentId,
            this.colPRNo});
            this.mcSearchLookUpEdit1View.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.mcSearchLookUpEdit1View.GridViewVisibleWidth = 0;
            this.mcSearchLookUpEdit1View.IsLandscape = false;
            this.mcSearchLookUpEdit1View.IsLayoutChanged = false;
            this.mcSearchLookUpEdit1View.Name = "mcSearchLookUpEdit1View";
            this.mcSearchLookUpEdit1View.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.mcSearchLookUpEdit1View.OptionsView.ShowGroupPanel = false;
            this.mcSearchLookUpEdit1View.ParentFormName = null;
            this.mcSearchLookUpEdit1View.ReportName = null;
            this.mcSearchLookUpEdit1View.session = null;
            this.mcSearchLookUpEdit1View.SortInfo.AddRange(new DevExpress.XtraGrid.Columns.GridColumnSortInfo[] {
            new DevExpress.XtraGrid.Columns.GridColumnSortInfo(this.colTransactionDate, DevExpress.Data.ColumnSortOrder.Ascending)});
            this.mcSearchLookUpEdit1View.SourceViewName = null;
            this.mcSearchLookUpEdit1View.ViewSubTitle = null;
            this.mcSearchLookUpEdit1View.ViewTitle = null;
            this.mcSearchLookUpEdit1View.XMLGridLayoutPath = null;
            // 
            // colTransactionDate
            // 
            this.colTransactionDate.AccessRoleIds = null;
            this.colTransactionDate.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colTransactionDate.FieldName = "TransactionDate";
            this.colTransactionDate.IsVariableDisplayFormat = false;
            this.colTransactionDate.Name = "colTransactionDate";
            this.colTransactionDate.Visible = true;
            this.colTransactionDate.VisibleIndex = 1;
            this.colTransactionDate.Width = 968;
            // 
            // colPurchaseRequestId
            // 
            this.colPurchaseRequestId.AccessRoleIds = null;
            this.colPurchaseRequestId.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colPurchaseRequestId.FieldName = "PurchaseRequestId";
            this.colPurchaseRequestId.IsVariableDisplayFormat = false;
            this.colPurchaseRequestId.Name = "colPurchaseRequestId";
            this.colPurchaseRequestId.Width = 390;
            // 
            // colDocumentId
            // 
            this.colDocumentId.AccessRoleIds = null;
            this.colDocumentId.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colDocumentId.FieldName = "DocumentId";
            this.colDocumentId.IsVariableDisplayFormat = false;
            this.colDocumentId.Name = "colDocumentId";
            this.colDocumentId.Width = 391;
            // 
            // colPRNo
            // 
            this.colPRNo.AccessRoleIds = null;
            this.colPRNo.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colPRNo.FieldName = "PRNo";
            this.colPRNo.IsVariableDisplayFormat = false;
            this.colPRNo.Name = "colPRNo";
            this.colPRNo.Visible = true;
            this.colPRNo.VisibleIndex = 0;
            this.colPRNo.Width = 99;
            // 
            // searchLookUpEditShipper
            // 
            this.searchLookUpEditShipper.Location = new System.Drawing.Point(126, 132);
            this.searchLookUpEditShipper.Name = "searchLookUpEditShipper";
            this.searchLookUpEditShipper.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.searchLookUpEditShipper.Properties.Appearance.Options.UseFont = true;
            this.searchLookUpEditShipper.Properties.AppearanceDisabled.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.searchLookUpEditShipper.Properties.AppearanceDisabled.Options.UseFont = true;
            this.searchLookUpEditShipper.Properties.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.searchLookUpEditShipper.Properties.AppearanceDropDown.Options.UseFont = true;
            this.searchLookUpEditShipper.Properties.AppearanceFocused.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.searchLookUpEditShipper.Properties.AppearanceFocused.Options.UseFont = true;
            this.searchLookUpEditShipper.Properties.AppearanceReadOnly.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.searchLookUpEditShipper.Properties.AppearanceReadOnly.Options.UseFont = true;
            this.searchLookUpEditShipper.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.searchLookUpEditShipper.Properties.DataSource = this.providerBindingSource;
            this.searchLookUpEditShipper.Properties.DisplayMember = "ProviderName";
            this.searchLookUpEditShipper.Properties.NullText = "";
            this.searchLookUpEditShipper.Properties.PopupView = this.mcGridView1;
            this.searchLookUpEditShipper.Properties.ValueMember = "ProviderId";
            this.searchLookUpEditShipper.Size = new System.Drawing.Size(400, 26);
            this.searchLookUpEditShipper.StyleController = this.layoutControl;
            this.searchLookUpEditShipper.TabIndex = 16;
            this.searchLookUpEditShipper.EditValueChanged += new System.EventHandler(this.searchLookUpEditShipper_EditValueChanged);
            // 
            // mcGridView1
            // 
            this.mcGridView1.Appearance.ColumnFilterButton.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mcGridView1.Appearance.ColumnFilterButton.Options.UseFont = true;
            this.mcGridView1.Appearance.ColumnFilterButtonActive.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mcGridView1.Appearance.ColumnFilterButtonActive.Options.UseFont = true;
            this.mcGridView1.Appearance.CustomizationFormHint.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mcGridView1.Appearance.CustomizationFormHint.Options.UseFont = true;
            this.mcGridView1.Appearance.DetailTip.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mcGridView1.Appearance.DetailTip.Options.UseFont = true;
            this.mcGridView1.Appearance.Empty.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mcGridView1.Appearance.Empty.Options.UseFont = true;
            this.mcGridView1.Appearance.EvenRow.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mcGridView1.Appearance.EvenRow.Options.UseFont = true;
            this.mcGridView1.Appearance.FilterCloseButton.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mcGridView1.Appearance.FilterCloseButton.Options.UseFont = true;
            this.mcGridView1.Appearance.FilterPanel.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mcGridView1.Appearance.FilterPanel.Options.UseFont = true;
            this.mcGridView1.Appearance.FixedLine.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mcGridView1.Appearance.FixedLine.Options.UseFont = true;
            this.mcGridView1.Appearance.FocusedCell.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mcGridView1.Appearance.FocusedCell.Options.UseFont = true;
            this.mcGridView1.Appearance.FocusedRow.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mcGridView1.Appearance.FocusedRow.Options.UseFont = true;
            this.mcGridView1.Appearance.FooterPanel.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mcGridView1.Appearance.FooterPanel.Options.UseFont = true;
            this.mcGridView1.Appearance.GroupButton.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mcGridView1.Appearance.GroupButton.Options.UseFont = true;
            this.mcGridView1.Appearance.GroupFooter.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mcGridView1.Appearance.GroupFooter.Options.UseFont = true;
            this.mcGridView1.Appearance.GroupPanel.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mcGridView1.Appearance.GroupPanel.Options.UseFont = true;
            this.mcGridView1.Appearance.GroupRow.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mcGridView1.Appearance.GroupRow.Options.UseFont = true;
            this.mcGridView1.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mcGridView1.Appearance.HeaderPanel.Options.UseFont = true;
            this.mcGridView1.Appearance.HideSelectionRow.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mcGridView1.Appearance.HideSelectionRow.Options.UseFont = true;
            this.mcGridView1.Appearance.HorzLine.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mcGridView1.Appearance.HorzLine.Options.UseFont = true;
            this.mcGridView1.Appearance.OddRow.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mcGridView1.Appearance.OddRow.Options.UseFont = true;
            this.mcGridView1.Appearance.Preview.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mcGridView1.Appearance.Preview.Options.UseFont = true;
            this.mcGridView1.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mcGridView1.Appearance.Row.Options.UseFont = true;
            this.mcGridView1.Appearance.RowSeparator.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mcGridView1.Appearance.RowSeparator.Options.UseFont = true;
            this.mcGridView1.Appearance.SelectedRow.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mcGridView1.Appearance.SelectedRow.Options.UseFont = true;
            this.mcGridView1.Appearance.TopNewRow.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mcGridView1.Appearance.TopNewRow.Options.UseFont = true;
            this.mcGridView1.Appearance.VertLine.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mcGridView1.Appearance.VertLine.Options.UseFont = true;
            this.mcGridView1.Appearance.ViewCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mcGridView1.Appearance.ViewCaption.Options.UseFont = true;
            this.mcGridView1.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.mcGridColumn1,
            this.mcGridColumn2,
            this.mcGridColumn3,
            this.mcGridColumn4,
            this.mcGridColumn5,
            this.mcGridColumn6,
            this.mcGridColumn7,
            this.mcGridColumn8,
            this.mcGridColumn9,
            this.mcGridColumn10});
            this.mcGridView1.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.mcGridView1.GridViewVisibleWidth = 0;
            this.mcGridView1.IsLandscape = false;
            this.mcGridView1.IsLayoutChanged = false;
            this.mcGridView1.Name = "mcGridView1";
            this.mcGridView1.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.mcGridView1.OptionsView.ShowGroupPanel = false;
            this.mcGridView1.ParentFormName = null;
            this.mcGridView1.ReportName = null;
            this.mcGridView1.session = null;
            this.mcGridView1.SourceViewName = null;
            this.mcGridView1.ViewSubTitle = null;
            this.mcGridView1.ViewTitle = null;
            this.mcGridView1.XMLGridLayoutPath = null;
            // 
            // mcGridColumn1
            // 
            this.mcGridColumn1.AccessRoleIds = null;
            this.mcGridColumn1.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn1.FieldName = "ProviderId";
            this.mcGridColumn1.IsVariableDisplayFormat = false;
            this.mcGridColumn1.Name = "mcGridColumn1";
            this.mcGridColumn1.Visible = true;
            this.mcGridColumn1.VisibleIndex = 1;
            this.mcGridColumn1.Width = 450;
            // 
            // mcGridColumn2
            // 
            this.mcGridColumn2.AccessRoleIds = null;
            this.mcGridColumn2.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn2.FieldName = "ProviderType";
            this.mcGridColumn2.IsVariableDisplayFormat = false;
            this.mcGridColumn2.Name = "mcGridColumn2";
            // 
            // mcGridColumn3
            // 
            this.mcGridColumn3.AccessRoleIds = null;
            this.mcGridColumn3.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn3.FieldName = "ProviderName";
            this.mcGridColumn3.IsVariableDisplayFormat = false;
            this.mcGridColumn3.Name = "mcGridColumn3";
            this.mcGridColumn3.Visible = true;
            this.mcGridColumn3.VisibleIndex = 0;
            this.mcGridColumn3.Width = 628;
            // 
            // mcGridColumn4
            // 
            this.mcGridColumn4.AccessRoleIds = null;
            this.mcGridColumn4.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn4.FieldName = "ContactPerson";
            this.mcGridColumn4.IsVariableDisplayFormat = false;
            this.mcGridColumn4.Name = "mcGridColumn4";
            // 
            // mcGridColumn5
            // 
            this.mcGridColumn5.AccessRoleIds = null;
            this.mcGridColumn5.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn5.FieldName = "ContactTitle";
            this.mcGridColumn5.IsVariableDisplayFormat = false;
            this.mcGridColumn5.Name = "mcGridColumn5";
            // 
            // mcGridColumn6
            // 
            this.mcGridColumn6.AccessRoleIds = null;
            this.mcGridColumn6.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn6.FieldName = "ContactPersonContactId";
            this.mcGridColumn6.IsVariableDisplayFormat = false;
            this.mcGridColumn6.Name = "mcGridColumn6";
            // 
            // mcGridColumn7
            // 
            this.mcGridColumn7.AccessRoleIds = null;
            this.mcGridColumn7.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn7.FieldName = "ContactInfoId";
            this.mcGridColumn7.IsVariableDisplayFormat = false;
            this.mcGridColumn7.Name = "mcGridColumn7";
            // 
            // mcGridColumn8
            // 
            this.mcGridColumn8.AccessRoleIds = null;
            this.mcGridColumn8.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn8.FieldName = "ProviderClass";
            this.mcGridColumn8.IsVariableDisplayFormat = false;
            this.mcGridColumn8.Name = "mcGridColumn8";
            // 
            // mcGridColumn9
            // 
            this.mcGridColumn9.AccessRoleIds = null;
            this.mcGridColumn9.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn9.FieldName = "TransactionId";
            this.mcGridColumn9.IsVariableDisplayFormat = false;
            this.mcGridColumn9.Name = "mcGridColumn9";
            // 
            // mcGridColumn10
            // 
            this.mcGridColumn10.AccessRoleIds = null;
            this.mcGridColumn10.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn10.FieldName = "ShortName";
            this.mcGridColumn10.IsVariableDisplayFormat = false;
            this.mcGridColumn10.Name = "mcGridColumn10";
            // 
            // lookUpEditProvider
            // 
            this.lookUpEditProvider.Location = new System.Drawing.Point(126, 12);
            this.lookUpEditProvider.Name = "lookUpEditProvider";
            this.lookUpEditProvider.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lookUpEditProvider.Properties.Appearance.Options.UseFont = true;
            this.lookUpEditProvider.Properties.AppearanceDisabled.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lookUpEditProvider.Properties.AppearanceDisabled.Options.UseFont = true;
            this.lookUpEditProvider.Properties.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lookUpEditProvider.Properties.AppearanceDropDown.Options.UseFont = true;
            this.lookUpEditProvider.Properties.AppearanceFocused.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lookUpEditProvider.Properties.AppearanceFocused.Options.UseFont = true;
            this.lookUpEditProvider.Properties.AppearanceReadOnly.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lookUpEditProvider.Properties.AppearanceReadOnly.Options.UseFont = true;
            this.lookUpEditProvider.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lookUpEditProvider.Properties.DataSource = this.providerBindingSource;
            this.lookUpEditProvider.Properties.DisplayMember = "ProviderName";
            this.lookUpEditProvider.Properties.NullText = "";
            this.lookUpEditProvider.Properties.PopupView = this.mcGridView2;
            this.lookUpEditProvider.Properties.ValueMember = "ProviderId";
            this.lookUpEditProvider.Size = new System.Drawing.Size(400, 26);
            this.lookUpEditProvider.StyleController = this.layoutControl;
            this.lookUpEditProvider.TabIndex = 4;
            this.lookUpEditProvider.Popup += new System.EventHandler(this.lookUpEditProvider_Popup);
            this.lookUpEditProvider.CloseUp += new DevExpress.XtraEditors.Controls.CloseUpEventHandler(this.lookUpEditProvider_CloseUp);
            this.lookUpEditProvider.EditValueChanged += new System.EventHandler(this.lookUpEditProvider_EditValueChanged);
            // 
            // mcGridView2
            // 
            this.mcGridView2.Appearance.ColumnFilterButton.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mcGridView2.Appearance.ColumnFilterButton.Options.UseFont = true;
            this.mcGridView2.Appearance.ColumnFilterButtonActive.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mcGridView2.Appearance.ColumnFilterButtonActive.Options.UseFont = true;
            this.mcGridView2.Appearance.CustomizationFormHint.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mcGridView2.Appearance.CustomizationFormHint.Options.UseFont = true;
            this.mcGridView2.Appearance.DetailTip.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mcGridView2.Appearance.DetailTip.Options.UseFont = true;
            this.mcGridView2.Appearance.Empty.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mcGridView2.Appearance.Empty.Options.UseFont = true;
            this.mcGridView2.Appearance.EvenRow.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mcGridView2.Appearance.EvenRow.Options.UseFont = true;
            this.mcGridView2.Appearance.FilterCloseButton.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mcGridView2.Appearance.FilterCloseButton.Options.UseFont = true;
            this.mcGridView2.Appearance.FilterPanel.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mcGridView2.Appearance.FilterPanel.Options.UseFont = true;
            this.mcGridView2.Appearance.FixedLine.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mcGridView2.Appearance.FixedLine.Options.UseFont = true;
            this.mcGridView2.Appearance.FocusedCell.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mcGridView2.Appearance.FocusedCell.Options.UseFont = true;
            this.mcGridView2.Appearance.FocusedRow.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mcGridView2.Appearance.FocusedRow.Options.UseFont = true;
            this.mcGridView2.Appearance.FooterPanel.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mcGridView2.Appearance.FooterPanel.Options.UseFont = true;
            this.mcGridView2.Appearance.GroupButton.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mcGridView2.Appearance.GroupButton.Options.UseFont = true;
            this.mcGridView2.Appearance.GroupFooter.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mcGridView2.Appearance.GroupFooter.Options.UseFont = true;
            this.mcGridView2.Appearance.GroupPanel.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mcGridView2.Appearance.GroupPanel.Options.UseFont = true;
            this.mcGridView2.Appearance.GroupRow.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mcGridView2.Appearance.GroupRow.Options.UseFont = true;
            this.mcGridView2.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mcGridView2.Appearance.HeaderPanel.Options.UseFont = true;
            this.mcGridView2.Appearance.HideSelectionRow.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mcGridView2.Appearance.HideSelectionRow.Options.UseFont = true;
            this.mcGridView2.Appearance.HorzLine.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mcGridView2.Appearance.HorzLine.Options.UseFont = true;
            this.mcGridView2.Appearance.OddRow.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mcGridView2.Appearance.OddRow.Options.UseFont = true;
            this.mcGridView2.Appearance.Preview.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mcGridView2.Appearance.Preview.Options.UseFont = true;
            this.mcGridView2.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mcGridView2.Appearance.Row.Options.UseFont = true;
            this.mcGridView2.Appearance.RowSeparator.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mcGridView2.Appearance.RowSeparator.Options.UseFont = true;
            this.mcGridView2.Appearance.SelectedRow.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mcGridView2.Appearance.SelectedRow.Options.UseFont = true;
            this.mcGridView2.Appearance.TopNewRow.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mcGridView2.Appearance.TopNewRow.Options.UseFont = true;
            this.mcGridView2.Appearance.VertLine.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mcGridView2.Appearance.VertLine.Options.UseFont = true;
            this.mcGridView2.Appearance.ViewCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mcGridView2.Appearance.ViewCaption.Options.UseFont = true;
            this.mcGridView2.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.mcGridColumn11,
            this.mcGridColumn12,
            this.mcGridColumn13,
            this.mcGridColumn14,
            this.mcGridColumn15,
            this.mcGridColumn16,
            this.mcGridColumn17,
            this.mcGridColumn18,
            this.mcGridColumn19,
            this.mcGridColumn20});
            this.mcGridView2.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.mcGridView2.GridViewVisibleWidth = 0;
            this.mcGridView2.IsLandscape = false;
            this.mcGridView2.IsLayoutChanged = false;
            this.mcGridView2.Name = "mcGridView2";
            this.mcGridView2.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.mcGridView2.OptionsView.ShowGroupPanel = false;
            this.mcGridView2.ParentFormName = null;
            this.mcGridView2.ReportName = null;
            this.mcGridView2.session = null;
            this.mcGridView2.SourceViewName = null;
            this.mcGridView2.ViewSubTitle = null;
            this.mcGridView2.ViewTitle = null;
            this.mcGridView2.XMLGridLayoutPath = null;
            // 
            // mcGridColumn11
            // 
            this.mcGridColumn11.AccessRoleIds = null;
            this.mcGridColumn11.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn11.FieldName = "ProviderId";
            this.mcGridColumn11.IsVariableDisplayFormat = false;
            this.mcGridColumn11.Name = "mcGridColumn11";
            this.mcGridColumn11.Visible = true;
            this.mcGridColumn11.VisibleIndex = 1;
            this.mcGridColumn11.Width = 450;
            // 
            // mcGridColumn12
            // 
            this.mcGridColumn12.AccessRoleIds = null;
            this.mcGridColumn12.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn12.FieldName = "ProviderType";
            this.mcGridColumn12.IsVariableDisplayFormat = false;
            this.mcGridColumn12.Name = "mcGridColumn12";
            // 
            // mcGridColumn13
            // 
            this.mcGridColumn13.AccessRoleIds = null;
            this.mcGridColumn13.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn13.FieldName = "ProviderName";
            this.mcGridColumn13.IsVariableDisplayFormat = false;
            this.mcGridColumn13.Name = "mcGridColumn13";
            this.mcGridColumn13.Visible = true;
            this.mcGridColumn13.VisibleIndex = 0;
            this.mcGridColumn13.Width = 628;
            // 
            // mcGridColumn14
            // 
            this.mcGridColumn14.AccessRoleIds = null;
            this.mcGridColumn14.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn14.FieldName = "ContactPerson";
            this.mcGridColumn14.IsVariableDisplayFormat = false;
            this.mcGridColumn14.Name = "mcGridColumn14";
            // 
            // mcGridColumn15
            // 
            this.mcGridColumn15.AccessRoleIds = null;
            this.mcGridColumn15.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn15.FieldName = "ContactTitle";
            this.mcGridColumn15.IsVariableDisplayFormat = false;
            this.mcGridColumn15.Name = "mcGridColumn15";
            // 
            // mcGridColumn16
            // 
            this.mcGridColumn16.AccessRoleIds = null;
            this.mcGridColumn16.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn16.FieldName = "ContactPersonContactId";
            this.mcGridColumn16.IsVariableDisplayFormat = false;
            this.mcGridColumn16.Name = "mcGridColumn16";
            // 
            // mcGridColumn17
            // 
            this.mcGridColumn17.AccessRoleIds = null;
            this.mcGridColumn17.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn17.FieldName = "ContactInfoId";
            this.mcGridColumn17.IsVariableDisplayFormat = false;
            this.mcGridColumn17.Name = "mcGridColumn17";
            // 
            // mcGridColumn18
            // 
            this.mcGridColumn18.AccessRoleIds = null;
            this.mcGridColumn18.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn18.FieldName = "ProviderClass";
            this.mcGridColumn18.IsVariableDisplayFormat = false;
            this.mcGridColumn18.Name = "mcGridColumn18";
            // 
            // mcGridColumn19
            // 
            this.mcGridColumn19.AccessRoleIds = null;
            this.mcGridColumn19.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn19.FieldName = "TransactionId";
            this.mcGridColumn19.IsVariableDisplayFormat = false;
            this.mcGridColumn19.Name = "mcGridColumn19";
            // 
            // mcGridColumn20
            // 
            this.mcGridColumn20.AccessRoleIds = null;
            this.mcGridColumn20.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn20.FieldName = "ShortName";
            this.mcGridColumn20.IsVariableDisplayFormat = false;
            this.mcGridColumn20.Name = "mcGridColumn20";
            // 
            // lookUpEditPONumber
            // 
            this.lookUpEditPONumber.Location = new System.Drawing.Point(530, 74);
            this.lookUpEditPONumber.Name = "lookUpEditPONumber";
            this.lookUpEditPONumber.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lookUpEditPONumber.Properties.Appearance.Options.UseFont = true;
            this.lookUpEditPONumber.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.lookUpEditPONumber.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lookUpEditPONumber.Properties.DisplayMember = "PONo";
            this.lookUpEditPONumber.Properties.NullText = "";
            this.lookUpEditPONumber.Properties.PopupView = this.mcGridView3;
            this.lookUpEditPONumber.Properties.ValueMember = "PurchaseOrderId";
            this.lookUpEditPONumber.Size = new System.Drawing.Size(114, 26);
            this.lookUpEditPONumber.StyleController = this.layoutControl;
            this.lookUpEditPONumber.TabIndex = 13;
            this.lookUpEditPONumber.ToolTip = "Purchase Order Number";
            this.lookUpEditPONumber.ProcessNewValue += new DevExpress.XtraEditors.Controls.ProcessNewValueEventHandler(this.lookUpEditPONumber_ProcessNewValue);
            this.lookUpEditPONumber.Popup += new System.EventHandler(this.lookUpEditPONumber_Popup);
            this.lookUpEditPONumber.CloseUp += new DevExpress.XtraEditors.Controls.CloseUpEventHandler(this.lookUpEditPONumber_CloseUp);
            this.lookUpEditPONumber.EditValueChanged += new System.EventHandler(this.lookUpEditPONumber_EditValueChanged);
            this.lookUpEditPONumber.DoubleClick += new System.EventHandler(this.lookUpEditPONumber_DoubleClick);
            // 
            // mcGridView3
            // 
            this.mcGridView3.Appearance.HeaderPanel.TextOptions.Trimming = DevExpress.Utils.Trimming.Word;
            this.mcGridView3.Appearance.HeaderPanel.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.mcGridView3.AppearancePrint.Row.Options.UseBorderColor = true;
            this.mcGridView3.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.mcGridView3.GridViewVisibleWidth = 0;
            this.mcGridView3.IsLandscape = false;
            this.mcGridView3.IsLayoutChanged = false;
            this.mcGridView3.Name = "mcGridView3";
            this.mcGridView3.OptionsBehavior.AutoExpandAllGroups = true;
            this.mcGridView3.OptionsLayout.Columns.StoreAppearance = true;
            this.mcGridView3.OptionsLayout.StoreAllOptions = true;
            this.mcGridView3.OptionsLayout.StoreAppearance = true;
            this.mcGridView3.OptionsLayout.StoreFormatRules = true;
            this.mcGridView3.OptionsMenu.EnableGroupRowMenu = true;
            this.mcGridView3.OptionsMenu.ShowConditionalFormattingItem = true;
            this.mcGridView3.OptionsMenu.ShowFooterItem = true;
            this.mcGridView3.OptionsMenu.ShowGroupSummaryEditorItem = true;
            this.mcGridView3.OptionsPrint.AutoWidth = false;
            this.mcGridView3.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.mcGridView3.OptionsView.ColumnAutoWidth = false;
            this.mcGridView3.OptionsView.ColumnHeaderAutoHeight = DevExpress.Utils.DefaultBoolean.True;
            this.mcGridView3.OptionsView.RowAutoHeight = true;
            this.mcGridView3.OptionsView.ShowFooter = true;
            this.mcGridView3.OptionsView.ShowGroupedColumns = true;
            this.mcGridView3.OptionsView.ShowGroupPanel = false;
            this.mcGridView3.ParentFormName = null;
            this.mcGridView3.ReportName = null;
            this.mcGridView3.session = null;
            this.mcGridView3.SourceViewName = null;
            this.mcGridView3.ViewSubTitle = null;
            this.mcGridView3.ViewTitle = null;
            this.mcGridView3.XMLGridLayoutPath = null;
            // 
            // lookUpEditPQNumber
            // 
            this.lookUpEditPQNumber.Location = new System.Drawing.Point(390, 102);
            this.lookUpEditPQNumber.Name = "lookUpEditPQNumber";
            this.lookUpEditPQNumber.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lookUpEditPQNumber.Properties.Appearance.Options.UseFont = true;
            this.lookUpEditPQNumber.Properties.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lookUpEditPQNumber.Properties.AppearanceDropDown.Options.UseFont = true;
            this.lookUpEditPQNumber.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lookUpEditPQNumber.Properties.DataSource = this.pQHeaderViewBindingSource;
            this.lookUpEditPQNumber.Properties.DisplayMember = "PQNo";
            this.lookUpEditPQNumber.Properties.NullText = "";
            this.lookUpEditPQNumber.Properties.PopupView = this.mcGridView4;
            this.lookUpEditPQNumber.Properties.ValueMember = "PriceQuotationId";
            this.lookUpEditPQNumber.Size = new System.Drawing.Size(136, 26);
            this.lookUpEditPQNumber.StyleController = this.layoutControl;
            this.lookUpEditPQNumber.TabIndex = 15;
            this.lookUpEditPQNumber.ToolTip = "Price Quotation Number";
            this.lookUpEditPQNumber.Popup += new System.EventHandler(this.lookUpEditPQNumber_Popup);
            this.lookUpEditPQNumber.CloseUp += new DevExpress.XtraEditors.Controls.CloseUpEventHandler(this.lookUpEditPQNumber_CloseUp);
            this.lookUpEditPQNumber.EditValueChanged += new System.EventHandler(this.lookUpEditPQNumber_EditValueChanged);
            // 
            // pQHeaderViewBindingSource
            // 
            this.pQHeaderViewBindingSource.DataMember = "PQHeaderView";
            this.pQHeaderViewBindingSource.DataSource = this.enterpriseDataset;
            // 
            // mcGridView4
            // 
            this.mcGridView4.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.mcGridColumn21,
            this.mcGridColumn22,
            this.colProviderId,
            this.colPriceQuotationId,
            this.mcGridColumn23,
            this.colTransactionId,
            this.colPQNo});
            this.mcGridView4.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.mcGridView4.GridViewVisibleWidth = 0;
            this.mcGridView4.IsLandscape = false;
            this.mcGridView4.IsLayoutChanged = false;
            this.mcGridView4.Name = "mcGridView4";
            this.mcGridView4.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.mcGridView4.OptionsView.ShowGroupPanel = false;
            this.mcGridView4.ParentFormName = null;
            this.mcGridView4.ReportName = null;
            this.mcGridView4.session = null;
            this.mcGridView4.SourceViewName = null;
            this.mcGridView4.ViewSubTitle = null;
            this.mcGridView4.ViewTitle = null;
            this.mcGridView4.XMLGridLayoutPath = null;
            // 
            // mcGridColumn21
            // 
            this.mcGridColumn21.AccessRoleIds = null;
            this.mcGridColumn21.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn21.FieldName = "PurchaseRequestId";
            this.mcGridColumn21.IsVariableDisplayFormat = false;
            this.mcGridColumn21.Name = "mcGridColumn21";
            // 
            // mcGridColumn22
            // 
            this.mcGridColumn22.AccessRoleIds = null;
            this.mcGridColumn22.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn22.FieldName = "DocumentId";
            this.mcGridColumn22.IsVariableDisplayFormat = false;
            this.mcGridColumn22.Name = "mcGridColumn22";
            // 
            // colProviderId
            // 
            this.colProviderId.AccessRoleIds = null;
            this.colProviderId.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colProviderId.FieldName = "ProviderId";
            this.colProviderId.IsVariableDisplayFormat = false;
            this.colProviderId.Name = "colProviderId";
            // 
            // colPriceQuotationId
            // 
            this.colPriceQuotationId.AccessRoleIds = null;
            this.colPriceQuotationId.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colPriceQuotationId.FieldName = "PriceQuotationId";
            this.colPriceQuotationId.IsVariableDisplayFormat = false;
            this.colPriceQuotationId.Name = "colPriceQuotationId";
            // 
            // mcGridColumn23
            // 
            this.mcGridColumn23.AccessRoleIds = null;
            this.mcGridColumn23.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.mcGridColumn23.FieldName = "TransactionDate";
            this.mcGridColumn23.IsVariableDisplayFormat = false;
            this.mcGridColumn23.Name = "mcGridColumn23";
            this.mcGridColumn23.Visible = true;
            this.mcGridColumn23.VisibleIndex = 1;
            this.mcGridColumn23.Width = 939;
            // 
            // colTransactionId
            // 
            this.colTransactionId.AccessRoleIds = null;
            this.colTransactionId.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colTransactionId.FieldName = "TransactionId";
            this.colTransactionId.IsVariableDisplayFormat = false;
            this.colTransactionId.Name = "colTransactionId";
            this.colTransactionId.Width = 881;
            // 
            // colPQNo
            // 
            this.colPQNo.AccessRoleIds = null;
            this.colPQNo.ColumnWidthRate = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.colPQNo.FieldName = "PQNo";
            this.colPQNo.IsVariableDisplayFormat = false;
            this.colPQNo.Name = "colPQNo";
            this.colPQNo.Visible = true;
            this.colPQNo.VisibleIndex = 0;
            this.colPQNo.Width = 128;
            // 
            // pOHeaderViewBindingSource
            // 
            this.pOHeaderViewBindingSource.DataSource = this.xpDataViewPOHeader1;
            this.pOHeaderViewBindingSource.Position = 0;
            // 
            // xpDataViewPOHeader1
            // 
            this.xpDataViewPOHeader1.Properties.AddRange(new DevExpress.Xpo.DataViewProperty[] {
            new DevExpress.Xpo.DataViewProperty("DocumentId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("ProviderId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("TransactionDate", typeof(System.DateTime)),
            new DevExpress.Xpo.DataViewProperty("IsCancelled", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("ProviderName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactInfoId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PurchaseOrderId", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PONo", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactPerson", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("ContactTitle", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address1", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Address2", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Phone", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Fax", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Email", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("DateAwarded", typeof(System.DateTime)),
            new DevExpress.Xpo.DataViewProperty("TotalAmount", typeof(decimal)),
            new DevExpress.Xpo.DataViewProperty("PaymentTerm", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("POStatus", typeof(byte)),
            new DevExpress.Xpo.DataViewProperty("DateOfApproval", typeof(System.DateTime)),
            new DevExpress.Xpo.DataViewProperty("IsApproved", typeof(bool)),
            new DevExpress.Xpo.DataViewProperty("ApprovedBy", typeof(int)),
            new DevExpress.Xpo.DataViewProperty("PersonName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("Signature", typeof(byte[])),
            new DevExpress.Xpo.DataViewProperty("LastName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("FirstName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("MiddleName", typeof(string)),
            new DevExpress.Xpo.DataViewProperty("NameSuffix", typeof(string))});
            this.xpDataViewPOHeader1.WhereClause = null;
            // 
            // personnelBindingSource
            // 
            this.personnelBindingSource.DataMember = "Personnel";
            this.personnelBindingSource.DataSource = this.enterpriseDataset;
            // 
            // personnelTableAdapter
            // 
            this.personnelTableAdapter.ClearBeforeFill = true;
            // 
            // providerTableAdapter
            // 
            this.providerTableAdapter.ClearBeforeFill = true;
            // 
            // purchaseRequestBindingSource
            // 
            this.purchaseRequestBindingSource.DataMember = "PurchaseRequest";
            this.purchaseRequestBindingSource.DataSource = this.enterpriseDataset;
            // 
            // purchaseRequestTableAdapter
            // 
            this.purchaseRequestTableAdapter.ClearBeforeFill = true;
            // 
            // pRHeaderViewTableAdapter
            // 
            this.pRHeaderViewTableAdapter.ClearBeforeFill = true;
            // 
            // pOHeaderViewTableAdapter
            // 
            this.pOHeaderViewTableAdapter.ClearBeforeFill = true;
            // 
            // pQHeaderViewTableAdapter
            // 
            this.pQHeaderViewTableAdapter.ClearBeforeFill = true;
            // 
            // personnelViewTableAdapter
            // 
            this.personnelViewTableAdapter.ClearBeforeFill = true;
            // 
            // bindingSourceShipper
            // 
            this.bindingSourceShipper.DataMember = "Provider";
            this.bindingSourceShipper.DataSource = this.enterpriseDataset;
            // 
            // layoutControlItemPrePaymentAmount
            // 
            this.layoutControlItemPrePaymentAmount.Control = this.calcEditPrePaymentAmount;
            this.layoutControlItemPrePaymentAmount.Location = new System.Drawing.Point(518, 92);
            this.layoutControlItemPrePaymentAmount.Name = "layoutControlItemPrePaymentAmount";
            this.layoutControlItemPrePaymentAmount.Size = new System.Drawing.Size(519, 58);
            this.layoutControlItemPrePaymentAmount.Text = "Pre-Payment Amount:";
            this.layoutControlItemPrePaymentAmount.TextSize = new System.Drawing.Size(102, 13);
            // 
            // layoutControlItemRemarks
            // 
            this.layoutControlItemRemarks.Control = this.textEditRemarks;
            this.layoutControlItemRemarks.Location = new System.Drawing.Point(0, 150);
            this.layoutControlItemRemarks.Name = "layoutControlItemRemarks";
            this.layoutControlItemRemarks.Size = new System.Drawing.Size(1037, 37);
            this.layoutControlItemRemarks.Text = "Remarks:";
            this.layoutControlItemRemarks.TextSize = new System.Drawing.Size(102, 13);
            // 
            // layoutControlItemTransDate
            // 
            this.layoutControlItemTransDate.Control = this.dateEditTransactionDate;
            this.layoutControlItemTransDate.Location = new System.Drawing.Point(518, 0);
            this.layoutControlItemTransDate.Name = "layoutControlItemTransDate";
            this.layoutControlItemTransDate.Size = new System.Drawing.Size(118, 46);
            this.layoutControlItemTransDate.Text = "Trans Date:";
            this.layoutControlItemTransDate.TextLocation = DevExpress.Utils.Locations.Top;
            this.layoutControlItemTransDate.TextSize = new System.Drawing.Size(102, 13);
            // 
            // layoutControlItemPurchaser
            // 
            this.layoutControlItemPurchaser.Control = this.comboBoxEditPurchaser;
            this.layoutControlItemPurchaser.Location = new System.Drawing.Point(0, 100);
            this.layoutControlItemPurchaser.Name = "layoutControlItemPurchaser";
            this.layoutControlItemPurchaser.Size = new System.Drawing.Size(1020, 30);
            this.layoutControlItemPurchaser.Text = "Purchaser";
            this.layoutControlItemPurchaser.TextSize = new System.Drawing.Size(50, 20);
            // 
            // layoutControlItemAddress
            // 
            this.layoutControlItemAddress.Control = this.textEditAddress;
            this.layoutControlItemAddress.Location = new System.Drawing.Point(0, 30);
            this.layoutControlItemAddress.Name = "layoutControlItemAddress";
            this.layoutControlItemAddress.Size = new System.Drawing.Size(518, 30);
            this.layoutControlItemAddress.Text = "Supplier Address:";
            this.layoutControlItemAddress.TextSize = new System.Drawing.Size(102, 13);
            // 
            // layoutControlItemPaymentTerm
            // 
            this.layoutControlItemPaymentTerm.Control = this.radioGroupPaymentTerm;
            this.layoutControlItemPaymentTerm.Location = new System.Drawing.Point(636, 0);
            this.layoutControlItemPaymentTerm.Name = "layoutControlItemPaymentTerm";
            this.layoutControlItemPaymentTerm.Size = new System.Drawing.Size(401, 92);
            this.layoutControlItemPaymentTerm.Text = "Payment Term";
            this.layoutControlItemPaymentTerm.TextLocation = DevExpress.Utils.Locations.Top;
            this.layoutControlItemPaymentTerm.TextSize = new System.Drawing.Size(102, 13);
            // 
            // layoutControlItemContactPerson
            // 
            this.layoutControlItemContactPerson.Control = this.lookUpEditProviderContact;
            this.layoutControlItemContactPerson.Location = new System.Drawing.Point(0, 60);
            this.layoutControlItemContactPerson.Name = "layoutControlItemContactPerson";
            this.layoutControlItemContactPerson.Size = new System.Drawing.Size(518, 30);
            this.layoutControlItemContactPerson.Text = "Supplier Contact:";
            this.layoutControlItemContactPerson.TextSize = new System.Drawing.Size(102, 13);
            // 
            // layoutControlItemPRNumber
            // 
            this.layoutControlItemPRNumber.Control = this.lookUpEditPRNumber;
            this.layoutControlItemPRNumber.Location = new System.Drawing.Point(0, 90);
            this.layoutControlItemPRNumber.Name = "layoutControlItemPRNumber";
            this.layoutControlItemPRNumber.Size = new System.Drawing.Size(264, 30);
            this.layoutControlItemPRNumber.Text = "PR#:";
            this.layoutControlItemPRNumber.TextSize = new System.Drawing.Size(102, 13);
            // 
            // layoutControlItemShipper
            // 
            this.layoutControlItemShipper.Control = this.searchLookUpEditShipper;
            this.layoutControlItemShipper.Location = new System.Drawing.Point(0, 120);
            this.layoutControlItemShipper.Name = "layoutControlItemShipper";
            this.layoutControlItemShipper.Size = new System.Drawing.Size(518, 30);
            this.layoutControlItemShipper.Text = "Shipper:";
            this.layoutControlItemShipper.TextSize = new System.Drawing.Size(102, 13);
            // 
            // layoutControlItemProvider
            // 
            this.layoutControlItemProvider.Control = this.lookUpEditProvider;
            this.layoutControlItemProvider.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItemProvider.Name = "layoutControlItemProvider";
            this.layoutControlItemProvider.Size = new System.Drawing.Size(518, 30);
            this.layoutControlItemProvider.Text = "Supplier Name:";
            this.layoutControlItemProvider.TextSize = new System.Drawing.Size(102, 13);
            // 
            // layoutControlItemPONumber
            // 
            this.layoutControlItemPONumber.Control = this.lookUpEditPONumber;
            this.layoutControlItemPONumber.Location = new System.Drawing.Point(518, 46);
            this.layoutControlItemPONumber.Name = "layoutControlItemPONumber";
            this.layoutControlItemPONumber.Size = new System.Drawing.Size(118, 46);
            this.layoutControlItemPONumber.Text = "PO #:";
            this.layoutControlItemPONumber.TextLocation = DevExpress.Utils.Locations.Top;
            this.layoutControlItemPONumber.TextSize = new System.Drawing.Size(102, 13);
            // 
            // layoutControlItemPQNumber
            // 
            this.layoutControlItemPQNumber.Control = this.lookUpEditPQNumber;
            this.layoutControlItemPQNumber.Location = new System.Drawing.Point(264, 90);
            this.layoutControlItemPQNumber.Name = "layoutControlItemPQNumber";
            this.layoutControlItemPQNumber.Size = new System.Drawing.Size(254, 30);
            this.layoutControlItemPQNumber.Text = "PQ#:";
            this.layoutControlItemPQNumber.TextSize = new System.Drawing.Size(102, 13);
            // 
            // xctlPOHeader
            // 
            this.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.Appearance.Options.UseBackColor = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Cursor = System.Windows.Forms.Cursors.SizeAll;
            this.IsInCustomization = true;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "xctlPOHeader";
            this.Size = new System.Drawing.Size(1057, 207);
            this.Load += new System.EventHandler(this.xctlPOHeader_Load);
            ((System.ComponentModel.ISupportInitialize)(this.Root)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl)).EndInit();
            this.layoutControl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.providerBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.enterpriseDataset)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.calcEditPrePaymentAmount.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditRemarks.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateEditTransactionDate.Properties.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateEditTransactionDate.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.comboBoxEditPurchaser.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.personnelViewBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditAddress.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radioGroupPaymentTerm.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditProviderContact.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewContacts)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditPRNumber.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pRHeaderViewBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mcSearchLookUpEdit1View)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.searchLookUpEditShipper.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mcGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditProvider.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mcGridView2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditPONumber.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mcGridView3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditPQNumber.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pQHeaderViewBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mcGridView4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pOHeaderViewBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpDataViewPOHeader1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.personnelBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.purchaseRequestBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSourceShipper)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemPrePaymentAmount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemRemarks)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemTransDate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemPurchaser)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemAddress)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemPaymentTerm)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemContactPerson)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemPRNumber)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemShipper)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemProvider)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemPONumber)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemPQNumber)).EndInit();
            this.ResumeLayout(false);

        }
    }
}