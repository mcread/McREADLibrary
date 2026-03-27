using DevExpress.XtraPrinting;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.GeneratedTypes.XPO;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace Enterprise.Controls.Reports
{
    public class MyCommandHandler : ICommandHandler
    {
         public DocumentInfoView DocLog
        {
            get;set;
        }

       public string contactName
        {
            get;
            set;
        }
        public Branch sourceBranch
        {
            get;
            set;
        }

        public string FileName
        {
            get;
            set;
        }

        public string DocumentTitle
        {
            get;
            set;
        }

        public virtual void HandleCommand(PrintingSystemCommand command, object[] args, IPrintControl control, ref bool handled)
        {
            const string Username = "";   //your username here
            const string Password = ""; //your password here

            if (CanHandleCommand(command, control) == false)
                return;

            // string DocumentTitle = "";
            if (DocLog != null)
                DocumentTitle = DocLog.DocumentTitle.Trim();

            if (sourceBranch == null)
                sourceBranch = Enterprise.Controls.Globals.DefaultBranch;

            MemoryStream mem = new MemoryStream();
            control.PrintingSystem.ExportToPdf(mem);

            if (DocLog != null)
            {
                FileName = DocLog.DocNo;
            }

            // Create a new attachment and put the PDF report into it.
            mem.Seek(0, System.IO.SeekOrigin.Begin);

            Attachment att = new Attachment(mem, FileName + ".pdf", "application/pdf");

            ContactInfo contactInfo = null;
            string mailFrom = string.Empty;

            Enterprise.Controls.Dialogs.xfrmMailDialog xfrm = new Controls.Dialogs.xfrmMailDialog();

            if (Enterprise.Controls.Globals.LoggedPersonnel.ContactInfoId != null)
                if (Enterprise.Controls.Globals.LoggedPersonnel.ContactInfoId > 0)
                    contactInfo = ContactInfo.GetByContactInfoId(Convert.ToInt32(Enterprise.Controls.Globals.LoggedPersonnel.ContactInfoId));

            if (contactInfo != null)
            {
                if (contactInfo.Email != null)
                    mailFrom = contactInfo.Email;
            }
            else
            {
                if (sourceBranch.BranchContactInfoId > 0)
                {
                    ContactInfo branchContactInfo = ContactInfo.GetByContactInfoId(Convert.ToInt32(sourceBranch.BranchContactInfoId));
                    if (branchContactInfo != null)
                        if (branchContactInfo.Email != null)
                        {
                            mailFrom = branchContactInfo.Email;
                            // xfrm.LoadEmailValues(MailFrom: branchContactInfo.Email.Trim(), MailPassword: McREAD.Utilities.StringCipher.Decrypt(branchContactInfo.EmailPassword), MailTo: string.Empty, Subject: Enterprise.Controls.Globals.DefaultCompany.CompanyCode.Trim() + " - " + DocLog.BranchDocNo.ToString().Trim(), (contactName != null ? contactName : string.Empty) + " Please download attached " + docTitle + " in PDF format", attach: att);
                        }
                }
            }

            xfrm.LoadEmailValues(MailFrom: mailFrom, MailPassword: string.Empty, MailTo: string.Empty, Subject: Enterprise.Controls.Globals.DefaultCompany.CompanyCode.Trim() + " - " + FileName.ToString().Trim(), (contactName != null ? contactName : string.Empty) + " Please download attached  " + DocumentTitle + " in PDF format", attach: att);

            //xfrm.LoadEmailValues("edmcread@gmail.com", "CyberGene123##", "edmcread@hotmail.com", Enterprise.Controls.Globals.DefaultCompany.CompanyCode.Trim() + poDoc.BranchDocNo.Trim(),( contactName!=null? contactName.Text:string.Empty) + " Please download attached Purchase Order in PDF format", att);

            xfrm.Show();

            //using (MailMessage mailMessage = new MailMessage())
            //{
            //    //Set to/from
            //    mailMessage.From = new MailAddress("brendon.muck@gmail.com");
            //    mailMessage.To.Add(new MailAddress("brendonmuck@hotmail.com"));
            //    mailMessage.Subject = "Test message";
            //    mailMessage.Body = "This is my test email!";

            //    //Create an attachment
            //    using (MemoryStream ms = new MemoryStream())
            //    {
            //        control.PrintingSystem.ExportToPdf(ms);
            //        ms.Position = 0;
            //        mailMessage.Attachments.Add(new Attachment(ms, "MyFile.pdf", "application/pdf"));

            //        using (SmtpClient client = new SmtpClient())
            //        {
            //            client.Host = "smtp.gmail.com";
            //            client.Port = 587;
            //            client.EnableSsl = true;
            //            client.DeliveryMethod = SmtpDeliveryMethod.Network;
            //            client.UseDefaultCredentials = false;
            //            client.Credentials = new NetworkCredential(Username, Password);

            //            client.Send(mailMessage);
            //        }
            //    }
            //}

            //Ensure the default action isn't fired by setting Handled to True
            handled = true;
        }



        public virtual bool CanHandleCommand(PrintingSystemCommand command, IPrintControl control)
        {
            //This handler overrides the Send Pdf command.
            return command == PrintingSystemCommand.SendPdf;
        }

    }
}
    