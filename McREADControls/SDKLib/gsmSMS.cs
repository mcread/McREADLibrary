using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Enterprise.Controls.GSMSMS
{
    public partial class gsmSMS : Component
    {
        public gsmSMS()
        {
            InitializeComponent();
            ApplyLicense();
        }

        private void ApplyLicense()
        {
            string strLicName;
            string strLicKey;
            string strLicType;

            strLicName = "mcread";
            strLicKey = "4723364344464";
            strLicType = "ADVANCED-DISTRIBUTION";

            objSMS.License(strLicName, strLicKey, strLicType);
        }

        public gsmSMS(IContainer container)
        {
            container.Add(this);

            InitializeComponent();
        }

        public static lcgsmSMSLib.GSMSMS objSMS;

        public void SendSMS(string txtMessage,string txtPhoneNo)
        {
            string strMsgRef = "";

            bool blnDel;
            bool blnAlert;
            blnDel = false;
            blnAlert = false;
            strMsgRef = objSMS.SendMessage(txtMessage, txtPhoneNo, blnDel, blnAlert);
        }

        public void GetSettings()
        {
            ////------------------------------------------------------------------
            ////Retrieve SMSInterval, SMSRetry and Timeout deafult property Values
            ////PIN is not retrieved as it is a write only property
            //txtSMSDelay.Text = objSMS.SMSInterval.ToString();
            //txtSMSRetry.Text = objSMS.SMSRetry.ToString();
            //txtTimeout.Text = objSMS.Timeout.ToString();
            //txtSMSC.Text = objSMS.SMSC;
            //if (objSMS.ErrorNo != 0)
            //{
            //    MessageBox.Show(objSMS.ErrorDescription, "LC SMS CS DEMO");
            //}
        }

        public void ApplySettings()
        {
            //objSMS.PIN = txtPin.Text;
            ////Use the below code to get last Error No
            ////if (objSMS.ErrorNo != 0 )
            ////   MessageBox.Show(objSMS.ErrorDescription,"LC SMS CS DEMO");

            //objSMS.SMSC = txtSMSC.Text;
            //objSMS.SMSInterval = Convert.ToInt16(txtSMSDelay.Text);
            //objSMS.SMSRetry = Convert.ToInt16(txtSMSRetry.Text);
            //objSMS.Timeout = Convert.ToInt16(txtTimeout.Text);
        }

        public void DetectModem()
        {
            //string strDetectedModem = "";
            //int i = 0;
            //int Count = 1;
            //bool blnfound = false;

            //string[] strPorts = objSMS.GetAvailableCOMPorts();

            //btnAutoDetectModem.Text = "Scanned " + Count + " out of " + (strPorts.GetUpperBound(0)) + " ports";

            //for (i = 1; i <= strPorts.GetUpperBound(0); i++)
            //{
            //    this.Text = "Detecting modem on  " + strPorts[i];
            //    Application.DoEvents();

            //    strDetectedModem = objSMS.DetectModem(strPorts[i], 500);
            //    if (!string.IsNullOrEmpty(strDetectedModem))
            //    {
            //        blnfound = true;
            //        if (MessageBox.Show("Modem found at " + strDetectedModem + ". " + "Is this the modem you intend to use?" + "  " + "Click No to continue searching for another modem.", "LC SMS CS DEMO", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == System.Windows.Forms.DialogResult.Yes)
            //        {
            //            cboPort.SelectedItem = strPorts[i];
            //            break;
            //        }

            //    }
            //    Count = Count + 1;
            //    btnAutoDetectModem.Text = "Scanned " + Count + " out of " + (strPorts.GetUpperBound(0)) + " ports";
            //}

            //if (!blnfound)
            //{
            //    MessageBox.Show("No Modem found. Try setting the port manually.", "LC SMS CS DEMO", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //}
            //this.Text = "LC SMS C# 2005 Demo - Library Version " + objSMS.Version;
            //btnAutoDetectModem.Text = "Auto Detect Modem";

        }
  
    }
}
