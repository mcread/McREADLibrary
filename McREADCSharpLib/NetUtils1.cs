using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Net.Mime;
using System.Threading;
using System.ComponentModel;
using System.Net.NetworkInformation;
using System.Windows.Forms;
using DevExpress.XtraPrinting;

using System.Net.NetworkInformation;
using System.Diagnostics;



namespace McREAD.Utilities
{

    public class WebMail
    {
        public class ErrorEncounteredEventArgs : EventArgs
        {
            public string ErrorMessage
            {
                get; set;
            }


        }   // Declare the delegate (if using non-generic pattern).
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
        public delegate void OnErrorEncounteredEventHandler(object sender, ErrorEncounteredEventArgs e);

        // Declare the event.
        public event OnErrorEncounteredEventHandler OnErrorEncounteredEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.

        private ErrorEncounteredEventArgs errorEncounteredArg = null;
        protected virtual void RaiseOnErrorEncounteredEvent()
        {
            // Raise the event by using the () operator.
            if (OnErrorEncounteredEvent != null)
            {
                //  var arg = new EventArgs();

                OnErrorEncounteredEvent(this, errorEncounteredArg);
            }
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
                Console.WriteLine("[{0}] Send cancelled.", token);
                RaiseOnMailCancelledEvent();
            }
            if (e.Error != null)
            {
                errorEncounteredArg = new ErrorEncounteredEventArgs();
                errorEncounteredArg.ErrorMessage = token + ": " + e.Error;
                RaiseOnErrorEncounteredEvent();
                // Console.WriteLine("[{0}] {1}", token, e.Error.ToString());               
            }
            else
            {
                mailSent = true;
                RaiseOnMailSentEvent();
                //  Console.WriteLine("Message sent.");
            }
        }

