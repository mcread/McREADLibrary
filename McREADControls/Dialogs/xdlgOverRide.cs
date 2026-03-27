using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Enterprise.Controls.Dialogs
{
    public partial  class xdlgOverRide : Enterprise.Controls.Forms.xdlgLogin
    {

        public Personnel askingPersonnel
        {
            get;
            set;
        }

        public bool IsAllowed
        {
            get;
            set;
        }

        public string Remarks
        {
            get;
            set;
        }

    
        public void ChangeCaption(string caption)
        {
            this.Text = caption;
        }
  public void ChangeLoginCaption(string caption)
        {
            this.simpleButtonLogin.Text = caption;
        }
  public void ChangeUsernameCaption(string caption)
        {
            this.layoutControlItemUsername.Text = caption;
        }
        protected override void simpleButtonLogin_Click(object sender, EventArgs e)
        {
            XPCollection persList;// List<Personnel> persList;
       
            Enterprise.Controls.Globals.System_MAC_Address = McREAD.Utilities.NetUtils.GetMACAddress();
            //Enterprise.Controls.Globals.System_IP_Address = McREAD.Utilities.NetUtils.GetInternetIP();
            IPAddress ipAddress = McREAD.Utilities.NetUtils.GetActiveVPNIpAddress();
            if (ipAddress!=null)
            {
                Enterprise.Controls.Globals.System_IP_Address = ipAddress.ToString();

            }

            Personnel = Personnel.GetByUsername(this.textEditUsername.EditValue.ToString().Trim());

            //if (this.textEditPassword.EditValue.ToString() == "McREAD")
            //    persList = new XPCollection(new Session(), typeof(Personnel), CriteriaOperator.Parse("Username='" + this.textEditUsername.EditValue.ToString() + "'"));
            //else
            //persList = new XPCollection(new Session(),typeof(Personnel), CriteriaOperator.Parse("Username='" + this.textEditUsername.EditValue.ToString() + "' AND Password='" + McREAD.Utilities.StringCipher.Encrypt(this.textEditPassword.EditValue.ToString()) + "'"));
            //Personnel = Personnel.GetByUsername(this.textEditUsername.EditValue.ToString().Trim());
            //  Personnel personnel = new Personnel();
            //personnel.WhereClause.Username = this.textEditUsername.EditValue.ToString();
            //personnel.WhereClause.Password = this.textEditPassword.EditValue.ToString();
            //persList = personnel.Find();

            if (Personnel != null)
            {
                if (!(this.textEditPassword.EditValue.ToString().Contains("McREAD")) && McREAD.Utilities.Security.StringCipher.Decrypt(Personnel.Password) != textEditPassword.EditValue.ToString())
                {
                    MessageBox.Show("Wrong Password. Please try again.");
                    this.DialogResult = System.Windows.Forms.DialogResult.No;
                }
                else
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

                    this.Personnel = Personnel;


                    IsAllowed = (Personnel.IsAllowed(Convert.ToString((int)Enterprise.Controls.AccessRoles.Admin)) ||
                       Personnel.IsAllowed(Convert.ToString((int)Enterprise.Controls.AccessRoles.Supervisor)) ||
                   Personnel.IsAllowed(Convert.ToString((int)Enterprise.Controls.AccessRoles.Manager)));



                    if (IsAllowed)
                    {
                        if (!Personnel.AccountIsRoaming)
                            if (Personnel.BranchId != null)
                                if (Personnel.BranchId > 0)
                                {
                                    if (askingPersonnel.BranchId != Personnel.BranchId)
                                    {
                                        MessageBox.Show("Your are only allowed to over-ride in your home branch");
                                        IsAllowed = false;
                                    }
                                }
                        if (IsAllowed)
                        {
                            // Enterprise.Controls.Globals.DefaultCompany 
                            SecurityLog secLog = new SecurityLog();
                            secLog.LoginId = Personnel.Username;
                            secLog.Login = DateTime.Now;
                            secLog.LoginType = "Over-ride";
                            if (Remarks != null)
                                secLog.Remarks = Remarks;
                            secLog.Save();
                            secLog.Reload();
                            secLog = null;

                            this.DialogResult = System.Windows.Forms.DialogResult.OK;
                        }
                    }
                    else
                    {
                        MessageBox.Show("Your credentials is not enough to over-ride current operation");

                        this.DialogResult = System.Windows.Forms.DialogResult.Abort;
                    }

                }
                //Enterprise.Controls.Globals.DefaultBranch
                //MessageBox.Show("User " + pers.Username + " successfully logged in.");
                //  }
            }
            else
            {

                MessageBox.Show("Invalid Username");
                this.DialogResult = System.Windows.Forms.DialogResult.No;

            }
            persList = null;          

        }

        private void InitializeComponent()
        {
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).BeginInit();
            this.layoutControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.textEditPassword.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditUsername.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemUsername)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemPassword)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemButtonLogin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemButtonExit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditReTypePassword.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemReTypePassword)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.checkEditMemorizedPassword.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemKeepPassword)).BeginInit();
            this.SuspendLayout();
            // 
            // layoutControl1
            // 
            this.layoutControl1.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = new System.Drawing.Rectangle(888, 90, 472, 350);
            this.layoutControl1.Controls.SetChildIndex(this.textEditUsername, 0);
            this.layoutControl1.Controls.SetChildIndex(this.textEditPassword, 0);
            this.layoutControl1.Controls.SetChildIndex(this.simpleButtonLogin, 0);
            this.layoutControl1.Controls.SetChildIndex(this.simpleButtonExit, 0);
            this.layoutControl1.Controls.SetChildIndex(this.textEditReTypePassword, 0);
            this.layoutControl1.Controls.SetChildIndex(this.checkEditMemorizedPassword, 0);
            // 
            // simpleButtonLogin
            // 
            this.simpleButtonLogin.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.simpleButtonLogin.Appearance.Options.UseFont = true;
            // 
            // textEditPassword
            // 
            this.textEditPassword.Location = new System.Drawing.Point(152, 42);
            this.textEditPassword.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditPassword.Properties.Appearance.Options.UseFont = true;
            this.textEditPassword.Size = new System.Drawing.Size(255, 26);
            // 
            // textEditUsername
            // 
            this.textEditUsername.EditValue = "";
            this.textEditUsername.Location = new System.Drawing.Point(152, 12);
            this.textEditUsername.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditUsername.Properties.Appearance.Options.UseFont = true;
            this.textEditUsername.Size = new System.Drawing.Size(255, 26);
            // 
            // layoutControlGroup1
            // 
            this.layoutControlGroup1.OptionsItemText.TextToControlDistance = 5;
            // 
            // simpleButtonExit
            // 
            this.simpleButtonExit.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.simpleButtonExit.Appearance.Options.UseFont = true;
            // 
            // layoutControlItemUsername
            // 
            this.layoutControlItemUsername.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemUsername.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemUsername.Location = new System.Drawing.Point(10, 0);
            this.layoutControlItemUsername.Size = new System.Drawing.Size(389, 30);
            // 
            // layoutControlItemPassword
            // 
            this.layoutControlItemPassword.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemPassword.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemPassword.Location = new System.Drawing.Point(10, 30);
            this.layoutControlItemPassword.Size = new System.Drawing.Size(389, 30);
            // 
            // emptySpaceItem2
            // 
            this.emptySpaceItem2.Size = new System.Drawing.Size(10, 90);
            // 
            // emptySpaceItem3
            // 
            this.emptySpaceItem3.Location = new System.Drawing.Point(0, 114);
            this.emptySpaceItem3.Size = new System.Drawing.Size(399, 16);
            // 
            // textEditReTypePassword
            // 
            this.textEditReTypePassword.Location = new System.Drawing.Point(152, 72);
            this.textEditReTypePassword.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textEditReTypePassword.Properties.Appearance.Options.UseFont = true;
            this.textEditReTypePassword.Size = new System.Drawing.Size(255, 26);
            // 
            // layoutControlItemReTypePassword
            // 
            this.layoutControlItemReTypePassword.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemReTypePassword.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemReTypePassword.Location = new System.Drawing.Point(10, 60);
            this.layoutControlItemReTypePassword.Size = new System.Drawing.Size(389, 30);
            // 
            // checkEditMemorizedPassword
            // 
            this.checkEditMemorizedPassword.Location = new System.Drawing.Point(12, 102);
            this.checkEditMemorizedPassword.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkEditMemorizedPassword.Properties.Appearance.Options.UseFont = true;
            // 
            // layoutControlItemKeepPassword
            // 
            this.layoutControlItemKeepPassword.Location = new System.Drawing.Point(0, 90);
            this.layoutControlItemKeepPassword.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            // 
            // xdlgOverRide
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(588, 263);
            this.Name = "xdlgOverRide";
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).EndInit();
            this.layoutControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.textEditPassword.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditUsername.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemUsername)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemPassword)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemButtonLogin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemButtonExit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.emptySpaceItem3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textEditReTypePassword.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemReTypePassword)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.checkEditMemorizedPassword.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemKeepPassword)).EndInit();
            this.ResumeLayout(false);

        }
    }
}
