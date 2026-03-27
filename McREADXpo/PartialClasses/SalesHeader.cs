using System;
using System.Collections;
using System.Linq;
using System.Text;
using  DevExpress.Xpo;
using DevExpress.Data.Filtering ;
using DevExpress.Xpo.DB ;


namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class SalesHeader : IEntityReadOnly
    {


        public SalesHeader Load(Int32 salesHeaderId)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, salesHeaderId) as SalesHeader;

        }


        public static SalesHeader GetBySalesHeaderId(Int32 salesHeaderId, Session session = null)

        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            return session.GetObjectByKey(typeof(SalesHeader), salesHeaderId, true) as SalesHeader;

        }


        public static SalesHeader GetByDocumentId(Int32 documentId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string criteria = "DocumentId=" + documentId.ToString();
            XPCollection SalesHeaderList = new XPCollection(session, typeof(SalesHeader), CriteriaOperator.Parse(criteria));
            if (SalesHeaderList.Count > 0)
                return SalesHeaderList[0] as SalesHeader;
            else
                return null;
        }

        public void CancelEntry(bool isDoNotUpdateInventory, bool IsEnableInventory, out string items)
        {
            XPCollection salesDetailList = SalesDetail.GetBySalesHeaderId(this.SalesHeaderId);
            foreach (SalesDetail saleItem in salesDetailList)
            {
                saleItem.CancelEntry(isDoNotUpdateInventory, IsEnableInventory);
            }

            this.IsCancelled = true;
            this.Save();
            this.Reload();
            items = SalesDetail.GetItemsAsString(this.SalesHeaderId);
        }



        public SalesHeader UpdateDR_DocumentIds(int? DR_DocumentId, bool isRemove = false)
        {
            if (DR_DocumentId != null)
            {
                if (this.DR_DocumentIds == null)
                    this.DR_DocumentIds = DR_DocumentId.ToString();
                else
                {
                    bool isAP_VoucherIdExists = false;
                    int[] nums = Array.ConvertAll(this.DR_DocumentIds.Split(','), int.Parse);
                    foreach (int n in nums)
                    {
                        if (n == DR_DocumentId)
                        {
                            isAP_VoucherIdExists = true;
                            break;
                        }
                    }
                    if (!isAP_VoucherIdExists && !isRemove)
                        this.DR_DocumentIds += "," + DR_DocumentId;
                    else
                    {
                        if (isRemove)
                        {
                            int numIndex = Array.IndexOf(nums, DR_DocumentId);
                            nums = nums.Where((val, idx) => idx != numIndex).ToArray();
                        }
                        //     else                            
                        //       nums = nums.Where(val => val != AP_VoucherId).ToArray();

                        if (nums.Length > 0)
                            this.DR_DocumentIds = nums.Select(a => a.ToString()).Aggregate((i, j) => i + "," + j);
                        else
                            this.DR_DocumentIds = null;
                    }
                }
            }

            this.Save();
            this.Reload();
            return this;
        }

        public static int GetSalesHeaderIdByDeliveryId(Delivery deliveryHeader, Session session = null)
        {
            if (session == null)
                session = new Session();

            int retVal = 0;



            string strSQL = "SELECT SalesHeaderId from SalesHeader where DR_DocumentIds LIKE '%" + Convert.ToString(deliveryHeader.DocumentId) + "%'";
            SelectedData result = session.ExecuteQuery(strSQL);


            if (result.ResultSet.Length > 0)
            {
                if (result.ResultSet[0].Rows.Length > 0)
                    if (result.ResultSet[0].Rows[0].Values.Length > 0)
                        retVal = Convert.ToInt32(result.ResultSet[0].Rows[0].Values[0]);
            }

            if (retVal==0)
            {
                strSQL = "SELECT SalesHeaderId From SalesHeader Where DeliveryId=" + deliveryHeader.DeliveryId;
                if (result.ResultSet.Length > 0)
                {
                    if (result.ResultSet[0].Rows.Length > 0)
                        if (result.ResultSet[0].Rows[0].Values.Length > 0)
                            retVal = Convert.ToInt32(result.ResultSet[0].Rows[0].Values[0]);
                }
            }


            return retVal;
        }

    }
}
