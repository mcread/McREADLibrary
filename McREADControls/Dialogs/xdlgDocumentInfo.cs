using DevExpress.Xpo;
using Enterprise.Types.Generated.XPO.Database;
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
    public partial class xdlgDocumentInfo : Enterprise.Controls.Forms.xfrmBaseForm
    {


        public DocumentInfoView DocumentInfo
        {
            get;
            set;
        }

        public DataViewRecord focusedRow { get; private set; }

        public xdlgDocumentInfo()
        {
            InitializeComponent();
            this.iPrintPreview.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            this.iOK.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
            this.iOK.Enabled = false;
            this.iRefresh.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
        }

        private void SetFocusedRow()
        {
            focusedRow = this.mcGridView1.GetFocusedRow() as DataViewRecord; //drv = this.voucherHeaderViewBindingSource.Current as DataRowView;
            if (focusedRow == null)
            {
                focusedRow = this.mcGridView1.GetFocusedRow() as DataViewRecord; //drv = this.voucherHeaderViewBindingSource.Current as DataRowView;
               
            }
            if (focusedRow != null)
            {
             //   this.DocumentInfo = VoucherHeader.GetByVoucherId(Convert.ToInt32(focusedRow["VoucherId"]));
                this.iOK.Enabled = true;
            }
        }

        private void mcGridView1_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            SetFocusedRow();
        }

        private void xdlgVoucherHeader_OnAcceptActivatedEvent(object sender, EventArgs e)
        {
           // this.VoucherHeaderInfo = VoucherHeaderView.GetByDocumentId(Convert.ToInt32(focusedRow["DocumentId"]));
            this.DocumentInfo = DocumentInfoView.GetByDocumentId(Convert.ToInt32(focusedRow["DocumentId"]));

            this.DialogResult = DialogResult.OK;
        }



        public void RestoreLayout(string formName)
        {
            McREAD.Utilities.RegistryTools.LoadAllSettings(Application.CompanyName + "\\" + Application.ProductName + "\\" + this.Name, this);

            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(formName, this.mcGridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            McREAD.Utilities.CFunctions.RestoreAppearanceLayoutFromXML(formName, this.mcGridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            McREAD.Utilities.CFunctions.RestorePrintAppearanceLayoutFromXML(formName, this.mcGridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

        }

        public void SaveLayout(string formName)
        {
            McREAD.Utilities.RegistryTools.SaveAllSettings(Application.CompanyName + "\\" + Application.ProductName + "\\" + formName, this);

            McREAD.Utilities.CFunctions.SaveLayoutToXML(formName, this.mcGridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            McREAD.Utilities.CFunctions.SaveAppearanceLayoutToXML(formName, this.mcGridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            McREAD.Utilities.CFunctions.SavePrintAppearanceLayoutToXML(formName, this.mcGridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

        }

        private void xdlgVoucherHeader_OnSaveLayoutActivatedEvent(object sender, EventArgs e)
        {
            this.SaveLayout(this.Name);
        }

        private void xdlgVoucherHeader_OnRestoreLayoutActivatedEvent(object sender, EventArgs e)
        {
            this.RestoreLayout(this.Name);
        }

        private void xdlgVoucherHeader_Load(object sender, EventArgs e)
        {
            RefreshData();

        }
        public string strWhereClause
        {
            get;
            set;
        }

        private void RefreshData()
        {
            if (!Enterprise.Controls.Globals.IsInDesignMode())
            {
                ShowWaitForm();
              
                string strSQL = "SELECT " + McREAD.Utilities.MoreFunctions.GetFields(this.xpDataViewDocumentInfo) + " FROM DocumentInfoView";
                if (strWhereClause != null)
                    strSQL += " WHERE " + strWhereClause;


                if (strRange != "")
                    strWhereClause += strRange;

                var viewData = new Session().ExecuteQuery(strSQL);
                this.xpDataViewDocumentInfo.LoadData(viewData);

                CloseWaitForm();
            }
        }



        private void xdlgVoucherHeader_OnRefreshDataActivatedEvent(object sender, EventArgs e)
        {
            RefreshData();
        }

        private void mcGridControl1_Click(object sender, EventArgs e)
        {

        }
    }
}
