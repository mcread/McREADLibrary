using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Enterprise.Controls.GSMSMS
{
    public partial class frmReadPhoneBook : Form
    {

        public frmReadPhoneBook()
        {
            InitializeComponent();
        }

        private void frmReadPhoneBook_Load(object sender, EventArgs e)
        {
            cboPBMemory.Items.Add("SIM Contacts");
            cboPBMemory.Items.Add("Phone Memory Contacts");
            cboPBMemory.Items.Add("Dialled Calls");
            cboPBMemory.Items.Add("Received Calls");
            cboPBMemory.Items.Add("Missed Calls");
            cboPBMemory.SelectedIndex = 0;
       
        }

        private void btnReadPhonebook_Click(object sender, EventArgs e)
        {
            this.Enabled = false;
            this.Cursor = Cursors.WaitCursor;

            switch (cboPBMemory.SelectedIndex)
            {
                case 0:
                    frmMain.objSMS.PhoneBookMemory = "SM"; //SIM Contacts
                    break;

                case 1:
                    frmMain.objSMS.PhoneBookMemory = "ME"; //GSM modem/phone memory contacts
                    break;

                case 2:
                    frmMain.objSMS.PhoneBookMemory = "DC"; //Dialled Calls
                    break;

                case 3:
                    frmMain.objSMS.PhoneBookMemory = "RC"; //Received Calls
                    break;
                
                case 4:
                    frmMain.objSMS.PhoneBookMemory = "MC"; //Missed Calls
                    break;
            }
            if (frmMain.objSMS.ErrorNo != 0)
            {
                MessageBox.Show(frmMain.objSMS.ErrorDescription, "LC SMS CS DEMO", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Enabled = true;
                this.Cursor = Cursors.Default;
                return;
            }

            frmMain.objSMS.ReadPhoneBook();
            if (frmMain.objSMS.ErrorNo != 0)
            {
                MessageBox.Show(frmMain.objSMS.ErrorDescription, "LC SMS CS DEMO", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Enabled = true;
                this.Cursor = Cursors.Default;
                return;
            }

            if (frmMain.objSMS.PhoneBookCount > 0)
            {
                DisplayPhoneBook();
            }
            else
            {
                MessageBox.Show("No Messages found.", "LC SMS CS DEMO", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            this.Enabled = true;
            this.Cursor = Cursors.Default;

        }

        private void tmrReadPB_Tick(object sender, EventArgs e)
        {
            tmrReadPB.Enabled = false;
            this.Enabled = false;
            this.Cursor = Cursors.WaitCursor;

            switch (cboPBMemory.SelectedIndex)
            {
                case 0:
                    frmMain.objSMS.PhoneBookMemory = "SM"; //SIM Contacts
                    break;

                case 1:
                    frmMain.objSMS.PhoneBookMemory = "ME"; //GSM modem/phone memory contacts
                    break;

                case 2:
                    frmMain.objSMS.PhoneBookMemory = "DC"; //Dialled Calls
                    break;

                case 3:
                    frmMain.objSMS.PhoneBookMemory = "RC"; //Received Calls
                    break;

                case 4:
                    frmMain.objSMS.PhoneBookMemory = "MC"; //Missed Calls
                    break;
            }
            if (frmMain.objSMS.ErrorNo != 0)
            {
                MessageBox.Show(frmMain.objSMS.ErrorDescription, "LC SMS CS DEMO", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Enabled = true;
                this.Cursor = Cursors.Default;
                return;
            }

            frmMain.objSMS.ReadPhoneBook();
            if (frmMain.objSMS.ErrorNo == 0)
            {
                if (frmMain.objSMS.InboxCount > 0)
                {
                    DisplayPhoneBook();
                }
                else
                {
                    lvPhonebook.Items.Clear();
                }
            }
            else
            {
                MessageBox.Show(frmMain.objSMS.ErrorDescription);
            }

            this.Enabled = true;
            tmrReadPB.Enabled = true;
            this.Cursor = Cursors.Default;
        }

        private void DisplayPhoneBook()
        {
            int i;

            lvPhonebook.Items.Clear();
            for (i = 1; i <= frmMain.objSMS.PhoneBookCount; i++)
            {
                lvPhonebook.Items.Add(i.ToString());
                lvPhonebook.Items[i - 1].SubItems.Add(frmMain.objSMS.get_PhoneBookName(i));
                lvPhonebook.Items[i - 1].SubItems.Add(frmMain.objSMS.get_PhoneBookPhone(i));
            }
        }

        private void chkPBTimer_CheckedChanged(object sender, EventArgs e)
        {
            if (chkPBTimer.Checked == true)
            {
                tmrReadPB.Interval = System.Convert.ToInt32(txtInterval.Text) * 1000;
                tmrReadPB.Enabled = true;
            }
            else
            {
                tmrReadPB.Enabled = false;
            }
        }
    }
}