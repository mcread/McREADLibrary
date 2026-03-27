using System;
using DevExpress.Xpo;
using DevExpress.Xpo.Metadata;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;


namespace Enterprise.Types.GeneratedTypes.XPO
{

    public partial class SellingPrice
    {

        public static SellingPrice GetBySellingPriceId(int dataSourceId, Session session = null)
        {
            SellingPrice srp = null;
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            try
            {
                srp = session.GetObjectByKey(typeof(SellingPrice), dataSourceId) as SellingPrice;
            }
            catch (Exception err)
            {
                Console.WriteLine(err.Message);
            }
            return srp;
        }
        public static int GetRowCount(Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            var rows = session.ExecuteScalar("Select Count(*) from SellingPrice");
            return Convert.ToInt32(rows);
        }

        public static XPCollection GetByPersonnelId(int personnelId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            string criteria = "PersonnelId=" + personnelId.ToString();
            XPCollection cashierList = new XPCollection(session, typeof(SellingPrice), CriteriaOperator.Parse(criteria));
            if (cashierList.Count > 0)
            {
                return cashierList;
            }
            else
                return null;
        }

        public static SellingPrice GetByPersonnelIdAndInventoryId(int personnelId, int stockInventoryId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            string criteria = "PersonnelId=" + personnelId.ToString() + " AND StockInventoryId=" + stockInventoryId.ToString();
            XPCollection sellingPriceList = new XPCollection(session, typeof(SellingPrice), CriteriaOperator.Parse(criteria));
            if (sellingPriceList.Count > 0)
            {
                return sellingPriceList[0] as SellingPrice;
            }
            else
                return null;
        }

        public static XPCollection GetByCustomerId(int CustomerId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            string criteria = "CustomerId=" + CustomerId.ToString();
            XPCollection cashierList = new XPCollection(session, typeof(SellingPrice), CriteriaOperator.Parse(criteria));
            if (cashierList.Count > 0)
            {
                return cashierList;
            }
            else
                return null;
        }

        public static decimal GetByCustomerIdAndStockInventory(int CustomerId, StockInventory stockInventory, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string criteria = "CustomerId=" + CustomerId.ToString() + " AND StockInventoryId=" + stockInventory.StockInventoryId.ToString();
            XPCollection sellingPriceList = new XPCollection(session, typeof(SellingPrice), CriteriaOperator.Parse(criteria));
            if (sellingPriceList.Count > 0)
            {
                return ((SellingPrice)sellingPriceList[0]).UnitPrice;
            }
            else
            {
                var stock = Stock.GetByStockId(stockInventory.StockId);
                var criteria1 = new BinaryOperator("CustomerId", CustomerId, BinaryOperatorType.Equal);
                var criteriaInvId = new BinaryOperator("StockInventoryId", stockInventory.StockInventoryId, BinaryOperatorType.Equal);
                BinaryOperator criteriaClassId = new BinaryOperator("StockClassId", (int)stock.StockClassId, BinaryOperatorType.Equal);
                if (stock.StockCategoryId != null)
                {
                    BinaryOperator criteriaCategoryId = new BinaryOperator("StockCategoryId", (int)stock.StockCategoryId, BinaryOperatorType.Equal);
                    XPCollection sellingPriceSetupList = new XPCollection(session, typeof(SellingPriceSetup), GroupOperator.Combine(GroupOperatorType.And, criteria1, GroupOperator.Combine(GroupOperatorType.Or, criteriaInvId, criteriaClassId, criteriaCategoryId)));
                    if (sellingPriceSetupList.Count > 0)
                        return ((SellingPrice)sellingPriceList[0]).UnitPrice;
                }
                else
                {
                    XPCollection sellingPriceSetupList = new XPCollection(session, typeof(SellingPriceSetup), GroupOperator.Combine(GroupOperatorType.And, criteria1, GroupOperator.Combine(GroupOperatorType.Or, criteriaInvId, criteriaClassId)));

                    if (sellingPriceSetupList.Count > 0)
                        return ((SellingPrice)sellingPriceList[0]).UnitPrice;
                }
            }
            return stockInventory.RetailPrice;
        }


