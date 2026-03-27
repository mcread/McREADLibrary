using DevExpress.Web;
using DevExpress.Xpo;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraSpreadsheet.Import.Xls;
using Enterprise.Controls.DerivedClasses;
//using McREAD.Forms ;
using Enterprise.Controls.Helpers;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.GeneratedTypes.XPO;
using McREAD.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
//using CrystalDecisions.CrystalReports.Engine;
using System.Drawing.Printing;
using System.Linq;
using System.Windows.Forms;

namespace Enterprise.Controls
{
    public partial class xctlCheckInfo : DevExpress.XtraEditors.XtraUserControl
    {

        // AccountingPrintTool accPrintTool = new AccountingPrintTool();

        public bool IsFundsOK
        { get; set; }

        public xctlCheckInfo()
        {
            InitializeComponent();
            this.layoutControlCheckInfo.SetLayoutControlDefaultOptions();

        }

        public delegate void OnCheckSavedEventHandler(object sender, EventArgs e);

        public event OnCheckSavedEventHandler OnCheckSavedEvent;

        protected virtual void RaiseOnCheckSavedEvent()
        {
            if (OnCheckSavedEvent != null)
            {
                OnCheckSavedEvent(this, new EventArgs());
            }
        }
        private bool _IsButtonClicked = false;

        public bool IsButtonClicked
        {
            get
            {
                return _IsButtonClicked;
            }
            set
            {
                _IsButtonClicked = value;
            }
        }


        public bool IsEditMode
        {
            get;
            set;
        }

        public CheckRegister Check { get; set; }

        public CashMovementRegister CashMovement
        {
            get;
            set;
        }

        public int AccountId
        {
            get;
            set;
        }
        public Bank Bank
        {
            get;
            set;
        }

        public int BankId
        {
            get;
            set;
        }

        public string CheckNo
        {
            get;
            set;
        }

        public DateTime CheckDate
        {
            get;
            set;
        }

        public decimal CheckAmount
        {
            get;
            set;
        }


        public string PayingBank
        {
            get;
            set;
        }
        public string Payee
        {
            get;
            set;
        }
        public int TransactionId
        {
            get;
            set;
        }

        public string DocCode
        {
            get;
            set;
        }

        public int ContactId
        {
            get;
            set;
        }
        public int CustomerId
        {
            get;
            set;
        }
        public int PersonnelId
        {
            get;
            set;
        }
        public int ProviderId
        {
            get;
            set;
        }
        public string VoucherHeaderName
        {
            get;
            set;
        }

        public int? VoucherId
        {
            get;
            set;
        }
        public int VoucherDetailId
        {
            get;
            set;
        }
        public int DocumentId
        {
            get;
            set;
        }

        public string DocNo
        {
            get;
            set;
        }

        public DocumentInfoView CheckDocInfo
        {
            get;
            set;
        }

        public VoucherHeader CheckVoucher
        {
            get;
            set;
            
        }


        public DateTime DateCredited { get; set; }

        private void xctlCVHeader_Load(object sender, EventArgs e)
        {
            if (!Enterprise.Controls.Globals.IsInDesignMode())
            {
                bankTableAdapter1.Connection = Globals.DefaultSqlConnection;
                bankCodesTableAdapter1.Connection = Globals.DefaultSqlConnection;
                bankTableAdapter1.Fill(enterpriseDataset1.Bank);
                bankCodesTableAdapter1.Fill(enterpriseDataset1.BankCodes);
                ShowBankCodes(false);
            }
        }

        public CheckRegister LoadCheck(int voucherId, decimal checkAmount = 0, Session session = null)
        {
            if (session == null)
                session = new Session();

            //Check = new CheckRegister();
            Check = CheckRegister.GetByVoucherId(voucherId, session);
            if (Check != null)
            {
                CheckVoucher = VoucherHeader.GetByVoucherId((int)voucherId, session);
                CheckDocInfo = DocumentInfoView.GetByDocumentId(CheckVoucher.DocumentId, session);
                if (Check.MergedCheckRegisterId != null)
                {
                    int mergeCheckId = Convert.ToInt32(Check.MergedCheckRegisterId);
                    Check = CheckRegister.GetByCheckRegisterId(mergeCheckId);

                    if (Check.CheckVoucherIds != null)
                    {
                        int[] nums = Array.ConvertAll(Check.CheckVoucherIds.Split(','), int.Parse);
                        foreach (int n in nums)
                        {
                            var chk = CheckRegister.GetByVoucherId((int)n);
                            if (chk != null)
                                checkAmount += chk.CheckAmount;
                        }
                    }
                }

                Payee = Check.Payee;

                if (checkAmount > 0)
                    CheckAmount = checkAmount;
                else
                    CheckAmount = Check.CheckAmount;

                CheckDate = Check.CheckDate;
                CheckNo = Check.CheckNumber;
                BankId = Check.BankId;
                VoucherId = Check.VoucherId;
                Bank = Bank.GetByBankId(Check.BankId, session: session);
                if (Bank != null)
                    AccountId = Bank.AccountId;

            }
            return Check;
        }
        public void LoadCashMovement(CashMovementRegister Check, Session session = null)
        {
            if (session == null)
                session = new Session();

            CashMovement = Check;

            if (CashMovement != null)
            {
                Payee = CashMovement.Payee;
                CheckAmount = CashMovement.CreditAmount;
                CheckDate = CashMovement.TransactionDate;
                CheckNo = CashMovement.CheckNumber;
                VoucherId = CashMovement.VoucherId;
                AccountId = CashMovement.AccountId;
                Bank = new Bank(session);
                Bank = Bank.GetBankByAccountId(CashMovement.AccountId);

                if (Bank != null)
                    BankId = Bank.BankId;

            }
            return;
        }

