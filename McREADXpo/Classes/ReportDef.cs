using System;
using DevExpress.Xpo;
using DevExpress.Xpo.Metadata;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using System.Threading.Tasks;
using System.Linq;
using Enterprise.Types.GeneratedTypes.XPO;

namespace Enterprise.Types.Generated.XPO.Enterprise
{

    public partial class ReportDef
    {
        public ReportDef(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }



        public static ReportDef GetByKey(int key, Session session = null)
        {
            if (session == null)
                session = new Session();

            return session.GetObjectByKey(typeof(ReportDef), key, true) as ReportDef;
        }

        public async static Task<XPCollection> GetAllAsync(Session session = null)
        {
            return await Task.Run(() => GetAll(session));
        }
        public static XPCollection GetAll(Session session = null)
        {

            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; } }

            // string criteria = "VoucherId=" + VoucherId.ToString();
            session.Connect();
            return new XPCollection(session, typeof(ReportDef));
        }

        public ReportDef AddIfNotExist(string viewName)
        {
            Session session = new Session();
            XPCollection ReportDefs = new XPCollection(session, typeof(ReportDef), CriteriaOperator.Parse("Upper(ViewName='" + viewName.ToUpper() + "'"));
            if (ReportDefs.Count == 0)
            {
                ReportDef ReportDef = new ReportDef(session);
                ReportDef.ViewName = viewName;

                ReportDef.Save();
                return ReportDef;
            }
            else
            {
                foreach (ReportDef st in ReportDefs)
                {
                    return st;
                    break;
                }

            }
            return null;
        }

        //public bool IsAllowed(Personnel personnel)
        //{
        //    bool isAllowed = false;

        //    if (personnel != null)
        //    {
        //        if (this.PersonnelIds != null)
        //        {
        //            int[] nums = Array.ConvertAll(this.PersonnelIds.Split(','), int.Parse);
        //            int[] num2 = Array.ConvertAll(personnell.personnel.Split(','), int.Parse);
        //            foreach (int n in nums)
        //            {
        //                foreach (int m in num2)
        //                    if (n == m)
        //                    {
        //                        isAllowed = true;
        //                        break;
        //                    }
        //            }

        //        }

        //        if (this.PersonnelIds != null)
        //        { 
        //            bool isPersonnelIdExists = false;
        //        int[] nums = Array.ConvertAll(this.PersonnelIds.Split(','), int.Parse);
        //        foreach (int n in nums)
        //        {
        //            if (n == personnel.PersonnelId)
        //            {
        //                isPersonnelIdExists = true;
        //                break;
        //            }
        //        }
        //        if (!isPersonnelIdExists )
        //            this.PersonnelIds += "," + PersonnelId;
        //        else
        //        {
        //            if (isRemove)
        //            {
        //                int numIndex = Array.IndexOf(nums, PersonnelId);
        //                nums = nums.Where((val, idx) => idx != numIndex).ToArray();
        //            }
        //            //     else                            
        //            //       nums = nums.Where(val => val != checkVoucherDocumentId).ToArray();

        //            if (nums.Length > 0)
        //                this.PersonnelIds = nums.Select(a => a.ToString()).Aggregate((i, j) => i + "," + j);
        //            else
        //                this.PersonnelIds = null;
        //        }
        //    }
        //}
        //    return isRoleIdExist;
        //}


        public ReportDef UpdateAccessRoleIds(int? AccessRoleId, bool isRemove = false)
        {
            if (AccessRoleId != null)
            {
                if (this.AccessRoleIds == null)
                    this.AccessRoleIds = AccessRoleId.ToString();
                else
                {
                    bool isAccessRoleIdExists = false;
                    int[] nums = Array.ConvertAll(this.AccessRoleIds.Split(','), int.Parse);
                    foreach (int n in nums)
                    {
                        if (n == AccessRoleId)
                        {
                            isAccessRoleIdExists = true;
                            break;
                        }
                    }
                    if (!isAccessRoleIdExists && !isRemove)
                        this.AccessRoleIds += "," + AccessRoleId;
                    else
                    {
                        if (isRemove)
                        {
                            int numIndex = Array.IndexOf(nums, AccessRoleId);
                            nums = nums.Where((val, idx) => idx != numIndex).ToArray();
                        }
                        //     else                            
                        //       nums = nums.Where(val => val != checkVoucherDocumentId).ToArray();

                        if (nums.Length > 0)
                            this.AccessRoleIds = nums.Select(a => a.ToString()).Aggregate((i, j) => i + "," + j);
                        else
                            this.AccessRoleIds = null;
                    }
                }
            }

            this.Save();
            this.Reload();
            return this;
        }


        public ReportDef UpdatePersonnelIds(int? PersonnelId, bool isRemove = false)
        {
            if (PersonnelId != null)
            {
                if (this.PersonnelIds == null)
                    this.PersonnelIds = PersonnelId.ToString();
                else
                {
                    bool isPersonnelIdExists = false;
                    int[] nums = Array.ConvertAll(this.PersonnelIds.Split(','), int.Parse);
                    foreach (int n in nums)
                    {
                        if (n == PersonnelId)
                        {
                            isPersonnelIdExists = true;
                            break;
                        }
                    }
                    if (!isPersonnelIdExists && !isRemove)
                        this.PersonnelIds += "," + PersonnelId;
                    else
                    {
                        if (isRemove)
                        {
                            int numIndex = Array.IndexOf(nums, PersonnelId);
                            nums = nums.Where((val, idx) => idx != numIndex).ToArray();
                        }
                        //     else                            
                        //       nums = nums.Where(val => val != checkVoucherDocumentId).ToArray();

                        if (nums.Length > 0)
                            this.PersonnelIds = nums.Select(a => a.ToString()).Aggregate((i, j) => i + "," + j);
                        else
                            this.PersonnelIds = null;
                    }
                }
            }

            this.Save();
            this.Reload();
            return this;


        }



    }

}