        public static decimal GetByProviderIdAndStockInventory(int ProviderId, StockInventory stockInventory, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            string criteria = "ProviderId=" + ProviderId.ToString() + " AND StockInventoryId=" + stockInventory.StockInventoryId.ToString();
            XPCollection sellingPriceList = new XPCollection(session, typeof(SellingPrice), CriteriaOperator.Parse(criteria));
            if (sellingPriceList.Count > 0)
            {
                return ((SellingPrice)sellingPriceList[0]).UnitPrice;
            }
            else
            {
                var stock = Stock.GetByStockId(stockInventory.StockId);
                var criteria1 = new BinaryOperator("ProviderId", ProviderId, BinaryOperatorType.Equal);
                var criteriaInvId = new BinaryOperator("StockInventoryId",stockInventory.StockInventoryId, BinaryOperatorType.Equal);
                BinaryOperator criteriaClassId = new BinaryOperator("StockClassId",(int) stock.StockClassId, BinaryOperatorType.Equal);
                BinaryOperator criteriaCategoryId = new BinaryOperator("StockCategoryId",(int) stock.StockCategoryId, BinaryOperatorType.Equal);
                XPCollection sellingPriceSetupList = new XPCollection(session, typeof(SellingPriceSetup), GroupOperator.Combine(GroupOperatorType.And, criteria1, GroupOperator.Combine(GroupOperatorType.Or, criteriaInvId, criteriaClassId, criteriaCategoryId))) ;
                if (sellingPriceSetupList.Count > 0)
                    return stockInventory.RetailPrice;
            }
            return stockInventory.RetailPrice;
        }


        public static decimal GetByContactIdAndStockInventory(int ContactId, StockInventory stockInventory, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string criteria = "ContactId=" + ContactId.ToString() + " AND StockInventoryId=" + stockInventory.StockInventoryId.ToString();
            XPCollection sellingPriceList = new XPCollection(session, typeof(SellingPrice), CriteriaOperator.Parse(criteria));
            if (sellingPriceList.Count > 0)
            {
                return ((SellingPrice)sellingPriceList[0]).UnitPrice;
            }
            else
            {
                var stock = Stock.GetByStockId(stockInventory.StockId);
                var criteria1 = new BinaryOperator("ContactId", ContactId, BinaryOperatorType.Equal);
                var criteriaInvId = new BinaryOperator("StockInventoryId", stockInventory.StockInventoryId, BinaryOperatorType.Equal);
                BinaryOperator criteriaClassId = new BinaryOperator("StockClassId",(int) stock.StockClassId, BinaryOperatorType.Equal);
                BinaryOperator criteriaCategoryId = new BinaryOperator("StockCategoryId",(int) stock.StockCategoryId, BinaryOperatorType.Equal);
                XPCollection sellingPriceSetupList = new XPCollection(session, typeof(SellingPriceSetup), GroupOperator.Combine(GroupOperatorType.And, criteria1, GroupOperator.Combine(GroupOperatorType.Or, criteriaInvId, criteriaClassId, criteriaCategoryId)));
                if (sellingPriceSetupList.Count > 0)
                    return stockInventory.RetailPrice;
            }
            return stockInventory.RetailPrice;
        }



        public static decimal GetByPersonnelIdAndStockInventory(int PersonnelId, StockInventory stockInventory, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string criteria = "PersonnelId=" + PersonnelId.ToString() + " AND StockInventoryId=" + stockInventory.StockInventoryId.ToString();
            XPCollection sellingPriceList = new XPCollection(session, typeof(SellingPrice), CriteriaOperator.Parse(criteria));
            if (sellingPriceList.Count > 0)
            {
                return ((SellingPrice)sellingPriceList[0]).UnitPrice;
            }
            else
            {
                var stock = Stock.GetByStockId(stockInventory.StockId);
                var criteria1 = new BinaryOperator("PersonnelId", PersonnelId, BinaryOperatorType.Equal);
                var criteriaInvId = new BinaryOperator("StockInventoryId", stockInventory.StockInventoryId, BinaryOperatorType.Equal);
                BinaryOperator criteriaClassId = new BinaryOperator("StockClassId",(int) stock.StockClassId, BinaryOperatorType.Equal);
                BinaryOperator criteriaCategoryId = new BinaryOperator("StockCategoryId",(int) stock.StockCategoryId, BinaryOperatorType.Equal);
                XPCollection sellingPriceSetupList = new XPCollection(session, typeof(SellingPriceSetup), GroupOperator.Combine(GroupOperatorType.And, criteria1, GroupOperator.Combine(GroupOperatorType.Or, criteriaInvId, criteriaClassId, criteriaCategoryId)));
                if (sellingPriceSetupList.Count > 0)
                    return stockInventory.RetailPrice;
            }
            return stockInventory.RetailPrice;
        }



