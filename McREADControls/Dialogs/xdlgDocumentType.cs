using DevExpress.Xpo;
using DevExpress.XtraEditors;
using Enterprise.Types.GeneratedTypes.XPO;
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
    public partial class xdlgDocumentType : Form
    {

        public DocumentType SelectedDocumentType
        {
            get;
            set;
        }
        public xdlgDocumentType()
        {
            InitializeComponent();
        }

        private void xdlgDocumentType_Load(object sender, EventArgs e)
        {
            this.lookUpEditDocumentType.Properties.DataSource = DocumentType.GetLookUpDocumentTypes(IsVoucherOnly: true);
        }

        private void lookUpEditDocumentType_EditValueChanged(object sender, EventArgs e)
        {
            LookUpEdit sndr = sender as LookUpEdit;
            string docCode = Convert.ToString(sndr.EditValue);
            SelectedDocumentType = new Session().GetObjectByKey(typeof(DocumentType),docCode) as DocumentType;
         
        }

        private void simpleButtonSelectDocumentType_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
        }

        private void simpleButtonDiscardSelection_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
    }
}
