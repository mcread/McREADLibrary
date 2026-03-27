using System;
using System.Linq;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
using xp = Enterprise.Types.GeneratedTypes.XPO;
using System.Threading.Tasks;

namespace Enterprise.Types.Generated.XPO.Enterprise

{

    public partial class AccessPermission
    {

        public static AccessPermission GetByKey(CompositeKeyFieldStruct key,Session session = null)
        {
            if (session == null)
                session = new Session();

            return session.GetObjectByKey(typeof(AccessPermission), key, true) as AccessPermission;
        }

        public async static Task<XPCollection> GetAllAsync(Session session=null)
        {
            return await Task.Run(() => GetAll(session));
        }
        public static XPCollection GetAll(Session session = null)
        {

            if (session == null)
                 { 
                if (XpoDefault.Session == null) 
                    session = new Session(); 
                else  
                { 
                    if (XpoDefault.Session == null) 
                        session = new Session(); 
                    else 
                        session=XpoDefault.Session;
                }
            }

            // string criteria = "VoucherId=" + VoucherId.ToString();
            session.Connect();
            return new XPCollection(session, typeof(AccessPermission));
        }


        public static AccessPermission Append(string controlName, string nameSpace, string getType,string caption , int? accessRoleId=null, bool? IsHidden=false, Session session = null)
        {
            if (session == null)
                { if (XpoDefault.Session == null) session = new Session(); else  { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}}

            var key = new CompositeKeyFieldStruct();
            key.ItemName = controlName;
            key.Namespace = nameSpace;
            AccessPermission accessPermission = session.GetObjectByKey(typeof(AccessPermission), key) as AccessPermission;
            if (accessPermission == null)
            {
                accessPermission = new AccessPermission(session);
                accessPermission.CompositeKeyField.ItemName = controlName;
                accessPermission.CompositeKeyField.Namespace = nameSpace;
                accessPermission.GType = getType;
                accessPermission.Caption = caption;
                accessPermission.IsHidden = !Convert.ToBoolean(IsHidden);
                if (accessRoleId != null)
                {
                    if (accessPermission.AccessRoleIds == null)
                        accessPermission.AccessRoleIds = accessRoleId.ToString();
                    else
                    {
                        bool isRoleIdExist = false;
                        int[] nums = Array.ConvertAll(accessPermission.AccessRoleIds.Split(','), int.Parse);
                        foreach (int n in nums)
                        {
                            if (n == accessRoleId)
                                isRoleIdExist = true;
                        }
                        if (!isRoleIdExist)
                            accessPermission.AccessRoleIds += "," + accessRoleId;
                    }
                }
                accessPermission.Save();
                accessPermission.Reload();
            }
            return accessPermission;
        }

        public void Update(int? accessRoleId)
        {
       
            if (accessRoleId != null)
            {
                if (this.AccessRoleIds == null)
                    this.AccessRoleIds = accessRoleId.ToString();
                else
                {
                    bool isRoleIdExist = false;
                    int[] nums = Array.ConvertAll(this.AccessRoleIds.Split(','), int.Parse);
                    foreach (int n in nums)
                    {
                        if (n == accessRoleId)
                            isRoleIdExist = true;
                    }
                    if (!isRoleIdExist)
                        this.AccessRoleIds += "," + accessRoleId;
                    else
                    {
                        int numIndex = Array.IndexOf(nums, accessRoleId);
                        nums = nums.Where((val, idx) => idx != numIndex).ToArray();
                        if (nums.Length > 0)
                            this.AccessRoleIds = nums.Select(a => a.ToString()).Aggregate((i, j) => i + "," + j);
                        else
                            this.AccessRoleIds = null;
                    }
                }
            }
            this.Save();
            this.Reload();
        }

        public static bool IsExists(string controlName, string nameSpace, out AccessPermission accessPermission, Session session = null)
        {
            if (session == null)
            {
                if (XpoDefault.Session == null)
                    session = new Session();
                else
                    session = XpoDefault.Session;
            }


            var key = new CompositeKeyFieldStruct();
            key.ItemName = controlName;
            key.Namespace = nameSpace;
           
           
            accessPermission = session.GetObjectByKey(typeof(AccessPermission), key) as AccessPermission;
           
            if (accessPermission == null)
            {
                return false;
            }
            // accessPermission = null;
            return true;
        }

        public bool IsAllowed(string accessRoleId)
        {
            bool isRoleIdExist = false;

            if (accessRoleId != null)
            {
                if (this.AccessRoleIds != null)
                {
                    int[] nums = Array.ConvertAll(this.AccessRoleIds.Split(','), int.Parse);
                    int[] num2 = Array.ConvertAll(accessRoleId.Split(','), int.Parse);
                    foreach (int n in nums)
                    {
                        foreach (int m in num2)
                            if (n == m)
                            {
                                isRoleIdExist = true;
                                break;
                            }
                    }

                }
            }
            return isRoleIdExist;
        }
           

        public void ClearPermission(Session session=null)            
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else  { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}}

            session.Delete(this);
            session.PurgeDeletedObjects();


        }

      
        public AccessPermission() : base(new Session()) { }
        public AccessPermission(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