        public static decimal GetByBranchIdAndStockInventory(int BranchId, StockInventory stockInventory, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string criteria = "BranchId=" + BranchId.ToString() + " AND StockInventoryId=" + stockInventory.StockInventoryId.ToString();
            XPCollection sellingPriceList = new XPCollection(session, typeof(SellingPrice), CriteriaOperator.Parse(criteria));
            if (sellingPriceList.Count > 0)
            {
                return ((SellingPrice)sellingPriceList[0]).UnitPrice;
            }
            else
            {
                var stock = Stock.GetByStockId(stockInventory.StockId);
                var criteria1 = new BinaryOperator("BranchId", BranchId, BinaryOperatorType.Equal);
                var criteriaInvId = new BinaryOperator("StockInventoryId", stockInventory.StockInventoryId, BinaryOperatorType.Equal);
                BinaryOperator criteriaClassId = new BinaryOperator("StockClassId",(int) stock.StockClassId, BinaryOperatorType.Equal);
                BinaryOperator criteriaCategoryId = new BinaryOperator("StockCategoryId",(int) stock.StockCategoryId, BinaryOperatorType.Equal);
                XPCollection sellingPriceSetupList = new XPCollection(session, typeof(SellingPriceSetup), GroupOperator.Combine(GroupOperatorType.And, criteria1, GroupOperator.Combine(GroupOperatorType.Or, criteriaInvId, criteriaClassId, criteriaCategoryId)));
                if (sellingPriceSetupList.Count > 0)
                    return stockInventory.RetailPrice;
            }
            return stockInventory.RetailPrice;
        }



        public static decimal GetBySubsidiaryAccountIdAndStockInventory(int SubsidiaryAccountId, StockInventory stockInventory, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string criteria = "SubsidiaryAccountId=" + SubsidiaryAccountId.ToString() + " AND StockInventoryId=" + stockInventory.StockInventoryId.ToString();
            XPCollection sellingPriceList = new XPCollection(session, typeof(SellingPrice), CriteriaOperator.Parse(criteria));
            if (sellingPriceList.Count > 0)
            {
                return ((SellingPrice)sellingPriceList[0]).UnitPrice;
            }
            else
            {
                var stock = Stock.GetByStockId(stockInventory.StockId);
                var criteria1 = new BinaryOperator("SubsidiaryAccountId", SubsidiaryAccountId, BinaryOperatorType.Equal);
                var criteriaInvId = new BinaryOperator("StockInventoryId", stockInventory.StockInventoryId, BinaryOperatorType.Equal);
                BinaryOperator criteriaClassId = new BinaryOperator("StockClassId",(int) stock.StockClassId, BinaryOperatorType.Equal);
                BinaryOperator criteriaCategoryId = new BinaryOperator("StockCategoryId",(int) stock.StockCategoryId, BinaryOperatorType.Equal);
                XPCollection sellingPriceSetupList = new XPCollection(session, typeof(SellingPriceSetup), GroupOperator.Combine(GroupOperatorType.And, criteria1, GroupOperator.Combine(GroupOperatorType.Or, criteriaInvId, criteriaClassId, criteriaCategoryId)));
                if (sellingPriceSetupList.Count > 0)
                    return stockInventory.RetailPrice;
            }
            return stockInventory.RetailPrice;
        }


