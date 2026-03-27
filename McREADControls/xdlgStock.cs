using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DevExpress.Xpo;
using DevExpress.XtraRichEdit.Model;
using Enterprise.Types.GeneratedTypes.XPO ;

namespace Enterprise.Controls
{
    public partial class xdlgStock : McREAD.Utilities.rfrmGridBaseForm
    {

        public bool IsDefineGenericDescriptionOnly
        {
            get;
            set;
        }

        public xdlgStock()
        {
            InitializeComponent();
           
        }



        public int StockId
        {
            get { return _StockId; }
            set
            {
                _StockId = value;
            }
        }

        public int? StockGenericDescriptionId
        {
            get;
            set;
        }
        
        private string _StockGenericDescription;
        private int _StockId;
        public Enterprise.Types.GeneratedTypes.XPO.Stock stock;

        public string StockGenericDescription
        {
            get { return _StockGenericDescription; }
            set
            {
                _StockGenericDescription = value;
            }
        }
        

        private void xdlgStock_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'enterpriseDataset.StockCategory' table. You can move, or remove it, as needed.
            this.stockCategoryTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
            this.stockCategoryTableAdapter.Fill(this.enterpriseDataset.StockCategory);
            // TODO: This line of code loads data into the 'enterpriseDataset.StockClass' table. You can move, or remove it, as needed.
            this.stockClassTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
            this.stockClassTableAdapter.Fill(this.enterpriseDataset.StockClass);
            this.iSave.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
            this.iPrintPreview.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            this.xpDataViewStockBrand.LoadData();
            this.RestoreLayout(this.Name);
        }

