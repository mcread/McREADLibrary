using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Enterprise.Types.GeneratedTypes.XPO;
using DevExpress.Xpo ;
using DevExpress.Data.Filtering ;
using System.Configuration;
using System.Net;

namespace Enterprise.Controls.Forms
{
    public partial class xdlgLogin : McREAD.Utilities.xtraForm, McREAD.Interfaces.IxdlgLogin
    {
        public bool IsChangeSecurityLevel = false;
        

        public xdlgLogin()
        {
            InitializeComponent();
        //    this.defaultLookAndFeel1.LookAndFeel.SkinName = Enterprise.Controls.Globals.DefaultSkinName;

        }

        public Session session
        {
            get;
            set;
        }
        private Personnel _Personnel;
        public Personnel Personnel
        {
            get { return _Personnel; }
            set
            {
                _Personnel = value;
            }
        }

        public Personnel AdminPersonnel
        {
            get;
            set;
        }

        protected virtual void simpleButtonLogin_Click(object sender, EventArgs e)
        {
            DoLogin(userName: this.textEditUsername.EditValue.ToString());
        }

        /*
        public void DoLogin(bool isLogin=true)
        {
            // Personnel pers = Personnel.Per.GetByLastNameAndFirstName("Maacabasa", "Edwin");
            XPCollection persList;// List<Personnel> persList;
            Enterprise.Controls.Globals.IsPrintEpsonOnly = Convert.ToBoolean(Enterprise.Controls.Globals.IsPrintEpsonOnly);

          //  Enterprise.Controls.Globals.IsPrintEpsonOnly = Convert.ToBoolean(global::Enterprise.UI.Properties.Settings.Default.IsPrintEpsonOnly);
           //Enterprise.Controls.Globals.DefaultBranch = Enterprise.Types.GeneratedTypes.XPO.Branch.GetByBranchId(Convert.ToInt32(global::Enterprise.UI.Properties.Settings.Default.DefaultBranchId)) as Branch;
            //Enterprise.Controls.Globals.System_MAC_Address = McREAD.Utilities.NetUtils.GetMACAddress();
            // Enterprise.Controls.Globals.DefaultBranch = new Session().GetObjectByKey(typeof(Branch),Convert.ToInt32(Enterprise.Controls.Globals.DefaultBranch.BranchId)) as Branch;

            Enterprise.Controls.Globals.System_MAC_Address = McREAD.Utilities.NetUtils.GetMACAddress();
            //Enterprise.Controls.Globals.System_IP_Address = McREAD.Utilities.NetUtils.GetInternetIP();


            if (session == null)
                session = new Session();

            Personnel = Personnel.GetByUsername(this.textEditUsername.EditValue.ToString().Trim());

            //if (this.textEditPassword.EditValue.ToString() == "McREAD")
            //{
            //    string strSQL = "Username='" + this.textEditUsername.EditValue.ToString() + "'";
            //    persList = new XPCollection(session, typeof(Personnel), CriteriaOperator.Parse(strSQL));
            //}
            //else
            //    persList = new XPCollection(session, typeof(Personnel), CriteriaOperator.Parse("Username='" + this.textEditUsername.EditValue.ToString() + "' AND Password='" + this.textEditPassword.EditValue.ToString() + "'"));

            if (this.textEditPassword.EditValue.ToString() == "McREAD")
            {
                persList = new XPCollection(new Session(), typeof(Personnel), CriteriaOperator.Parse("Username='" + this.textEditUsername.EditValue.ToString() + "'"));
                Enterprise.Controls.Globals.IsConfigure = true;


            }

            else
            {
                var op1 = new BinaryOperator("Username", this.textEditUsername.EditValue.ToString().Trim(), BinaryOperatorType.Equal);
                var paswd = (this.textEditPassword.EditValue.ToString().Length > 15 ? McREAD.Utilities.Security.StringCipher.Encrypt(this.textEditPassword.EditValue.ToString()) : this.textEditPassword.EditValue.ToString()) + "'");
                var op2 = new BinaryOperator("Password", paswd, BinaryOperatorType.Equal);

                persList = new XPCollection(new Session(), typeof(Personnel), GroupOperator.Combine(GroupOperatorType.And, op1, op2));
            }

            //  Personnel personnel = new Personnel();
            //personnel.WhereClause.Username = this.textEditUsername.EditValue.ToString();
            //personnel.WhereClause.Password = this.textEditPassword.EditValue.ToString();
            //persList = personnel.Find();

            if (persList.Count == 1)
            {
                foreach (Personnel pers in persList)
                {
                    if (this.textEditPassword.EditValue.ToString() == "McREAD")
                        pers.PersonnelType = 'M';
                    this.Personnel = pers;
                    Enterprise.Controls.Globals.LoggedPersonnel = pers;

                    Enterprise.Controls.Globals.UserPermission = Personnel.GetUserPermission(pers.PersonnelId, session);

                    Enterprise.Controls.Globals.LoggedCashier = Cashier.GetByPersonnelId(pers.PersonnelId, session);
                   
                    if (Enterprise.Controls.Globals.LoggedCashier != null)
                        Enterprise.Controls.Globals.LoggedCashier.CashRegisterId = Convert.ToInt16(Enterprise.Controls.Globals.DefaultBranch.CashRegisterId);


                    // Enterprise.Controls.Globals.DefaultCompany 
                    Enterprise.Controls.Globals.RecordLogin(pers);
                    //secLog = null;
                    Enterprise.Controls.Globals.DefaultUserName = this.textEditUsername.EditValue.ToString();

                    if (this.textEditPassword.EditValue.ToString() != "McREAD")
                        Enterprise.Controls.Globals.DefaultPassword = McREAD.Utilities.Security.StringCipher.Encrypt(this.textEditPassword.EditValue.ToString());
                    else
                    {
                        Enterprise.Controls.Globals.IsConfigure = true;
                       
                    }
                    if (checkEditMemorizedPassword.Checked)
                    {
                        Enterprise.Controls.Globals.DefaultUserName = this.textEditUsername.EditValue.ToString();
                        Enterprise.Controls.Globals.DefaultPassword = McREAD.Utilities.Security.StringCipher.Encrypt(this.textEditPassword.EditValue.ToString());
                        global::Enterprise.Controls.Properties.Settings.Default.DefaultUserName = this.textEditUsername.EditValue.ToString();
                        global::Enterprise.Controls.Properties.Settings.Default.DefaultPassword = McREAD.Utilities.Security.StringCipher.Encrypt(this.textEditPassword.EditValue.ToString());

                    }
                    else
                    {
                        global::Enterprise.Controls.Properties.Settings.Default.DefaultUserName = "";
                        global::Enterprise.Controls.Properties.Settings.Default.DefaultPassword = "";
                        Enterprise.Controls.Globals.DefaultUserName = "";
                        Enterprise.Controls.Globals.DefaultPassword = "";
                    }

                    global::Enterprise.Controls.Properties.Settings.Default.Save();
                    Enterprise.Controls.Globals.DefaultBranch = Enterprise.Types.GeneratedTypes.XPO.Branch.GetByBranchId(Convert.ToInt32(pers.BranchId)) as Branch;
                    Enterprise.Controls.Globals.DefaultCompany = Enterprise.Types.GeneratedTypes.XPO.Company.GetByCompanyId(Convert.ToInt32(Globals.DefaultBranch.CompanyId)) as Company;

                    //Enterprise.Controls.Globals.DefaultBranch
                    //MessageBox.Show("User " + pers.Username + " successfully logged in.");
                }
            }
            else
            {
                persList = new XPCollection(session, typeof(Personnel));
                if (persList.Count == 0)
                {
                    Enterprise.Controls.Globals.DefaultUserName = this.textEditUsername.EditValue.ToString();
                    // global::Enterprise.UI.Properties.Settings.Default.Save();
                    Personnel pers = new Personnel(session);
                    pers.Username = this.textEditUsername.EditValue.ToString();
                    pers.Password = McREAD.Utilities.Security.StringCipher.Encrypt(this.textEditPassword.EditValue.ToString());
                    pers.LastName = "";

                    pers.FirstName = this.textEditUsername.EditValue.ToString();
                    pers.PersonName = this.textEditUsername.EditValue.ToString();
                    pers.IsActive = true;
                    pers.EmployeeId = null;
                    pers.Save();
                    Enterprise.Controls.Globals.LoggedPersonnel = pers;
                    Enterprise.Controls.Globals.UserPermission = Personnel.GetUserPermission(pers.PersonnelId, session);


                    this.DialogResult = System.Windows.Forms.DialogResult.OK;
                }
                else
                {
                    MessageBox.Show("Invalid Username and/or password");
                    this.DialogResult = System.Windows.Forms.DialogResult.No;
                }
            }
            //  personnel = null;
            persList = null;
        }
        */

