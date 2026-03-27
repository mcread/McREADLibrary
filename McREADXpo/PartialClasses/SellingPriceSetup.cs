using System;
using DevExpress.Xpo;
using DevExpress.Xpo.Metadata;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;


namespace Enterprise.Types.GeneratedTypes.XPO
{

    public partial class SellingPriceSetup
    {

        public static SellingPriceSetup GetBySellingPriceId(int dataSourceId, Session session = null)
        {
            SellingPriceSetup srp = null;
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            try
            {
                srp = session.GetObjectByKey(typeof(SellingPriceSetup), dataSourceId) as SellingPriceSetup;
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
            XPCollection cashierList = new XPCollection(session, typeof(SellingPriceSetup), CriteriaOperator.Parse(criteria));
            if (cashierList.Count > 0)
            {
                return cashierList;
            }
            else
                return null;
        }

        public static SellingPriceSetup GetByPersonnelIdAndInventoryId(int personnelId, int stockInventoryId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            string criteria = "PersonnelId=" + personnelId.ToString() + " AND StockInventoryId=" + stockInventoryId.ToString();
            XPCollection sellingPriceList = new XPCollection(session, typeof(SellingPriceSetup), CriteriaOperator.Parse(criteria));
            if (sellingPriceList.Count > 0)
            {
                return sellingPriceList[0] as SellingPriceSetup;
            }
            else
                return null;
        }

        public static XPCollection GetByCustomerId(int CustomerId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            string criteria = "CustomerId=" + CustomerId.ToString();
            XPCollection cashierList = new XPCollection(session, typeof(SellingPriceSetup), CriteriaOperator.Parse(criteria));
            if (cashierList.Count > 0)
            {
                return cashierList;
            }
            else
                return null;
        }

        public static SellingPriceSetup GetByCustomerIdAndInventoryId(int CustomerId, int stockInventoryId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            string criteria = "CustomerId=" + CustomerId.ToString() + " AND StockInventoryId=" + stockInventoryId.ToString();
            XPCollection sellingPriceList = new XPCollection(session, typeof(SellingPriceSetup), CriteriaOperator.Parse(criteria));
            if (sellingPriceList.Count > 0)
            {
                return sellingPriceList[0] as SellingPriceSetup;
            }
            else
                return null;
        }


        public static XPCollection GetByMemberId(int MemberId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            string criteria = "MemberId=" + MemberId.ToString();
            XPCollection cashierList = new XPCollection(session, typeof(SellingPriceSetup), CriteriaOperator.Parse(criteria));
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
            XPCollection cashierList = new XPCollection(session, typeof(SellingPriceSetup), CriteriaOperator.Parse(criteria));
            if (cashierList.Count > 0)
            {
                return cashierList;
            }
            else
                return null;
        }

        public static SellingPriceSetup GetByProviderIdAndInventoryId(int ProviderId, int stockInventoryId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            string criteria = "ProviderId=" + ProviderId.ToString() + " AND StockInventoryId=" + stockInventoryId.ToString();
            XPCollection sellingPriceList = new XPCollection(session, typeof(SellingPriceSetup), CriteriaOperator.Parse(criteria));
            if (sellingPriceList.Count > 0)
            {
                return sellingPriceList[0] as SellingPriceSetup;
            }
            else
                return null;
        }

        public static SellingPriceSetup GetByMemberIdAndInventoryId(int MemberId, int stockInventoryId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            string criteria = "MemberId=" + MemberId.ToString() + " AND StockInventoryId=" + stockInventoryId.ToString();
            XPCollection sellingPriceList = new XPCollection(session, typeof(SellingPriceSetup), CriteriaOperator.Parse(criteria));
            if (sellingPriceList.Count > 0)
            {
                return sellingPriceList[0] as SellingPriceSetup;
            }
            else
                return null;
        }

        public static XPCollection GetByBranchId(int BranchId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            string criteria = "BranchId=" + BranchId.ToString();
            XPCollection cashierList = new XPCollection(session, typeof(SellingPriceSetup), CriteriaOperator.Parse(criteria));
            if (cashierList.Count > 0)
            {
                return cashierList;
            }
            else
                return null;
        }

        public static SellingPriceSetup GetByBranchIdAndInventoryId(int BranchId, int stockInventoryId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            string criteria = "BranchId=" + BranchId.ToString() + " AND StockInventoryId=" + stockInventoryId.ToString();
            XPCollection sellingPriceList = new XPCollection(session, typeof(SellingPriceSetup), CriteriaOperator.Parse(criteria));
            if (sellingPriceList.Count > 0)
            {
                return sellingPriceList[0] as SellingPriceSetup;
            }
            else
                return null;
        }

        public static XPCollection GetByContactId(int ContactId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            string criteria = "ContactId=" + ContactId.ToString();
            XPCollection cashierList = new XPCollection(session, typeof(SellingPriceSetup), CriteriaOperator.Parse(criteria));
            if (cashierList.Count > 0)
            {
                return cashierList;
            }
            else
                return null;
        }

        public static SellingPriceSetup GetByContactIdAndInventoryId(int ContactId, int stockInventoryId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            string criteria = "ContactId=" + ContactId.ToString() + " AND StockInventoryId=" + stockInventoryId.ToString();
            XPCollection sellingPriceList = new XPCollection(session, typeof(SellingPriceSetup), CriteriaOperator.Parse(criteria));
            if (sellingPriceList.Count > 0)
            {
                return sellingPriceList[0] as SellingPriceSetup;
            }
            else
                return null;
        }


        public static SellingPriceSetup GetByIsDealerCustomer(Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            var criteria = new BinaryOperator("IsCustomerDealer", true, BinaryOperatorType.Equal);
            XPCollection sellingPriceList = new XPCollection(session, typeof(SellingPriceSetup), criteria );
            if (sellingPriceList.Count > 0)
            {
                return sellingPriceList[0] as SellingPriceSetup;
            }
            else
                return null;
        }

        public static SellingPriceSetup GetByIsDealer(Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            var criteria = new BinaryOperator("IsDealer", true, BinaryOperatorType.Equal);
            XPCollection sellingPriceList = new XPCollection(session, typeof(SellingPriceSetup), criteria );
            if (sellingPriceList.Count > 0)
            {
                return sellingPriceList[0] as SellingPriceSetup;
            }
            else
                return null;
        }
        public static SellingPriceSetup SetSpecialPrice(int StockInventoryId, decimal sellingPrice, bool IsNotVATinclusive, int DocumentId, int hostBranchId, int? CustomerId = null, int? MemberId = null, int? BranchId = null, int? ContactId=null, int? PersonnelId = null, int? ProviderId = null, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            SellingPriceSetup specialPrice = null;

            if (CustomerId != null)
            {


                specialPrice = SellingPriceSetup.GetByCustomerIdAndInventoryId(Convert.ToInt32(CustomerId), StockInventoryId, session);

                if (specialPrice == null)
                {
                    specialPrice = new SellingPriceSetup(session);
                    specialPrice.StockInventoryId = StockInventoryId;
                    specialPrice.CustomerId = CustomerId;
                }

            }

            if (MemberId != null)
            {
                
                        specialPrice = SellingPriceSetup.GetByMemberIdAndInventoryId(Convert.ToInt32(MemberId), StockInventoryId, session);

                        if (specialPrice == null)
                        {
                            specialPrice = new SellingPriceSetup(session);
                            specialPrice.StockInventoryId = StockInventoryId;
                            specialPrice.MemberId = MemberId;
                        }
                   
            }

            if (BranchId != null)
            {
                specialPrice = SellingPriceSetup.GetByBranchIdAndInventoryId(Convert.ToInt32(BranchId), StockInventoryId, session);

                if (specialPrice == null)
                {
                    specialPrice = new SellingPriceSetup(session);
                    specialPrice.StockInventoryId = StockInventoryId;
                    specialPrice.BranchId = BranchId;
                }
            }

            if (ContactId != null)
            {
                specialPrice = SellingPriceSetup.GetByContactIdAndInventoryId(Convert.ToInt32(ContactId), StockInventoryId, session);

                if (specialPrice == null)
                {
                    specialPrice = new SellingPriceSetup(session);
                    specialPrice.StockInventoryId = StockInventoryId;
                    specialPrice.ContactId = ContactId;
                }
            }

            if (PersonnelId != null)
            {
                specialPrice = SellingPriceSetup.GetByPersonnelIdAndInventoryId(Convert.ToInt32(PersonnelId), StockInventoryId, session);

                if (specialPrice == null)
                {
                    specialPrice = new SellingPriceSetup(session);
                    specialPrice.StockInventoryId = StockInventoryId;
                    specialPrice.PersonnelId = PersonnelId;
                }
            }

            if (ProviderId != null)
            {
                specialPrice = SellingPriceSetup.GetByProviderIdAndInventoryId(Convert.ToInt32(ProviderId), StockInventoryId, session);

                if (specialPrice == null)
                {
                    specialPrice = new SellingPriceSetup(session);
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
      public static SellingPriceSetup SetSpecialPrice(int StockInventoryId, decimal sellingPrice, bool IsNotVATinclusive, int DocumentId, int hostBranchId, Customer Customer = null, Enterprise.Types.Generated.XPO.Coop.Member Member = null, Branch Branch= null, Contact Contact=null, Personnel Personnel = null, Provider Provider = null, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            SellingPriceSetup specialPrice = null;

            if (Customer != null)
            {
                specialPrice = SellingPriceSetup.GetByCustomerIdAndInventoryId(Convert.ToInt32(Customer.CustomerId), StockInventoryId, session);

                if (specialPrice == null)
                {
                    specialPrice = new SellingPriceSetup(session);
                    specialPrice.StockInventoryId = StockInventoryId;
                    specialPrice.CustomerId = Customer.CustomerId;
                }
            }

            if ( Member != null)
            {
                specialPrice = SellingPriceSetup.GetByMemberIdAndInventoryId(Convert.ToInt32(Member.MemberId), StockInventoryId, session);
                if (specialPrice == null)
                {
                    specialPrice = new SellingPriceSetup(session);
                    specialPrice.StockInventoryId = StockInventoryId;
                    specialPrice.MemberId = Member.MemberId;
                }

            }

            if (Branch != null)
            {
                specialPrice = SellingPriceSetup.GetByBranchIdAndInventoryId(Convert.ToInt32(Branch.BranchId), StockInventoryId, session);
                if (specialPrice == null)
                {
                    specialPrice = new SellingPriceSetup(session);
                    specialPrice.StockInventoryId = StockInventoryId;
                    specialPrice.BranchId = Branch.BranchId;
                }
            }

            if (Contact != null)
            {
                specialPrice = SellingPriceSetup.GetByContactIdAndInventoryId(Convert.ToInt32(Contact.ContactId), StockInventoryId, session);
                if (specialPrice == null)
                {
                    specialPrice = new SellingPriceSetup(session);
                    specialPrice.StockInventoryId = StockInventoryId;
                    specialPrice.ContactId = Contact.ContactId;
                }

            }

            if (Personnel != null)
            {
                specialPrice = SellingPriceSetup.GetByPersonnelIdAndInventoryId(Convert.ToInt32(Personnel.PersonnelId), StockInventoryId, session);
                if (specialPrice == null)
                {
                    specialPrice = new SellingPriceSetup(session);
                    specialPrice.StockInventoryId = StockInventoryId;
                    specialPrice.PersonnelId = Personnel.PersonnelId;
                }
            }

            if (Provider != null)
            {
                specialPrice = SellingPriceSetup.GetByProviderIdAndInventoryId(Convert.ToInt32(Provider.ProviderId), StockInventoryId, session);
                if (specialPrice == null)
                {
                    specialPrice = new SellingPriceSetup(session);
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
 
        public static SellingPriceSetup GetSpecialPrice(int StockInventoryId, int hostBranchId, int? CustomerId = null, int? MemberId = null, int? BranchId = null, int? ContactId=null, int? PersonnelId = null, int? ProviderId = null, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            SellingPriceSetup specialPrice = null;

            if (CustomerId != null)
            {
                specialPrice = SellingPriceSetup.GetByCustomerIdAndInventoryId(Convert.ToInt32(CustomerId), StockInventoryId, session);

            }

            if (MemberId != null)
            {
                specialPrice = SellingPriceSetup.GetByMemberIdAndInventoryId(Convert.ToInt32(MemberId), StockInventoryId, session);

               
            }

            if (BranchId != null)
            {
                specialPrice = SellingPriceSetup.GetByBranchIdAndInventoryId(Convert.ToInt32(BranchId), StockInventoryId, session);

            }

            if (ContactId != null)
            {
                specialPrice = SellingPriceSetup.GetByContactIdAndInventoryId(Convert.ToInt32(ContactId), StockInventoryId, session);

             
            }

            if (PersonnelId != null)
            {
                specialPrice = SellingPriceSetup.GetByPersonnelIdAndInventoryId(Convert.ToInt32(PersonnelId), StockInventoryId, session);

            }

            if (ProviderId != null)
            {
                specialPrice = SellingPriceSetup.GetByProviderIdAndInventoryId(Convert.ToInt32(ProviderId), StockInventoryId, session);

            }

            return specialPrice;

        }


        public static SellingPriceSetup GetSpecialPrice(int StockInventoryId, int hostBranchId, Customer Customer = null, Enterprise.Types.Generated.XPO.Coop.Member Member = null, Branch Branch= null, Contact Contact=null, Personnel Personnel = null, Provider Provider = null, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            SellingPriceSetup specialPrice = null;

            if (Customer != null)
            {
                specialPrice = SellingPriceSetup.GetByCustomerIdAndInventoryId(Convert.ToInt32(Customer.CustomerId), StockInventoryId, session);

            }

            if ( Member != null)
            {
                specialPrice = SellingPriceSetup.GetByMemberIdAndInventoryId(Convert.ToInt32(Member.MemberId), StockInventoryId, session);               
            }

            if (Branch != null)
            {
                specialPrice = SellingPriceSetup.GetByBranchIdAndInventoryId(Convert.ToInt32(Branch.BranchId), StockInventoryId, session);
            }

            if (Contact != null)
            {
                specialPrice = SellingPriceSetup.GetByContactIdAndInventoryId(Convert.ToInt32(Contact.ContactId), StockInventoryId, session);             
            }

            if (Personnel != null)
            {
                specialPrice = SellingPriceSetup.GetByPersonnelIdAndInventoryId(Convert.ToInt32(Personnel.PersonnelId), StockInventoryId, session);
            }

            if (Provider != null)
            {
                specialPrice = SellingPriceSetup.GetByProviderIdAndInventoryId(Convert.ToInt32(Provider.ProviderId), StockInventoryId, session);
            }

            return specialPrice;

        }
       public SellingPriceSetup() : base(new Session()) { }
        public SellingPriceSetup(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
