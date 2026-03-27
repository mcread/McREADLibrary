using DevExpress.Skins;
using DevExpress.UserSkins;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using DevExpress.XtraPrinting;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace McREAD.Utilities
{
    public partial class xtraForm : DevExpress.XtraEditors.XtraForm
    {
        public DevExpress.LookAndFeel.DefaultLookAndFeel defaultLookAndFeel1;
        private System.ComponentModel.IContainer components;
        public ProgressBarControl progressBarControl0;
        public StringBuilder barcodeBuffer; // A buffer to store the barcode characters


        protected DevExpress.XtraSplashScreen.SplashScreenManager splashScreenManager1;

        public string SkinName
        {
            get;
            set;
        }

        public bool IsPerformLayout
        {
            get;
            set;
        }

        public bool ShouldCloseWithoutDisposing
        {
            get; 
            set;
        }


        public bool IsKeyboardInputDeviceActive
        {
            get;
            set;
        }
      

        public delegate void OnShowWaitFormActivatedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnShowWaitFormActivatedEventHandler OnShowWaitFormActivatedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnShowWaitFormActivatedEvent()
        {
            // Raise the event by using the () operator.
            if (OnShowWaitFormActivatedEvent != null)
                OnShowWaitFormActivatedEvent(this, new EventArgs());
        }

        // Declare the delegate (if using non-generic pattern).
        public delegate void OnCloseWaitFormActivatedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnCloseWaitFormActivatedEventHandler OnCloseWaitFormActivatedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnCloseWaitFormActivatedEvent()
        {
            // Raise the event by using the () operator.
            if (OnCloseWaitFormActivatedEvent != null)
                OnCloseWaitFormActivatedEvent(this, new EventArgs());
        }


        public delegate void OnKeyboardInputActivatedEventHandler(object sender, KeyboardInputEventArgs e);

        // Declare the event.
        public event OnKeyboardInputActivatedEventHandler OnKeyboardInputActivatedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnKeyboardInputActivatedEvent(KeyboardInputEventArgs e)
        {
            // Raise the event by using the () operator.
            if (OnKeyboardInputActivatedEvent != null)
                OnKeyboardInputActivatedEvent(this, e);
        }

        public DevExpress.LookAndFeel.UserLookAndFeel lookAndFeel
        {
            get;
            set;
        }

        public bool IsUseSkin
        {
            get;
            set;
        }

        public string FormName
        {
            get;
            set;
        }

        public string ParentSkinName
        {
            get;
            set;
        }

        public void InitLookAndFeel(string parentSkin = null)
        {
            if (parentSkin != null)
            this.ParentSkinName = parentSkin;

            this.defaultLookAndFeel1 = new DevExpress.LookAndFeel.DefaultLookAndFeel(this.Container);

            //  DevExpress.UserSkins.OfficeSkins.Register();
            DevExpress.UserSkins.BonusSkins.Register();
            SkinManager.EnableFormSkins();
            SkinManager.EnableMdiFormSkins();
            Application.EnableVisualStyles();
            // Application.SetCompatibleTextRenderingDefault(false);
            // DevExpress.UserSkins.OfficeSkins.Register();
            //  DevExpress.UserSkins.BonusSkins.Register();
            // DevExpress.Skins.SkinManager.EnableFormSkins();
            DevExpress.LookAndFeel.LookAndFeelHelper.ForceDefaultLookAndFeelChanged();
        }

        public void SetSkin(string formName, string skinName)
        {
            string strKey = "Software\\McREAD\\" + Application.ProductName + "\\Form\\" + formName;

            RegistryTools.WriteRegistry(Microsoft.Win32.Registry.CurrentUser, strKey, "SkinName", skinName, Microsoft.Win32.RegistryValueKind.String);
            if (this.defaultLookAndFeel1 == null)
                this.InitLookAndFeel();
            this.defaultLookAndFeel1.LookAndFeel.SkinName =Convert.ToString(skinName);
            DevExpress.LookAndFeel.UserLookAndFeel.Default.SkinName = Convert.ToString(skinName);
            this.lookAndFeel = this.defaultLookAndFeel1.LookAndFeel;
            this.SkinName = skinName;
            this.FormName = formName;

        }

   public void ClearSkin(string formName)
        {
            string strKey = "Software\\McREAD\\" + Application.ProductName + "\\Form\\" + formName;

            RegistryTools.DeleteRegistry(Microsoft.Win32.Registry.CurrentUser, strKey, "SkinName");//, skinName, Microsoft.Win32.RegistryValueKind.String);
            if (this.defaultLookAndFeel1 == null)
                this.InitLookAndFeel();
            if (this.ParentSkinName != null)
            {
                DevExpress.LookAndFeel.UserLookAndFeel.Default.SkinName = Convert.ToString(this.ParentSkinName);
                this.lookAndFeel.SkinName = Convert.ToString(this.ParentSkinName);
                this.SkinName = this.ParentSkinName;
            }

        }
        private void InitializeComponent()
        {
            this.splashScreenManager1 = new DevExpress.XtraSplashScreen.SplashScreenManager(this, typeof(global::McREAD.Utilities.WaitForm1), true, true, true);
            this.defaultLookAndFeel1 = new DevExpress.LookAndFeel.DefaultLookAndFeel();
            this.progressBarControl0 = new DevExpress.XtraEditors.ProgressBarControl();
            ((System.ComponentModel.ISupportInitialize)(this.progressBarControl0.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // defaultLookAndFeel1
            // 
            this.defaultLookAndFeel1.LookAndFeel.SkinName = "Money Twins";
            // 
            // progressBarControl0
            // 
            this.progressBarControl0.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.progressBarControl0.Location = new System.Drawing.Point(0, 351);
            this.progressBarControl0.Name = "progressBarControl0";
            this.progressBarControl0.Size = new System.Drawing.Size(695, 18);
            this.progressBarControl0.TabIndex = 0;
            this.progressBarControl0.Visible = false;
            // 
            // xtraForm
            // 
            this.ClientSize = new System.Drawing.Size(695, 369);
            this.Controls.Add(this.progressBarControl0);
            this.Name = "xtraForm";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.xtraForm_FormClosing);
            this.Load += new System.EventHandler(this.Xtraform_Load);
            this.Shown += new System.EventHandler(this.xtraForm_Shown);
           // this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.xtraForm_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.progressBarControl0.Properties)).EndInit();
            this.ResumeLayout(false);

        }


        private void MainForm_KeyPress(object sender, KeyPressEventArgs e)
        {
           
        }

        // Method to simulate barcode input
        public void SimulateBarcodeInput(string barcode)
        {
            foreach (char c in barcode)
            {
                // Simulate KeyPress event for each character in the barcode
                KeyPressEventArgs args = new KeyPressEventArgs(c);
               // xtraForm_KeyDown(this, args);
            }
        }

        // Method to check if the barcode input is complete
        private bool IsKeyboardInputComplete(string lastChar)
        {
            // Implement your logic to detect the end of barcode input
            // For example, you might look for a specific suffix character

            // Here, we'll assume barcode input ends with the enter key (ASCII value 13)
            return lastChar.ToString().Contains("\r"); // Check for the enter key
        }


        private void Xtraform_Load(object sender, EventArgs e)
        {
           

            this.ShowWaitForm();

        }

        public void ActivateKeyboardInput()
        {
            if (IsKeyboardInputDeviceActive)
            {
                // Initialize the barcode buffer
                barcodeBuffer = new StringBuilder();
                // Add event handlers
                this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.xtraForm_KeyDown); ;

            }
        }

        public void ShowWaitForm(string caption = null, string description = null)
        {
            if (!this.IsInDesignMode())
            {
                if (splashScreenManager1 == null)
                    this.splashScreenManager1 = new DevExpress.XtraSplashScreen.SplashScreenManager(this, typeof(global::McREAD.Utilities.WaitForm1), true, true);
                if (!splashScreenManager1.IsSplashFormVisible)
                {
                    this.Focus();
                    splashScreenManager1.ShowWaitForm();

                    if (caption != null)
                        splashScreenManager1.SetWaitFormCaption(caption);
                    //  DevExpress.XtraSplashScreen.SplashScreenManager.
                    if (description != null)
                        splashScreenManager1.SetWaitFormDescription(description);


                }
            }
        }

        public void SetWaitFormCaption(string caption)
        {
            if (!this.IsInDesignMode())
            {
                if (splashScreenManager1 == null)
                    this.splashScreenManager1 = new DevExpress.XtraSplashScreen.SplashScreenManager(this, typeof(global::McREAD.Utilities.WaitForm1), true, true);
                if (splashScreenManager1.IsSplashFormVisible)
                    splashScreenManager1.SetWaitFormCaption(caption);
            }
        }

        public void SetWaitFormDescription(string description)
        {
            if (!this.IsInDesignMode())
            {
                if (splashScreenManager1 == null)
                    this.splashScreenManager1 = new DevExpress.XtraSplashScreen.SplashScreenManager(this, typeof(global::McREAD.Utilities.WaitForm1), true, true);
                if (splashScreenManager1.IsSplashFormVisible)
                    splashScreenManager1.SetWaitFormDescription(description);
            }
        }

        public void CloseWaitForm()
        {
            if (!this.IsInDesignMode())
                try
                {
                    if (splashScreenManager1 == null)
                        this.splashScreenManager1 = new DevExpress.XtraSplashScreen.SplashScreenManager(this, typeof(global::McREAD.Utilities.WaitForm1), true, true);
                    if (splashScreenManager1.IsSplashFormVisible)
                        splashScreenManager1.CloseWaitForm();
                }
                catch (Exception err)
                {

                }
        }

        private void xtraForm_Shown(object sender, EventArgs e)
        {
                        this.CloseWaitForm();
        }

        public bool IsInDesignMode()
        {
            bool isInDesignMode = System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime && System.Diagnostics.Debugger.IsAttached == false;

            if (!isInDesignMode)
            {
                using (var process = System.Diagnostics.Process.GetCurrentProcess())
                {
                    return process.ProcessName.ToLowerInvariant().Contains("devenv");
                }
            }

            return isInDesignMode;

        }

        private void xtraForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (IsKeyboardInputDeviceActive)
            {
                // Initialize the barcode buffer
                barcodeBuffer = null;
                // Add event handlers
                // this.KeyPress -= MainForm_KeyPress;
                this.KeyDown -= xtraForm_KeyDown;
            }
            // Check a condition (e.g., a flag) to determine if the form should be closed or not
            if (ShouldCloseWithoutDisposing)
            {
                // Set e.Cancel to true to prevent the form from being closed and disposed
                e.Cancel = true;

                // Optionally hide the form instead of closing
                this.Hide();
            }
        }

        private void xtraForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (IsKeyboardInputDeviceActive)
            {

                // Detect the end of the barcode input
                if (e.KeyData== Keys.Enter)
                {
                    // Process the complete barcode string
                    KeyboardInputEventArgs args = new KeyboardInputEventArgs();
                    args.KeyboardStringValue = barcodeBuffer.ToString();
                    // Clear the barcode buffer for the next input
                    barcodeBuffer.Clear();
                    RaiseOnKeyboardInputActivatedEvent(args);

                }
                else
                    // Append the pressed key to the barcode buffer
                    barcodeBuffer.Append(e.KeyValue.ToChar());


            }
        }

        #region "handle input devices"

        private readonly StringBuilder _inputBuffer = new StringBuilder();
        private readonly Stopwatch _stopwatch = new Stopwatch();

        private bool isFirstKey = true;

        // config thresholds
        private const int DeviceInputThreshold = 500; // ms between keystrokes
        private const int MinDeviceInputLength = 6;  // barcode/RFID usually longer than human input

        public xtraForm()
        {
            this.KeyPreview = true;
            this.KeyDown += BaseForm_KeyDown;
            this.KeyPress += BaseForm_KeyPress;
            _stopwatch.Start();
        }


        // 🔹 Handle Function Keys and Overrides
        private void BaseForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F12)
            {
                RequestSupervisorOverride();
                e.Handled = true;
            }
            else if (e.Control && e.KeyCode == Keys.D) // Ctrl+D
            {
                OpenCashDrawer();
                e.Handled = true;
            }
        }


        private void BaseForm_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (isFirstKey)
            {
                _stopwatch.Restart();   // Start timing on first character
                isFirstKey = false;
            }

            if (e.KeyChar == (char)Keys.Enter)
            {
                _stopwatch.Stop();
                long elapsed = _stopwatch.ElapsedMilliseconds;                

                //if (elapsed > DeviceInputThreshold)
                //{
                //    // too slow → likely new input (human typing)
                //    _inputBuffer.Clear();
                //}
                string input = _inputBuffer.ToString();
                _inputBuffer.Clear();
                   if (elapsed <= DeviceInputThreshold)
                {

                    // Detected DEVICE input (scanner, RFID, etc.)
                    HandleDeviceInput(input);
                }
                else
                {
                    // Likely human input
                    HandleHumanInput(input);
                }
                // Reset for next input sequence
                isFirstKey = true;
            }
            else
            {
                _inputBuffer.Append(e.KeyChar);
            }
        }

        private void HandleDeviceInput(string input)
        {
            //MessageBox.Show($"DEVICE input detected: {input}");
            // route to barcode processor, RFID processor, etc.
        }

        private void HandleHumanInput(string input)
        {
            //MessageBox.Show($"HUMAN input detected: {input}");
            // normal textbox handling, username, etc.
        }

        protected virtual void OnBarcodeScanned(string barcode)
        {
            // Override in child forms (POS main screen)
        }

        protected virtual void OnRFIDScanned(string rfid)
        {
            // Override in child forms (login, supervisor override)
        }

        protected virtual void RequestSupervisorOverride()
        {
            MessageBox.Show("Supervisor override requested.");
        }

        protected virtual void OpenCashDrawer()
        {
            MessageBox.Show("Opening cash drawer...");
        }

        #endregion "handle input devices"

    }

    public partial class xtraForm
 {

 
 }
}
