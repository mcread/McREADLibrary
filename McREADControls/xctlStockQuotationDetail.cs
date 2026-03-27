using System;
using System.Collections.Generic;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using xp=Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.GeneratedTypes;
//using DB = Enterprise.DB;
using McREAD.Utilities;
using Microsoft.VisualBasic.FileIO;
using DevExpress.Xpo ;
using Enterprise.Types.GeneratedTypes.XPO;

namespace Enterprise.Controls
{
    public partial class xctlStockQuotationDetail : DevExpress.XtraEditors.XtraUserControl
    {
        private bool _HasPQItems=false;
        xp.StockQuotation stockQuotation;
  
        //Stock stock=null;

 //private xp.StockClassBrand stockClassBrand;
        //private xp.Brand stockBrand;
        private xp.Brand brandName;
        private xp.StockClass stockClass=null;
        private xp.StockGenericDescription stockGenericDescription;
        private xp.Package package;
        private List<xp.Package> _PackageList;
        public List<xp.Package> PackageList
        {
            get { return _PackageList; }
            set { _PackageList = value; }
        }
        
        private int _TransactionId;
        public int TransactionId
        {
            get { return _TransactionId; }
            set
            {
                _TransactionId = value;
            }
        }


        public bool HasPQItems
        {
            get { return _HasPQItems; }
            set
            {
                _HasPQItems = value;
            }
        }
        

        public xctlStockQuotationDetail()
        {
            InitializeComponent();
        }
        private void stockTransactionDetailBindingSource_CurrentItemChanged(object sender, EventArgs e)
        {
            DataRowView dr = this.stockTransactionDetailBindingSource.Current as DataRowView;
            if (dr != null)
            {

                if (!Convert.IsDBNull(dr["UnitCost"]) && !Convert.IsDBNull(dr["Quantity"]))
                {
                    dr["TotalCost"] = Math.Round(Convert.ToDecimal(dr["Quantity"]) * Convert.ToDecimal(dr["UnitCost"]), 2);
                }
            }
        }

        private void repositoryItemLookUpEdit1_ProcessNewValue(object sender, DevExpress.XtraEditors.Controls.ProcessNewValueEventArgs e)
        {

            DataRowView dr = this.stockTransactionDetailBindingSource.Current as DataRowView;
            if (dr != null)
            {
               DataRowView sdr = this.stockInventoryLookUpBindingSource.Current as DataRowView;
                // DataRowView sdr = this.stockViewByDescriptionBindingSource.Current as DataRowView; 

                if (!Convert.IsDBNull(dr["UnitCost"]) && !Convert.IsDBNull(dr["Quantity"]))
                {
                    dr["TotalCost"] = Math.Round(Convert.ToDecimal(dr["Quantity"]) * Convert.ToDecimal(dr["UnitCost"]), 2);
                }
            }

        }