        public CashMovementRegister LoadCashMovement(int voucherDetailId, Session session = null)
        {
            if (session == null)
                session = new Session();

            CashMovement = CashMovementRegister.GetByVoucherDetailId((int)voucherDetailId, session);
            if (CashMovement != null)
            {
                Payee = CashMovement.Payee;
                CheckAmount = CashMovement.CreditAmount;
                CheckDate = CashMovement.TransactionDate;
                CheckNo = CashMovement.CheckNumber;
                VoucherId = CashMovement.VoucherId;
                AccountId = CashMovement.AccountId;
                Bank = new Bank(session);
                Bank = Bank.GetBankByAccountId(CashMovement.AccountId);

                if (Bank != null)
                    BankId = Bank.BankId;

            }
            return CashMovement;
        }
        public void SaveCheckChanges(bool showNotification = false, int? documentId = null, string action = "Create Check", Session session = null)
        {
            if (session == null)
                session = new Session();

            if (Bank == null)
            {
                Bank = new Bank(session);
            }
            Bank = Bank.Load(BankId);
            if (Check != null)
            {
                if (Check.VoucherDetailId > 0)
                {
                    var voucherDetail = new VoucherDetail(session);
                    voucherDetail = voucherDetail.Load(Check.VoucherDetailId);
                    if (voucherDetail.AccountId != Bank.AccountId)
                    {
                        voucherDetail.AccountId = Bank.AccountId;
                        voucherDetail.Save();
                        Check.BankId = Bank.BankId;
                    }
                    voucherDetail = null;
                }
                else
                {
                    var voucherDetail = new VoucherDetail(session);
                    voucherDetail = voucherDetail.GetByCreditSideAccountsByVoucherHeaderIdAndCreditAmount(Convert.ToInt32(Check.VoucherId), Check.CheckAmount);

                    if (voucherDetail == null)
                        voucherDetail = new VoucherDetail(session);
                    else
                    {
                        Check.VoucherDetailId = voucherDetail.VoucherDetailId;

                        if (voucherDetail.AccountId != Bank.AccountId)
                        {
                            voucherDetail.AccountId = Bank.AccountId;
                            voucherDetail.Save();
                            Check.BankId = Bank.BankId;
                        }
                    }
                    voucherDetail = null;
                }

                Check.CheckDate = Convert.ToDateTime(dateEditCheckDate.EditValue).Date;
                Check.Payee = textEditPayee.EditValue.ToString();
                Check.CheckNumber = textEditCheckNo.EditValue != null ? textEditCheckNo.EditValue.ToString() : string.Empty;
                Check.PayingBank = Bank != null ? Bank.BankName : null;
                Check.DateCredited = dateEditDateCredited.EditValue != null ? Convert.ToDateTime(dateEditDateCredited.EditValue) : DateTime.MinValue;
                Check.Save();
                Check.Reload();


                if (Check.CheckVoucherIds != null)
                {
                    int[] nums = Array.ConvertAll(Check.CheckVoucherIds.Split(','), int.Parse);
                    foreach (int n in nums)
                    {
                        var chk = CheckRegister.GetByVoucherId((int)n);
                        if (chk != null)
                        {
                            chk.MergedCheckRegisterId = Check.CheckRegisterId;
                            chk.CheckDate = Check.CheckDate;
                            chk.CheckNumber = Check.CheckNumber;
                            chk.Save();
                            chk.Reload();
                        }
                    }
                }

                if (Check.CheckNumber != string.Empty)
                {
                    if (Bank.LastCheckNumber == string.Empty)
                    {
                        Bank.LastCheckNumber = Check.CheckNumber;
                        Bank.Save();
                        if (enterpriseDataset1 != null)
                            enterpriseDataset1.Bank.AcceptChanges();

                        Bank = null;
                    }
                    else
                    {
                        if (Convert.ToDecimal(Bank.LastCheckNumber) <= Convert.ToDecimal(Check.CheckNumber))
                        {
                            Bank.LastCheckNumber = Check.CheckNumber;
                            Bank.Save();
                            Bank.Reload();
                            enterpriseDataset1.Bank.AcceptChanges();

                            Bank = null;
                        }
                    }
                }


                if (documentId != null)
                {
                    DocumentLog docLog = DocumentLog.GetByDocumentId(Convert.ToInt32(documentId), session);
                    TransactionLog transLog = new TransactionLog(session);

                    string transactionDescription = "Payee: " + Check.Payee;
                    transactionDescription += ", CheckAmount: " + string.Format("{0:n2}", Check.CheckAmount);
                    transactionDescription += ", CheckDate: " + Check.CheckDate.ToShortDateString();
                    transactionDescription += ", CheckNumber: " + Check.CheckNumber.Trim();
                    transactionDescription += ", BranchDocNo: " + docLog.BranchDocNo.Trim();
                    transactionDescription += ", MainDocNo:" + docLog.DocNo.Trim();
                    transactionDescription += ", DocID#: " + docLog.DocumentId.ToString();

                    transLog.GetTransactionLogId(Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId), DateTime.Now, description: transactionDescription, action: action, hostBranch: Enterprise.Controls.Globals.DefaultBranch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: docLog.DocumentId);

                    //transactionDescription = "Change Created by from " + docLog.CreatedBy.ToString();
                    //transactionDescription += " to " + Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;
                    //docLog.CreatedBy = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;

                    //docLog.Save();

                    //transLog.GetTransactionLogId(Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId), DateTime.Now, description: transactionDescription, action: @"Change Created/Prepared By", hostBranch: Enterprise.Controls.Globals.DefaultBranch);

                    docLog = null;
                    transLog = null;

                }



            }
            if (CashMovement != null)
            {
                CashMovement.CashMovementDate = Convert.ToDateTime(dateEditCheckDate.EditValue).Date;
                CashMovement.Payee = textEditPayee.EditValue.ToString();
                CashMovement.CheckNumber = textEditCheckNo.EditValue != null ? textEditCheckNo.EditValue.ToString() : string.Empty;
                //CashMovement.AccountId = 
                // CashMovement.PayingBank = Bank != null ? Bank.BankName : null;
                CashMovement.DateCredited = dateEditDateCredited.EditValue != null ? Convert.ToDateTime(dateEditDateCredited.EditValue) : DateTime.MinValue;
                CashMovement.Save();
            }
            XPCollection cashMovements = null;
            if (CashMovement != null)
                cashMovements = CashMovementRegister.GetByVoucherId(CashMovement.VoucherId, session);
            else
            {
                if (Check != null)
                    cashMovements = CashMovementRegister.GetByVoucherId(Convert.ToInt32(Check.VoucherId), session);
            }

            if (cashMovements != null)
            {
                if (cashMovements.Count > 0)
                {
                    foreach (CashMovementRegister cashMovement in cashMovements)
                    {
                        if (CashMovement != null)
                        {
                            if (cashMovement.CreditAmount > 0)
                            {
                                //  cashMovement.PayingBank = CashMovement.PayingBank;
                                cashMovement.CheckNumber = CashMovement.CheckNumber;
                                cashMovement.DateCredited = CashMovement.DateCredited;
                                //  cashMovement.BankId = CashMovement.BankId;
                                cashMovement.Save();
                            }
                        }
                        if (Check != null)
                        {
                            if (cashMovement.CreditAmount > 0)
                            {
                                //  cashMovement.PayingBank = Check.PayingBank;
                                cashMovement.CheckNumber = Check.CheckNumber;
                                cashMovement.DateCredited = Check.DateCredited;
                                //  cashMovement.BankId = Check.BankId;
                                cashMovement.Save();
                            }
                        }
                    }
                }
            }
            if (showNotification)
            {
                MessageBox.Show("Check successfully changed.");
            }
        }


