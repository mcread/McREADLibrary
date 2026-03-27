using DevExpress.XtraEditors;
using McREAD.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Enterprise.Controls.Dialogs
{
    public partial class xdlgPOS : McREAD.Utilities.xtraForm
    {
        public xdlgPOS()
        {
            InitializeComponent();
        }

        private void xctlPOS1_OnCommandPromptEditValueChangedEvent(object sender, CommandPromptEditValueChangedEventArgs e)
        {
              if (e.EditValue == null)
                return;
            if (!string.IsNullOrEmpty(e.EditValue.ToString()))
            {
                // Process the command prompt input           
                Globals.ProcessKeyboardInput(e.EditValue.ToString(), ref sender, xctlPOS1: this.xctlPOS1);
            }
           // txtInputBuffer.Clear(); // Clear the text after processing
        }

        private void xdlgPOS_OnKeyboardInputActivatedEvent(object sender, McREAD.Utilities.KeyboardInputEventArgs e)
        {
            Enterprise.Controls.Globals.ProcessKeyboardInput(e.KeyboardStringValue, ref sender, xctlPOS1: this.xctlPOS1);

        }

        private void xdlgPOS_Load(object sender, EventArgs e)
        {
            if (this.IsKeyboardInputDeviceActive)
                base.ActivateKeyboardInput();

            this.xctlPOS1.RestoreLayout(this.Name);
            RegistryTools.LoadAllSettings(Application.CompanyName + "\\" + Application.ProductName, this);


        }

        private bool IsResized = false;
      

        private void xdlgPOS_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (IsMoved)
            {
                this.xctlPOS1.SaveLayout(this.Name,IsSaveToCommon: false);
                RegistryTools.SaveAllSettings(Application.CompanyName + "\\" + Application.ProductName, this);
            }
        }

        private void xdlgPOS_Resize(object sender, EventArgs e)
        {
            IsResized = true;

        }

        private void xdlgPOS_KeyDown(object sender, KeyEventArgs e)
        {

        }
        bool IsMoved = false;
        private void xdlgPOS_Move(object sender, EventArgs e)
        {
            IsMoved = true;
        }
    }
}
