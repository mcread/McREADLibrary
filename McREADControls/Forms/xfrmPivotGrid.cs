using DevExpress.Xpo.DB;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Enterprise.Controls;
using DevExpress.XtraBars;
using DevExpress.XtraEditors;
using DevExpress.Xpo;
using DevExpress.LookAndFeel;
using McREAD.Utilities.Database;
using Enterprise.Controls.Helpers;

namespace Enterprise.Controls.Forms
{
    public partial class xfrmPivotGrid : Enterprise.Controls.Forms.xfrmBaseForm
    {

        public string FormName
        {
            get;
            set;
        }
        public xfrmPivotGrid()
        {
            InitializeComponent();
            if (!Enterprise.Controls.Globals.IsInDesignMode())
            {
                this.InnerPageFooter = "Printed by : " + Enterprise.Controls.Globals.LoggedPersonnel.Username;
                this.InnerPageFooterAlignment = StringAlignment.Near;
            }
        }

        public xfrmPivotGrid(string ViewName)
        {
            InitializeComponent();
            if (!Enterprise.Controls.Globals.IsInDesignMode())
            {
                this.InnerPageFooter = "Printed by : " + Enterprise.Controls.Globals.LoggedPersonnel.Username;
                this.InnerPageFooterAlignment = StringAlignment.Near;

                this.xpDataViewDataSource.ViewName = ViewName;
                this.RestoreLayout(this.Name + ViewName);
            }
        }

        private void xfrmPivotGrid_Load(object sender, EventArgs e)
        {
            if (!Enterprise.Controls.Globals.IsInDesignMode())
            {
                SelectedData tbl = McREAD.Utilities.Database.CFunctions.GetDatabaseObjects() as SelectedData;
                this.xpDataViewDatabaseObjects.LoadData(tbl);
            }
        }

        private void iViewNames_EditValueChanged(object sender, EventArgs e)
        {
            BarEditItem itm = sender as BarEditItem;
            if (itm.EditValue!=null)
            {
                McREAD.Utilities.Database.CFunctions.PopulateProperties(this.xpDataViewDataSource, McREAD.Utilities.Database.CFunctions.GetViewSchema(itm.EditValue.ToString(), sqlConn: Enterprise.Controls.Globals.DefaultSqlConnection));
                this.xpDataViewDataSource.ViewName = itm.EditValue.ToString();
                this.xpDataViewDataSource.LoadData();
            }
        }

        private void repositoryItemSearchLookUpEdit1_EditValueChanged(object sender, EventArgs e)
        {
            SearchLookUpEdit itm = sender as SearchLookUpEdit;

            if (itm.EditValue!=null)
            {
                McREAD.Utilities.Database.CFunctions.PopulateProperties(this.xpDataViewDataSource, McREAD.Utilities.Database.CFunctions.GetViewSchema(itm.EditValue.ToString(), sqlConn: Enterprise.Controls.Globals.DefaultSqlConnection));
                this.xpDataViewDataSource.ViewName = itm.EditValue.ToString();
                this.xpDataViewDataSource.LoadData();
                this.pivotGridControl1.DataSource = this.xpDataViewDataSource;
                this.pivotGridControl1.RetrieveFields();
                this.RestoreLayout(this.Name + this.xpDataViewDataSource.ViewName);
            }
        }

        private void xfrmPivotGrid_OnSaveLayoutActivatedEvent(object sender, EventArgs e)
        {
            if (FormName != null)
                this.SaveLayout(formName: FormName + (this.xpDataViewDataSource.ViewName != null ? this.xpDataViewDataSource.ViewName : ""), IsSaveToCommon: false);
            else
                this.SaveLayout(formName: this.Name + (this.xpDataViewDataSource.ViewName != null ? this.xpDataViewDataSource.ViewName : ""), IsSaveToCommon: false);

        }

        private void pivotGridControl1_PopupMenuShowing(object sender, DevExpress.XtraPivotGrid.PopupMenuShowingEventArgs e)
        {
            this.pivotGridControl1.McPivotGridControl_PopupMenuShowing(sender, e);

        }

        private void xfrmPivotGrid_OnRestoreLayoutActivatedEvent(object sender, EventArgs e)
        {
            if (FormName != null)
                this.RestoreLayout(formName: FormName + (this.xpDataViewDataSource.ViewName != null ? this.xpDataViewDataSource.ViewName : ""), IsRestoreFromCommon: false);
            else
                this.RestoreLayout(formName: this.Name + (this.xpDataViewDataSource.ViewName != null ? this.xpDataViewDataSource.ViewName : ""), IsRestoreFromCommon: false);
        }