        public void SaveToQuotation(Int32 priceQuotationID)
        {
            foreach (DataRowView drStock in this.stockTransactionDetailBindingSource)
            {
                if (!Convert.IsDBNull(drStock["IsSelected"]))
                    if (Convert.ToBoolean(drStock["IsSelected"]))
                    {
                        //Get stock definition details 
                        stockQuotation = new xp.StockQuotation();
                        if (!Convert.IsDBNull(drStock["StockQuotationId"]))
                        {
                            stockQuotation = stockQuotation.Session.GetObjectByKey(stockQuotation.ClassInfo, Convert.ToInt32(drStock["StockQuotationId"])) as xp.StockQuotation;
                        }
                        else
                        {
                            stockQuotation.PurchaseRequestDetailId = Convert.ToInt32(drStock["PurchaseRequestDetailId"]);
                            stockQuotation.PriceQuotationId = priceQuotationID;
                        }

                        if (!Convert.IsDBNull(drStock["StockGenericDescriptionId"]))
                            stockQuotation.StockGenericDescriptionId = Convert.ToInt32(drStock["StockGenericDescriptionId"]);
                        if (!Convert.IsDBNull(drStock["StockId"]))
                            stockQuotation.StockId = Convert.ToInt32(drStock["StockId"]);

                        stockQuotation.UnitOfMeasure = Convert.ToString(drStock["UnitOfMeasure"]);


                        if (!Convert.IsDBNull(drStock["BrandId"]))
                            stockQuotation.StockBrandId = Convert.ToInt32(drStock["BrandId"]);
                        if (!Convert.IsDBNull(drStock["StockId"]))
                            stockQuotation.StockId = Convert.ToInt32(drStock["StockId"]);
                        if (!Convert.IsDBNull(drStock["PackageId"]))
                            stockQuotation.PackageId = Convert.ToInt32(drStock["PackageId"]);
                        if (!Convert.IsDBNull(drStock["UnitCost"]))
                            stockQuotation.UnitCost = Convert.ToDecimal(drStock["UnitCost"]);
                        if (!Convert.IsDBNull(drStock["PackedQty"]))
                            stockQuotation.PackedQty = Convert.ToInt32(drStock["PackedQty"]);
                        if (!Convert.IsDBNull(drStock["PackedUnitCost"]))
                            stockQuotation.PackedUnitCost = Convert.ToDecimal(drStock["PackedUnitCost"]);
                        if (!Convert.IsDBNull(drStock["PackedTotalCost"]))
                            stockQuotation.PackedTotalCost = Convert.ToDecimal(drStock["PackedTotalCost"]);

                        stockQuotation.IsStockAvailable = true;
                        stockQuotation.Save();
                        drStock["StockQuotationId"] = stockQuotation.StockQuotationId;

                        //stock = null;
                    }

            }
        }

        private void repositoryItemLookUpEdit2_EditValueChanged(object sender, EventArgs e)
        {
            List<xp.Package> packList = new List<xp.Package>();
            LookUpEdit lokup = sender as LookUpEdit;
            foreach (xp.Package item in this.PackageList )
            {
            	if (item.StockPackageType==lokup.Text)
                {
                    packList.Add(item);
                }
            }
            this.packageBindingSource.DataSource = packList;
        }

        private void repositoryItemCalcEditQty_ValueChanged(object sender, EventArgs e)
        {
            CalcEdit calc = sender as CalcEdit;
            DataRowView drTrans = this.stockTransactionDetailBindingSource.Current as DataRowView;
            if (drTrans != null)
            {
                if (!Convert.IsDBNull(drTrans["UnitCost"]))
                {
                    drTrans["TotalCost"] = Convert.ToDecimal(drTrans["UnitCost"]) * Convert.ToDecimal(calc.Value);
                }
            }

        }

        private void repositoryItemCalcEditUnitCost_ValueChanged(object sender, EventArgs e)
        {
           
        }

