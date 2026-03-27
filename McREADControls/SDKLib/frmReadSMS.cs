using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Enterprise.Controls.GSMSMS
{
    public partial class frmReadSMS : Form
    {
        public frmReadSMS()
        {
            InitializeComponent();
        }

        private bool mblnTimerEnabled;

        private void frmReadSMS_Load(object sender, EventArgs e)
        {
            mblnTimerEnabled = false;
            chkInboxConcatenate.Checked = frmMain.objSMS.InboxConcatenate;
            cboMsgMemory.Items.Add("SIM Memory");
            cboMsgMemory.Items.Add("Phone Memory");
            cboMsgMemory.SelectedIndex = 0;
        }


        private void btnReadSMS_Click(object sender, EventArgs e)
        {
            this.Enabled = false;
            this.Cursor = Cursors.WaitCursor;

            switch (cboMsgMemory.SelectedIndex)
            {
                case 0:
                    frmMain.objSMS.InboxMemory = "SM";
                    break;

                case 1:
                    frmMain.objSMS.InboxMemory = "ME";
                    break;
            }
            if (frmMain.objSMS.ErrorNo != 0)
            {
                MessageBox.Show(frmMain.objSMS.ErrorDescription,"LC SMS CS DEMO",MessageBoxButtons.OK ,MessageBoxIcon.Information);
                this.Enabled = true;
                this.Cursor = Cursors.Default;
                return;
            }

            frmMain.objSMS.InboxConcatenate = chkInboxConcatenate.Checked;

            //ReadInbox method has ReadType as Optional Parameter
            //If ReadType = 0: then Read all unread messages from Inbox
            //If ReadType = 1: then Read all read messages from Inbox
            //If ReadType = 4: then Read all messages from Inbox
            frmMain.objSMS.ReadInbox(4);
            if (frmMain.objSMS.ErrorNo != 0)
            {
                MessageBox.Show(frmMain.objSMS.ErrorDescription,"LC SMS CS DEMO",MessageBoxButtons.OK ,MessageBoxIcon.Information);
                this.Enabled = true;
                this.Cursor = Cursors.Default;
                return;
            }

            if (frmMain.objSMS.InboxCount > 0)
            {
                DisplayMessages();
            }
            else
            {
                MessageBox.Show("No Messages found.","LC SMS CS DEMO",MessageBoxButtons.OK ,MessageBoxIcon.Information);
            }
            this.Enabled = true;
            this.Cursor = Cursors.Default;
        }

        private void btnDeleteSMS_Click(object sender, EventArgs e)
        {
            int i;

            this.Enabled = false;
            if (mblnTimerEnabled)
            {
                tmrReadInbox.Enabled = false;
            }

            //Delete selected messages
            for (i = lvInbox.Items.Count; i >= 1; i--)
            {
                if (lvInbox.Items[i - 1].Checked)
                {
                    frmMain.objSMS.InboxDelete(i);
                    if (frmMain.objSMS.ErrorNo != 0)
                    {
                        MessageBox.Show("Message " + i + " could not be deleted." + "\r\n" + "Reason: " + frmMain.objSMS.ErrorDescription, "LC SMS CS DEMO", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            MessageBox.Show("Deletion of message(s) from Inbox memory completed.", "LC SMS CS DEMO", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DisplayMessages();
            if (mblnTimerEnabled)
            {
                tmrReadInbox.Enabled = true;
            }
            this.Enabled = true;
           
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            this.Enabled = false;
            if (mblnTimerEnabled)
            {
                tmrReadInbox.Enabled = false;
            }

            frmMain.objSMS.InboxClear();
            if (frmMain.objSMS.ErrorNo == 0)
            {
                MessageBox.Show("Successfully deleted all messages from Inbox memory.","LC SMS CS DEMO",MessageBoxButtons.OK ,MessageBoxIcon.Information);
                lvInbox.Items.Clear();
            }
            else
            {
                MessageBox.Show(frmMain.objSMS.ErrorDescription, "LC SMS CS DEMO", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            this.Enabled = true;
            if (mblnTimerEnabled)
            {
                tmrReadInbox.Enabled = true;
            }
        }

        private void DisplayMessages()
        {
            int i;

            lvInbox.Items.Clear();
            for (i = 1; i <= frmMain.objSMS.InboxCount; i++)
            {
                lvInbox.Items.Add(i.ToString());
                lvInbox.Items[i - 1].SubItems.Add(frmMain.objSMS.get_InboxMessage(i));
                lvInbox.Items[i - 1].SubItems.Add(frmMain.objSMS.get_InboxPhone(i));
                lvInbox.Items[i - 1].SubItems.Add(frmMain.objSMS.get_InboxTime(i));
                lvInbox.Items[i - 1].SubItems.Add(frmMain.objSMS.get_InboxSMSC(i));
                lvInbox.Items[i - 1].SubItems.Add(frmMain.objSMS.get_InboxPart(i));
            }
        }

        private void tmrReadInbox_Tick(object sender, EventArgs e)
        {
            tmrReadInbox.Enabled = false;
            this.Enabled = false;
            this.Cursor = Cursors.WaitCursor;

            frmMain.objSMS.InboxConcatenate = chkInboxConcatenate.Checked;
            frmMain.objSMS.ReadInbox(4);

            if (frmMain.objSMS.ErrorNo == 0)
            {
                if (frmMain.objSMS.InboxCount > 0)
                {
                    DisplayMessages();
                }
                else
                {
                    lvInbox.Items.Clear();
                }
            }
            else
            {
                MessageBox.Show(frmMain.objSMS.ErrorDescription);
            }

            this.Enabled = true;
            tmrReadInbox.Enabled = true;
            this.Cursor = Cursors.Default;
        }

        private void chkInboxTimer_CheckedChanged(object sender, EventArgs e)
        {
            if (chkInboxTimer.Checked == true)
            {
                tmrReadInbox.Interval = System.Convert.ToInt32(txtInterval.Text) * 1000;
                tmrReadInbox.Enabled = true;
            }
            else
            {
                tmrReadInbox.Enabled = false;
            }
        }

 
    }
}