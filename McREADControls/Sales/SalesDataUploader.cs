using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;

namespace Enterprise.Controls.Sales
{
    public partial class SalesDataUploader : Component
    {
        public static Queue<SalesHeader> SalesHeaderQueue = new Queue<SalesHeader>();
        public SalesDataUploader()
        {
            InitializeComponent();
        }

        public SalesDataUploader(IContainer container)
        {
            container.Add(this);

            InitializeComponent();
        }

        public void UploadSales()
        {
            Session session = new Session();

            if (SalesHeaderQueue.Count > 0)
            {
                var salesHeader = SalesHeaderQueue.Dequeue();
                SalesHeader salesHeaderUL = new SalesHeader(Enterprise.Controls.Globals.DataSessions.SessionCloud);
                salesHeaderUL.BranchId = salesHeader.BranchId;
                salesHeaderUL.ContactId = salesHeader.ContactId;
                salesHeaderUL.CustomerId = salesHeader.CustomerId;
                salesHeaderUL.DocumentId = salesHeader.DocumentId;
                salesHeaderUL.GrossAmount = salesHeader.GrossAmount;
                salesHeaderUL.HostBranchId = salesHeader.HostBranchId;
                salesHeaderUL.IsCancelled = salesHeader.IsCancelled;
                salesHeaderUL.IsDiscountByItem = salesHeader.IsDiscountByItem;
                salesHeaderUL.MemberId = salesHeader.MemberId;
                salesHeaderUL.NameOfBuyer = salesHeader.NameOfBuyer;
                salesHeaderUL.NetAmount = salesHeader.NetAmount;
                salesHeaderUL.PersonnelId = salesHeader.PersonnelId;
                salesHeaderUL.ProviderId = salesHeader.ProviderId;
                salesHeaderUL.ReferenceDoc = salesHeader.ReferenceDoc;
                salesHeaderUL.SaleIsCash = salesHeader.SaleIsCash;
                salesHeaderUL.SalesOrderId = salesHeader.SalesOrderId;
                salesHeaderUL.SalesType = salesHeader.SalesType;
                salesHeaderUL.SaleTransactedBy = salesHeader.SaleTransactedBy;
                salesHeaderUL.HostBranchId = salesHeader.HostBranchId;
                salesHeaderUL.TotalDiscount = salesHeader.TotalDiscount;
                salesHeaderUL.TotalSalesTax = salesHeader.TotalSalesTax;
                salesHeaderUL.TransactionDate = salesHeader.TransactionDate;
                salesHeaderUL.TransactionId = salesHeader.TransactionId;
                salesHeaderUL.VATableSales = salesHeader.VATableSales;
                salesHeaderUL.VATExemptSales = salesHeader.VATExemptSales;
                salesHeaderUL.ZeroRatedSales = salesHeader.ZeroRatedSales;
                salesHeaderUL.Save();

                XPCollection salesDetails = SalesDetail.GetBySalesHeaderId(salesHeader.SalesHeaderId);

                if (salesDetails.Count > 0)
                {
                    foreach (SalesDetail item in salesDetails)
                    {
                        SalesDetail itemUL = new SalesDetail(Enterprise.Controls.Globals.DataSessions.SessionCloud);
                        itemUL.SalesHeaderId = salesHeaderUL.SalesHeaderId;
                        itemUL.ReceiptNumber = item.ReceiptNumber;
                        itemUL.Quantity = item.Quantity;
                        itemUL.PackageId = item.PackageId;
                        itemUL.NumberOfBuys = item.NumberOfBuys;
                        itemUL.Margin = item.Margin;
                        itemUL.MachineName = item.MachineName;
                        itemUL.ItemIsCancelled = item.ItemIsCancelled;
                        itemUL.IsTakeOut = item.IsTakeOut;
                        itemUL.IsServed = item.IsServed;
                        itemUL.IsProcessedForDerivatives = item.IsProcessedForDerivatives;
                        itemUL.IsInventoryUpdated = item.IsInventoryUpdated;
                        itemUL.IP_Address = item.IP_Address;
                        itemUL.InventoryId = item.InventoryId;
                        itemUL.Discount = item.Discount;
                        itemUL.StockCode = item.StockCode;
                        itemUL.StockDescription = item.StockDescription;
                        itemUL.StockId = item.StockId;
                        itemUL.StockMovementId = item.StockMovementId;
                        itemUL.TotalAmount = item.TotalAmount;
                        itemUL.TotalCost = item.TotalCost;
                        itemUL.TotalPriceTaxExcluded = item.TotalPriceTaxExcluded;
                        itemUL.TotalPriceTaxIncluded = item.TotalPriceTaxIncluded;
                        itemUL.TotalSalesTax = item.TotalSalesTax;
                        itemUL.TransactionDate = item.TransactionDate;
                        itemUL.UnitCost = item.UnitCost;
                        itemUL.UnitOfMeasure = item.UnitOfMeasure;
                        itemUL.UnitPrice = item.UnitPrice;
                        itemUL.UnitPriceTaxExcluded = item.UnitPriceTaxExcluded;
                        itemUL.UnitSalesTax = item.UnitSalesTax;
                        itemUL.Save();


                        if (itemUL.SalesDetailId > 0)
                        {
                            item.IsUploaded = true;
                            item.Save();
                        }



                    }

                }



            }
        }
    }
}
