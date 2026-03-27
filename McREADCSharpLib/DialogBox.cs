using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace McREAD.Utilities
{
    // Simple input dialog
    public class InputDialog : XtraForm
    {
        public string InputText => txtInput.Text;

        private readonly TextEdit txtInput = new TextEdit();

        public InputDialog(string title, string prompt)
        {
            this.Text = title;
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;

            var lblPrompt = new LabelControl { Text = prompt, Dock = DockStyle.Top };
            txtInput.Dock = DockStyle.Top;
            txtInput.Properties.NullValuePrompt = "Enter name here";

            var btnPanel = new Panel { Dock = DockStyle.Bottom, Height = 40 };
            var btnOK = new SimpleButton { Text = "OK", DialogResult = DialogResult.OK };
            var btnCancel = new SimpleButton { Text = "Cancel", DialogResult = DialogResult.Cancel };

            btnOK.Click += (s, e) => this.DialogResult = DialogResult.OK;
            btnCancel.Click += (s, e) => this.DialogResult = DialogResult.Cancel;

            btnPanel.Controls.AddRange(new Control[] { btnOK, btnCancel });
            this.Controls.AddRange(new Control[] { txtInput, lblPrompt, btnPanel });

            this.AcceptButton = btnOK;
            this.CancelButton = btnCancel;
        }
    }

    // Simple selection dialog
    public class SelectionDialog : XtraForm
    {
        public string SelectedItem => listBoxControl1.SelectedItem?.ToString();

        private readonly ListBoxControl listBoxControl1 = new ListBoxControl();

        public SelectionDialog(string title, string prompt, IEnumerable<string> items)
        {
            this.Text = title;
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;

            var lblPrompt = new LabelControl { Text = prompt, Dock = DockStyle.Top };
            listBoxControl1.Dock = DockStyle.Fill;
            listBoxControl1.Items.AddRange((object[])items);

            var btnPanel = new Panel { Dock = DockStyle.Bottom, Height = 40 };
            var btnOK = new SimpleButton { Text = "OK", DialogResult = DialogResult.OK };
            var btnCancel = new SimpleButton { Text = "Cancel", DialogResult = DialogResult.Cancel };

            btnOK.Click += (s, e) => this.DialogResult = DialogResult.OK;
            btnCancel.Click += (s, e) => this.DialogResult = DialogResult.Cancel;

            btnPanel.Controls.AddRange(new Control[] { btnOK, btnCancel });
            this.Controls.AddRange(new Control[] { listBoxControl1, lblPrompt, btnPanel });

            this.AcceptButton = btnOK;
            this.CancelButton = btnCancel;
        }
    }
}