        public Enterprise.Types.GeneratedTypes.XPO.StockGenericDescription GenericStock
        {
            get;
            set;
        }
        private void xdlgStock_OnSaveActivatedEvent(object sender, EventArgs e)
        {
            bool isValid = true;
            if (lookUpEditStockClass.EditValue == null)
                if (string.IsNullOrEmpty(lookUpEditStockClass.EditValue.ToString()))
                {
                    MessageBox.Show(" No Stock Class Specified for " + Convert.ToString(this.textEditDescription.EditValue));
                    isValid = false;
                }


            //if (textEditDesc.EditValue == null)
            //{
            //    MessageBox.Show("Please supply PRODUCT/STOCK NAME for " + Convert.ToString(this.textEditDescription.EditValue));
            //    isValid = false;
            //}
            if (this.lookUpEditUoM.EditValue == null)
            {
                MessageBox.Show(" No Unit Of Measure Supplied for " + Convert.ToString(this.textEditDescription.EditValue));
                isValid = false;
            }

            if (isValid)
            {
                if (IsDefineGenericDescriptionOnly)
                {
                    // Enterprise.Types.GeneratedTypes.XPO.StockGenericDescription genericStock = new Types.GeneratedTypes.XPO.StockGenericDescription();
                    GenericStock = new Types.GeneratedTypes.XPO.StockGenericDescription();
                    GenericStock.StockClassId = Convert.ToInt32(lookUpEditStockClass.EditValue);
                    if (lookUpEditStockBrand.EditValue != null)
                        if (!string.IsNullOrEmpty(lookUpEditStockBrand.EditValue.ToString()))
                            GenericStock.StockBrandId = Convert.ToInt32(lookUpEditStockBrand.EditValue);

                    if (textEditStockModel.EditValue != null)
                        if (!string.IsNullOrEmpty(textEditStockModel.EditValue.ToString()))
                            GenericStock.StockModel = textEditStockModel.EditValue.ToString();

                    GenericStock.StockCategoryId = Convert.ToInt32(lookUpEditStockCategory.EditValue);
                    if (GenericStock.StockCategoryId == 0)
                        GenericStock.StockCategoryId = null;

                    if (textEditSpecs.EditValue != null)
                        GenericStock.Specs = textEditSpecs.EditValue.ToString();
                    if (this.lookUpEditUoM.EditValue != null)
                        GenericStock.UnitOfMeasure = this.lookUpEditUoM.EditValue.ToString();

                    // if (this.textEditDesc.EditValue != null)
                    GenericStock.Description = this.textEditDescription.EditValue.ToString();

                    GenericStock.IsActive = true;
                    // stock.PartNumber = 
                    GenericStock.Save();
                    GenericStock.Reload();

                    this.DialogResult = System.Windows.Forms.DialogResult.OK;

                }
                else
                {
                    if (lookUpEditStockClass.EditValue != null)
                    {
                        stock = new Types.GeneratedTypes.XPO.Stock();
                        stock.StockClassId = Convert.ToInt32(lookUpEditStockClass.EditValue);
                        if (lookUpEditStockBrand.EditValue != null)
                            if (!string.IsNullOrEmpty(lookUpEditStockBrand.EditValue.ToString()))
                                stock.StockBrandId = Convert.ToInt32(lookUpEditStockBrand.EditValue);




                        if (textEditStockModel.EditValue != null)
                            if (!string.IsNullOrEmpty(textEditStockModel.EditValue.ToString()))
                                stock.StockModel = textEditStockModel.EditValue.ToString();
                        if (lookUpEditStockCategory.EditValue != null)
                            stock.StockCategoryId = Convert.ToInt32(lookUpEditStockCategory.EditValue);
                        if (textEditSpecs.EditValue != null)
                            stock.Specs = textEditSpecs.EditValue.ToString();
                        if (textEditPartNumber.EditValue != null)
                            stock.PartNumber = textEditPartNumber.EditValue.ToString();

                        stock.IsActive = true;
                        stock.IsForSale = true;

                        stock.IsItemTracked = this.checkEditIsSerialized.Checked;
                        stock.Description = this.textEditDescription.EditValue.ToString();
                        stock.UnitOfMeasure = this.lookUpEditUoM.EditValue.ToString();
                        stock.CostingMethod = "Average";
                        stock.InventoryAccountId = Enterprise.Controls.Globals.CompanyAccountSetup.MerchandiseInventoryId;
                        stock.SalesAccountId = Enterprise.Controls.Globals.CompanyAccountSetup.SalesOfStockId;
                        stock.CostOfSalesAccountId = Enterprise.Controls.Globals.CompanyAccountSetup.CostOfGoodsSoldId;
                        stock.ARSalesAccountId = Enterprise.Controls.Globals.CompanyAccountSetup.AccountsReceivableTradeId;

                        if (stock.Description != null || stock.UnitOfMeasure != null)
                        {
                            Package pack = new Package();
                            pack = pack.GetByUnitOfMeasureAndContents(stock.UnitOfMeasure, 1, true);

                            stock.PackageId = pack.PackageId;
                            stock.Save();
                            stock.Reload();
                            this.StockId = stock.StockId;
                            if (stock.StockClassId != null && stock.StockBrandId != null)
                            {
                                StockClassBrand.AddIfNotExist((int)stock.StockClassId, (int)stock.StockBrandId);
                            }

                            this.DialogResult = System.Windows.Forms.DialogResult.OK;
                        }
                        else
                            MessageBox.Show("Entries not filled");
                    }
                }
            }
        }


