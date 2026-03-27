using DevExpress.XtraEditors;
using McREAD.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Enterprise.Controls.Dialogs
{
    public partial class xfrmMailDialog : Enterprise.Controls.Forms.xfrmBaseForm
    {
        public xfrmMailDialog()
        {
            InitializeComponent();
            this.iOK.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
            this.iOK.Caption = "Send";
        }

        private void xfrmMailDialog_OnAcceptActivatedEvent(object sender, EventArgs e)
        {
                   NetUtils.SendMail(inboxEmail: this.textEditSender.EditValue.ToString().Trim(),
                    inboxPassword: InboxPassword, receiverEmail: this.textEditReceiver.EditValue.ToString().Trim(),
                    subject: this.textEditSubject.EditValue.ToString().Trim(), this.memoEditBody.EditValue.ToString().Trim(), attachment: MailAttachment, carbonCopy: textEditCarbonCopy.EditValue);
        }

       public Attachment MailAttachment
        {
            get;
            set;
        }

        public string InboxPassword
        {
            get;
            set;
        }

        public void LoadEmailValues(string MailFrom, string MailPassword, string MailTo, string Subject, string MailBody, Attachment attach)
        {
            this.textEditSender.EditValue = MailFrom;
            this.textEditReceiver.EditValue = MailTo;
            this.textEditSubject.EditValue = Subject;
            this.memoEditBody.EditValue = MailBody;
            MailAttachment = attach;
            InboxPassword = MailPassword;
            this.textEditInboxPassword.EditValue = MailPassword;
            this.imageListBoxControl1.Items[0].Description = this.textEditSubject.EditValue.ToString();
        }

        private void textEditInboxPassword_EditValueChanged(object sender, EventArgs e)
        {
            TextEdit txt = sender as TextEdit;

            InboxPassword = txt.EditValue != null ? txt.EditValue.ToString() : string.Empty;
        }
    }
}
