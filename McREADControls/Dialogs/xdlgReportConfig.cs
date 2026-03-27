 using DevExpress.XtraGrid.Design;
using Enterprise.Controls.Helpers;
using Enterprise.Types.Generated.XPO.Enterprise;
using Microsoft.Office.Interop.Excel;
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
    public partial class xdlgReportConfig : Enterprise.Controls.Forms.xfrmBaseForm
    {

        public ReportConfig SelectedReportConfig
        {
            get;
            set;
        }      

        public object baseObject
        {
            get;
            set;
        }

        public string ParentFormName
        {
            get;
            set;
        }
        public xdlgReportConfig()
        {
            InitializeComponent();
        }

        public void LoadControls()
        {
            if (SelectedReportConfig != null)
            {
                textEditReportTitle.EditValue = SelectedReportConfig.ReportTitle;
                textEditSubHeading.EditValue= SelectedReportConfig.ReportSubHeading;
                textEditRemarks.EditValue = SelectedReportConfig.Remarks;
                checkEditIsDefault.Checked = SelectedReportConfig.IsDefault;
                checkEditIsActive.Checked = SelectedReportConfig.IsActive;  
            }
        }

        private void xdlgReportConfig_OnSaveLayoutActivatedEvent(object sender, EventArgs e)
        {

        }

        private void xdlgReportConfig_OnSaveActivatedEvent(object sender, EventArgs e)
        {
            if (textEditReportTitle.EditValue != null)
            {
                if (SelectedReportConfig == null)
                {
                    SelectedReportConfig = new ReportConfig();
                    SelectedReportConfig.IsActive = true;
                }

                SelectedReportConfig.ReportTitle = textEditReportTitle.EditValue.ToString();

                if (textEditSubHeading.EditValue != null)
                    SelectedReportConfig.ReportSubHeading = textEditSubHeading.EditValue.ToString();

                if (textEditRemarks.EditValue != null)
                    SelectedReportConfig.Remarks = textEditRemarks.EditValue.ToString();

                SelectedReportConfig.IsDefault = checkEditIsDefault.Checked;
                SelectedReportConfig.IsActive = checkEditIsActive.Checked;
                SelectedReportConfig.ParentForm = this.ParentFormName;
                SelectedReportConfig.ControlType = this.baseObject.ToString();
                //string   filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + ((HomeFolder != string.Empty ? HomeFolder.Trim() : string.Empty) + "\\") + Application.ProductName + "\\xml\\grid\\" + name.ToString() + viewName.ToString() + ".xml";
                SelectedReportConfig.Save();
                SelectedReportConfig.Reload();

                var testVar = ((Control)this.baseObject).SaveLayout(name: SelectedReportConfig.ControlType + SelectedReportConfig.ReportConfigId.ToString(), isSaveToCommon: checkEditIsSaveToCommon.Checked);
                SelectedReportConfig.XMLPath = ((Control)this.baseObject).SaveLayout(name: SelectedReportConfig.ControlType + SelectedReportConfig.ReportConfigId.ToString(), isSaveToCommon: checkEditIsSaveToCommon.Checked).ToString();

                SelectedReportConfig.Save();
                SelectedReportConfig.Reload();

            }
        }
    }
}