        public static decimal GetByMemberIdAndStockInventory(int MemberId, StockInventory stockInventory, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string criteria = "MemberId=" + MemberId.ToString() + " AND StockInventoryId=" + stockInventory.StockInventoryId.ToString();
            XPCollection sellingPriceList = new XPCollection(session, typeof(SellingPrice), CriteriaOperator.Parse(criteria));
            if (sellingPriceList.Count > 0)
            {
                return ((SellingPrice)sellingPriceList[0]).UnitPrice;
            }
            else
            {
                var stock = Stock.GetByStockId(stockInventory.StockId);
                var criteria1 = new BinaryOperator("MemberId", MemberId, BinaryOperatorType.Equal);
                var criteriaInvId = new BinaryOperator("StockInventoryId", stockInventory.StockInventoryId, BinaryOperatorType.Equal);
                BinaryOperator criteriaClassId = new BinaryOperator("StockClassId",(int) stock.StockClassId, BinaryOperatorType.Equal);
                BinaryOperator criteriaCategoryId = new BinaryOperator("StockCategoryId",(int) stock.StockCategoryId, BinaryOperatorType.Equal);
                XPCollection sellingPriceSetupList = new XPCollection(session, typeof(SellingPriceSetup), GroupOperator.Combine(GroupOperatorType.And, criteria1, GroupOperator.Combine(GroupOperatorType.Or, criteriaInvId, criteriaClassId, criteriaCategoryId)));
                if (sellingPriceSetupList.Count > 0)
                    return stockInventory.RetailPrice;
            }
            return stockInventory.RetailPrice;
        }


        public static decimal GetByClientIdAndStockInventory(int ClientId, StockInventory stockInventory, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string criteria = "ClientId=" + ClientId.ToString() + " AND StockInventoryId=" + stockInventory.StockInventoryId.ToString();
            XPCollection sellingPriceList = new XPCollection(session, typeof(SellingPrice), CriteriaOperator.Parse(criteria));
            if (sellingPriceList.Count > 0)
            {
                return ((SellingPrice)sellingPriceList[0]).UnitPrice;
            }
            else
            {
                var stock = Stock.GetByStockId(stockInventory.StockId);
                var criteria1 = new BinaryOperator("ClientId", ClientId, BinaryOperatorType.Equal);
                var criteriaInvId = new BinaryOperator("StockInventoryId", stockInventory.StockInventoryId, BinaryOperatorType.Equal);
                BinaryOperator criteriaClassId = new BinaryOperator("StockClassId",(int) stock.StockClassId, BinaryOperatorType.Equal);
                BinaryOperator criteriaCategoryId = new BinaryOperator("StockCategoryId",(int) stock.StockCategoryId, BinaryOperatorType.Equal);
                XPCollection sellingPriceSetupList = new XPCollection(session, typeof(SellingPriceSetup), GroupOperator.Combine(GroupOperatorType.And, criteria1, GroupOperator.Combine(GroupOperatorType.Or, criteriaInvId, criteriaClassId, criteriaCategoryId)));
                if (sellingPriceSetupList.Count > 0)
                    return stockInventory.RetailPrice;
            }
            return stockInventory.RetailPrice;
        }




        public static XPCollection GetByMemberId(int MemberId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            string criteria = "MemberId=" + MemberId.ToString();
            XPCollection cashierList = new XPCollection(session, typeof(SellingPrice), CriteriaOperator.Parse(criteria));
            if (cashierList.Count > 0)
            {
                return cashierList;
            }
            else
                return null;
        }

        public static XPCollection GetByProviderId(int ProviderId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            string criteria = "ProviderId=" + ProviderId.ToString();
            XPCollection cashierList = new XPCollection(session, typeof(SellingPrice), CriteriaOperator.Parse(criteria));
            if (cashierList.Count > 0)
            {
                return cashierList;
            }
            else
                return null;
        }

       
        public static SellingPrice GetByCustomerIdAndInventoryId(int CustomerId, int stockInventoryId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string criteria = "CustomerId=" + CustomerId.ToString() + " AND StockInventoryId=" +stockInventoryId.ToString();
            XPCollection sellingPriceList = new XPCollection(session, typeof(SellingPrice), CriteriaOperator.Parse(criteria));
            if (sellingPriceList.Count > 0)
            {
                return sellingPriceList[0] as SellingPrice;
            }
            else
                return null;
        }

   
        public static SellingPrice GetByClientIdAndInventoryId(int ClientId, int stockInventoryId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string criteria = "ClientId=" + ClientId.ToString() + " AND StockInventoryId=" +stockInventoryId.ToString();
            XPCollection sellingPriceList = new XPCollection(session, typeof(SellingPrice), CriteriaOperator.Parse(criteria));
            if (sellingPriceList.Count > 0)
            {
                return sellingPriceList[0] as SellingPrice;
            }
            else
                return null;
        }