        private void xctlStockTransactionDetail_Load(object sender, EventArgs e)
        {
            if (!Enterprise.Controls.Globals.IsInDesignMode())
            {
                this.stockInventoryLookUpTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                this.packageTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                this.packageTypeTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                this.stockGenericDescriptionViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                this.brandTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                this.measurementUnitTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                this.stockClassBrandViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                this.pRStockDetailsByGenericDescriptionViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
                this.stockQuotationViewTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;

                this.stockInventoryLookUpTableAdapter.Fill(this.enterpriseDataset.StockInventoryLookUp);
                this.packageTableAdapter.Fill(this.enterpriseDataset.Package);
                this.packageTypeTableAdapter.Fill(this.enterpriseDataset.PackageType);
                this.stockGenericDescriptionViewTableAdapter.Fill(this.enterpriseDataset.StockGenericDescriptionView);
                this.brandTableAdapter.Fill(this.enterpriseDataset.Brand);
                this.measurementUnitTableAdapter.Fill(this.enterpriseDataset.MeasurementUnit);
            }
         
        }
        public void GetPRStockDetails(Int32 purchaseRequestId)
        {
         
            this.pRStockDetailsByGenericDescriptionViewTableAdapter.FillByPurchaseRequestId(this.enterpriseDataset.PRStockDetailsByGenericDescriptionView, purchaseRequestId);
            this.enterpriseDataset.StockTransactionDetail.Rows.Clear();
            int num = 0;
            foreach (DataRowView dr in this.pRStockGenericDescriptionBindingSource)

            {
                num++;
                 DataRow drs = this.enterpriseDataset.StockTransactionDetail.NewStockTransactionDetailRow();
               xp.Stock stock = null;
                if (!Convert.IsDBNull(dr["StockId"]))
                {
                    stock = xp.Stock.GetByStockId(Convert.ToInt32(dr["StockId"]));
                    if (stock != null)
                    {
                        drs["StockId"] = Convert.ToInt32(dr["StockId"]);
                        drs["Description"] = Convert.ToString(stock.Description);
                        drs["UnitOfMeasure"] = Convert.ToString(stock.UnitOfMeasure);
                    }
                }

                if (!Convert.IsDBNull(dr["StockGenericDescriptionId"]))
                {
                    if (Convert.ToInt32(dr["StockGenericDescriptionId"]) > 0)
                    {
                        drs["StockGenericDescriptionId"] = Convert.ToInt32(dr["StockGenericDescriptionId"]);

                        if (Enterprise.Controls.Globals.StockNamingConventionPrefix != null)
                            drs["Description"] = Convert.ToString(dr["StockGenericDescriptionBy" + Enterprise.Controls.Globals.StockNamingConventionPrefix.Trim()]);
                        else
                            drs["Description"] = Convert.ToString(dr["StockGenericDescription"]);
                    }
                }
                drs["UnitOfMeasure"] = Convert.ToString(dr["UnitOfMeasure"]);

                drs["Quantity"] = Convert.ToDecimal(dr["Quantity"]);
                drs["PurchaseRequestDetailId"] = dr["PurchaseRequestDetailId"];
                drs["OrderNumber"] = num;
                this.enterpriseDataset.StockTransactionDetail.Rows.Add(drs);
            }


        }
        public void GetPQStockDetails(Int32 priceQuotationId)
        {
          
            this.stockQuotationViewTableAdapter.FillByPriceQuotationId(this.enterpriseDataset.StockQuotationView, priceQuotationId);
            this.enterpriseDataset.StockTransactionDetail.Rows.Clear();
            int num = 0;
            foreach (DataRowView dr in this.stockQuotationViewBindingSource)
            {
                num++;
                DataRow drs = this.enterpriseDataset.StockTransactionDetail.NewStockTransactionDetailRow();
                xp.Stock stock = null;
                if (!Convert.IsDBNull(dr["StockId"]))
                {
                    stock = xp.Stock.GetByStockId(Convert.ToInt32(dr["StockId"]));
                    if (stock != null)
                    {
                        drs["Description"] = Convert.ToString(stock.Description);
                        drs["StockId"] = stock.StockId;
                        drs["UnitOfMeasure"] = stock.UnitOfMeasure;
                    }
                }
                drs["OrderNumber"] = num;
                drs["StockQuotationId"] = dr["StockQuotationId"];
                drs["BrandId"] = Convert.ToInt32(dr["StockBrandId"]);
                drs["Quantity"] = Convert.ToDecimal(dr["Quantity"]);
                drs["PackedQty"] = Convert.ToDecimal(dr["PackedQty"]);
                if (!Convert.IsDBNull(dr["StockGenericDescriptionId"]))
                {
                    if (Convert.ToInt32(dr["StockGenericDescriptionId"]) > 0)
                    {
                        drs["StockGenericDescriptionId"] = Convert.ToInt32(dr["StockGenericDescriptionId"]);
                        if (Globals.StockNamingConventionPrefix != null)
                            drs["Description"] = dr["StockGenericDescriptionBy" + Globals.StockNamingConventionPrefix.Trim()];
                        else
                            drs["Description"] = dr["StockGenericDescription"];
                    }
                }
                drs["PackageId"] = Convert.ToInt32(dr["PackageId"]);
                if (!Convert.IsDBNull(dr["PackageId"]))
                    if (Convert.ToInt32(dr["PackageId"]) > 0)
                    {
                        package = new xp.Package();
                        package = package.Load(Convert.ToInt32(dr["PackageId"]));
                        drs["StockPackageType"] = package.StockPackageType;
                    }
                drs["UnitCost"] = Convert.ToDecimal(dr["UnitCost"]);
                drs["PackedUnitCost"] = Convert.ToDecimal(dr["PackedUnitCost"]);
                drs["PackedTotalCost"] = Convert.ToDecimal(dr["PackedTotalCost"]);
                drs["TotalCost"] = Convert.ToDecimal(dr["PackedTotalCost"]);
                this.enterpriseDataset.StockTransactionDetail.Rows.Add(drs);
            }
        }