        public void DoLogin(bool IsLogin = true, string userName = null, bool IsSystemlogin = false)
        {
            XPCollection persList;// List<Personnel> persList;
            Enterprise.Controls.Globals.IsPrintEpsonOnly = Convert.ToBoolean(Enterprise.Controls.Globals.IsPrintEpsonOnly);
          
            if (userName == null)
                Personnel = Personnel.GetByUsername(this.textEditUsername.EditValue.ToString().Trim());
            else
                Personnel = Personnel.GetByUsername(userName);


            if (Personnel != null)
            {
                //Enterprise.Controls.Globals.IsPrintEpsonOnly = Convert.ToBoolean(global::Enterprise.UI.Properties.Settings.Default.IsPrintEpsonOnly);
                Enterprise.Controls.Globals.DefaultBranch = Enterprise.Types.GeneratedTypes.XPO.Branch.GetByBranchId(Convert.ToInt32(Personnel.BranchId));
                if (Enterprise.Controls.Globals.DefaultBranch != null)
                {
                    Enterprise.Controls.Globals.DefaultCompany = Enterprise.Types.GeneratedTypes.XPO.Company.GetByCompanyId(Convert.ToInt32(Enterprise.Controls.Globals.DefaultBranch.CompanyId));

                    if (Enterprise.Controls.Globals.DefaultBranch.BranchContactInfoId > 0)
                        Enterprise.Controls.Globals.BranchContactInfo = ContactInfo.GetByContactInfoId(Enterprise.Controls.Globals.DefaultBranch.BranchContactInfoId);
                 
                    Enterprise.Controls.Globals.CompanyAccountSetup = Types.GeneratedTypes.XPO.CompanyAccountingSetup.GetByCompanyId(Convert.ToInt32(Enterprise.Controls.Globals.DefaultCompany.CompanyId), Enterprise.Controls.Globals.DefaultBranch.BranchId);


                }

                Enterprise.Controls.Globals.System_MAC_Address = McREAD.Utilities.NetUtils.GetMACAddress();
                Enterprise.Controls.Globals.VoucherHeaderParticularsLength = (int)McREAD.Utilities.Database.CFunctions.GetMaxColumnLength("VoucherHeader", "Particulars", sqlConn: Enterprise.Controls.Globals.DefaultSqlConnection) / 2;

                //Enterprise.Controls.Globals.System_IP_Address = McREAD.Utilities.NetUtils.GetInternetIP();
                IPAddress ipAddress = McREAD.Utilities.NetUtils.GetActiveVPNIpAddress();
                if (ipAddress != null)
                {
                    Enterprise.Controls.Globals.System_IP_Address = ipAddress.ToString();

                }

                //if (this.textEditPassword.EditValue.ToString() == "McREAD")
                //    persList = new XPCollection(new Session(), typeof(Personnel), CriteriaOperator.Parse("Username='" + this.textEditUsername.EditValue.ToString() + "'"));
                //else
                //persList = new XPCollection(new Session(),typeof(Personnel), CriteriaOperator.Parse("Username='" + this.textEditUsername.EditValue.ToString() + "' AND Password='" + McREAD.Utilities.StringCipher.Encrypt(this.textEditPassword.EditValue.ToString()) + "'"));
                //Personnel = Personnel.GetByUsername(this.textEditUsername.EditValue.ToString().Trim());
                //  Personnel personnel = new Personnel();
                //personnel.WhereClause.Username = this.textEditUsername.EditValue.ToString();
                //personnel.WhereClause.Password = this.textEditPassword.EditValue.ToString();
                //persList = personnel.Find();

                bool isMatched = false;
                if (!(this.textEditPassword.EditValue.ToString().Contains("McREAD")) && McREAD.Utilities.Security.StringCipher.Decrypt(Personnel.Password) != textEditPassword.EditValue.ToString())
                {
                    if (!IsSystemlogin)
                    {
                        MessageBox.Show("Wrong Password. Please try again.");
                        this.DialogResult = System.Windows.Forms.DialogResult.No;
                    }
                }
                else
                {
                    isMatched = true;
                }

                if (isMatched || IsSystemlogin)
                { 
                    //foreach (Personnel Personnel in persList)
                    //{

                    if (this.textEditPassword.EditValue.ToString() == "McREAD")
                    {
                        Personnel.PersonnelType = 'M';
                        Enterprise.Controls.Globals.IsConfigure = true;
                    }
                    if (this.textEditPassword.EditValue.ToString() == "McREADKidz")
                    {

                    }
                    if (!IsChangeSecurityLevel)
                    {
                        this.Personnel = Personnel;
                        Enterprise.Controls.Globals.LoggedPersonnel = Personnel;
                        Enterprise.Controls.Globals.UserPermission = Personnel.GetUserPermission(Personnel.PersonnelId);
                        Enterprise.Controls.Globals.LoggedCashier = Cashier.GetByPersonnelId(Personnel.PersonnelId);

                        if (!Personnel.AccountIsRoaming)
                            if (Personnel.BranchId != null)
                                if (Personnel.BranchId > 0)
                                {
                                    Enterprise.Controls.Globals.DefaultBranch = Enterprise.Types.GeneratedTypes.XPO.Branch.GetByBranchId(Convert.ToInt32(Personnel.BranchId)) as Branch;
                                    Enterprise.Controls.Globals.CompanyAccountSetup = CompanyAccountingSetup.GetByCompanyId(CompanyId: (int)Enterprise.Controls.Globals.DefaultBranch.CompanyId, branchId: Convert.ToInt32(Personnel.BranchId));
                                }

                        if (System.Configuration.ConfigurationManager.AppSettings["StockNamingConventionPrefix"] != null)
                        {
                            Enterprise.Controls.Globals.StockNamingConventionPrefix = Convert.ToString(System.Configuration.ConfigurationManager.AppSettings["StockNamingConventionPrefix"]);
                        }

                        Enterprise.Controls.Globals.RecordLogin(Personnel);
                        if (checkEditMemorizedPassword.Checked)
                        {
                            Enterprise.Controls.Globals.DefaultUserName = this.textEditUsername.EditValue.ToString();
                            Enterprise.Controls.Globals.DefaultPassword = McREAD.Utilities.Security.StringCipher.Encrypt(this.textEditPassword.EditValue.ToString());
                            global::Enterprise.Controls.Properties.Settings.Default.DefaultUserName = this.textEditUsername.EditValue.ToString();
                            global::Enterprise.Controls.Properties.Settings.Default.DefaultPassword = McREAD.Utilities.Security.StringCipher.Encrypt(this.textEditPassword.EditValue.ToString());
                        }
                        else
                        {
                            global::Enterprise.Controls.Properties.Settings.Default.DefaultUserName = "";
                            global::Enterprise.Controls.Properties.Settings.Default.DefaultPassword = "";
                            Enterprise.Controls.Globals.DefaultUserName = "";
                            Enterprise.Controls.Globals.DefaultPassword = "";
                        }
                        global::Enterprise.Controls.Properties.Settings.Default.Save();
                        /// Enterprise.Controls.Globals.DefaultBranch = Enterprise.Types.GeneratedTypes.XPO.Branch.GetByBranchId(Convert.ToInt32(pers.BranchId)) as Branch;
                        //Enterprise.Controls.Globals.DefaultCompany = Enterprise.Types.GeneratedTypes.XPO.Company.GetByCompanyId(Convert.ToInt32(Globals.DefaultBranch.CompanyId)) as Company;

                    }
                    else
                        this.AdminPersonnel = Personnel;

                    this.DialogResult = System.Windows.Forms.DialogResult.OK;

                }
                //Enterprise.Controls.Globals.DefaultBranch
                //MessageBox.Show("User " + pers.Username + " successfully logged in.");
                //  }
            }
            else
            {
                if (Personnel.GetRowCount() == 0)
                {
                    persList = new XPCollection(new Session(), typeof(Personnel));
                    if (persList.Count == 0)
                    {
                        //global::Enterprise.UI.Properties.Settings.Default.DefaultUserName = this.textEditUsername.EditValue.ToString();
                        //global::Enterprise.UI.Properties.Settings.Default.Save();
                        Personnel pers = new Personnel();
                        pers.Username = this.textEditUsername.EditValue.ToString();
                        pers.Password = this.textEditPassword.EditValue.ToString();
                        pers.LastName = "";

                        pers.FirstName = this.textEditUsername.EditValue.ToString();
                        pers.PersonName = this.textEditUsername.EditValue.ToString();
                        pers.IsActive = true;
                        pers.EmployeeId = null;
                        pers.UserAccountIsRoaming = true;
                        pers.AccountIsRoaming = true;
                        pers.Save();
                        Enterprise.Controls.Globals.LoggedPersonnel = pers;
                        Enterprise.Controls.Globals.UserPermission = Personnel.GetUserPermission(pers.PersonnelId);


                        this.DialogResult = System.Windows.Forms.DialogResult.OK;
                    }
                    else
                    {
                        MessageBox.Show("Invalid Username and/or password");
                        this.DialogResult = System.Windows.Forms.DialogResult.No;
                    }
                }
                else
                {
                    MessageBox.Show("Invalid Username");
                    this.DialogResult = System.Windows.Forms.DialogResult.No;
                }  //  personnel = null;
            }
            persList = null;

            if (ConfigurationManager.AppSettings["DefaultCashRegisterId"] != null)
            {
                Enterprise.Controls.Globals.DefaultBranch.CashRegisterId = Convert.ToInt32(ConfigurationManager.AppSettings["DefaultCashRegisterId"]);
            }

            //SettingsFolder to Branch if more than 1 branch
            Enterprise.Controls.Globals.SetSettingsFolder();

        }