        private string GetStockDescr()
        {

            string strClass = "";
            string strCat = "";
            string strBrand = "";
            string strModel = "";
            string strSpecs = "";

            if (lookUpEditStockClass.Text.Length > 0)
            {
                strClass = lookUpEditStockClass.Text.Trim();
            }
            if (lookUpEditStockCategory.Text.Length > 0)
            {
                strCat = ", " + lookUpEditStockCategory.Text.Trim();
            }             
            if (textEditSpecs.Text.Length > 0)
                strSpecs = ", " + textEditSpecs.Text.Trim();

            //textEditDesc.EditValue = strClass + strCat;
            if (lookUpEditStockBrand.Text.Length > 0)
            {
                strBrand =", "+ lookUpEditStockBrand.Text.Trim();
            }
    if (textEditStockModel.Text.Length > 0)
            {
                strModel =" " + textEditStockModel.Text.Trim();
            }
            if (textEditDesc.EditValue != null)
            {
                if (!string.IsNullOrEmpty(textEditDesc.EditValue.ToString().Trim()))
                    StockGenericDescription = textEditDesc.EditValue.ToString() +strBrand + strModel + strSpecs;
               else
                StockGenericDescription = strClass + strCat + strBrand + strModel + strSpecs;
      }
            else
                StockGenericDescription = strClass + strCat + strBrand + strModel + strSpecs;

            this.textEditDescription.EditValue = StockGenericDescription;

            
            return StockGenericDescription;

        }
        private void lookUpEditStockClass_EditValueChanged(object sender, EventArgs e)
        {
            GetStockDescr();    
        }

        private void textEditSpecs_EditValueChanged(object sender, EventArgs e)
        {
            GetStockDescr();
        }

        private void textEditDescription_EditValueChanged(object sender, EventArgs e)
        {
           // GetStockDescr();
        }

        private void lookUpEditStockCategory_EditValueChanged(object sender, EventArgs e)
        {
          GetStockDescr();
        }

        private void lookUpEditStockClass_Properties_GetNotInListValue(object sender, DevExpress.XtraEditors.Controls.GetNotInListValueEventArgs e)
        {
            MessageBox.Show(e.Value.ToString());
        }

        private void iNewClass_Click(object sender, EventArgs e)
        {

          }


        private void lookUpEditStockClass_AddNewValue(object sender, DevExpress.XtraEditors.Controls.AddNewValueEventArgs e)
        {
            StockClass stockClass = new StockClass();
            //stockClass = stockClass.Load(Convert.ToInt32(this.stockGenericDescription.StockClassId));
            string newName = Microsoft.VisualBasic.Interaction.InputBox("New stock Class ", "New Class Name");
            if (newName.Length > 0)
            {
                stockClass = stockClass.AddIfNotExist(newName);
                this.stockClassTableAdapter.Fill(this.enterpriseDataset.StockClass);
                this.lookUpEditStockClass.EditValue = stockClass.StockClassId;
                this.lookUpEditStockClass.Text = stockClass.ClassName;
                e.NewValue = stockClass.StockClassId;
            }
        }

        private void lookUpEditStockCategory_Properties_AddNewValue(object sender, DevExpress.XtraEditors.Controls.AddNewValueEventArgs e)
        {
            StockCategory stockCategory = new StockCategory();
            //stockCategory = stockCategory.Load(Convert.ToInt32(this.stockGenericDescription.StockCategoryId));
            string newName = Microsoft.VisualBasic.Interaction.InputBox("New stock Category ", "New Category Name");
          
            if (newName.Length > 0) 
            {
                stockCategory = stockCategory.AddIfNotExist(newName);
                this.stockCategoryTableAdapter.Fill(this.enterpriseDataset.StockCategory);
                this.lookUpEditStockCategory.EditValue = stockCategory.StockCategoryId;
                this.lookUpEditStockCategory.Text = stockCategory.CategoryName;
                e.NewValue = stockCategory.StockCategoryId;
            }
        }

        private void xdlgStock_OnSaveLayoutActivatedEvent(object sender, EventArgs e)
        {
            this.SaveLayout(this.Name);
        }