        public void RestoreLayout(string frmName)
        {
            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(this.Name, this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            McREAD.Utilities.CFunctions.RestoreAppearanceLayoutFromXML(frmName + this.Name, this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            McREAD.Utilities.CFunctions.RestorePrintAppearanceLayoutFromXML(frmName + this.Name, this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
        }

        public void SaveLayout(string name)
        {
            this.gridView1.FindFilterText = null;
            McREAD.Utilities.CFunctions.SaveLayoutToXML(name + this.Name, this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            McREAD.Utilities.CFunctions.SaveAppearanceLayoutToXML(name + this.Name, this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            McREAD.Utilities.CFunctions.SavePrintAppearanceLayoutToXML(name + this.Name, this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

        }

        public void ImportCSV()
        {
            TextFieldParser importFile;
            String[] currentRow;
            String[] fieldName;
            importFile = McREAD.Utilities.VBFunctions.GetCSVFile();
            fieldName = importFile.ReadFields();
            Int16 i=0;
            while (!(importFile.EndOfData))
            {
                currentRow = importFile.ReadFields();
                DataRow dr;
                i++;
                dr = this.enterpriseDataset.StockTransactionDetail.NewRow();
                dr[fieldName[0]] = i;
                dr[fieldName[1]] = Convert.ToInt32(currentRow[0]);
                dr[fieldName[11]] = Convert.ToDecimal(currentRow[1]);
                dr[fieldName[12]] = Convert.ToDecimal(currentRow[2]);
                dr[fieldName[13]] = Convert.ToDecimal(dr[fieldName[11]]) * Convert.ToDecimal(dr[fieldName[12]]);
                dr[fieldName[16]] = currentRow[4];
                this.enterpriseDataset.StockTransactionDetail.Rows.Add(dr);
            }
            this.enterpriseDataset.StockTransactionDetail.AcceptChanges();

            importFile = null;
            fieldName = null;
        }

        private void repositoryItemLookUpEditPackageType_EditValueChanged(object sender, EventArgs e)
        {

            this.packageTableAdapter.Connection = Enterprise.Controls.Globals.DefaultSqlConnection;
            LookUpEdit lokup = sender as LookUpEdit;
            this.packageTableAdapter.FillByPackageType(this.enterpriseDataset.Package, Convert.ToString(lokup.EditValue));
            if (this.enterpriseDataset.Package.Rows.Count == 1)
            {
                DataRowView drTrans = this.stockTransactionDetailBindingSource.Current as DataRowView;
                DataRow dr = this.enterpriseDataset.Package.Rows[0];
                drTrans["PackageId"] = dr["PackageId"];
            }
            this.colPackageId.OptionsColumn.AllowFocus = true;

        }

        //private void repositoryItemSpinEditPackedQty_EditValueChanged(object sender, EventArgs e)
        //{

        //}

        private void repositoryItemLookUpEditPackage_EditValueChanged(object sender, EventArgs e)
        {
            LookUpEdit lokup = sender as LookUpEdit;
            DataRowView drTrans = this.stockTransactionDetailBindingSource.Current as DataRowView;
            package = new xp.Package();
            package=package.Load(Convert.ToInt32(lokup.EditValue));
            drTrans["QtyPerItem"] = package.NumberOfContents;
            if (!Convert.IsDBNull(drTrans["PackedQty"]))
            {
                drTrans["Quantity"] = Convert.ToInt32(package.NumberOfContents) * Convert.ToDecimal(drTrans["PackedQty"]);
                if (!Convert.IsDBNull(drTrans["UnitCost"]))
                {
                    drTrans["TotalCost"] = Convert.ToDecimal(drTrans["UnitCost"]) * Convert.ToDecimal(drTrans["Quantity"]);
                }
            }

        }

        private void repositoryItemCalcEditPackedUCost_EditValueChanged(object sender, EventArgs e)
        {
            CalcEdit calc = sender as CalcEdit;
            DataRowView drTrans = this.stockTransactionDetailBindingSource.Current as DataRowView;
            if (drTrans != null)
            {
                if (!Convert.IsDBNull(drTrans["PackedQty"]))
                {
                    drTrans["PackedTotalCost"] = Convert.ToDecimal(drTrans["PackedQty"]) * Convert.ToDecimal(calc.Value);
                    if (!Convert.IsDBNull(drTrans["PackageId"]))
                    {
                        package = new xp.Package();
                        package = package.Load(Convert.ToInt32(drTrans["PackageId"]));
                        if (package != null)
                            if (package.NumberOfContents > 0)
                                drTrans["UnitCost"] = Convert.ToDecimal(calc.Value) / package.NumberOfContents;
                    }
                    if (!Convert.IsDBNull(drTrans["Quantity"]))
                    {
                        drTrans["TotalCost"] = Convert.ToDecimal(drTrans["UnitCost"]) * Convert.ToDecimal(drTrans["Quantity"]);
                    }
                }
            }
        }

        //private void repositoryItemLookUpEditStockBrand_DoubleClick(object sender, EventArgs e)
        //{
        //    LookUpEdit lokup = sender as LookUpEdit;

        //    if (lokup.Text != "")
        //    {
        //        brandName = new xp.Brand();
        //        //stockBrand.WhereClause.BrandName = lokup.Text;
        //        XPCollection stockBrandList = brandName.GetByBrandName(lokup.Text);
        //        if (stockBrandList.Count==0)
        //            {
        //            if (MessageBox.Show("About to append " + lokup.Text + " in the stock Brand list ", "Update Brand List", MessageBoxButtons.OKCancel) == DialogResult.OK)
        //            {
        //                //stockBrand = new Brand();
        //                brandName.BrandName  = lokup.Text;
        //             brandName.Save();
        //                //brandBindingSource.DataSource = brand.ToList();
        //            }
        //        }
        //        else
        //        {
        //            brandName = stockBrandList[0] as xp.Brand ;
         
        //        }
    

        //        if (stockClass != null )
        //        {
        //                xp.StockClassBrand  stockClassBrand = new xp.StockClassBrand();
        //                XPCollection stockBrands = stockClassBrand.GetByStockClassIdAndBrandId(stockClass.StockClassId, brandName.BrandId);  //stockClassBrand = new StockClassBrand();
        //                if (stockBrands.Count == 0)
        //                {
        //                    stockClassBrand.BrandId = brandName.BrandId;
        //                    stockClassBrand.StockClassId = stockClass.StockClassId;
        //                    stockClassBrand.Save();
        //                    stockClassBrand = null;
        //                }
        //            this.stockClassBrandViewTableAdapter.FillByStockClassId(this.enterpriseDataset.StockClassBrandView, stockClass.StockClassId);
        //           // this.colBrandId.ColumnEdit..EditValue  = stockBrand.BrandId;
        //        }

        //    }
            
        //}

        private void gridView1_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            DataRowView drTrans = this.stockTransactionDetailBindingSource.Current as DataRowView;
            if (drTrans != null)
            {
                if (!Convert.IsDBNull(drTrans["StockGenericDescriptionId"]))
                {
                    stockGenericDescription = new xp.StockGenericDescription();
                    stockGenericDescription = stockGenericDescription.Session.GetObjectByKey(stockGenericDescription.ClassInfo, Convert.ToInt32(drTrans["StockGenericDescriptionId"])) as xp.StockGenericDescription;
                   this.stockClassBrandViewTableAdapter.FillByStockClassId(this.enterpriseDataset.StockClassBrandView, Convert.ToInt32(stockGenericDescription.StockClassId));

                }

            }

        }

        private void repositoryItemLookUpEditStockBrand_ProcessNewValue(object sender, DevExpress.XtraEditors.Controls.ProcessNewValueEventArgs e)
        {

            brandName = new xp.Brand();
            //stockBrand.WhereClause.BrandName = lokup.Text;
            XPCollection stockBrandList = brandName.GetByBrandName(e.DisplayValue.ToString());
            if (stockBrandList.Count == 0)
            {
                if (MessageBox.Show("About to append " + e.DisplayValue.ToString() + " in the stock Brand list ", "Update Brand List", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    //stockBrand = new Brand();
                    brandName.BrandName = e.DisplayValue.ToString();
                    brandName.Save();
                    //brandBindingSource.DataSource = brand.ToList();
                    this.brandTableAdapter.Fill(this.enterpriseDataset.Brand);
                    e.Handled = true;
                }
            }
            else
            {
                brandName = stockBrandList[0] as xp.Brand;

            }


            if (stockClass != null)
            {
                xp.StockClassBrand stockClassBrand = new xp.StockClassBrand();
                XPCollection stockBrands = StockClassBrand.GetByStockClassIdAndBrandId(stockClass.StockClassId, brandName.BrandId);  //stockClassBrand = new StockClassBrand();
                if (stockBrands.Count == 0)
                {
                    stockClassBrand.BrandId = brandName.BrandId;
                    stockClassBrand.StockClassId = stockClass.StockClassId;
                    stockClassBrand.Save();
                    stockClassBrand = null;
                }
                this.stockClassBrandViewTableAdapter.FillByStockClassId(this.enterpriseDataset.StockClassBrandView, stockClass.StockClassId);
                // this.colBrandId.ColumnEdit..EditValue  = stockBrand.BrandId;
            }
        }

        private void repositoryItemLookUpEditPackageType_ProcessNewValue(object sender, DevExpress.XtraEditors.Controls.ProcessNewValueEventArgs e)
        {
            if (MessageBox.Show("About to append " + e.DisplayValue.ToString() + " in the ITEM TYPE list ", "Update Item Type List", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                //stockBrand = new Brand();
                xp.PackageType packType = new xp.PackageType();

          packType.StockPackageType  = e.DisplayValue.ToString();
            packType.Save();
                //brandBindingSource.DataSource = brand.ToList();
                this.packageTypeTableAdapter.Fill(this.enterpriseDataset.PackageType );
                e.Handled = true;
            }
        }

        private void repositoryItemCalcEditUnitCost_EditValueChanged(object sender, EventArgs e)
        {
            CalcEdit calc = sender as CalcEdit;
            DataRowView drTrans = this.stockTransactionDetailBindingSource.Current as DataRowView;
            if (drTrans != null)
            {
                if (!Convert.IsDBNull(drTrans["Quantity"]))
                {
                    drTrans["TotalCost"] = Convert.ToDecimal(drTrans["Quantity"]) * Convert.ToDecimal(calc.Value);
                }
            }
        }

        private void repositoryItemLookUpEditPackage_ProcessNewValue(object sender, DevExpress.XtraEditors.Controls.ProcessNewValueEventArgs e)
        {

            if (MessageBox.Show("About to append " + e.DisplayValue.ToString() + " in the # UoM / Item list ", "Update # UoM / Item List", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                DataRowView drs = this.stockTransactionDetailBindingSource.Current as DataRowView;

                //stockBrand = new Brand();
                xp.Package pack = new xp.Package();
                pack.StockPackageType = Convert.ToString(drs["StockPackageType"]);
                pack.NumberOfContents = Convert.ToInt16(e.DisplayValue);
                pack.Save();
                //brandBindingSource.DataSource = brand.ToList();
                this.packageTableAdapter.Fill(this.enterpriseDataset.Package);
                e.Handled = true;
            }
        }

        private void repositoryItemSpinEditPackedQty_EditValueChanged_1(object sender, EventArgs e)
        {
           SpinEdit calc = sender as SpinEdit;
            DataRowView drTrans = this.stockTransactionDetailBindingSource.Current as DataRowView;
            if (drTrans != null)
            {
                if (!Convert.IsDBNull(drTrans["PackedQty"]))
                {
                    drTrans["PackedTotalCost"] = Convert.ToDecimal(drTrans["PackedQty"]) * Convert.ToDecimal(calc.Value);
                    if (!Convert.IsDBNull(drTrans["PackageId"]))
                    {
                        package = new xp.Package();
                        package=package.Load(Convert.ToInt32(drTrans["PackageId"]));
                        if (package.NumberOfContents > 0)
                        {
                            drTrans["Quantity"] = Convert.ToDecimal(calc.Value) * package.NumberOfContents;
                            drTrans["UnitCost"] = Convert.ToDecimal(calc.Value) / package.NumberOfContents;
                        }
                    }
                    if (!Convert.IsDBNull(drTrans["Quantity"]))
                    {
                        drTrans["TotalCost"] = Convert.ToDecimal(drTrans["UnitCost"]) * Convert.ToDecimal(drTrans["Quantity"]);
                    }
                }
            }
        }

        private void repositoryItemCheckEditPQItemSelected_EditValueChanged(object sender, EventArgs e)
        {
            CheckEdit sndr = sender as CheckEdit;
            if (Convert.ToBoolean(sndr.EditValue))
                if (!this.HasPQItems)
                    this.HasPQItems = true;

        }

        private void repositoryItemLookUpEditUoM_ProcessNewValue(object sender, DevExpress.XtraEditors.Controls.ProcessNewValueEventArgs e)
        {

        }

        private void toolStripDeleteItem_Click(object sender, EventArgs e)
        {
            if (gridView1.SelectedRowsCount > 0)
            {
                var selectedRows = gridView1.GetSelectedRows();

                var drs = new ArrayList();


                for (var i = 0; i < selectedRows.Length; i++)
                {
                    var drv = gridView1.GetDataRow(selectedRows[i]);
                    drs.Add(drv);
                }

                for (var i = 0; i < selectedRows.Length; i++)
                {
                    var dr = drs[i] as DataRow;
                    if (!Convert.IsDBNull(dr["StockQuotationId"]))
                    {
                        var vdtl = new Enterprise.Types.GeneratedTypes.XPO.StockQuotation();
                        vdtl = vdtl.Load(Convert.ToInt32(dr["StockQuotationId"]));
                        vdtl.Delete();
                        //vdtl.Session.PurgeDeletedObjects();
                    }
                    dr.Delete();
                }
                enterpriseDataset.AccountTransactionDetail.AcceptChanges();
              
                drs = null;
                selectedRows = null;
            }
        }

        private void gridView1_CellValueChanged(object sender, DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        {
            DataRow currentRow = gridView1.GetFocusedDataRow() as DataRow;

            switch (e.Column.FieldName)
            {
                case "StockId":
                    {
                        xp.Stock stock = Globals.GetStockByStockId(Convert.ToInt32(e.Value));//stockDr = this.repositoryItemLookUpEdit1.GetDataSourceRowByKeyValue(Convert.ToInt32(e.Value))  as DataRowView;
                        if (stock != null)
                        {
                            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["UnitOfMeasure"], Convert.ToString(stock.UnitOfMeasure));
                            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["Description"], Convert.ToString(stock.Description));
                            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["Specs"], Convert.ToString(stock.Specs));

                        }
                    }
                    break;
                case "InventoryId":
                    {
                        xp.StockInventory inv = xp.StockInventory.GetByInventoryId(Convert.ToInt32(e.Value));
                        if (inv != null)
                        {
                            xp.Stock stock = Globals.GetStockByStockId(Convert.ToInt32(inv.StockId));//stockDr = this.repositoryItemLookUpEdit1.GetDataSourceRowByKeyValue(Convert.ToInt32(e.Value))  as DataRowView;
                            if (stock != null)
                            {
                                gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["Description"], Convert.ToString(stock.Description));
                                gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["StockId"], Convert.ToString(stock.StockId));
                                gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["Specs"], Convert.ToString(stock.Specs));

                            }

                            if (inv.PackageId > 0)
                            {
                                xp.Package itemType = xp.Package.GetByPackageId((int)(inv.PackageId));

                                if (itemType != null)
                                    gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["UnitOfMeasure"], Convert.ToString(itemType.UnitOfMeasure));
                                else
                                    gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["UnitOfMeasure"], Convert.ToString(stock.UnitOfMeasure));
                            }
                            else
                            {
                                if (stock != null)
                                    gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["UnitOfMeasure"], Convert.ToString(stock.UnitOfMeasure));
                            }
                        }
                    }
                    break;
                case "Quantity":
                    {
                        Boolean IsNull = Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["UnitCost"]));
                        if (!IsNull)
                        {
                            Decimal cellValue = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["UnitCost"]));
                            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["TotalCost"], Convert.ToDecimal(Convert.ToDecimal(e.Value) * cellValue));
                        }
                        else

                            if (Convert.ToDecimal(e.Value) > 0)
                            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["UnitCost"], Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["TotalCost"])) / Convert.ToDecimal(Convert.ToDecimal(e.Value)));
                        Globals.ComputeCost(this.gridView1,e);
                    }
                    break;
                case "UnitCostIsTaxIncluded":
                    Globals.ComputeCost(this.gridView1,e);
                    break;
                case "IsTaxIncluded":
                    Globals.ComputeCost(this.gridView1,e);
                    break;
                case "PackedQty":
                    {
                        Boolean IsNull = Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["PackedUnitCost"]));
                        if (!IsNull)
                        {
                            Decimal cellValue = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["PackedUnitCost"]));
                            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["PackedTotalCost"], Convert.ToDecimal(Convert.ToDecimal(e.Value) * cellValue));
                        }
                        else

                            if (Convert.ToDecimal(e.Value) > 0)
                            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["PackedUnitCost"], Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["PackedTotalCost"])) / Convert.ToDecimal(Convert.ToDecimal(e.Value)));
                        Globals.ComputeCost(this.gridView1,e);
                    }
                    break;
                case "UnitCost":
                    {
                        Boolean IsNull = Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Quantity"]));
                        bool IsTax = false;

                        if (!Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["IsTaxIncluded"])))
                            IsTax = Convert.ToBoolean(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["IsTaxIncluded"]));
                        if (!IsNull)
                        {
                            Decimal qtyValue = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Quantity"]));
                            var lineTotalCost = Convert.ToDouble(Convert.ToDecimal(e.Value) * qtyValue);


                            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["TotalCost"], Convert.ToDecimal(lineTotalCost));

                            Globals.ComputeCost(this.gridView1,e);
                        }
                    }
                    break;
                case "PackedUnitCost":
                    {
                        Boolean IsNull = Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["PackedQty"]));
                        bool IsTax = false;

                        if (!Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["IsTaxIncluded"])))
                            IsTax = Convert.ToBoolean(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["IsTaxIncluded"]));
                        if (!IsNull)
                        {
                            Decimal qtyValue = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["PackedQty"]));
                            var lineTotalCost = Convert.ToDouble(Convert.ToDecimal(e.Value) * qtyValue);

                            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["PackedTotalCost"], Convert.ToDecimal(lineTotalCost));
                           
                            Globals.ComputeCost(this.gridView1,e);
                        }
                    }
                    break;
            }
        }





    }
}

