using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;



namespace Enterprise.Controls
{
    public partial class xwtStock : McREAD.Utilities.rfrmGridBaseForm 
    {
        public xwtStock()
        {
            InitializeComponent();
           
        }

        public Enterprise.Types.GeneratedTypes.XPO.StockGenericDescription stock;
        private void xwtStock_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'enterpriseDataset.StockCategory' table. You can move, or remove it, as needed.
            this.stockCategoryTableAdapter.Fill(this.enterpriseDataset.StockCategory);
            // TODO: This line of code loads data into the 'enterpriseDataset.StockClass' table. You can move, or remove it, as needed.
            this.stockClassTableAdapter.Fill(this.enterpriseDataset.StockClass);
            // TODO: This line of code loads data into the 'enterpriseDataset.StockGenericDescriptionView' table. You can move, or remove it, as needed.
            this.stockGenericDescriptionViewTableAdapter.Fill(this.enterpriseDataset.StockGenericDescriptionView);

        }

        private void xwtStock_OnSaveActivatedEvent(object sender, EventArgs e)
        {
            Enterprise.Types.GeneratedTypes.XPO.StockGenericDescription stock = new Types.GeneratedTypes.XPO.StockGenericDescription();
            stock.StockClassId = Convert.ToInt32(lookUpEditStockClass.EditValue);

            stock.StockCategoryId = Convert.ToInt32(lookUpEditStockCategory.EditValue);
            stock.Specs = textEditSpecs.EditValue.ToString();
            stock.IsActive = true;
            stock.Save();
            this.DialogResult = System.Windows.Forms.DialogResult.OK;
        }

   
    
    }
}