        public void RestoreLayout(string frmName, bool IsRestoreFromCommon = false)
        {
            if (IsDefineGenericDescriptionOnly)
            {
                McREAD.Utilities.RegistryTools.LoadAllSettings(Application.CompanyName + "\\" + Application.ProductName + "\\" + this.Name, this);

                McREAD.Utilities.CFunctions.RestoreLayoutFromXML(frmName+"Generic", ref this.layoutControl1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
            }
            else
            {
                McREAD.Utilities.RegistryTools.LoadAllSettings(Application.CompanyName + "\\" + Application.ProductName + "\\" + this.Name, this);

                McREAD.Utilities.CFunctions.RestoreLayoutFromXML(frmName, ref this.layoutControl1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);

            }
        }

        public void SaveLayout(string frmName, bool IsSaveToCommon = false)
        {
            if (IsDefineGenericDescriptionOnly)
            {
                McREAD.Utilities.RegistryTools.SaveAllSettings(Application.CompanyName + "\\" + Application.ProductName + "\\" + this.Name, this);

                McREAD.Utilities.CFunctions.SaveLayoutToXML(frmName+"Generic", this.layoutControl1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
            }
            else
            {
                McREAD.Utilities.RegistryTools.SaveAllSettings(Application.CompanyName + "\\" + Application.ProductName + "\\" + this.Name, this);

                McREAD.Utilities.CFunctions.SaveLayoutToXML(frmName, this.layoutControl1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);


            }
        }

        private void textEditDesc_Leave(object sender, EventArgs e)
        {
            GetStockDescr();
        }

        private void xdlgStock_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F2)
            {
                // bool  IsShowStockInventory = true;
                var strInnerJoin = " INNER JOIN Stock ON StockClass.StockClassId=Stock.StockClassId ";
                strInnerJoin += " INNER JOIN StockInventory ON Stock.StockId=StockInventory.StockId ";

                var strWhere = " WHERE StockInventory.WarehouseId=" + Enterprise.Controls.Globals.DefaultBranch.WarehouseId;
                ShowStockClass(strInnerJoin: strInnerJoin, strWhere: strWhere);
                // ShowStockClass();
            }
        }

        public void ShowStockClass(string strInnerJoin = null, string strWhere = null)
        {
            //strWhere += strWhere != null ? " AND " : " WHERE " + " IsActive=1";            strWhere += strWhere!=null ? " AND  StockClass.IsActive=1": " WHERE StockClass.IsActive=1";
            strWhere += strWhere != null ? " AND  StockClass.IsActive=1" : " WHERE StockClass.IsActive=1";

            Enterprise.Controls.Dialogs.xdlgStockClass dlg = new Controls.Dialogs.xdlgStockClass();
            dlg.strInnerJoin = strInnerJoin;
            dlg.strWhere = strWhere;
            dlg.LoadData();
            dlg.ShowDialog();
            if (dlg.DialogResult == DialogResult.OK)
            {
                lookUpEditStockClass.EditValue = dlg.StockClassId;

            //    Enterprise.Controls.Dialogs.xdlgStockInventoryView xdlg = new Controls.Dialogs.xdlgStockInventoryView();
            //    xdlg.WhereClause = " WarehouseId=" + Enterprise.Controls.Globals.DefaultBranch.WarehouseId;
            //    xdlg.LoadData(dlg.StockClassId);
            //    xdlg.ShowDialog();
            //    if (xdlg.DialogResult == DialogResult.OK)
            //    {
            //       // GetStockOutDetails(Convert.ToInt32(xdlg.StockInventoryIdSelected));

            //    }
            }

        }

        private void lookUpEditStockBrand_EditValueChanged(object sender, EventArgs e)
        {
            GetStockDescr();
        }

        private void lookUpEditStockBrand_AddNewValue(object sender, DevExpress.XtraEditors.Controls.AddNewValueEventArgs e)
        {
            Brand Brand = new Brand();
            //Brand = Brand.Load(Convert.ToInt32(this.stockGenericDescription.BrandId));
            string newName = Microsoft.VisualBasic.Interaction.InputBox("New Brand Name ", "New Brand Name");
            if (newName.Length > 0)
            {
                Brand = Brand.AddIfNotExist(newName);
                xpDataViewStockBrand.LoadData();
             
             
                e.NewValue = Brand.BrandId;
            }
        }

        private void textEditStockModel_EditValueChanged(object sender, EventArgs e)
        {
            GetStockDescr();
        }
    }
}