        public CheckRegister SaveMergedCheck(string reference, string voucherIds, string action = "Create Check", bool showNotification = false, Session session = null)
        {
            if (session == null)
                session = new Session();

            if (Bank == null)
            {
                Bank = new Bank(session);
            }
            Bank = Bank.Load(BankId);

            if (Check != null)
            {
                /*
                if (Check.VoucherDetailId > 0)
                {
                    var voucherDetail = new VoucherDetail(session);
                    voucherDetail = voucherDetail.Load(Check.VoucherDetailId);
                    if (voucherDetail.AccountId != Bank.AccountId)
                    {
                        voucherDetail.AccountId = Bank.AccountId;
                        voucherDetail.Save();
                        Check.BankId = Bank.BankId;
                    }
                    voucherDetail = null;
                }
                else
                {
                    var voucherDetail = new VoucherDetail(session);
                    voucherDetail = voucherDetail.GetByCreditSideAccountsByVoucherHeaderIdAndCreditAmount(Check.VoucherId, Check.CheckAmount);

                    if (voucherDetail == null)
                        voucherDetail = new VoucherDetail(session);
                    else
                    {
                        Check.VoucherDetailId = voucherDetail.VoucherDetailId;

                        if (voucherDetail.AccountId != Bank.AccountId)
                        {
                            voucherDetail.AccountId = Bank.AccountId;
                            voucherDetail.Save();
                            Check.BankId = Bank.BankId;
                        }
                    }
                    voucherDetail = null;
                }
                */

                Check.CheckDate = Convert.ToDateTime(dateEditCheckDate.EditValue).Date;
                Check.Payee = textEditPayee.EditValue.ToString();
                Check.CheckNumber = textEditCheckNo.EditValue != null ? textEditCheckNo.EditValue.ToString() : string.Empty;
                Check.PayingBank = Bank != null ? Bank.BankName : null;
                Check.BankId = Bank.BankId;
                Check.DateCredited = dateEditDateCredited.EditValue != null ? Convert.ToDateTime(dateEditDateCredited.EditValue) : DateTime.MinValue;
                Check.CheckVoucherIds = voucherIds;
                Check.Save();
                Check.Reload();

                if (Check.CheckNumber != string.Empty)
                {
                    if (Bank.LastCheckNumber == string.Empty)
                    {
                        Bank.LastCheckNumber = Check.CheckNumber;
                        Bank.Save();
                        enterpriseDataset1.Bank.AcceptChanges();

                        Bank = null;
                    }
                    else
                    {
                        if (Convert.ToDecimal(Bank.LastCheckNumber) <= Convert.ToDecimal(Check.CheckNumber))
                        {
                            Bank.LastCheckNumber = Check.CheckNumber;
                            Bank.Save();
                            Bank.Reload();
                            enterpriseDataset1.Bank.AcceptChanges();

                            Bank = null;
                        }
                    }
                }

                TransactionLog transLog = new TransactionLog(session);

                string transactionDescription = "Payee: " + Check.Payee;
                transactionDescription += ", CheckAmount: " + string.Format("{0:n2}", Check.CheckAmount);
                transactionDescription += ", CheckDate: " + Check.CheckDate.ToShortDateString();
                transactionDescription += ", CheckNumber: " + Check.CheckNumber.Trim();
                transactionDescription += ", Covered CVs: " + reference.Trim();


                transLog.GetTransactionLogId(Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId), DateTime.Now, description: transactionDescription, action: action, hostBranch: Enterprise.Controls.Globals.DefaultBranch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address);

                transLog = null;

                if (showNotification)
                {
                    MessageBox.Show("Checks successfully combined.");
                }

                return Check;

            }

            /*
            if (CashMovement != null)
            {
                CashMovement.CashMovementDate = Convert.ToDateTime(dateEditCheckDate.EditValue).Date;
                CashMovement.Payee = textEditPayee.EditValue.ToString();
                CashMovement.CheckNumber = textEditCheckNo.EditValue != null ? textEditCheckNo.EditValue.ToString() : string.Empty;
                //CashMovement.AccountId = 
                // CashMovement.PayingBank = Bank != null ? Bank.BankName : null;
                CashMovement.DateCredited = dateEditDateCredited.EditValue != null ? Convert.ToDateTime(dateEditDateCredited.EditValue) : DateTime.MinValue;
                CashMovement.Save();
            }
            XPCollection cashMovements = null;
            if (CashMovement != null)
                cashMovements = CashMovementRegister.GetByVoucherId(CashMovement.VoucherId, session);
            else
                cashMovements = CashMovementRegister.GetByVoucherId(Check.VoucherId, session);

            if (cashMovements.Count > 0)
            {
                foreach (CashMovementRegister cashMovement in cashMovements)
                {
                    if (CashMovement != null)
                    {
                        if (cashMovement.CreditAmount > 0)
                        {
                            //  cashMovement.PayingBank = CashMovement.PayingBank;
                            cashMovement.CheckNumber = CashMovement.CheckNumber;
                            cashMovement.DateCredited = CashMovement.DateCredited;
                            //  cashMovement.BankId = CashMovement.BankId;
                            cashMovement.Save();
                        }
                    }
                    if (Check != null)
                    {
                        if (cashMovement.CreditAmount > 0)
                        {
                            //  cashMovement.PayingBank = Check.PayingBank;
                            cashMovement.CheckNumber = Check.CheckNumber;
                            cashMovement.DateCredited = Check.DateCredited;
                            //  cashMovement.BankId = Check.BankId;
                            cashMovement.Save();
                        }
                    }
                }
            }
            */