        public void SendMailFromGMail()
        {
            ThreadPool.QueueUserWorkItem(t =>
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
            mailClient.SendAsync(MailMsg, userToken);
                // MailMsg.Dispose();
            });
        }


        public void SendMailFromOffice365()
        {
            ThreadPool.QueueUserWorkItem(t =>
            {
                // Proper Authentication Details need to be passed when sending email from gmail
                System.Net.NetworkCredential mailAuthentication = new System.Net.NetworkCredential(mailSenderAddress, MailSenderPassword);

                SmtpClient client = new SmtpClient("smtp.office365.com", 587);
                client.EnableSsl = true;
                client.Credentials = mailAuthentication; //new System.Net.NetworkCredential("xxx@yyy.com", "password");
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls;
              
                // Set the method that is called back when the send operation ends.
                client.SendCompleted += new SendCompletedEventHandler(SendCompletedCallback);
                // The userState can be any object that allows your callback 
                // method to identify this send operation.
                // For this example, I am passing the message itself
                string userToken = MailMsg.Subject;
             client.SendAsync(MailMsg, userToken);
           // client.Send(MailMsg, userToken);
               // client.SendAsync(message, message);
            });
        }

        public void SendMailFromYahoo()
        {
            ThreadPool.QueueUserWorkItem(t =>
            {
                // Proper Authentication Details need to be passed when sending email from gmail
                System.Net.NetworkCredential mailAuthentication = new System.Net.NetworkCredential(mailSenderAddress, MailSenderPassword);

                SmtpClient client = new SmtpClient("smtp.mail.yahoo.com", 587);
                client.EnableSsl = true;
                client.UseDefaultCredentials = false;
                mailMsg.IsBodyHtml = true;
                client.Credentials = mailAuthentication; 

                // Set the method that is called back when the send operation ends.
                client.SendCompleted += new SendCompletedEventHandler(SendCompletedCallback);
                // method to identify this send operation.
                // For this example, I am passing the message itself
                // The userState can be any object that allows your callback 
                string userToken = MailMsg.Subject;

                client.SendAsync(MailMsg, userToken);
              
            });
        }

        public void SendMailFromMailCom()
        {
            ThreadPool.QueueUserWorkItem(t =>
            {
                // Proper Authentication Details need to be passed when sending email from gmail
                System.Net.NetworkCredential mailAuthentication = new System.Net.NetworkCredential(mailSenderAddress, MailSenderPassword);

                SmtpClient client = new SmtpClient("smtp.mail.com", 465);
                client.EnableSsl = true;
                client.UseDefaultCredentials = false;
                mailMsg.IsBodyHtml = true;
                client.DeliveryMethod = SmtpDeliveryMethod.Network;
                client.Credentials = mailAuthentication;

                // Set the method that is called back when the send operation ends.
                client.SendCompleted += new SendCompletedEventHandler(SendCompletedCallback);
                // method to identify this send operation.
                // For this example, I am passing the message itself
                // The userState can be any object that allows your callback 
                string userToken = MailMsg.Subject;

                client.SendAsync(MailMsg, userToken);

            });
        }

        public void SendMailFromLocalSMTP()
        {
            ThreadPool.QueueUserWorkItem(t =>
            {
                // Proper Authentication Details need to be passed when sending email from gmail
                System.Net.NetworkCredential mailAuthentication = new System.Net.NetworkCredential(mailSenderAddress, MailSenderPassword);

                SmtpClient client = new SmtpClient("26.18.73.4", 25);
                client.EnableSsl = true;
                client.Credentials = mailAuthentication; //new System.Net.NetworkCredential("xxx@yyy.com", "password");
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls;

                // Set the method that is called back when the send operation ends.
                client.SendCompleted += new SendCompletedEventHandler(SendCompletedCallback);
                // The userState can be any object that allows your callback 
                // method to identify this send operation.
                // For this example, I am passing the message itself
                string userToken = MailMsg.Subject;
                client.SendAsync(MailMsg, userToken);
                // client.Send(MailMsg, userToken);
                // client.SendAsync(message, message);
            });
        }


        public void AddPDFAttachment(string filenameURL)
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
        public void AddPDFAttachment(MemoryStream attachObject, string filenameURL)
        {
            // Create  the file attachment for this e-mail message.
            Attachment data = new Attachment(attachObject, MediaTypeNames.Application.Pdf);
            // Add time stamp information for the file.
            //ContentDisposition disposition = data.ContentDisposition;
            //disposition.CreationDate = System.IO.File.GetCreationTime(filenameURL);
            //disposition.ModificationDate = System.IO.File.GetLastWriteTime(filenameURL);
            //disposition.ReadDate = System.IO.File.GetLastAccessTime(filenameURL);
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

        public void AddAttachment(Attachment attachment)
        {
            this.MailMsg.Attachments.Add(attachment);
        }

        public void SetSender()
        {
            var fromAddress = new MailAddress(this.MailSenderAddress);
            if (this.MailMsg != null)
                this.MailMsg.From = fromAddress;
        }

        public void SetReceiver(string email)
        {
            // var toAddress = new MailAddress(email);
            this.MailMsg = new MailMessage();
            this.MailMsg.From = (new MailAddress(this.MailSenderAddress));          
        
            foreach (var address in email.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries))
            {
                this.MailMsg.To.Add(address);
            }
        }

        public void SetCarbonCopy(string email)
        {
           // var toAddress = new MailAddress(email);
          //  this.MailMsg = new MailMessage();
            foreach (var address in email.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries))
            {
                this.MailMsg.CC.Add(address);
            }
        }
    }

    public static partial class NetUtils
    {

        public static IPAddress GetActiveVPNIpAddress()
        {
            NetworkInterface[] networkInterfaces = NetworkInterface.GetAllNetworkInterfaces();

            foreach (NetworkInterface networkInterface in networkInterfaces)
            {
                if (networkInterface.OperationalStatus == OperationalStatus.Up &&
                    networkInterface.NetworkInterfaceType == NetworkInterfaceType.Ethernet)
                {
                    IPInterfaceProperties properties = networkInterface.GetIPProperties();

                    foreach (UnicastIPAddressInformation ip in properties.UnicastAddresses)
                    {
                        if (ip.Address.ToString().Contains("26")) //AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                        {
                            //Console.WriteLine($"VPN IP Address: {ip.Address}");
                            return ip.Address;
                        }
                    }
                }
            }

            return null;
        }

        public static string GetInternetIP()
        {
            try
            {
                // check IP using DynDNS's service
                WebRequest request = WebRequest.Create("http://checkip.dyndns.org");
                WebResponse response = request.GetResponse();
                StreamReader stream = new StreamReader(response.GetResponseStream());

                // IMPORTANT: set Proxy to null, to drastically INCREASE the speed of request
                request.Proxy = null;

                // read complete response
                string ipAddress = stream.ReadToEnd();

                // replace everything and keep only IP
                return ipAddress.
                    Replace("<html><head><title>Current IP Check</title></head><body>Current IP Address: ", string.Empty).
                    Replace("</body></html>", string.Empty);
            }
            catch (WebException we)
            {
                // do something with exception
                Console.Write(we.ToString());
            }
            return "";
        }

        public static double CheckInternetSpeed()
        {
            // Create Object Of WebClient
            System.Net.WebClient wc = new System.Net.WebClient();

            //DateTime Variable To Store Download Start Time.
            DateTime dt1 = DateTime.Now;

            //Number Of Bytes Downloaded Are Stored In ‘data’
            byte[] data = wc.DownloadData("http://google.com");

            //DateTime Variable To Store Download End Time.
            DateTime dt2 = DateTime.Now;

            //To Calculate Speed in Kb Divide Value Of data by 1024 And Then by End Time Subtract Start Time To Know Download Per Second.
            return Math.Round((data.Length / 1024) / (dt2 - dt1).TotalSeconds, 2);
        }

        public static string GetMACAddress()
        {
            NetworkInterface[] nics = NetworkInterface.GetAllNetworkInterfaces();
            String sMacAddress = string.Empty;
            foreach (NetworkInterface adapter in nics)
            {
                if (sMacAddress == String.Empty)// only return MAC Address from first card  
                {
                    //IPInterfaceProperties properties = adapter.GetIPProperties(); Line is not required
                    sMacAddress = adapter.GetPhysicalAddress().ToString();
                }
            }
            return sMacAddress;
        }

        public static void SendToGMail(string inboxEmail, string inboxPassword, string receiverEmail, string subject, string bodyText, string fileURL = null)
        {
            McREAD.Utilities.WebMail eMail = new Utilities.WebMail();
            eMail.MailSenderAddress = inboxEmail;
            eMail.MailSenderPassword = inboxPassword;

            eMail.SetReceiver(receiverEmail);

            eMail.MailMsg.Subject = subject;

            eMail.MailMsg.Body = bodyText;
            eMail.AddPDFAttachment(filenameURL: fileURL);

            eMail.SendMailFromGMail();

        }
        public static void SendMail(string inboxEmail, string inboxPassword, string receiverEmail, string subject, string bodyText, Attachment attachment = null, object carbonCopy =null)
        {
            try
            {


                McREAD.Utilities.WebMail eMail = new Utilities.WebMail();
                eMail.MailSenderAddress = inboxEmail;
                eMail.MailSenderPassword = inboxPassword;

                eMail.SetReceiver(receiverEmail);
                if (carbonCopy != null)
                    eMail.SetCarbonCopy(Convert.ToString(carbonCopy));
                eMail.MailMsg.Subject = subject;

                eMail.MailMsg.Body = bodyText;
                if (attachment != null)
                    eMail.AddAttachment(attachment);
                eMail.OnMailSentEvent += new WebMail.OnMailSentEventHandler(MailSent);
                eMail.OnErrorEncounteredEvent += new WebMail.OnErrorEncounteredEventHandler(ErrorEncountered);
                if (inboxEmail.Contains("gmail.com"))
                    eMail.SendMailFromGMail();
                else if (inboxEmail.Contains("yahoo.com"))
                    eMail.SendMailFromYahoo();
                else if (inboxEmail.Contains("techie.com") || inboxEmail.Contains("programmer.net"))
                    eMail.SendMailFromMailCom();
                else if (inboxEmail.Contains("hotmail.com"))
                    eMail.SendMailFromOffice365();
                else
                    eMail.SendMailFromLocalSMTP();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

     
        private static void ErrorEncountered(object sender, WebMail.ErrorEncounteredEventArgs e)
        {
            // MailMsg.Dispose();
            MessageBox.Show("Error Encountered during mail delivery. ErrorMsg: "+ e.ErrorMessage,"Mail Delivery Failure");
        }

        private static void MailSent(object sender, EventArgs e)
        {
            //  MailMsg.Dispose();
            MessageBox.Show("eMail Successfully Sent");
        }
   
  
    
    }

}
    