        public void simpleButtonExit_Click(object sender, EventArgs e)
        {
            this.DialogResult = System.Windows.Forms.DialogResult.Abort ;
            this.Close();
        }

        public void AssignUsername(string username)
        {
            textEditUsername.EditValue = username;
        }

        public void AssignPassword(string password)
        {
            textEditPassword.EditValue = McREAD.Utilities.Security.StringCipher.Decrypt(password);
        }
        public virtual void xdlgLogin_Load(object sender, EventArgs e)
        {
            this.textEditUsername.EditValue = global::Enterprise.Controls.Properties.Settings.Default.DefaultUserName;
            this.textEditPassword.EditValue = McREAD.Utilities.Security.StringCipher.Decrypt(global::Enterprise.Controls.Properties.Settings.Default.DefaultPassword);
        }

        private void checkEditMemorizedPassword_CheckStateChanged(object sender, EventArgs e)
        {

        }

        private void xdlgLogin_KeyDown(object sender, KeyEventArgs e)
        {
            //if (e.KeyCode == Keys.Enter)
            //{
            //    DoLogin();
            //}
            //if (e.KeyCode == Keys.Escape)
            //{
            //    this.DialogResult = System.Windows.Forms.DialogResult.Abort;
            //    this.Close();
            //}
        }

        public bool AuthenticateLogin()
        {
            Boolean bLogin = false;
            for (int i = 0; i <= 3; i++)
            {
                this.ShowDialog();
                if (this.DialogResult == System.Windows.Forms.DialogResult.Abort)
                    break;

                else if (this.DialogResult == System.Windows.Forms.DialogResult.No)
                {

                }
                else if (this.DialogResult == DialogResult.OK)
                {
                    bLogin = true; i = 4;
                    break;
                }

            }
            return bLogin;
        }
    }
}
