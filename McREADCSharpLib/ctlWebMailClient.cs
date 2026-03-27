using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Net;
using System.Net.Mail;
using System.Net.Mime;
using System.IO;


namespace McREAD.Utilities
{
    public partial class ctlWebMailClient : Component
    {
        public System.Diagnostics.EventLog EventLog1;
        // Declare the delegate (if using non-generic pattern).
        public delegate void OnMailSentEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnMailSentEventHandler OnMailSentEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnMailSentEvent()
        {
            // Raise the event by using the () operator.
            if (OnMailSentEvent != null)
                OnMailSentEvent(this, new EventArgs());
        }

        // Declare the delegate (if using non-generic pattern).
        public delegate void OnMailCancelledEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnMailCancelledEventHandler OnMailCancelledEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnMailCancelledEvent()
        {
            // Raise the event by using the () operator.
            if (OnMailCancelledEvent != null)
                OnMailCancelledEvent(this, new EventArgs());
        }

        private System.Net.Mail.MailMessage mailMsg = null;// = new System.Net.Mail.MailMessage();
        private String mailSenderAddress;

        private String mailSenderPassword;


        /// <value></value>
        public System.Net.Mail.MailMessage MailMsg
        {
            get
            {
                return mailMsg;
            }
            set
            {
                mailMsg = value;
            }
        }

        /// <value>mailSenderAddress</value>
        public String MailSenderAddress
        {
            get
            {
                return mailSenderAddress;
            }
            set
            {
                mailSenderAddress = value;
            }
        }

        /// <value></value>
        public String MailSenderPassword
        {
            get
            {
                return mailSenderPassword;
            }
            set
            {
                mailSenderPassword = value;
            }
        }


        static bool mailSent = false;
        private void SendCompletedCallback(object sender, AsyncCompletedEventArgs e)
        {
            // Get the unique identifier for this asynchronous operation.
            String token = (string)e.UserState;

            if (e.Cancelled)
            {
                if (EventLog1 != null)
                {
                    EventLog1.WriteEntry("Mail Sent Cancelled.");
                }
                RaiseOnMailCancelledEvent();
                // Console.WriteLine("[{0}] Send canceled.", token);
            }
            if (e.Error != null)
            {
                if (EventLog1 != null)
                {
                    EventLog1.WriteEntry(e.Error.ToString());
                }
                // Console.WriteLine("[{0}] {1}", token, e.Error.ToString());
            }
            else
            {
                if (EventLog1 != null)
                {
                    EventLog1.WriteEntry("Mail Sent");
                }
                RaiseOnMailSentEvent();

                // Console.WriteLine("Message sent.");
            }
            mailSent = true;
        }

        public void SendMailToGMail()
        {
            try
            {
                MailMsg.IsBodyHtml = false;

                // Proper Authentication Details need to be passed when sending email from gmail
                System.Net.NetworkCredential mailAuthentication = new System.Net.NetworkCredential(mailSenderAddress, MailSenderPassword);

                // Smtp Mail server of Gmail is "smpt.gmail.com" and it uses port no. 587
                // For different server like yahoo this details changes and you can
                // Get it from respective server.
                System.Net.Mail.SmtpClient mailClient = new System.Net.Mail.SmtpClient("smtp.gmail.com", 587);

                // Enable SSL
                mailClient.EnableSsl = true;

                //timeout
                //mailClient.Timeout = 100000;

                mailClient.UseDefaultCredentials = false;
                mailClient.DeliveryMethod = SmtpDeliveryMethod.Network;

                mailClient.Credentials = mailAuthentication;
                // Set the method that is called back when the send operation ends.
                mailClient.SendCompleted += new
                SendCompletedEventHandler(SendCompletedCallback);
                // The userState can be any object that allows your callback  
                // method to identify this send operation. 
                // For this example, the userToken is a string constant. 
                string userToken = MailMsg.Subject;
                if (EventLog1 != null)
                {
                    EventLog1.WriteEntry(MailMsg.To.ToString());
                    // EventLog1.WriteEntry(Err.StackTrace);
                }
                try
                {
                    mailClient.SendAsync(MailMsg, userToken);
                    // mailClient.Send(MailMsg);
                }
                catch (SmtpException err)
                {
                    if (EventLog1 != null)
                    {
                        EventLog1.WriteEntry(err.Message);
                        if (err.InnerException != null)
                            EventLog1.WriteEntry(err.InnerException.Message);
                    }
                }
            }
            catch (Exception Err)
            {
                if (EventLog1 != null)
                {
                    EventLog1.WriteEntry(Err.Message);
                    EventLog1.WriteEntry(Err.StackTrace);
                }
            }


        }