            return null;

        }



        public void SaveCashMovementChanges(bool showNotification = false, int? documentId = null, string action = "Create CashMovement", Session session = null)
        {
            if (session == null)
                session = new Session();

            if (Bank == null)
            {
                Bank = new Bank(session);
            }
            Bank = Bank.Load(BankId);
            if (CashMovement != null)
            {
                if (CashMovement.VoucherDetailId > 0)
                {
                    var voucherDetail = new VoucherDetail(session);
                    voucherDetail = voucherDetail.Load(CashMovement.VoucherDetailId);
                    if (voucherDetail.AccountId != Bank.AccountId)
                    {
                        voucherDetail.AccountId = Bank.AccountId;
                        voucherDetail.Save();
                        CashMovement.BankId = Bank.BankId;
                    }
                    voucherDetail = null;
                }
                else
                {
                    var voucherDetail = new VoucherDetail(session);
                    voucherDetail = voucherDetail.GetByCreditSideAccountsByVoucherHeaderIdAndCreditAmount(CashMovement.VoucherId, CashMovement.CreditAmount);
                    if (voucherDetail == null)
                        voucherDetail = new VoucherDetail(session);
                    else
                    {
                        CashMovement.VoucherDetailId = voucherDetail.VoucherDetailId;

                        //Change voucherDetail AccountId according to bank selected in the check control
                        if (voucherDetail.AccountId != Bank.AccountId)
                        {
                            voucherDetail.AccountId = Bank.AccountId;
                            voucherDetail.Save();
                            CashMovement.BankId = Bank.BankId;
                        }
                    }
                    voucherDetail = null;
                }
            }
            else
                CashMovement = new CashMovementRegister(session);

            CashMovement.CashMovementDate = Convert.ToDateTime(dateEditCheckDate.EditValue).Date;
            CashMovement.Payee = textEditPayee.EditValue.ToString();
            CashMovement.CheckNumber = textEditCheckNo.EditValue.ToString();
            CashMovement.PayingBank = Bank.BankName;
            CashMovement.DateCredited = Convert.ToDateTime(dateEditDateCredited.EditValue);
            CashMovement.Save();



            if (CashMovement.CheckNumber != string.Empty)
            {
                if (Bank.LastCheckNumber == string.Empty)
                {
                    Bank.LastCheckNumber = CashMovement.CheckNumber;
                    Bank.Save();
                    enterpriseDataset.Bank.AcceptChanges();

                    Bank = null;
                }
                else
                {
                    if (Convert.ToDecimal(Bank.LastCheckNumber) <= Convert.ToDecimal(Check.CheckNumber))
                    {
                        Bank.LastCheckNumber = Check.CheckNumber;
                        Bank.Save();
                        enterpriseDataset.Bank.AcceptChanges();

                        Bank = null;
                    }
                }
            }

            if (documentId != null)
            {
                DocumentLog docLog = DocumentLog.GetByDocumentId(Convert.ToInt32(documentId), session);
                TransactionLog transLog = new TransactionLog(session);

                string transactionDescription = "Payee: " + Check.Payee;
                transactionDescription += ", CheckAmount: " + string.Format("{0:n2}", Check.CheckAmount);
                transactionDescription += ", CheckDate: " + Check.CheckDate.ToShortDateString();
                transactionDescription += ", CheckNumber: " + Check.CheckNumber.Trim();
                transactionDescription += ", BranchDocNo: " + docLog.BranchDocNo.Trim();
                transactionDescription += ", MainDocNo:" + docLog.DocNo.Trim();
                transactionDescription += ", DocID#: " + docLog.DocumentId.ToString();

                transLog.GetTransactionLogId(Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId), DateTime.Now, description: transactionDescription, action: action, hostBranch: Enterprise.Controls.Globals.DefaultBranch, MACAddress: Enterprise.Controls.Globals.System_MAC_Address, documentId: docLog.DocumentId);

                //transactionDescription = "Change Created by from " + docLog.CreatedBy.ToString();
                //transactionDescription += " to " + Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;
                //docLog.CreatedBy = Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId;

                //docLog.Save();

                //transLog.GetTransactionLogId(Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.PersonnelId), DateTime.Now, description: transactionDescription, action: @"Change Created/Prepared By", hostBranch: Enterprise.Controls.Globals.DefaultBranch);

                docLog = null;
                transLog = null;

            }

            XPCollection cashMovements = CashMovementRegister.GetByVoucherId(CashMovement.VoucherId, session);
            if (cashMovements.Count > 0)
            {
                foreach (CashMovementRegister cashMovement in cashMovements)
                {
                    if (cashMovement.CreditAmount > 0)
                    {
                        Check.PayingBank = Check.PayingBank;
                        Check.CheckNumber = Check.CheckNumber;
                        Check.CheckDate = Check.CheckDate;
                        Check.BankId = Check.BankId;
                        Check.Save();
                    }
                }
            }

            if (showNotification)
            {
                MessageBox.Show("CashMovement successfully changed.");
            }
        }

        public void Display()
        {
            textEditPayee.EditValue = Payee;
            dateEditCheckDate.DateTime = CheckDate;
            textEditCheckNo.EditValue = CheckNo;
            calEditCheckAmount.EditValue = CheckAmount;
            dateEditDateCredited.EditValue = DateCredited;
            lookUpEditBank.EditValue = BankId;
        }

        public void ClearEntries()
        {
            textEditPayee.EditValue = null;
            textEditPayee.Text = null;
            //dateEditCheckDate.DateTime = new DateTime();
            dateEditCheckDate.EditValue = null;
            textEditCheckNo.EditValue = null;
            textEditCheckNo.Text = null;
            calEditCheckAmount.EditValue = null;
            calEditCheckAmount.EditValue = null;
            dateEditDateCredited.Text = null;
            //if (this.layoutControlItemBank.Visibility == DevExpress.XtraLayout.Utils.LayoutVisibility.Always)
            //{
            lookUpEditBank.Text = null;
            //lookUpEditBank.EditValue = null;
            //}
            //if (this.layoutControlItemBankCode.Visibility == DevExpress.XtraLayout.Utils.LayoutVisibility.Always)
            //{
            //  lookUpEditBankCode.Text = null;
            lookUpEditBankCode.EditValue = null;

            // }

            Check = null;

            AccountId = 0;
            Bank = null;


            BankId = 0;


            CheckNo = null;


            CheckDate = new DateTime();


            CheckAmount = 0;


            Payee = null;

            TransactionId = 0;


            DocCode = null;


            ContactId = 0;

            CustomerId = 0;

            PersonnelId = 0;

            ProviderId = 0;

            VoucherHeaderName = null;


            VoucherId = 0;


            DocumentId = 0;


            DocNo = null;



            DateCredited = new DateTime();

        }
        private void lookUpEditBank_EditValueChanged(object sender, EventArgs e)
        {
            var lok = sender as LookUpEdit;
            if (lok.EditValue != null)
            {
                PayingBank = lok.Text;

                if (Convert.ToInt32(lok.EditValue) > 0)
                {
                    BankId = Convert.ToInt32(lok.EditValue);
                    Bank = new Bank();

                    Bank = Bank.Load(BankId);
                    if (Bank != null)
                    {
                        if (AccountId != Bank.AccountId && AccountId != 0)
                        {
                            if (Bank.LastCheckNumber != string.Empty)
                            {
                                CheckNo = Bank.LastCheckNumber;
                                textEditCheckNo.Text = CheckNo.ToString().PadLeft(Bank.NumberOfCheckDigits, '0');
                                AccountId = Bank.AccountId;
                                var nLastCheckNumber = Convert.ToInt64(this.Bank.LastCheckNumber);
                                nLastCheckNumber++;
                                textEditCheckNo.EditValue = nLastCheckNumber.ToString().PadLeft(Bank.NumberOfCheckDigits, '0');
                            }
                            else
                            {
                                if (AccountId == Bank.AccountId && textEditCheckNo.Text == string.Empty)
                                {
                                    if (Bank.LastCheckNumber != string.Empty)
                                    {
                                        this.CheckNo = this.Bank.LastCheckNumber;
                                        var nLastCheckNumber = Convert.ToInt64(this.Bank.LastCheckNumber);
                                        nLastCheckNumber++;
                                        textEditCheckNo.EditValue = nLastCheckNumber.ToString().PadLeft(Bank.NumberOfCheckDigits, '0');
                                    }
                                }
                                else
                                {
                                    if (AccountId != Bank.AccountId && textEditCheckNo.Text != string.Empty)
                                    {
                                        if (IsButtonClicked && Bank.LastCheckNumber == string.Empty)
                                        {
                                            textEditCheckNo.EditValue = string.Empty;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            else
            {
                //Enterprise.Types.GeneratedTypes.XPO.Bank bank = new Bank();
                //bank.BankName = lok.Text.ToString();
                //bank.Save();
                //bank = null;
                //this.bankTableAdapter.Fill(this.enterpriseDataset.Bank);
            }

        }

        private void textEditPayee_EditValueChanged(object sender, EventArgs e)
        {
            if (textEditPayee.EditValue != null)
            {
                Payee = textEditPayee.EditValue.ToString();
            }
        }

        private void dateEditCheckDate_EditValueChanged(object sender, EventArgs e)
        {
            CheckDate = Convert.ToDateTime(dateEditCheckDate.EditValue).Date;

        }

        private void textEdit1_EditValueChanged(object sender, EventArgs e)
        {
            if (textEditCheckNo.EditValue != null)
                CheckNo = textEditCheckNo.EditValue.ToString();
        }

        private void textEdit2_EditValueChanged(object sender, EventArgs e)
        {
            if (calEditCheckAmount.EditValue != null)
                CheckAmount = Convert.ToDecimal(calEditCheckAmount.EditValue);
        }


        public CheckRegister SaveCheckPayment(VoucherHeader voucherHeader, CheckRegister check = null, Session session = null)
        {
            if (session == null)
                session = new Session();

            var checkIsNull = false;
            if (BankId > 0)
            {
                if (check == null)
                {
                    checkIsNull = true;
                    check = new CheckRegister(session);
                }
                if (CashMovement == null)
                    CashMovement = new CashMovementRegister(session);
                CashMovement.PayingBank = lookUpEditBank.Text;
                CashMovement.BankId = BankId;
                CashMovement.CreditAmount = CheckAmount;
                CashMovement.AmountInWords = CheckAmount.ToString().ToWords(pointString: "And");
                CashMovement.TransactionDate = CheckDate;

                if (checkIsNull)
                {
                    CashMovement.CheckNumber = string.Empty;
                }
                if (CheckNo != null)
                    if (CheckNo != string.Empty)
                    {
                        if (char.IsDigit(CheckNo.ToString(), 0))
                        {
                            check.CheckNumber = CheckNo;
                        }
                    }
                check.Payee = Payee;
                check.VoucherId = voucherHeader.VoucherId;
                check.VoucherNumber = voucherHeader.VoucherNumber;
                check.BankId = BankId;
                check.CheckAmount = CheckAmount;
                check.TransactionDate = voucherHeader.TransactionDate;

                if (voucherHeader.ProviderId > 0)
                {
                    check.ProviderId = voucherHeader.ProviderId;
                }

                if (voucherHeader.ContactId > 0)
                {
                    check.ContacId = voucherHeader.ContactId;
                }

                if (voucherHeader.PersonnelId > 0)
                {
                    check.PersonnelId = voucherHeader.PersonnelId;
                }

                if (voucherHeader.CustomerId > 0)
                {
                    check.CustomerId = voucherHeader.CustomerId;
                }

                if (voucherHeader.BranchId > 0)
                {
                    check.BranchId = voucherHeader.BranchId;
                }

                if (voucherHeader.MemberId > 0)
                {
                    check.MemberId = voucherHeader.MemberId;
                }

                if (voucherHeader.SubsidiaryAccountId > 0)
                {
                    check.SubsidiaryAccountId = voucherHeader.SubsidiaryAccountId;
                }

                check.IsPaid = false;
                check.IsCancelled = false;
                check.Save();

                if (check.CheckNumber != null)
                {
                    Bank.LastCheckNumber = check.CheckNumber;
                    Bank.Save();
                }
                Check = check;

                XPCollection cashMovements = CashMovementRegister.GetByVoucherId(Convert.ToInt32(check.VoucherId), session);
                if (cashMovements.Count > 0)
                {
                    foreach (CashMovementRegister cashMovement in cashMovements)
                    {
                        if (cashMovement.CreditAmount > 0)
                        {
                            cashMovement.PayingBank = check.PayingBank;
                            if (check.CheckNumber != null)
                                cashMovement.CheckNumber = check.CheckNumber;
                            if (check.CheckDate != DateTime.MinValue)
                                cashMovement.CashMovementDate = check.CheckDate;
                            cashMovement.BankId = check.BankId;
                            cashMovement.Save();
                        }
                    }
                }

                RaiseOnCheckSavedEvent();
            }

            return check;
        }


        public CashMovementRegister SaveCashMovement(VoucherHeader voucherHeader, CashMovementRegister cashMovementEntry = null, Session session = null)
        {
            if (session == null)
                session = new Session();

            var checkIsNull = false;

            if (BankId > 0)
            {
                if (cashMovementEntry == null)
                {
                    checkIsNull = true;
                    cashMovementEntry = new CashMovementRegister(session);
                }
                cashMovementEntry.BankId = BankId;
                cashMovementEntry.CreditAmount = CheckAmount;
                cashMovementEntry.AmountInWords = CheckAmount.ToString().ToWords(pointString: "And");
                cashMovementEntry.CashMovementDate = CheckDate;

                if (checkIsNull)
                {
                    cashMovementEntry.CheckNumber = string.Empty;
                }
                if (CheckNo != string.Empty)
                {
                    if (char.IsDigit(CheckNo.ToString(), 0))
                    {
                        cashMovementEntry.CheckNumber = CheckNo;
                    }
                }
                cashMovementEntry.Payee = Payee;
                cashMovementEntry.VoucherId = voucherHeader.VoucherId;
                cashMovementEntry.VoucherNumber = voucherHeader.VoucherNumber;
                cashMovementEntry.TransactionDate = voucherHeader.TransactionDate;

                if (voucherHeader.ProviderId > 0)
                {
                    cashMovementEntry.ProviderId = voucherHeader.ProviderId;
                }

                if (voucherHeader.ContactId > 0)
                {
                    cashMovementEntry.ContactId = voucherHeader.ContactId;
                }

                if (voucherHeader.PersonnelId > 0)
                {
                    cashMovementEntry.PersonnelId = voucherHeader.PersonnelId;
                }

                if (voucherHeader.CustomerId > 0)
                {
                    cashMovementEntry.CustomerId = voucherHeader.CustomerId;
                }

                if (voucherHeader.ClientId > 0)
                {
                    cashMovementEntry.ClientId = voucherHeader.ClientId;
                }

                if (voucherHeader.BranchId > 0)
                {
                    cashMovementEntry.BranchId = voucherHeader.BranchId;
                }

                if (voucherHeader.MemberId > 0)
                {
                    cashMovementEntry.MemberId = voucherHeader.MemberId;
                }

                if (voucherHeader.SubsidiaryAccountId > 0)
                {
                    cashMovementEntry.SubsidiaryAccountId = voucherHeader.SubsidiaryAccountId;
                }

                cashMovementEntry.IsPaid = false;
                cashMovementEntry.IsCancelled = false;
                cashMovementEntry.Save();

                if (cashMovementEntry.CheckNumber != null)
                {
                    Bank.LastCheckNumber = cashMovementEntry.CheckNumber;
                    Bank.Save();
                }
                CashMovement = cashMovementEntry;
                RaiseOnCheckSavedEvent();
            }
            return cashMovementEntry;
        }

        public CheckReceipt SaveCheckReceipt(CashReceipt cashReceipt, Session session)
        {
            var check = new CheckReceipt(session);
            check.PayingBank = this.lookUpEditBankCode.Text;
            check.CheckAmount = CheckAmount;
            check.CheckDate = CheckDate;
            check.CheckNumber = CheckNo;
            check.CashReceiptId = cashReceipt.CashReceiptId;

            check.Save();


            RaiseOnCheckSavedEvent();

            return check;
        }
        public BankDeposit SaveBankDeposit(CashReceipt cashReceipt, Session session)
        {
            var depositSlip = new BankDeposit(session);
            depositSlip.BankId = BankId;
            depositSlip.DepositAmount = CheckAmount;
            depositSlip.DepositDate = CheckDate;
            depositSlip.TransactionNumber = CheckNo;
            depositSlip.CashReceiptId = cashReceipt.CashReceiptId;
            depositSlip.Save();
            RaiseOnCheckSavedEvent();

            return depositSlip;
        }

        public void IssueCheck()
        {
            Check.IsPaid = true;
            Check.Save();
        }

        public void CancelCheck()
        {
            Check.IsCancelled = true;
            Check.Save();
        }

        public void PrintCheck(bool IsPrintDirectly = false)
        {

            // accPrintTool.PrintCheck(Convert.ToInt32(VoucherId), IsPrint: false);


            /*
            var testChk = CheckRegister.GetByVoucherId(Convert.ToInt32(VoucherId));
            int checkId = 0;

            if (testChk != null)
                if (testChk.MergedCheckRegisterId != null)
                {
                    checkId = Convert.ToInt32(testChk.MergedCheckRegisterId);
                }

            using (var crvPrint = new frmCrystalViewer())
            {
                using (var crvView = new frmCrystalViewerViewOnly())
                {
                    var rpt = new ReportDocument();
                    rpt.Load(global::Enterprise.Controls.Properties.Settings.Default.ReportPath + "rptCheck.rpt");
                    if (checkId > 0)
                        checkRegisterTableAdapter1.FillByCheckRegisterId(enterpriseDataset1.CheckRegister, checkId);
                    else
                        checkRegisterTableAdapter1.FillByVoucherId(enterpriseDataset1.CheckRegister, Convert.ToInt32(VoucherId));
                    rpt.SetDataSource(enterpriseDataset1);
                    var printerSettings = new PrinterSettings();
                    if (IsPrintDirectly)
                    {
                        while (true)
                        {
                            printerSettings = new PrinterSettings();
                            if (Enterprise.Controls.Globals.IsPrintEpsonOnly)
                            {
                                if (printerSettings.PrinterName.Contains("EPSON"))

                                    if (!printerSettings.IsValid)
                                    {
                                        MessageBox.Show("Printer Not Yet Ready. Please Fix", "Printer Error");
                                        printerSettings = null;
                                    }
                                    else
                                    {
                                        break;
                                    }

                                else
                                {
                                    MessageBox.Show("Epson Printer Not Yet Ready. Please Fix", "Printer Error");
                                    printerSettings = null;
                                }

                            }
                            else
                                break;
                        }
                    }
                    var pageSettings = new PageSettings() { PaperSize = new System.Drawing.Printing.PaperSize("1/2 BondPaper", 850, 550), Landscape = false };
                    pageSettings.Margins.Bottom = 20;
                    pageSettings.Margins.Top = 20;
                    pageSettings.Margins.Left = 25;
                    pageSettings.Margins.Right = 25;
                    rpt.PrintOptions.CopyFrom(printerSettings, pageSettings);
                    rpt.SetDataSource(enterpriseDataset1);
                    crvPrint.ReportSource = rpt;
                    crvView.ReportSource = rpt;
                    if (IsPrintDirectly)
                    {
                        rpt.PrintToPrinter(printerSettings, pageSettings, false);
                    }
                    else
                    {
                        crvView.ViewReport();
                    }
                }
            }
   
        */
        }

        private void textEditCheckNo_Leave(object sender, EventArgs e)
        {
            if (Bank != null)
            {
                if (textEditCheckNo.EditValue != null)
                {
                    if (textEditCheckNo.EditValue.ToString() != string.Empty)
                    {
                        textEditCheckNo.EditValue = textEditCheckNo.EditValue.ToString().GetStringPart() + (textEditCheckNo.EditValue.ToString().GetNumberPart()).ToString().PadLeft(Bank.NumberOfCheckDigits - textEditCheckNo.EditValue.ToString().GetStringPart().Length, '0'); // textEditCheckNo.EditValue.ToString().PadLeft(Bank.NumberOfCheckDigits, '0');
                    }
                }
            }
        }

        private void lookUpEditBank_EditValueChanging(object sender, ChangingEventArgs e)
        {
        }

        private void lookUpEditBank_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            IsButtonClicked = true;
        }

        private void dateEditDateCredited_EditValueChanged(object sender, EventArgs e)
        {
            DateCredited = Convert.ToDateTime(dateEditDateCredited.EditValue).Date;
        }

        private void lookUpEditBank_Properties_GetNotInListValue(object sender, GetNotInListValueEventArgs e)
        {
            Enterprise.Types.GeneratedTypes.XPO.Bank bank = new Bank();
            bank.BankName = e.Value.ToString();
            bank.Save();
            bank = null;
            this.bankTableAdapter1.Fill(this.enterpriseDataset1.Bank);
        }

        private void lookUpEditBank_ProcessNewValue(object sender, ProcessNewValueEventArgs e)
        {

        }

        private void lookUpEditBankName_ProcessNewValue(object sender, ProcessNewValueEventArgs e)
        {
            Enterprise.Types.GeneratedTypes.XPO.BankCodes bank = new BankCodes();

            bank = bank.Load(e.DisplayValue.ToString());
            if (bank == null)
                if (MessageBox.Show("Add " + e.DisplayValue.ToString() + " to list?", "Add Dialog", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {

                    bank = new BankCodes();

                    bank.BankCode = e.DisplayValue.ToString();
                    bank.Save();

                }
            bank = null;
            this.bankCodesTableAdapter1.Fill(this.enterpriseDataset1.BankCodes);
            e.Handled = true;

        }

        public void ShowBankCodes(bool Show)
        {
            if (!Show)
            {
                this.layoutControlItemBankCode.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                this.layoutControlItemBank.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
            }
            else
            {
                this.layoutControlItemBankCode.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                this.layoutControlItemBank.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            }
        }


        public void RestoreLayout(XtraForm frm, bool IsRestoreFromCommon = false)
        {
            this.layoutControlCheckInfo.RestoreLayout(frm.Name, settingsFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);

        }
        public void RestoreLayout(string frmName, bool IsRestoreFromCommon = false)
        {
            this.layoutControlCheckInfo.RestoreLayout(frmName, settingsFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);

        }
        public void SaveLayout(string frmName, bool IsSaveToCommon = false)
        {
            this.layoutControlCheckInfo.SaveLayout(frmName, settingsFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
        }
        public void SaveLayout(XtraForm frm, bool IsSaveToCommon = false)
        {
            this.layoutControlCheckInfo.SaveLayout(frm.Name, settingsFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);

        }

        public void InitComponent()
        {
            this.InitComponent();
        }

        private void textEditCheckNo_DoubleClick(object sender, EventArgs e)
        {
            TextEdit txt = (TextEdit)sender;
            txt.Properties.ResetMaskSettings();

        }

        private void layoutControlCheckInfo_PopupMenuShowing(object sender, DevExpress.XtraLayout.PopupMenuShowingEventArgs e)
        {
            McLayoutControl layoutControl = (McLayoutControl)sender;
            layoutControl.McLayoutControl_PopupMenuShowing(sender, e);
        }


        private void RefreshList(Bank bankSelected)
        {

            //base.ShowWaitForm();

            this.accountingDataset1.CashPosition.Rows.Clear();
            this.cashPositionTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;

            DataTable dt = this.cashPositionTableAdapter.GetDataByAccountId(Convert.ToInt32(bankSelected.AccountId));
            //  this.cashPositionTableAdapter.FillByAccountId(this.enterpriseReportsDataset., Convert.ToInt32(sndr.EditValue));

            foreach (DataRow item in dt.Rows)//this.enterpriseReportsDataset.CashPosition)
            {


                // if (Convert.ToDateTime(item["CheckDate"]).Date > Convert.ToDateTime(item["TransactionDate"]).Date)
                if (Convert.ToString(item["DocCode"]) != Enterprise.Controls.DocumentTypeCodes.CheckVoucherDocumentCode)
                    item["TransactionDate"] = item["TransDate"];
                if (Convert.ToString(item["DocCode"]) == Enterprise.Controls.DocumentTypeCodes.CheckVoucherDocumentCode)
                    if (item["CheckDate"] != null)
                        if (!Convert.IsDBNull(item["CheckDate"]))
                        {
                            if (Convert.ToDateTime(item["CheckDate"]) != DateTime.MinValue)
                                item["TransactionDate"] = Convert.ToDateTime(item["CheckDate"]);

                            if (!Convert.IsDBNull(item["DateCredited"]))
                                if (Convert.ToDateTime(item["DateCredited"]) != DateTime.MinValue)
                                    item["TransactionDate"] = item["DateCredited"];

                            if (Convert.ToDateTime(item["CheckDate"]).Date > DateTime.Now.Date)
                            {
                                //item.Delete();
                                item["TransDate"] = item["CheckDate"];

                            }
                        }
                if (Convert.ToString(item["DocCode"]) != Enterprise.Controls.DocumentTypeCodes.CheckVoucherDocumentCode)
                    if (item["CashMovementDate"] != null)
                        if (!Convert.IsDBNull(item["CashMovementDate"]))
                        {
                            if (Convert.ToDateTime(item["CashMovementDate"]) != DateTime.MinValue)
                                item["TransactionDate"] = Convert.ToDateTime(item["CashMovementDate"]);

                            if (!Convert.IsDBNull(item["DateCredited"]))
                                if (Convert.ToDateTime(item["DateCredited"]) != DateTime.MinValue)
                                    item["TransactionDate"] = item["DateCredited"];

                            if (Convert.ToDateTime(item["CashMovementDate"]).Date > DateTime.Now.Date)
                            {
                                //item.Delete();
                                item["TransDate"] = item["CashMovementDate"];

                            }
                        }
            }
            //else
            //   item["TransDate"] = item["TransactionDate"];


            dt.AcceptChanges();
            //  this.enterpriseReportsDataset.CashPosition.AcceptChanges();
            //this.enterpriseReportsDataset.CashPosition.OrderBy


            //Bank bank = new Bank();
            Bank bank = Bank.GetBankByAccountId(Convert.ToInt32(bankSelected.AccountId));
            this.checkWithNoVoucherTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
            this.accountingDataset1.CheckWithNoVoucher.Rows.Clear();
            this.checkWithNoVoucherTableAdapter.FillByBankId(this.accountingDataset1.CheckWithNoVoucher, bank.BankId);
            foreach (DataRow item in (this.accountingDataset1.CheckWithNoVoucher.Rows))
            {
                DataRow row = dt.NewRow();
                // DateTime dt1 = Convert.ToDateTime(item["DateCredited"]);
                row["CheckRegisterId"] = item["CheckRegisterId"];
                row["BegBal"] = 0;
                row["EndBal"] = 0;
                row["Debit"] = 0;
                row["Credit"] = item["CheckAmount"];
                row["PayingBank"] = item["PayingBank"];
                row["CheckAmount"] = item["CheckAmount"];
                row["CheckDate"] = item["CheckDate"];
                row["CheckNumber"] = item["CheckNumber"];
                row["Payee"] = item["Payee"];
                row["Name"] = item["Payee"];
                row["DateCredited"] = item["DateCredited"];
                row["TransactionDate"] = item["CheckDate"];
                if (!Convert.IsDBNull(item["DateCredited"]))
                    row["TransactionDate"] = item["DateCredited"];
                dt.Rows.Add(row);
                row = null;
            }



            DataRow[] rows = dt.Select("", "TransactionDate ASC");
            //this.enterpriseReportsDataset.CashPosition.Rows.Clear();
            // this.enterpriseReportsDataset.CashPosition.AcceptChanges();
            this.accountingDataset1.CheckWithNoVoucher.Rows.Clear();


            foreach (DataRow item in rows)
            {
                //  DateTime dt1; DateTime dt2;
                DataRow row = this.accountingDataset1.CashPosition.NewCashPositionRow();
                row["DocumentId"] = item["DocumentId"];
                row["CheckRegisterId"] = item["CheckRegisterId"];
                row["VoucherId"] = item["VoucherId"];
                row["VoucherDetailId"] = item["VoucherDetailId"];
                row["Name"] = item["Name"];
                row["DocNo"] = item["DocNo"];
                row["DocCode"] = item["DocCode"];
                row["TransDate"] = item["TransDate"];
                row["IsPaid"] = item["IsPaid"];
                row["IsApproved"] = item["IsApproved"];
                row["IsMarked"] = item["IsMarked"];
                row["BegBal"] = item["BegBal"];
                row["EndBal"] = item["EndBal"];
                row["Debit"] = item["Debit"];
                row["Credit"] = item["Credit"];
                row["PayingBank"] = item["PayingBank"];
                row["CheckAmount"] = item["CheckAmount"];
                row["CheckDate"] = item["CheckDate"];
                row["CheckNumber"] = item["CheckNumber"];
                row["Payee"] = item["Payee"];
                row["IsExcluded"] = item["IsExcluded"];
                row["DateCredited"] = item["DateCredited"];
                row["TransactionDate"] = item["TransactionDate"];
                if (!Convert.IsDBNull(item["DateCredited"]))
                    row["TransactionDate"] = item["DateCredited"];
                this.accountingDataset1.CashPosition.Rows.Add(row);
                row = null;

            }
            rows = null;

            BeginningBalance begbal = new BeginningBalance();

            begbal = begbal.GetByAccountIdAndProviderId(Convert.ToInt32(bankSelected.AccountId), Convert.ToInt32(bankSelected.ProviderId));
            int i = 0; int count = 0;
            decimal lastEndBal = 0;
            bool isXclud = false;
            if (this.accountingDataset1.CashPosition.Rows.Count > 0)
            {
                foreach (DataRow item in this.accountingDataset1.CashPosition)
                {
                    if (!Convert.IsDBNull(item["IsExcluded"]))
                    {
                        isXclud = Convert.ToBoolean(item["IsExcluded"]);
                        if (isXclud)
                            item["Credit"] = 0;
                    }
                    if (i == 0)
                    {
                        if (begbal != null && !Convert.IsDBNull(item["TransactionDate"]))
                            if (begbal.TransactionDate.Date <= Convert.ToDateTime(item["TransactionDate"]))
                            {
                                item["BegBal"] = begbal.DebitBalance;
                                i++;
                            }
                            else
                                item["BegBal"] = 0;

                        else
                            item["BegBal"] = 0;

                    }
                    else
                        item["BegBal"] = lastEndBal;
                    if (i != 0)
                    {

                        item["EndBal"] = Convert.ToDecimal(item["BegBal"]) + Convert.ToDecimal(item["Debit"]) - Convert.ToDecimal(item["Credit"]);

                        lastEndBal = Convert.ToDecimal(item["EndBal"]);
                    }
                    count++;
                    item["SeqNo"] = count;
                }
            }
            else
            {
                if (begbal != null)
                {
                    DataRow row = this.accountingDataset1.CashPosition.NewCashPositionRow();
                    row["SeqNo"] = 1;
                    //row["CheckRegisterId"] = item["CheckRegisterId"];
                    //row["VoucherId"] =begbal.v
                    //row["Name"] = item["Name"];
                    //row["DocNo"] = item["DocNo"];
                    //row["DocCode"] = item["DocCode"];
                    row["TransDate"] = begbal.TransactionDate; ;
                    //row["IsPaid"] = item["IsPaid"];
                    //row["IsApproved"] = item["IsApproved"];
                    //row["IsMarked"] = item["IsMarked"];
                    row["BegBal"] = begbal.DebitBalance;
                    row["EndBal"] = begbal.DebitBalance;
                    //  row["Debit"] = begbal.DebitBalance;
                    //  row["Credit"] = begbal.CreditBalance;
                    //row["PayingBank"] = item["PayingBank"];
                    //row["CheckAmount"] = item["CheckAmount"];
                    //row["CheckDate"] = item["CheckDate"];
                    //row["CheckNumber"] = item["CheckNumber"];
                    //row["Payee"] = item["Payee"];
                    //row["IsExcluded"] = item["IsExcluded"];
                    //row["DateCredited"] = item["DateCredited"];
                    row["TransactionDate"] = begbal.TransactionDate;
                    //if (!Convert.IsDBNull(item["DateCredited"]))
                    //    row["TransactionDate"] = item["DateCredited"];
                    this.accountingDataset1.CashPosition.Rows.Add(row);
                    row = null;
                }
            }
            dt.Dispose();
            dt = null;
            rows = null;
            begbal = null;
            //base.CloseWaitForm();
        }

        public decimal CalculateProjectedBalance(DateTime targetDate, Bank bankSelected)
        {
            RefreshList(bankSelected); // Ensure we have current data

            // Find the last transaction before or on the target date
            var transactions = accountingDataset1.CashPosition
                .Where(t => Convert.ToDateTime(t["TransactionDate"]) < targetDate)
                .OrderBy(t => Convert.ToDateTime(t["TransactionDate"]))
                .ToList();

            if (transactions.Any())
            {
                if (!Convert.IsDBNull(transactions.Last()["EndBal"]))
                    return Convert.ToDecimal(transactions.Last()["EndBal"]);
                else
                    return 0;
            }

            // No transactions - return beginning balance
            var begbal = new BeginningBalance().GetByAccountIdAndProviderId(
                Convert.ToInt32(bankSelected.AccountId),
                Convert.ToInt32(bankSelected.ProviderId));

            return begbal?.DebitBalance ?? 0;
        }

        public bool ValidateCheckAmount(Bank bankSelected, decimal checkAmount, DateTime checkDate)
        {
            decimal availableBalance = CalculateProjectedBalance(checkDate, bankSelected);

            // You might want to add a safety margin here
            decimal minimumBalance = bankSelected.MinimumBalance; // or some configured minimum

            return (availableBalance - checkAmount) >= minimumBalance;
        }

        public bool CheckFunds()
        {
            if (CheckAmount != 0 && Bank != null && CheckDate != DateTime.MinValue)
            {
                IsFundsOK = ValidateCheckAmount(bankSelected: Bank, checkAmount: CheckAmount, checkDate: CheckDate);
            }
            return IsFundsOK;
        }

        public void LoadBankBalance()
        {
            this.textEditBankBalance.EditValue = CalculateProjectedBalance(CheckDate==DateTime.MinValue ? DateTime.Now.Date: CheckDate, Bank);
        }
    }
}


    