        public static SellingPrice GetByProviderIdAndInventoryId(int ProviderId, int stockInventoryId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string criteria = "ProviderId=" + ProviderId.ToString() + " AND StockInventoryId=" + stockInventoryId.ToString();
            XPCollection sellingPriceList = new XPCollection(session, typeof(SellingPrice), CriteriaOperator.Parse(criteria));
            if (sellingPriceList.Count > 0)
            {
                return sellingPriceList[0] as SellingPrice;
            }
            else
                return null;
        }

        public static SellingPrice GetByMemberIdAndInventoryId(int MemberId, int stockInventoryId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            string criteria = "MemberId=" + MemberId.ToString() + " AND StockInventoryId=" + stockInventoryId.ToString();
            XPCollection sellingPriceList = new XPCollection(session, typeof(SellingPrice), CriteriaOperator.Parse(criteria));
            if (sellingPriceList.Count > 0)
            {
                return sellingPriceList[0] as SellingPrice;
            }
            else
                return null;
        }

        public static XPCollection GetByBranchId(int BranchId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            string criteria = "BranchId=" + BranchId.ToString();
            XPCollection cashierList = new XPCollection(session, typeof(SellingPrice), CriteriaOperator.Parse(criteria));
            if (cashierList.Count > 0)
            {
                return cashierList;
            }
            else
                return null;
        }

        public static SellingPrice GetByBranchIdAndInventoryId(int BranchId, int stockInventoryId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            string criteria = "BranchId=" + BranchId.ToString() + " AND StockInventoryId=" + stockInventoryId.ToString();
            XPCollection sellingPriceList = new XPCollection(session, typeof(SellingPrice), CriteriaOperator.Parse(criteria));
            if (sellingPriceList.Count > 0)
            {
                return sellingPriceList[0] as SellingPrice;
            }
            else
                return null;
        }

        public static XPCollection GetByContactId(int ContactId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            string criteria = "ContactId=" + ContactId.ToString();
            XPCollection cashierList = new XPCollection(session, typeof(SellingPrice), CriteriaOperator.Parse(criteria));
            if (cashierList.Count > 0)
            {
                return cashierList;
            }
            else
                return null;
        }

        public static SellingPrice GetByContactIdAndInventoryId(int ContactId, int stockInventoryId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            string criteria = "ContactId=" + ContactId.ToString() + " AND StockInventoryId=" + stockInventoryId.ToString();
            XPCollection sellingPriceList = new XPCollection(session, typeof(SellingPrice), CriteriaOperator.Parse(criteria));
            if (sellingPriceList.Count > 0)
            {
                return sellingPriceList[0] as SellingPrice;
            }
            else
                return null;
        }

