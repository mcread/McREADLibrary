using DevExpress.Data.Filtering;
using DevExpress.DocumentServices.ServiceModel.DataContracts;
using DevExpress.Xpo;
using DevExpress.Xpo.DB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    partial class Branch
    {
        public static XPCollection GetAllBranches(Session session = null)
        {

            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            // string criteria = "VoucherId=" + VoucherId.ToString();

            return new XPCollection(session, typeof(Branch));
        }
        public static Branch GetByBranchId(Int32 id, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            return session.GetObjectByKey(typeof(Branch), id) as Branch;
        }


        public static Branch GetByOfficeCode(string  officeCode, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string criteria = $"OfficeCode='{officeCode}'";
            XPCollection BranchLedgerList = new XPCollection(session, typeof(Branch), CriteriaOperator.Parse(criteria));
            if (BranchLedgerList.Count == 1)
                return BranchLedgerList[0] as Branch;
            else
                return null;
        }

        public static XPCollection GetOfficeBranches()
        {
            XPCollection resultSet = new XPCollection(new Session(), typeof(Branch));
            return resultSet;
        }

        public static XPDataView GetLookUpOfficeBranches()
        {
            var xpDataViewLookup = new XPDataView();
            var xpDataViewPropertyBranchCode = new DataViewProperty();
            var xpDataViewPropertyBranchId = new DataViewProperty();
            var xpDataViewPropertyBranchName = new DataViewProperty();

            xpDataViewPropertyBranchCode.Name = "BranchCode";
            xpDataViewPropertyBranchCode.ValueType = typeof(string);
            xpDataViewPropertyBranchId.Name = "BranchId";
            xpDataViewPropertyBranchId.ValueType = typeof(int);
            xpDataViewPropertyBranchName.Name = "BranchName";
            xpDataViewPropertyBranchName.ValueType = typeof(string);

            xpDataViewLookup.Properties.AddRange(new DevExpress.Xpo.DataViewProperty[] { xpDataViewPropertyBranchCode, xpDataViewPropertyBranchId , xpDataViewPropertyBranchName });

            SelectedData resultSet = new Session().ExecuteQuery(" SELECT Branch.BranchCode,Branch.BranchId, Branch.BranchName FROM Branch");

            xpDataViewLookup.LoadData(resultSet);
            return xpDataViewLookup;

        }
      
        public static int GetRowCount(Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            var rows = session.ExecuteScalar("Select Count(*) from Branch");
            return Convert.ToInt32(rows);
        }


        public static XPDataView GetBranchLookupByBranchIdList(int branchId, string BranchIdList, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string strWhere = ""; ;
            XPDataView xpd = null;
            string[] BranchIds = null;
            if (Branch.GetRowCount() > 0)
            {
                if (BranchIdList != null)
                {
                    BranchIds = BranchIdList.Split(',');
                    if (BranchIds.Length > 1)
                    {


                        strWhere = " AND BranchId IN (" + BranchIdList.Trim() + ")";
                    }
                    else
                        strWhere = " AND BranchId LIKE '" + BranchIdList + "%'";
                }
               // else
               //     strWhere = " BranchClass='G' OR BranchClass='S' OR BranchClass='GS' ";

                var strSQL = "SELECT Branch.BranchName, Branch.BranchId FROM Branch  WHERE (Branch.IsActive = 1 " + strWhere +") ORDER BY Branch.BranchName";
                SelectedData resultSet = session.ExecuteQuery(strSQL);

                xpd = new XPDataView();
                xpd.AddProperty("BranchName", typeof(string));
                xpd.AddProperty("BranchId", typeof(int));
                xpd.LoadData(resultSet);
            }

            return xpd;
        }


        public Branch UpdateAllowedPersonnelIds(int? personnelId, bool isRemove = false)
        {
            if (personnelId != null)
            {
                if (this.AllowedPersonnelIds == null)
                    this.AllowedPersonnelIds = personnelId.ToString();
                else
                {
                    bool isCheckVoucherDocumentIdExists = false;
                    int[] nums = Array.ConvertAll(this.AllowedPersonnelIds.Split(','), int.Parse);
                    foreach (int n in nums)
                    {
                        if (n == personnelId)
                        {
                            isCheckVoucherDocumentIdExists = true;
                            break;
                        }
                    }
                    if (!isCheckVoucherDocumentIdExists && !isRemove)
                        this.AllowedPersonnelIds += "," + personnelId;
                    else
                    {
                        if (isRemove)
                        {
                            int numIndex = Array.IndexOf(nums, personnelId);
                            nums = nums.Where((val, idx) => idx != numIndex).ToArray();
                        }
                        //     else                            
                        //       nums = nums.Where(val => val != checkVoucherDocumentId).ToArray();

                        if (nums.Length > 0)
                            this.AllowedPersonnelIds = nums.Select(a => a.ToString()).Aggregate((i, j) => i + "," + j);
                        else
                            this.AllowedPersonnelIds = null;
                    }
                }
            }

            this.Save();
            this.Reload();
            return this;
        }



    }
}