        public void AddPDFAttachment(string filenameURL)
        {
            EventLog1.WriteEntry(filenameURL);
            if (System.IO.File.Exists(filenameURL))
            {
                // Create  the file attachment for this e-mail message.
                Attachment data = new Attachment(filenameURL, MediaTypeNames.Application.Pdf);
                // Add time stamp information for the file.
                ContentDisposition disposition = data.ContentDisposition;
                disposition.CreationDate = System.IO.File.GetCreationTime(filenameURL);
                disposition.ModificationDate = System.IO.File.GetLastWriteTime(filenameURL);
                disposition.ReadDate = System.IO.File.GetLastAccessTime(filenameURL);
                // Add the file attachment to this e-mail message.
                this.MailMsg.Attachments.Add(data);
            }
        }


        public void AddPDFAttachment(FileStream attachObject, string filenameURL)
        {
            // Create  the file attachment for this e-mail message.
            Attachment data = new Attachment(attachObject, MediaTypeNames.Application.Pdf);
            // Add time stamp information for the file.
            ContentDisposition disposition = data.ContentDisposition;
            disposition.CreationDate = System.IO.File.GetCreationTime(filenameURL);
            disposition.ModificationDate = System.IO.File.GetLastWriteTime(filenameURL);
            disposition.ReadDate = System.IO.File.GetLastAccessTime(filenameURL);
            // Add the file attachment to this e-mail message.
            this.MailMsg.Attachments.Add(data);
        }


        public void AddZipAttachment(string filenameURL)
        {
            // Create  the file attachment for this e-mail message.
            Attachment data = new Attachment(filenameURL, MediaTypeNames.Application.Zip);
            // Add time stamp information for the file.
            ContentDisposition disposition = data.ContentDisposition;
            disposition.CreationDate = System.IO.File.GetCreationTime(filenameURL);
            disposition.ModificationDate = System.IO.File.GetLastWriteTime(filenameURL);
            disposition.ReadDate = System.IO.File.GetLastAccessTime(filenameURL);
            // Add the file attachment to this e-mail message.
            this.MailMsg.Attachments.Add(data);
        }

        public void AddJpgAttachment(string filenameURL)
        {
            // Create  the file attachment for this e-mail message.
            Attachment data = new Attachment(filenameURL, MediaTypeNames.Image.Jpeg);
            // Add time stamp information for the file.
            ContentDisposition disposition = data.ContentDisposition;
            disposition.CreationDate = System.IO.File.GetCreationTime(filenameURL);
            disposition.ModificationDate = System.IO.File.GetLastWriteTime(filenameURL);
            disposition.ReadDate = System.IO.File.GetLastAccessTime(filenameURL);
            // Add the file attachment to this e-mail message.
            this.MailMsg.Attachments.Add(data);
        }

        public void SetSender()
        {
            var fromAddress = new MailAddress(this.MailSenderAddress);
            if (this.MailMsg != null)
                this.MailMsg.From = fromAddress;
        }

        public void SetReceiver(string email)
        {
            var toAddress = new MailAddress(email);
            this.MailMsg = new MailMessage(new MailAddress(this.MailSenderAddress), toAddress);
        }
        public ctlWebMailClient()
        {
            InitializeComponent();
        }
    }





}