        public static SellingPrice SetSpecialPrice(int StockInventoryId, decimal sellingPrice, bool IsNotVATinclusive, int DocumentId, int hostBranchId, int? CustomerId = null, int? MemberId = null, int? BranchId = null, int? ContactId=null, int? PersonnelId = null, int? ProviderId = null, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            SellingPrice specialPrice = null;

            if (CustomerId != null)
            {


                specialPrice = SellingPrice.GetByCustomerIdAndInventoryId(Convert.ToInt32(CustomerId), StockInventoryId, session);

                if (specialPrice == null)
                {
                    specialPrice = new SellingPrice(session);
                    specialPrice.StockInventoryId = StockInventoryId;
                    specialPrice.CustomerId = CustomerId;
                }

            }

            if (MemberId != null)
            {
                
                        specialPrice = SellingPrice.GetByMemberIdAndInventoryId(Convert.ToInt32(MemberId), StockInventoryId, session);

                        if (specialPrice == null)
                        {
                            specialPrice = new SellingPrice(session);
                            specialPrice.StockInventoryId = StockInventoryId;
                            specialPrice.MemberId = MemberId;
                        }
                   
            }

            if (BranchId != null)
            {
                specialPrice = SellingPrice.GetByBranchIdAndInventoryId(Convert.ToInt32(BranchId), StockInventoryId, session);

                if (specialPrice == null)
                {
                    specialPrice = new SellingPrice(session);
                    specialPrice.StockInventoryId = StockInventoryId;
                    specialPrice.BranchId = BranchId;
                }
            }

            if (ContactId != null)
            {
                specialPrice = SellingPrice.GetByContactIdAndInventoryId(Convert.ToInt32(ContactId), StockInventoryId, session);

                if (specialPrice == null)
                {
                    specialPrice = new SellingPrice(session);
                    specialPrice.StockInventoryId = StockInventoryId;
                    specialPrice.ContactId = ContactId;
                }
            }

            if (PersonnelId != null)
            {
                specialPrice = SellingPrice.GetByPersonnelIdAndInventoryId(Convert.ToInt32(PersonnelId), StockInventoryId, session);

                if (specialPrice == null)
                {
                    specialPrice = new SellingPrice(session);
                    specialPrice.StockInventoryId = StockInventoryId;
                    specialPrice.PersonnelId = PersonnelId;
                }
            }

            if (ProviderId != null)
            {
                specialPrice = SellingPrice.GetByProviderIdAndInventoryId(Convert.ToInt32(ProviderId), StockInventoryId, session);

                if (specialPrice == null)
                {
                    specialPrice = new SellingPrice(session);
                    specialPrice.StockInventoryId = StockInventoryId;
                    specialPrice.ProviderId = ProviderId;
                }
            }

            specialPrice.UnitPrice = sellingPrice;
            specialPrice.IsNotVATinclusive = IsNotVATinclusive;
            specialPrice.LastDocumentId = DocumentId;
            specialPrice.DateOfSetting = DateTime.Now;
            specialPrice.HostBranchId = hostBranchId;

            specialPrice.Save();

            return specialPrice;

        }
      public static SellingPrice SetSpecialPrice(int StockInventoryId, decimal sellingPrice, bool IsNotVATinclusive, int DocumentId, int hostBranchId, Customer Customer = null, Enterprise.Types.Generated.XPO.Coop.Member Member = null, Branch Branch= null, Contact Contact=null, Personnel Personnel = null, Provider Provider = null, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            SellingPrice specialPrice = null;

            if (Customer != null)
            {
                specialPrice = SellingPrice.GetByCustomerIdAndInventoryId(Convert.ToInt32(Customer.CustomerId), StockInventoryId, session);

                if (specialPrice == null)
                {
                    specialPrice = new SellingPrice(session);
                    specialPrice.StockInventoryId = StockInventoryId;
                    specialPrice.CustomerId = Customer.CustomerId;
                }
            }

            if ( Member != null)
            {
                specialPrice = SellingPrice.GetByMemberIdAndInventoryId(Convert.ToInt32(Member.MemberId), StockInventoryId, session);
                if (specialPrice == null)
                {
                    specialPrice = new SellingPrice(session);
                    specialPrice.StockInventoryId = StockInventoryId;
                    specialPrice.MemberId = Member.MemberId;
                }

            }

            if (Branch != null)
            {
                specialPrice = SellingPrice.GetByBranchIdAndInventoryId(Convert.ToInt32(Branch.BranchId), StockInventoryId, session);
                if (specialPrice == null)
                {
                    specialPrice = new SellingPrice(session);
                    specialPrice.StockInventoryId = StockInventoryId;
                    specialPrice.BranchId = Branch.BranchId;
                }
            }

            if (Contact != null)
            {
                specialPrice = SellingPrice.GetByContactIdAndInventoryId(Convert.ToInt32(Contact.ContactId), StockInventoryId, session);
                if (specialPrice == null)
                {
                    specialPrice = new SellingPrice(session);
                    specialPrice.StockInventoryId = StockInventoryId;
                    specialPrice.ContactId = Contact.ContactId;
                }

            }

            if (Personnel != null)
            {
                specialPrice = SellingPrice.GetByPersonnelIdAndInventoryId(Convert.ToInt32(Personnel.PersonnelId), StockInventoryId, session);
                if (specialPrice == null)
                {
                    specialPrice = new SellingPrice(session);
                    specialPrice.StockInventoryId = StockInventoryId;
                    specialPrice.PersonnelId = Personnel.PersonnelId;
                }
            }

            if (Provider != null)
            {
                specialPrice = SellingPrice.GetByProviderIdAndInventoryId(Convert.ToInt32(Provider.ProviderId), StockInventoryId, session);
                if (specialPrice == null)
                {
                    specialPrice = new SellingPrice(session);
                    specialPrice.StockInventoryId = StockInventoryId;
                    specialPrice.ProviderId = Provider.ProviderId;
                }
            }

            specialPrice.UnitPrice = sellingPrice;
            specialPrice.IsNotVATinclusive = IsNotVATinclusive;
            specialPrice.LastDocumentId = DocumentId;
            specialPrice.DateOfSetting = DateTime.Now;
            specialPrice.HostBranchId = hostBranchId;

            specialPrice.Save();

            return specialPrice;

        }
 
