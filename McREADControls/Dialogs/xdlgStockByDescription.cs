using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DevExpress.Xpo;
using DevExpress.Xpo.DB;
using Enterprise.Controls.Helpers;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraEditors;

namespace Enterprise.Controls.Dialogs
{
    public partial class xdlgStockByDescription : McREAD.Utilities.xfrmBaseForm
    {
        public xdlgStockByDescription()
        {
            InitializeComponent();
            this.iOK.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
            this.RestoreLayout();
        }

        public string WhereClause
        {
            get;
            set;
        }
        public DataViewRecord StockDataViewRecord
        {
            get;
            set;
        }

        public int StockIdSelected
        {
            get;
            set;
        }

        private void gridView1_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            DataViewRecord xpDataViewRow = this.gridView1.GetFocusedRow() as DataViewRecord;
            this.StockDataViewRecord = xpDataViewRow;
            if (xpDataViewRow != null)
            {
                StockIdSelected =Convert.ToInt32(xpDataViewRow["StockId"]);
               // RaiseOnClassSelectedEvent();
            }
        }


        public void LoadData(int stockClassId)
        {
            this.xpDataViewStockByDescription1.WhereClause = "StockClassId=" + stockClassId;
            this.xpDataViewStockByDescription1.LoadData();
        }


        public void LoadData(string searchString)
        {
            this.xpDataViewStockByDescription1.WhereClause = $"Description LIKE '%{searchString}%' AND IsActive=1";
            this.xpDataViewStockByDescription1.LoadData();
        }

        private void gridView1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                this.DialogResult = DialogResult.OK;
            }
        }

        private void gridView1_DoubleClick(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
        }


        public void SaveLayout()
        {
            McREAD.Utilities.RegistryTools.SaveAllSettings(Application.CompanyName + "\\" + Application.ProductName + "\\"  + this.Name, this);

            McREAD.Utilities.CFunctions.SaveLayoutToXML(this, this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

        }
        public void RestoreLayout()
        {
            McREAD.Utilities.RegistryTools.LoadAllSettings(Application.CompanyName + "\\" + Application.ProductName + "\\"  + this.Name, this);

            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(this, this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

        }

        private void xdlgStockByDescription_OnSaveLayoutActivatedEvent(object sender, EventArgs e)
        {
            this.SaveLayout();
        }

        private void xdlgStockByDescription_OnRestoreLayoutActivatedEvent(object sender, EventArgs e)
        {
            this.RestoreLayout();
        }

        private void gridView1_PopupMenuShowing(object sender, DevExpress.XtraGrid.Views.Grid.PopupMenuShowingEventArgs e)
        {
            GridView view = sender as GridView;
            view.GridView_PopupMenuShowing(sender, e);
        }

        private void xdlgStockByDescription_OnAcceptActivatedEvent(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
        }

        private void textEditSearch_EditValueChanged(object sender, EventArgs e)
        {
            TextEdit hint = (TextEdit)sender;
            if (hint.EditValue!=null)
                if (hint.EditValue.ToString().Length >=2)
                {
                    this.LoadData(searchString: hint.EditValue.ToString());
                }
        }
    }
}
