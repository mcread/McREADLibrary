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
    public partial class dlgPropertyEditor : McREAD.Utilities.xfrmBaseForm
    {
        public dlgPropertyEditor()
        {
            InitializeComponent();
            this.RestoreLayout();
        }

        private void dlgPropertyEditor_OnSaveLayoutActivatedEvent(object sender, EventArgs e)
        {
            this.SaveLayout();
        }

        public void RestoreLayout()
        {
            McREAD.Utilities.RegistryTools.LoadAllSettings(Application.CompanyName + "\\" + Application.ProductName + "\\" + this.Name, this);
        }

        public void SaveLayout()
        {
            McREAD.Utilities.RegistryTools.SaveAllSettings(Application.CompanyName + "\\" + Application.ProductName + "\\" + this.Name, this);
        }

        private void dlgPropertyEditor_OnRestoreLayoutActivatedEvent(object sender, EventArgs e)
        {
            this.RestoreLayout();
        }

        private void dlgPropertyEditor_OnAcceptActivatedEvent(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
        }
    }
}