        public static SellingPrice GetSpecialPrice(int StockInventoryId, int hostBranchId, int? CustomerId = null, int? MemberId = null, int? BranchId = null, int? ContactId=null, int? PersonnelId = null, int? ProviderId = null, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            SellingPrice specialPrice = null;

            if (CustomerId != null)
            {
                specialPrice = SellingPrice.GetByCustomerIdAndInventoryId(Convert.ToInt32(CustomerId), StockInventoryId, session);

            }

            if (MemberId != null)
            {
                specialPrice = SellingPrice.GetByMemberIdAndInventoryId(Convert.ToInt32(MemberId), StockInventoryId, session);

               
            }

            if (BranchId != null)
            {
                specialPrice = SellingPrice.GetByBranchIdAndInventoryId(Convert.ToInt32(BranchId), StockInventoryId, session);

            }

            if (ContactId != null)
            {
                specialPrice = SellingPrice.GetByContactIdAndInventoryId(Convert.ToInt32(ContactId), StockInventoryId, session);

             
            }

            if (PersonnelId != null)
            {
                specialPrice = SellingPrice.GetByPersonnelIdAndInventoryId(Convert.ToInt32(PersonnelId), StockInventoryId, session);

            }

            if (ProviderId != null)
            {
                specialPrice = SellingPrice.GetByProviderIdAndInventoryId(Convert.ToInt32(ProviderId), StockInventoryId, session);

            }

            return specialPrice;

        }


        public static SellingPrice GetSpecialPrice(int StockInventoryId, int hostBranchId, Customer Customer = null, Enterprise.Types.Generated.XPO.Coop.Member Member = null, Branch Branch= null, Contact Contact=null, Personnel Personnel = null, Provider Provider = null,Client Client = null, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            SellingPrice specialPrice = null;

            if (Customer != null)
            {
                specialPrice = SellingPrice.GetByCustomerIdAndInventoryId(Convert.ToInt32(Customer.CustomerId), StockInventoryId, session);

            }
  if (Client != null)
            {
                specialPrice = SellingPrice.GetByClientIdAndInventoryId(Convert.ToInt32(Client.ClientId), StockInventoryId, session);

            }
            if ( Member != null)
            {
                specialPrice = SellingPrice.GetByMemberIdAndInventoryId(Convert.ToInt32(Member.MemberId), StockInventoryId, session);               
            }

            if (Branch != null)
            {
                specialPrice = SellingPrice.GetByBranchIdAndInventoryId(Convert.ToInt32(Branch.BranchId), StockInventoryId, session);
            }

            if (Contact != null)
            {
                specialPrice = SellingPrice.GetByContactIdAndInventoryId(Convert.ToInt32(Contact.ContactId), StockInventoryId, session);             
            }

            if (Personnel != null)
            {
                specialPrice = SellingPrice.GetByPersonnelIdAndInventoryId(Convert.ToInt32(Personnel.PersonnelId), StockInventoryId, session);
            }

            if (Provider != null)
            {
                specialPrice = SellingPrice.GetByProviderIdAndInventoryId(Convert.ToInt32(Provider.ProviderId), StockInventoryId, session);
            }

            return specialPrice;

        }
       public SellingPrice() : base(new Session()) { }
        public SellingPrice(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