        private void xfrmPivotGrid_OnRefreshDataActivatedEvent(object sender, EventArgs e)
        {
            strWhere = "";
            if (biStartingDate.EditValue == null)
                biStartingDate.EditValue = Convert.ToDateTime("01/01/" + DateTime.Now.Year.ToString().Trim());
            string strSQL = "SELECT " + this.xpDataViewDataSource.GetFields() + " FROM " + this.xpDataViewDataSource.ViewName;
            this.LoadData(dataView2:ref this.xpDataViewDataSource, strSQL);
        }

        private void xfrmPivotGrid_OnPrintPreviewActivatedEvent(object sender, EventArgs e)
        {
            // Check whether the GridControl can be previewed. 
            if (!this.pivotGridControl1.IsPrintingAvailable)
            {
                MessageBox.Show("The 'DevExpress.XtraPrinting' library is not found", "Error");
                return;
            }

            // Open the Preview window. 
            //gridControl1.ShowRibbonPrintPreview();
            UserLookAndFeel usr = new UserLookAndFeel(this);
            printableComponentLink0.Component = pivotGridControl1;
            printableComponentLink0.CreateDocument();
            printableComponentLink0.ShowRibbonPreview(usr);
        }

        public void SaveLayout(string formName, bool IsSaveToCommon = false)
        {
            McREAD.Utilities.CFunctions.SaveLayoutToXML(formName+this.xpDataViewDataSource.ViewName, this.pivotGridControl1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);

            McREAD.Utilities.RegistryTools.SaveAllSettings(Application.CompanyName + "\\" + Application.ProductName + "\\" + formName + this.xpDataViewDataSource.ViewName, this);

        }
        public void RestoreLayout(string formName, bool IsRestoreFromCommon=false)
        {
           this.pivotGridControl1.RestoreLayoutFromXML(name:formName + this.xpDataViewDataSource.ViewName, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);

            McREAD.Utilities.RegistryTools.LoadAllSettings(Application.CompanyName + "\\" + Application.ProductName + "\\" + formName + this.xpDataViewDataSource.ViewName, this);

        }

        private void iDataSources_EditValueChanged(object sender, EventArgs e)
        {
            this.xpDataViewDataSource.ViewName = ((BarEditItem)sender).EditValue != null ? ((BarEditItem)sender).EditValue.ToString() : null;
            if (this.xpDataViewDataSource.ViewName != null)
                this.xpDataViewDataSource.PopulateXPDataViewProperties(McREAD.Utilities.Database.CFunctions.GetViewSchema(this.xpDataViewDataSource.ViewName, sqlConn: Enterprise.Controls.Globals.DefaultSqlConnection));
        }

        private void xfrmPivotGrid_OnSaveLayoutToCommonEvent(object sender, EventArgs e)
        {
            if (FormName != null)
                this.SaveLayout(formName: FormName + this.xpDataViewDataSource.ViewName != null ? this.xpDataViewDataSource.ViewName : "", IsSaveToCommon: true);
            else
                this.SaveLayout(formName: this.Name + this.xpDataViewDataSource.ViewName != null ? this.xpDataViewDataSource.ViewName : "", IsSaveToCommon: true);

        }

        private void xfrmPivotGrid_OnRestoreLayoutFromCommonEvent(object sender, EventArgs e)
        {
            if (FormName != null)
                this.RestoreLayout(formName: FormName + this.xpDataViewDataSource.ViewName != null ? this.xpDataViewDataSource.ViewName : "", IsRestoreFromCommon: true);
            else
                this.RestoreLayout(formName: this.Name + this.xpDataViewDataSource.ViewName != null ? this.xpDataViewDataSource.ViewName : "", IsRestoreFromCommon: true);

        }

        private void pivotGridControl1_CellClick(object sender, DevExpress.XtraPivotGrid.PivotCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                // Get the data source item(s) that contribute to this cell
                var cellData = e.CreateDrillDownDataSource();

                // Iterate through the records
                for (int i = 0; i < cellData.RowCount; i++)
                {
                    object recordValue = cellData[i]["DocumentId"];
                }
            }
        }
    
    
    
    }
}
