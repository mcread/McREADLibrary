using DevExpress.XtraEditors;
using DevExpress.XtraReports.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Enterprise.Controls.Sales
{
    public partial class xctlPOS : Enterprise.Controls.DerivedClasses.McControl
    {
        public event Action<string> BarcodeScanned;  // event to notify parent form


        // Declare the delegate (if using non-generic pattern).
        public delegate void OnCommandPromptEditValueChangedEventHandler(object sender, CommandPromptEditValueChangedEventArgs e);

        // Declare the event.
        public event OnCommandPromptEditValueChangedEventHandler OnCommandPromptEditValueChangedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        CommandPromptEditValueChangedEventArgs commandPromptEditValueChangedEventArgs = null;
        protected virtual void RaiseOnCommandPromptEditValueChangedEvent()
        {
            // Raise the event by using the () operator.
            if (OnCommandPromptEditValueChangedEvent != null)
                OnCommandPromptEditValueChangedEvent(this, commandPromptEditValueChangedEventArgs);
        }

        // Declare the delegate (if using non-generic pattern).
        public delegate void OnSimpleButtonAcceptPaymentClickedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnSimpleButtonAcceptPaymentClickedEventHandler OnSimpleButtonAcceptPaymentClickedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnSimpleButtonAcceptPaymentClickedEvent()
        {
            // Raise the event by using the () operator.
            if (OnSimpleButtonAcceptPaymentClickedEvent != null)
                OnSimpleButtonAcceptPaymentClickedEvent(this, new EventArgs());
        }

        // Declare the delegate (if using non-generic pattern).
        public delegate void OnSimpleButtonPostSaleClickedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnSimpleButtonPostSaleClickedEventHandler OnSimpleButtonPostSaleClickedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnSimpleButtonPostSaleClickedEvent()
        {
            // Raise the event by using the () operator.
            if (OnSimpleButtonPostSaleClickedEvent != null)
                OnSimpleButtonPostSaleClickedEvent(this, new EventArgs());
        }

        // Declare the delegate (if using non-generic pattern).
        public delegate void OnSimpleButtonNewSaleClickedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnSimpleButtonNewSaleClickedEventHandler OnSimpleButtonNewSaleClickedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnSimpleButtonNewSaleClickedEvent()
        {
            // Raise the event by using the () operator.
            if (OnSimpleButtonNewSaleClickedEvent != null)
                OnSimpleButtonNewSaleClickedEvent(this, new EventArgs());
        }
        // Declare the delegate (if using non-generic pattern).
        public delegate void OnSimpleButtonVoidSaleClickedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnSimpleButtonVoidSaleClickedEventHandler OnSimpleButtonVoidSaleClickedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnSimpleButtonVoidSaleClickedEvent()
        {
            // Raise the event by using the () operator.
            if (OnSimpleButtonVoidSaleClickedEvent != null)
                OnSimpleButtonVoidSaleClickedEvent(this, new EventArgs());
        }


        // Declare the delegate (if using non-generic pattern).
        public delegate void OnSimpleButtonRefundClickedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnSimpleButtonRefundClickedEventHandler OnSimpleButtonRefundClickedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnSimpleButtonRefundClickedEvent()
        {
            // Raise the event by using the () operator.
            if (OnSimpleButtonRefundClickedEvent != null)
                OnSimpleButtonRefundClickedEvent(this, new EventArgs());
        }

        // Declare the delegate (if using non-generic pattern).
        public delegate void OnSimpleButtonReplaceClickedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnSimpleButtonReplaceClickedEventHandler OnSimpleButtonReplaceClickedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnSimpleButtonReplaceClickedEvent()
        {
            // Raise the event by using the () operator.
            if (OnSimpleButtonReplaceClickedEvent != null)
                OnSimpleButtonReplaceClickedEvent(this, new EventArgs());
        }

        // Declare the delegate (if using non-generic pattern).
        public delegate void OnSimpleButtonPrintClickedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnSimpleButtonPrintClickedEventHandler OnSimpleButtonPrintClickedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnSimpleButtonPrintClickedEvent()
        {
            // Raise the event by using the () operator.
            if (OnSimpleButtonPrintClickedEvent != null)
                OnSimpleButtonPrintClickedEvent(this, new EventArgs());
        }



        // Declare the delegate (if using non-generic pattern).
        public delegate void OnSimpleButtonOpenDrawerClickedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnSimpleButtonOpenDrawerClickedEventHandler OnSimpleButtonOpenDrawerClickedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnSimpleButtonOpenDrawerClickedEvent()
        {
            // Raise the event by using the () operator.
            if (OnSimpleButtonOpenDrawerClickedEvent != null)
                OnSimpleButtonOpenDrawerClickedEvent(this, new EventArgs());
        }

        // Declare the delegate (if using non-generic pattern).
        public delegate void OnSimpleButtonPrintReceiptClickedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnSimpleButtonPrintReceiptClickedEventHandler OnSimpleButtonPrintReceiptClickedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnSimpleButtonPrintReceiptClickedEvent()
        {
            // Raise the event by using the () operator.
            if (OnSimpleButtonPrintReceiptClickedEvent != null)
                OnSimpleButtonPrintReceiptClickedEvent(this, new EventArgs());
        }

        // Declare the delegate (if using non-generic pattern).
        public delegate void OnSimpleButtonXReadClickedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnSimpleButtonXReadClickedEventHandler OnSimpleButtonXReadClickedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnSimpleButtonXReadClickedEvent()
        {
            // Raise the event by using the () operator.
            if (OnSimpleButtonXReadClickedEvent != null)
                OnSimpleButtonXReadClickedEvent(this, new EventArgs());
        }

        // Declare the delegate (if using non-generic pattern).
        public delegate void OnSimpleButtonZReadClickedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnSimpleButtonZReadClickedEventHandler OnSimpleButtonZReadClickedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnSimpleButtonZReadClickedEvent()
        {
            // Raise the event by using the () operator.
            if (OnSimpleButtonZReadClickedEvent != null)
                OnSimpleButtonZReadClickedEvent(this, new EventArgs());
        }



        public xctlPOS()
        {
            InitializeComponent();
            SetupBarcodeBox();

        }

        private void textEditComanndPrompt_Leave(object sender, EventArgs e)
        {
            //commandPromptEditValueChangedEventArgs = new CommandPromptEditValueChangedEventArgs();
            //commandPromptEditValueChangedEventArgs.EditValue = ((TextEdit)sender).EditValue;

            //RaiseOnCommandPromptEditValueChangedEvent();

        }

        private void simpleButtonAcceptPayment_Click(object sender, EventArgs e)
        {
            RaiseOnSimpleButtonAcceptPaymentClickedEvent();

        }

        private void simpleButtonPostSale_Click(object sender, EventArgs e)
        {
            RaiseOnSimpleButtonPostSaleClickedEvent();

        }

        private void simpleButtonNewSale_Click(object sender, EventArgs e)
        {
            RaiseOnSimpleButtonNewSaleClickedEvent();

        }

        private void simpleButtonVoidSale_Click(object sender, EventArgs e)
        {
            RaiseOnSimpleButtonVoidSaleClickedEvent();
        }

        private void textEditComanndPrompt_EditValueChanged(object sender, EventArgs e)
        {

        }

        public void ClearCommandText()
        {
            this.textEditCommandPrompt.Clear();
            this.textEditCommandPrompt.Text = null;
            this.textEditCommandPrompt.EditValue = null;            
            this.textEditCommandPrompt.Refresh();
            this.textEditCommandPrompt.Select();

            // If manual mode was active, hide again after entry
            if (this.textEditCommandPrompt.Visible)
                this.textEditCommandPrompt.Visible = false;
        }


        //public new void SaveLayout(string nameSpace, bool IsSaveToCommon = false)
        //{
        //    //base.SaveLayout(nameSpace + this.Name.ToString(), IsSaveToCommon: IsSaveToCommon);
        //    McREAD.Utilities.CFunctions.SaveLayoutToXML(nameSpace + this.Name.ToString(), this.layoutControl, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
        //}

        //public new void RestoreLayout(string nameSpace, bool IsRestoreFromCommon = false)
        //{
        //    //base.RestoreLayout(name: nameSpace, IsRestoreFromCommon: IsRestoreFromCommon);
        //    this.layoutControl.RestoreLayout(parentName: nameSpace + this.Name.ToString(),  settingsFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
        //}

        private void xctlPOS_Enter(object sender, EventArgs e)
        {
            this.textEditCommandPrompt.Focus();
        }

        public void FocusMe()
        {
            this.textEditCommandPrompt.Focus();
        }

        private void xctlPOS_Load(object sender, EventArgs e)
        {
            if (OnSimpleButtonVoidSaleClickedEvent == null)
                this.layoutControlItemVoidSale.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            else
                this.layoutControlItemVoidSale.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
            if (OnSimpleButtonNewSaleClickedEvent == null)
                this.layoutControlItemNewSale.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            else
                this.layoutControlItemVoidSale.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
            if (OnSimpleButtonPostSaleClickedEvent == null)
                this.layoutControlItemNewSale.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            else
                this.layoutControlItemPostSale.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
            if (OnSimpleButtonAcceptPaymentClickedEvent == null)
                this.layoutControlItemAcceptPayment.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            else
                this.layoutControlItemAcceptPayment.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;


        }

        private void simpleButtonProcess_Click(object sender, EventArgs e)
        {
            if (this.textEditCommandPrompt.EditValue != null)
            {                
                commandPromptEditValueChangedEventArgs = new CommandPromptEditValueChangedEventArgs();
                commandPromptEditValueChangedEventArgs.EditValue = textEditCommandPrompt.EditValue;

                ClearCommandText();
                
                RaiseOnCommandPromptEditValueChangedEvent();
            }
        }

        private void SetupBarcodeBox()
        {
            this.textEditCommandPrompt.Visible = false;  // hidden in normal (scanner) mode
            this.textEditCommandPrompt.KeyDown += this.textEditCommandPrompt_KeyDown;

            // Timer to refocus
            Timer focusTimer = new Timer { Interval = 500 };
            focusTimer.Tick += (s, e) =>
            {
                if (!this.textEditCommandPrompt.Focused && !this.textEditCommandPrompt.Visible)
                    this.textEditCommandPrompt.Focus();
            };
            focusTimer.Start();
        }

        private void textEditCommandPrompt_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                string code = this.textEditCommandPrompt.Text.Trim();

                if (!string.IsNullOrEmpty(code))
                    BarcodeScanned?.Invoke(code);

                this.textEditCommandPrompt.Clear();//    .Text = string.Empty;

                // Hide if we were in manual entry mode
                if (this.textEditCommandPrompt.Visible)
                    this.textEditCommandPrompt.Visible = false;
            }
        }

        public void EnableManualMode()
        {
            this.textEditCommandPrompt.Visible = true;
            this.textEditCommandPrompt.Focus();
            this.textEditCommandPrompt.SelectAll();
        }

        private void simpleButtonRefund_Click(object sender, EventArgs e)
        {
            RaiseOnSimpleButtonRefundClickedEvent();
        }

        private void simpleButtonOpenDrawer_Click(object sender, EventArgs e)
        {
            RaiseOnSimpleButtonOpenDrawerClickedEvent();
        }

        private void simpleButtonPrintReceipt_Click(object sender, EventArgs e)
        {
            RaiseOnSimpleButtonPrintReceiptClickedEvent();
        }

        private void simpleButtonReplaceItem_Click(object sender, EventArgs e)
        {
            RaiseOnSimpleButtonReplaceClickedEvent();
        }

        private void simpleButtonXRead_Click(object sender, EventArgs e)
        {
            RaiseOnSimpleButtonXReadClickedEvent(); 
        }

        private void simpleButtonZRead_Click(object sender, EventArgs e)
        {
            RaiseOnSimpleButtonZReadClickedEvent();    
        }
    }
}
