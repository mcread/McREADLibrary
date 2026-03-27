using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace Enterprise.Controls.GSMSMS
{
    public partial class frmMain : Form
    {
        //*******************************************************************************
        //
        // Logiccode GSM SMS .Net Library Demo for CS 2005,2008,2010,2012
        // Copyright (c) 2002-2015 Logiccode Software, All rights reserved.
        //
        // This sample highlights usage of all properties & methods of Logiccode SMS.
        //
        // Note: To compile and run this project, you must add reference to
        // Logiccode GSM SMS 3.3 .Net Library Library. this can be done by clicking "Project > Add Reference"
        // menu and in the .Net Tab selecting  "Logiccode GSM SMS 3.3 .Net Library" from the list and
        // then clicking "OK" button.
        //
        // Disclaimer - The source code in this file is provided "as is", without warranty
        //              of any kind, either expressed or implied.
        //********************************************************************************

        //-----------------------------------------------------------------


        public frmMain()
        {
            InitializeComponent();
        }

        //Declare the GSMSMS object
        public static lcgsmSMSLib.GSMSMS objSMS;

        private void frmMain_Load(object sender, EventArgs e)
        {
            int i;
            objSMS = new lcgsmSMSLib.GSMSMS();

            //------------------------------------------------------------------------
            //If you have purchased LC SMS license, then pass the license information
            //to the below license method

            string strLicName;
            string strLicKey;
            string strLicType;

            strLicName = "McREAD";
            strLicKey = "4429334030433";
            strLicType = "ADVANCED-DISTRIBUTION";

            objSMS.License(strLicName, strLicKey, strLicType);

            //This method is used to check whether the license is valid i.e to check
            //whether License information entered is correct
            //if (objSMS.IsLicensed == false )
            //    MessageBox.Show("LC SMS is not Licensed", "LC SMS CS DEMO", MessageBoxButtons.OK, MessageBoxIcon.Information);


            //Alternate way of checking validity of License Information is
            //string strLicName;
            //string strLicKey;
            //string strLicType;

            //strLicName= "Individual/Company Name";
            //strLicKey = "License Key";
            //strLicType = "License Type";
            //if (objSMS.License(strLicName, strLicKey, strLicType) == false)
            //    MessageBox.Show("LC SMS is not Licensed","LC SMS CS DEMO", MessageBoxButtons.OK, MessageBoxIcon.Information);

            //------------------------------------------------------------------------

            //------------------------------------------------------
            //Fill COM Port Combo Box and set its default value
            cboPort.Items.Add("Select Port");
            string[] strPorts = (string[])objSMS.GetAvailableCOMPorts();

            for (i = 1; i <= strPorts.Length - 1; i++)
            {
                cboPort.Items.Add(strPorts[i]);
            }
            string strCOMPort;
            strCOMPort = objSMS.COMPort;
            for (i = 0; i <= (cboPort.Items.Count - 1); i++)
            {
                if (cboPort.Items[i].ToString() == strCOMPort)
                {
                    cboPort.SelectedIndex = i;
                    break;
                }
            }
            if (cboPort.SelectedIndex == -1)
            {
                cboPort.SelectedIndex = 0;
            }
            //------------------------------------------------------

            //------------------------------------------------------
            //Fill BaudRate Combo Box and set its default value
            cboBaudRate.Items.Add("110");
            cboBaudRate.Items.Add("300");
            cboBaudRate.Items.Add("1200");
            cboBaudRate.Items.Add("2400");
            cboBaudRate.Items.Add("4800");
            cboBaudRate.Items.Add("9600");
            cboBaudRate.Items.Add("19200");
            cboBaudRate.Items.Add("38400");
            cboBaudRate.Items.Add("57600");
            cboBaudRate.Items.Add("115200");
            cboBaudRate.Items.Add("230400");
            cboBaudRate.Items.Add("460800");
            cboBaudRate.Items.Add("921600");
            string strBaudrate;
            strBaudrate = objSMS.BaudRate.ToString();
            for (i = 0; i <= (cboBaudRate.Items.Count - 1); i++)
            {
                if (cboBaudRate.Items[i].ToString() == strBaudrate)
                {
                    cboBaudRate.SelectedIndex = i;
                    break;
                }
            }
            //------------------------------------------------------

            //------------------------------------------------------
            //Fill DataBits Combo Box and set its default value
            cboDataBits.Items.Add("5");
            cboDataBits.Items.Add("6");
            cboDataBits.Items.Add("7");
            cboDataBits.Items.Add("8");
            string strDataBits;
            strDataBits = objSMS.DataBits.ToString();
            for (i = 0; i <= (cboDataBits.Items.Count - 1); i++)
            {
                if (cboDataBits.Items[i].ToString() == strDataBits)
                {
                    cboDataBits.SelectedIndex = i;
                    break;
                }
            }
            //------------------------------------------------------

            //------------------------------------------------------
            //Fill Parity Combo Box and set its default value
            cboParity.Items.Add("None");
            cboParity.Items.Add("Odd");
            cboParity.Items.Add("Even");
            cboParity.Items.Add("Mark");
            cboParity.Items.Add("Space");
            string strParity;
            strParity = objSMS.Parity;
            for (i = 0; i <= (cboParity.Items.Count - 1); i++)
            {
                if (cboParity.Items[i].ToString().Substring(0, 1) == strParity)
                {   
                    cboParity.SelectedIndex = i;
                    break;
                }
            }
            //------------------------------------------------------

            //------------------------------------------------------
            //Fill StopBits Combo Box and set its default value
            cboStopBits.Items.Add("1");
            cboStopBits.Items.Add("1.5");
            cboStopBits.Items.Add("2");
            string strStopBits;
            strStopBits = objSMS.StopBits;
            for (i = 0; i <= (cboStopBits.Items.Count - 1); i++)
            {
                if (cboStopBits.Items[i].ToString() == strStopBits)
                {
                    cboStopBits.SelectedIndex = i;
                    break;
                }
            }
            //------------------------------------------------------

            //------------------------------------------------------
            //Fill Flow Control Combo Box and set its default value
            cboFlowControl.Items.Add("None");
            cboFlowControl.Items.Add("Hardware");
            cboFlowControl.Items.Add("Xon / Xoff");
            cboFlowControl.SelectedIndex = objSMS.FlowControl;
            //------------------------------------------------------

            //------------------------------------------------------
            //Retrieve Long Message Settings
            if (objSMS.Concatenate)
            {
                chkConcatenate.Checked = true;
            }
            else
            {
                chkConcatenate.Checked = false;
            }
            //------------------------------------------------------

            //------------------------------------------------------
            //Fill Message Combo Box and set its default value
            cboCharacter.Items.Add("7-bit GSM Alphabet");
            cboCharacter.Items.Add("8-bit ANSI");
            cboCharacter.Items.Add("16-bit Unicode(UCS2)");
            int intCharEncoding;
            intCharEncoding = objSMS.CharEncoding;
            switch (intCharEncoding)
            {
                case 7:
                    cboCharacter.SelectedIndex = 0;
                    break;
                case 8:
                    cboCharacter.SelectedIndex = 1;
                    break;
                case 16:
                    cboCharacter.SelectedIndex = 2;
                    break;
            }
            //------------------------------------------------------

            //------------------------------------------------------
            //Initialize message validity setting
            txtValidityPeriod.Text = "1";

            cboValidity.Items.Add("Min");
            cboValidity.Items.Add("Hour");
            cboValidity.Items.Add("Day");
            cboValidity.Items.Add("Week");
            cboValidity.SelectedIndex = 2;
            //------------------------------------------------------

            //------------------------------------------------------
            //Retrieve default values of Timeout,SMSDelay,
            //SMSRetry,Log properties
            txtSMSDelay.Text = objSMS.SMSInterval.ToString();
            txtSMSRetry.Text = objSMS.SMSRetry.ToString();
            txtTimeout.Text = objSMS.Timeout.ToString();
            chkLog.Checked = objSMS.Log;
            //------------------------------------------------------

            //------------------------------------------------------
            //Initialize WAP Push Settings
            cboAction.Items.Add("signal-low");
            cboAction.Items.Add("signal-medium");
            cboAction.Items.Add("signal-high");
            cboAction.SelectedIndex = objSMS.WapPushAction;

            txtExpiryTime.Text = "1";

            cboExpiryTime.Items.Add("Hour");
            cboExpiryTime.Items.Add("Day");
            cboExpiryTime.Items.Add("Week");
            cboExpiryTime.Items.Add("Month");
            cboExpiryTime.SelectedIndex = 0;

            txtWapPushUrl.Text = "http://www.logiccodesoft.com";
            //------------------------------------------------------

            btnOpenUnicodeFile.Visible = false;
            rbNormal.Checked = true;

            this.Text = this.Text + " - Library Version " + objSMS.Version;
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            if (objSMS.OpenCOMPort() == true)
            {              
                MessageBox.Show("Successfully opened the specified COM port.","LC SMS CS DEMO",MessageBoxButtons.OK ,MessageBoxIcon.Information); 
            }
            else
            {
                MessageBox.Show("Error: " + objSMS.ErrorDescription,"LC SMS CS DEMO",MessageBoxButtons.OK ,MessageBoxIcon.Information);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            if (objSMS.CloseCOMPort() == true)
            {
                MessageBox.Show("Successfully closed the specified COM port.","LC SMS CS DEMO",MessageBoxButtons.OK ,MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Error: " + objSMS.ErrorDescription,"LC SMS CS DEMO",MessageBoxButtons.OK ,MessageBoxIcon.Information);
            }
        }

        private void cboPort_SelectedIndexChanged(object sender, EventArgs e)
        {
            objSMS.COMPort = cboPort.Text;
        }

        private void cboBaudRate_SelectedIndexChanged(object sender, EventArgs e)
        {
            objSMS.BaudRate = System.Convert.ToInt32(cboBaudRate.Text);
        }

        private void cboDataBits_SelectedIndexChanged(object sender, EventArgs e)
        {
            objSMS.DataBits = System.Convert.ToInt16(cboDataBits.Text);
        }

        private void cboParity_SelectedIndexChanged(object sender, EventArgs e)
        {
            objSMS.Parity = cboParity.Text.Substring(0, 1);
        }

        private void cboStopBits_SelectedIndexChanged(object sender, EventArgs e)
        {
            objSMS.StopBits = cboStopBits.Text;
        }

        private void cboFlowControl_SelectedIndexChanged(object sender, EventArgs e)
        {
            objSMS.FlowControl = Convert.ToInt16(cboFlowControl.SelectedIndex);
        }

        private void btnRefreshSettings_Click(object sender, EventArgs e)
        {
            //------------------------------------------------------------------
            //Retrieve SMSInterval, SMSRetry and Timeout deafult property Values
            //PIN is not retrieved as it is a write only property
            txtSMSDelay.Text = objSMS.SMSInterval.ToString();
            txtSMSRetry.Text = objSMS.SMSRetry.ToString();
            txtTimeout.Text = objSMS.Timeout.ToString();
            txtSMSC.Text = objSMS.SMSC;
            if (objSMS.ErrorNo != 0)
            {
                MessageBox.Show(objSMS.ErrorDescription,"LC SMS CS DEMO");
            }
            //-------------------------------------------------------------------
        }

        private void btnApplySettings_Click(object sender, EventArgs e)
        {
            objSMS.PIN = txtPin.Text;
            //Use the below code to get last Error No
            //if (objSMS.ErrorNo != 0 )
            //   MessageBox.Show(objSMS.ErrorDescription,"LC SMS CS DEMO");
            
            objSMS.SMSC = txtSMSC.Text;
            objSMS.SMSInterval = Convert.ToInt16(txtSMSDelay.Text);
            objSMS.SMSRetry = Convert.ToInt16(txtSMSRetry.Text);
            objSMS.Timeout = Convert.ToInt16(txtTimeout.Text);
        }
   
        private void btnSendMsg_Click(object sender, EventArgs e)
        {
            string strMsgRef="";
            if (chkConcatenate.Checked == true)
            {
                objSMS.Concatenate = true;
            }
            else
            {
                objSMS.Concatenate = false;
            }

            switch (cboCharacter.SelectedIndex)
            {
                case 0:
                    objSMS.CharEncoding = 7;
                    break;

                case 1:
                    objSMS.CharEncoding = 8;
                    break;

                case 2:
                    objSMS.CharEncoding = 16;
                    break;
            }

            objSMS.ValidityPeriod = txtValidityPeriod.Text + cboValidity.Text.Substring(0, 1);

            bool blnDel;
            bool blnAlert;
            blnDel = chkDeliveryReport.Checked;
            blnAlert = chkAlert.Checked;

            if (rbWapPush.Checked == true)
            {
                //Set content created date
                objSMS.WapPushCreatedOn = chkCreatedOn.Checked;

                objSMS.WapPushAction = System.Convert.ToInt16(cboAction.SelectedIndex);

                if (chkExpiryTime.Checked == true)
                {
                    objSMS.WapPushExpiryTime = txtExpiryTime.Text + cboExpiryTime.Text.Substring(0, 1);
                }

                string strPhone;
                string strWapurl;

                strPhone = txtPhoneNo.Text;
                strWapurl = txtWapPushUrl.Text;

                objSMS.WapPushEncode(strPhone, txtMessage.Text, strWapurl,  blnDel);

                if (objSMS.WapPushCheckLength() == false)
                {
                    MessageBox.Show("Can not send the message since Wap Push message exceeds permissible length.", "LC SMS CS DEMO", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                strMsgRef= objSMS.WapPushSend();

            }
            else
            {
                strMsgRef=objSMS.SendMessage(txtMessage.Text, txtPhoneNo.Text, blnDel, blnAlert);
            }


            if (objSMS.ErrorNo == 0)
            {
                MessageBox.Show("Message sent successfully." +  "\r\n" + "Message Reference Number: " + strMsgRef, "LC SMS CS DEMO", MessageBoxButtons.OK, MessageBoxIcon.Information); 
            }
            else
            {
                MessageBox.Show(objSMS.ErrorDescription, "LC SMS CS DEMO", MessageBoxButtons.OK, MessageBoxIcon.Error); 
            }

        }

        private void btnOpenUnicodeFile_Click(object sender, EventArgs e)
        {
            OpenFileDialog1.InitialDirectory = Application.StartupPath + "\\SampleUnicodeTextFiles";
            OpenFileDialog1.DefaultExt = ".txt";
            OpenFileDialog1.Filter = "Text Files (*.txt) | *.txt";
            OpenFileDialog1.FilterIndex = 1;
            OpenFileDialog1.FileName = "";
            OpenFileDialog1.ShowDialog();

            string msgTextFileName;
            string mstrMsgToSend = "";
            byte[] strBuffer;
            bool IsUnicode = false;

            if (OpenFileDialog1.FileName == "")
            {
                txtMessage.Text = "";
            }
            else
            {
                msgTextFileName = OpenFileDialog1.FileName;

                BinaryReader objBr = new BinaryReader(File.OpenRead(msgTextFileName));
                strBuffer = objBr.ReadBytes(System.Convert.ToInt32(objBr.BaseStream.Length));
                objBr.Close();

                if (strBuffer.Length > 2)
                {
                    if (strBuffer[0] == 0xFF && strBuffer[1] == 0xFE)
                    {
                        IsUnicode = true;
                    }
                }

                if (IsUnicode)
                {
                    System.Text.UnicodeEncoding encoding = new System.Text.UnicodeEncoding();
                    mstrMsgToSend = encoding.GetString(strBuffer).Substring(1);
                }
                else
                {
                    MessageBox.Show("Invalid unicode text file format!", "LC SMS CS DEMO", MessageBoxButtons.OK, MessageBoxIcon.Exclamation); 
                    mstrMsgToSend = "";
                }
            }

            txtMessage.Text = mstrMsgToSend;
        }

        private void txtMessage_TextChanged(object sender, EventArgs e)
        {
            txtMsgLength.Text = txtMessage.Text.Length.ToString();
        }

        private void rbNormal_CheckedChanged(object sender, EventArgs e)
        {
            btnOpenUnicodeFile.Visible = false;
            cboCharacter.SelectedIndex = 0;
            gbWapPushPara.Enabled = false;
            lblEncoding.Enabled = true;
            cboCharacter.Enabled = true;
            chkAlert.Enabled = true;
            chkConcatenate.Enabled = true;
        }

        private void rbUnicode_CheckedChanged(object sender, EventArgs e)
        {
            btnOpenUnicodeFile.Visible = true;
            cboCharacter.SelectedIndex = 2;
            gbWapPushPara.Enabled = false;
            lblEncoding.Enabled = true;
            cboCharacter.Enabled = true;
            chkAlert.Enabled = true;
            chkConcatenate.Enabled = true;
        }

        private void rbWapPush_CheckedChanged(object sender, EventArgs e)
        {
            btnOpenUnicodeFile.Visible = false;
            cboCharacter.SelectedIndex = 0;
            gbWapPushPara.Enabled = true;
            lblEncoding.Enabled = false;
            cboCharacter.Enabled = false;
            chkAlert.Enabled = false;
            chkConcatenate.Enabled = false;
        }

        private void btnModemInformation_Click(object sender, EventArgs e)
        {
            this.Enabled = false;
            frmModemInfo frm = new frmModemInfo();
            frm.frmMain = this;
            frm.Show();
            frm.Text = "Please wait...";
            frm.txtBatteryLevel.Text = objSMS.BatteryIndicator.ToString();
            frm.txtIMEI.Text = objSMS.IMEI;
            frm.txtIMSI.Text = objSMS.IMSI;
            frm.txtManufacturer.Text = objSMS.Manufacturer;
            frm.txtModel.Text = objSMS.Model;
            frm.txtFirmware.Text = objSMS.Firmware;
            frm.txtSignalStrength.Text = objSMS.SignalStrength.ToString();
            frm.txtNetworkInfo.Text = objSMS.NetworkInfo;
            frm.txtSMSSupported.Text = objSMS.SMSSupported.ToString();
            frm.Text = "Modem Information";
            frm.btnClose.Enabled = true;

        }

        private void btnReadSMS_Click(object sender, EventArgs e)
        {
            frmReadSMS frm = new frmReadSMS();
            frm.ShowDialog();
        }

        private void txtTerminal_KeyPress(object sender, KeyPressEventArgs e)
        {
            string strCommand;
            string[] strSplit;
            string strResponse;

            txtTerminal.Enabled = false;

            if (e.KeyChar == '\r' || e.KeyChar == '\u001A')
            {
                strSplit = txtTerminal.Text.Split('\n');
                strCommand = strSplit[(strSplit.Length - 1)] + e.KeyChar;
                strResponse = objSMS.SendCommand(strCommand);
                if (objSMS.ErrorNo == 0)
                {
                    if (strResponse.Length != 0)
                    {
                        txtTerminal.Text = txtTerminal.Text + "\r\n" + strResponse;
                    }
                }
                else
                {
                    MessageBox.Show(objSMS.ErrorDescription, "LC SMS CS DEMO", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            txtTerminal.Enabled = true;
            txtTerminal.Focus();
            txtTerminal.SelectionStart = txtTerminal.Text.Length;
        }

        private void btnUSSD_Click(object sender, EventArgs e)
        {
            string strUSSD;
            strUSSD = txtUSSD.Text;
            MessageBox.Show(objSMS.USSD(strUSSD,0,0), "LC SMS CS DEMO", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void chkLog_CheckedChanged(object sender, EventArgs e)
        {
            objSMS.Log = chkLog.Checked;
            //objsms.LogPath="Drive:\YourFileName.txt";  //Default Path is 'C:\lcgsmsms.txt' ...Change the path using this property
        }

        private void btnAutoDetectModem_Click(object sender, EventArgs e)
        {
            string strDetectedModem = "";
            int i = 0;
            int Count = 1;
            bool blnfound = false;

            string[] strPorts = objSMS.GetAvailableCOMPorts();

            btnAutoDetectModem.Text = "Scanned " + Count + " out of " + (strPorts.GetUpperBound(0)) + " ports";

            for (i = 1; i <= strPorts.GetUpperBound(0); i++)
            {
                this.Text = "Detecting modem on  " + strPorts[i];
                Application.DoEvents();

                strDetectedModem = objSMS.DetectModem(strPorts[i], 500);
                if (!string.IsNullOrEmpty(strDetectedModem))
                {
                    blnfound = true;
                    if (MessageBox.Show("Modem found at " + strDetectedModem + ". " + "Is this the modem you intend to use?" + "  " + "Click No to continue searching for another modem.", "LC SMS CS DEMO", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == System.Windows.Forms.DialogResult.Yes)
                    {
                        cboPort.SelectedItem = strPorts[i];
                        break;
                    }
      
                }
                Count = Count + 1;
                btnAutoDetectModem.Text = "Scanned " + Count + " out of " + (strPorts.GetUpperBound(0) ) + " ports";
            }

            if (!blnfound)
            {
                MessageBox.Show("No Modem found. Try setting the port manually.", "LC SMS CS DEMO", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            this.Text = "LC SMS C# 2005 Demo - Library Version " + objSMS.Version;
            btnAutoDetectModem.Text = "Auto Detect Modem";
        }

        private void btnDialCall_Click(object sender, EventArgs e)
        {
            if (objSMS.DialCall(txtPhoneNo.Text) == true)
            {
                MessageBox.Show("Call dialled successfully.", "LC SMS CS DEMO", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Error: " + objSMS.ErrorDescription, "LC SMS CS DEMO", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnEndCall_Click(object sender, EventArgs e)
        {
            if (objSMS.EndCall() == true)
            {
                MessageBox.Show("Call ended successfully.", "LC SMS CS DEMO", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Error: " + objSMS.ErrorDescription, "LC SMS CS DEMO", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnReadPhonebook_Click(object sender, EventArgs e)
        {
            frmReadPhoneBook frm = new frmReadPhoneBook();
            frm.ShowDialog();
        }

        private void frmMain_FormClosed(object sender, FormClosedEventArgs e)
        {
            objSMS.Dispose();
        }

       
    }
}