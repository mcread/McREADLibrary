using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraPivotGrid;
using Enterprise.Controls.DerivedClasses;

namespace Enterprise.Controls.Forms.Helpers
{
    public partial class GridViewApperancesForm : Enterprise.Controls.Forms.xfrmBaseForm
    {

        string gridViewName;

        public string GridViewName
        {
            get { return gridViewName; }
            set
            {
                gridViewName = value;
            }
        }

        public GridViewApperancesForm(GridView view)
        {
            InitializeComponent();
            propertyGrid1.SelectedObject = view.Appearance;
        }
        public GridViewApperancesForm(McGridView view, bool IsPrintAppearance = false)
        {
            InitializeComponent();
            if (IsPrintAppearance)
                propertyGrid1.SelectedObject = view.AppearancePrint;
            else
                propertyGrid1.SelectedObject = view.Appearance;

        }

        public GridViewApperancesForm(PivotGridControl view, bool IsPrintAppearance = false)
        {
            InitializeComponent();
            if (IsPrintAppearance)
                propertyGrid1.SelectedObject = view.AppearancePrint;
            else
                propertyGrid1.SelectedObject = view.Appearance;
        }

        private void PivotGridAppearanceForm_OnSaveLayoutActivatedEvent(object sender, EventArgs e)
        {
            SaveLayout();
        }

        private void PivotGridAppearanceForm_OnRestoreLayoutActivatedEvent(object sender, EventArgs e)
        {
            this.RestoreLayout();
        }
        public void SaveLayout()
        {
            McREAD.Utilities.RegistryTools.SaveAllSettings(Application.CompanyName + "\\" + Application.ProductName + "\\"  + this.Name, this);

        }
        public void RestoreLayout()
        {
            McREAD.Utilities.RegistryTools.LoadAllSettings(Application.CompanyName + "\\" + Application.ProductName + "\\"  + this.Name, this);

        }

        private void PivotGridAppearanceForm_Load(object sender, EventArgs e)
        {
            this.RestoreLayout();
        }
    }
}
