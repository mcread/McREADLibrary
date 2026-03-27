using DevExpress.Xpo.DB;
using DevExpress.XtraEditors;
using Enterprise.Controls.DerivedClasses;
using Enterprise.Controls.Helpers;
using McREAD.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Enterprise.Controls.Dialogs
{
    public partial class xdlgMenuItem : Enterprise.Controls.Forms.xfrmBaseForm
    {
        public xdlgMenuItem()
        {
            InitializeComponent();
        }

        private void xdlgMenuItem_Load(object sender, EventArgs e)
        {
            if (!Enterprise.Controls.Globals.IsInDesignMode())
            {
                this.imageListBoxControl1.DataSource = DevExpress.Images.ImageResourceCache.Default;
                var loadedAssemblies = AppDomain.CurrentDomain.GetAssemblies();
                List<Assembly> lst = new List<Assembly>();

                foreach (Assembly asm in loadedAssemblies)
                {
                    if (asm.FullName.Contains("Enterprise"))
                        lst.Add(asm);
                }

                this.mcSearchLookUpEditAssemblyName.Properties.DataSource = lst;
                this.mcSearchLookUpEditAssemblyName.Properties.DisplayMember = "FullName";
                //this.mcSearchLookUpEditAssemblyName.Properties.ValueMember = "GetType";

                this.mcSearchLookUpEditFunctionName.Properties.DataSource = AppDomain.CurrentDomain.GetType();
            }
        }

        private void mcSearchLookUpEditAssemblyName_EditValueChanged(object sender, EventArgs e)
        {
            McSearchLookUpEdit obj = sender as McSearchLookUpEdit;
            if (obj.EditValue!=null)
            {
                Assembly asm = (Assembly)obj.EditValue;
                Type[] types = asm.GetTypes();

                List<String> lst = new List<String>();
                foreach (Type type in types)
                {
                    if (type.FullName.Contains("xfrm"))
                        lst.Add(type.FullName);
                }

                this.mcSearchLookUpEditFunctionName.Properties.DataSource = lst;
                this.mcSearchLookUpEditFunctionName.Properties.DisplayMember = "Column";
                this.mcSearchLookUpEditFunctionName.Properties.DisplayMember = "Column";

            }
        }
        private void mcSearchLookUpEditFunctionName_EditValueChanged(object sender, EventArgs e)
        {
            McSearchLookUpEdit obj = sender as McSearchLookUpEdit;
            List<string> lst = new List<string>();        
            if (obj.EditValue != null)
            {
                Type typ = Type.GetType(obj.EditValue.ToString());
                if (typ != null)
                {
                    var methods = typ.GetMethods();
                    foreach (System.Reflection.MethodInfo method in methods)
                    {
                        string line = method.Name;
                        foreach (System.Reflection.ParameterInfo param in method.GetParameters())
                        {
                            line += " ParamName:" + param.Name.ToString();
                            line += " Type: " + param.ParameterType.ToString();
                            line += " Position: " + param.Position.ToString();
                            line += " Optional: " + param.IsOptional.ToString();
                        }

                        lst.Add(line);
                    }

                    this.mcSearchLookUpEditMethods.Properties.DataSource = lst;


                    if (typ.FullName.Contains("xfrmDataBrowser"))
                    {
                        SelectedData tbl = McREAD.Utilities.Database.CFunctions.GetDatabaseObjects() as SelectedData;
                        this.xpDataViewDataSource.LoadData(tbl);
                        this.mcSearchLookUpEditViewName.Properties.DataSource = this.xpDataViewDataSource;
                        this.layoutControlItemViewName.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                        this.layoutControlItemTitle.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                    }
                    else
                    {
                        this.layoutControlItemViewName.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                        this.layoutControlItemTitle.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                    }
                }
            }
        }

        private void mcSearchLookUpEditMethods_EditValueChanged(object sender, EventArgs e)
        {

        }

        private void xdlgMenuItem_OnSaveLayoutActivatedEvent(object sender, EventArgs e)
        {
            if (FormName != null)
                this.SaveLayout(viewName: FormName );
            else
                this.SaveLayout(viewName: this.Name );
        }

        private void xdlgMenuItem_OnRestoreLayoutActivatedEvent(object sender, EventArgs e)
        {
            if (FormName != null)
                this.RestoreLayout(viewName: FormName);
            else
                this.RestoreLayout(viewName: this.Name);
        }

        public void RestoreLayout(string viewName, bool IsRestoreFromCommon = false, string folderPath = "", string filePath = "")
        {
            McREAD.Utilities.RegistryTools.LoadAllSettings(Application.CompanyName + "\\" + Application.ProductName + "\\" + this.Name, this);
            this.mcLayoutControl1.RestoreLayoutFromXML(frm: this.Name, IsRestoreFromCommon: IsRestoreFromCommon);

        }


        public void SaveLayout(string viewName, bool IsSaveToCommon = false, string folderPath = "")
        {
            McREAD.Utilities.RegistryTools.SaveAllSettings(Application.CompanyName + "\\" + Application.ProductName + "\\" + this.Name, this);
            this.mcLayoutControl1.SaveLayoutToXML(frm: this.Name, IsSaveToCommon: IsSaveToCommon);
        }

        private void xdlgMenuItem_OnRestoreLayoutFromCommonEvent(object sender, EventArgs e)
        {
            if (FormName != null)
                this.RestoreLayout(viewName: FormName, IsRestoreFromCommon: true);
            else
                this.RestoreLayout(viewName: this.Name, IsRestoreFromCommon: true);
        }

        private void xdlgMenuItem_OnSaveLayoutToCommonEvent(object sender, EventArgs e)
        {
            if (FormName != null)
                this.SaveLayout(viewName: FormName, IsSaveToCommon: true);
            else
                this.SaveLayout(viewName: this.Name, IsSaveToCommon: true);
        }

        private void xdlgMenuItem_OnAcceptActivatedEvent(object sender, EventArgs e)
        {
            if (this.textEditButtonName!=null) 
                if (this.textEditCaption!=null)
                    if (this.mcSearchLookUpEditFunctionName.EditValue != null) 
                    {                    
                    this.DialogResult= DialogResult.OK; 
                    }
        }

        private void mcSearchLookUpEdit_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {
            SearchLookUpEdit searchLookUp = (sender as SearchLookUpEdit);
            searchLookUp.SaveGridLayout(this.Name);

        }

        private void mcSearchLookUpEdit_Popup(object sender, EventArgs e)
        {
            SearchLookUpEdit searchLookUp = (sender as SearchLookUpEdit);
            searchLookUp.RestoreGridLayout(this.Name);

        }

        private void simpleButton_Icon_Click(object sender, EventArgs e)
        {
            xdlgIcons xdlg = new xdlgIcons();
            xdlg.ShowDialog();
            if (xdlg.DialogResult == DialogResult.OK) 
            {
             
                
            }
        }
    }
}
