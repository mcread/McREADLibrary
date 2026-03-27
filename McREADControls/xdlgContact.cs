using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using Enterprise.Types.GeneratedTypes.XPO;
using DevExpress.XtraEditors.Controls;
using DevExpress.Xpo;
using Enterprise.Controls.Helpers;
using DevExpress.XtraGrid.Views.Grid;


namespace Enterprise.Controls
{
    public partial class xdlgContacts : DevExpress.XtraEditors.XtraForm
    {
        public xdlgContacts()
        {
            InitializeComponent();
        }

        public Contact contact
        {
            get;
            set;
        }
        public ContactInfo contactInfo
        {
            get;
            set;
        }
        public Nullable<int> ContactId
        {
            get;
            set;
        }
        public string ContactName
        {
            get;
            set;
        }

        public Contact Contact
        {
            get;
            set;
        }

        public string Remarks
        {
            get;
            set;
        }

        public string ContactIdList
        {
            get;
            set;
        }

        public bool IsSetup
        {
            get;
            set;
        }
        private void xdlgContact_Load(object sender, EventArgs e)
        {
            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(this.Name + this.gridView1.Name, this.gridView1);

            if (ContactIdList == null)
                this.gridControl1.DataSource = Globals.ContactLookUp;
            else
            {
                this.gridControl1.DataSource = Contact.GetContactLookupByBranchIdAndContactIdList((int)Enterprise.Controls.Globals.DefaultBranch.BranchId, this.ContactIdList);

            }
            if (IsSetup)
            {
                this.iSelect.Enabled = true;
                this.iSearch.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                this.splitContainerControl1.PanelVisibility = SplitPanelVisibility.Panel2;
                this.checkedListBoxControl1.DataSource = Globals.ContactLookUp;
                this.checkedListBoxControl1.DisplayMember = "ContactName";
                this.checkedListBoxControl1.ValueMember = "ContactId";
                this.checkedListBoxControl1.SelectedValue = this.ContactIdList;
            }
            else
                this.splitContainerControl1.PanelVisibility = SplitPanelVisibility.Panel1;

        }

        private void lookUpEditContact_EditValueChanged(object sender, EventArgs e)
        {
            LookUpEdit lok = sender as LookUpEdit;
            if (lok.EditValue != null)
            {
                contact = null;
                contact = new Contact();

                this.ContactId = Convert.ToInt32(lok.EditValue);

                contact= contact.Load(Convert.ToInt32(lok.EditValue));
                this.ContactName = contact.FullNameWithMiddleInitial(); 

                contactInfo = new ContactInfo();
                contactInfo= contactInfo.Load(Convert.ToInt32(contact.ContactInfoId));
                //this.textEditAddress.Text = supplierAddress.Address1 + supplierAddress.Address2;
                //contact = null;
            }
      
        }

        private void gridView1_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            DataViewRecord dr = gridView1.GetRow(e.RowHandle) as DataViewRecord;
            this.ContactId = Convert.ToInt32(dr["ContactId"]);
            this.ContactName = dr["ContactName"].ToString();
            this.iSelect.Enabled = true;
            this.Contact = new Contact();
            this.Contact = this.Contact.Session.GetObjectByKey(this.Contact.ClassInfo, this.ContactId) as Contact;

            //DataRowView dr = gridView1.GetRow(e.RowHandle) as DataRowView;
            //this.ContactId = Convert.ToInt32(dr["ContactId"]);
            //this.ContactName = dr["ContactName"].ToString();
            //contact = new Contact();
            //contact  = contact.Session.GetObjectByKey(contact.ClassInfo, this.ContactId) as Contact;
            this.toolStripStatusLabel1.Text = this.ContactName;
            // this.iSelect.Enabled = true; 

        }

        private void gridView1_RowCellClick(object sender, DevExpress.XtraGrid.Views.Grid.RowCellClickEventArgs e)
        {
            DataViewRecord dr = gridView1.GetRow(e.RowHandle) as DataViewRecord;
            this.ContactId = Convert.ToInt32(dr["ContactId"]);
            this.ContactName = dr["ContactName"].ToString();
            contact = new Contact();
            contact = contact.Session.GetObjectByKey(contact.ClassInfo, this.ContactId) as Contact;
            this.toolStripStatusLabel1.Text = "Current Selection: " + this.ContactName;
            this.iSelect.Enabled = true;
        }

        private void iClose_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            McREAD.Utilities.CFunctions.SaveLayoutToXML(this.Name + this.gridView1.Name, this.gridView1);
            this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        }

        private void iSelect_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            if (IsSetup)
            {
                if (this.checkedListBoxControl1.CheckedItems.Count > 0)
                {
                    this.ContactIdList = string.Empty;
                    foreach (DataViewRecord itm in this.checkedListBoxControl1.CheckedItems)
                    {
                        this.ContactIdList += this.ContactIdList == string.Empty ? Convert.ToString(itm["ContactId"]) : (", " + Convert.ToString(itm["ContactId"]));

                    }
                }
            }
            this.DialogResult = System.Windows.Forms.DialogResult.OK;

        }

        private void gridView1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                DataViewRecord dr = gridView1.GetRow(this.gridView1.GetFocusedDataSourceRowIndex()) as DataViewRecord;
                if (dr != null)
                {
                    this.ContactId = Convert.ToInt32(dr["ContactId"]);
                    this.ContactName = dr["ContactName"].ToString();
                    contact = new Contact();
                    contact = contact.Session.GetObjectByKey(contact.ClassInfo, this.ContactId) as Contact;
                    this.toolStripStatusLabel1.Text = "Current Selection: " + this.ContactName;
                    this.iSelect.Enabled = true;

                    this.DialogResult = DialogResult.OK;
                }
            }
        }

        private void iRemarks_EditValueChanged(object sender, EventArgs e)
        {
            DevExpress.XtraBars.BarEditItem txt = sender as DevExpress.XtraBars.BarEditItem;
            if (txt.EditValue != null)
                Remarks = Convert.ToString(txt.EditValue);
        }

        private void gridView1_PopupMenuShowing(object sender, DevExpress.XtraGrid.Views.Grid.PopupMenuShowingEventArgs e)
        {
            GridView view = sender as GridView;
            view.GridView_PopupMenuShowing(sender, e);
        }

        private void iSaveLayout_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            McREAD.Utilities.CFunctions.SaveLayoutToXML(this.Name + this.gridView1.Name, this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

        }

        private void iNewContact_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            Enterprise.UI.Dialogs.xfrmContact xfrm = new UI.Dialogs.xfrmContact();
            xfrm.Tag = this.Tag;
            xfrm.ShowDialog();
            if (xfrm.DialogResult == System.Windows.Forms.DialogResult.OK)
            {
                if (xfrm.Contact != null)
                {
                    this.ContactId = Convert.ToInt32(xfrm.Contact.ContactId);
                    this.ContactName = xfrm.Contact.ContactName;
                    this.Contact = xfrm.Contact;
                    this.toolStripStatusLabel1.Text = "Selected Contact: " + this.ContactName;
                    this.iSelect.Enabled = true;
                    this.DialogResult = DialogResult.OK;
                }
            }
        }
    }
}
