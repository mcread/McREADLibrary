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

    public partial class CustomMenuItem
    {
        public static CustomMenuItem GetByKey(CompositeKeyFieldStruct key,Session session = null)
        {
            if (session == null)
                session = new Session();

            return session.GetObjectByKey(typeof(CustomMenuItem), key, true) as CustomMenuItem;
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
            return new XPCollection(session, typeof(CustomMenuItem));
        }


        public static CustomMenuItem Append(string controlName, string nameSpace, string getType,string caption , int? accessRoleId=null, Session session = null)
        {
            if (session == null)
                { if (XpoDefault.Session == null) session = new Session(); else  { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}}

            var key = new CompositeKeyFieldStruct();
            key.MenuItemName = controlName;
            key.PageGroupName = nameSpace;
            CustomMenuItem MenuItem = session.GetObjectByKey(typeof(CustomMenuItem), key) as CustomMenuItem;
            if (MenuItem == null)
            {
                MenuItem = new CustomMenuItem(session);
                MenuItem.CompositeKeyField.MenuItemName = controlName;
                MenuItem.CompositeKeyField.PageGroupName = nameSpace;
                MenuItem.MenuItemType = getType;
                MenuItem.Caption = caption;
                MenuItem.Save();
            }
            return MenuItem;
        }

        //public void Update(int? accessRoleId)
        //{
       
        //    if (accessRoleId != null)
        //    {
        //        if (this.AccessRoleIds == null)
        //            this.AccessRoleIds = accessRoleId.ToString();
        //        else
        //        {
        //            bool isRoleIdExist = false;
        //            int[] nums = Array.ConvertAll(this.AccessRoleIds.Split(','), int.Parse);
        //            foreach (int n in nums)
        //            {
        //                if (n == accessRoleId)
        //                    isRoleIdExist = true;
        //            }
        //            if (!isRoleIdExist)
        //                this.AccessRoleIds += "," + accessRoleId;
        //            else
        //            {
        //                int numIndex = Array.IndexOf(nums, accessRoleId);
        //                nums = nums.Where((val, idx) => idx != numIndex).ToArray();
        //                if (nums.Length > 0)
        //                    this.AccessRoleIds = nums.Select(a => a.ToString()).Aggregate((i, j) => i + "," + j);
        //                else
        //                    this.AccessRoleIds = null;
        //            }
        //        }
        //    }
        //    this.Save();
        //}

        public static bool IsExists(string controlName, string nameSpace, out CustomMenuItem MenuItem, Session session = null)
        {
            if (session == null)
            {
                if (XpoDefault.Session == null)
                    session = new Session();
                else
                    session = XpoDefault.Session;
            }


            var key = new CompositeKeyFieldStruct();
            key.MenuItemName = controlName;
            key.PageGroupName = nameSpace;
           
           
            MenuItem = session.GetObjectByKey(typeof(CustomMenuItem), key) as CustomMenuItem;
           
            if (MenuItem == null)
            {
                return false;
            }
            // MenuItem = null;
            return true;
        }

        //public bool IsAllowed(string accessRoleId)
        //{
        //    bool isRoleIdExist = false;

        //    if (accessRoleId != null)
        //    {
        //        if (this.AccessRoleIds != null)
        //        {
        //            int[] nums = Array.ConvertAll(this.AccessRoleIds.Split(','), int.Parse);
        //            int[] num2 = Array.ConvertAll(accessRoleId.Split(','), int.Parse);
        //            foreach (int n in nums)
        //            {
        //                foreach (int m in num2)
        //                    if (n == m)
        //                    {
        //                        isRoleIdExist = true;
        //                        break;
        //                    }
        //            }

        //        }
        //    }
        //    return isRoleIdExist;
        //}
           

        public void DeleteMenuItem(Session session=null)            
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else  { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}}

            session.Delete(this);
            session.PurgeDeletedObjects();


        }

        public static XPCollection GetByPageGroupName(string pageGroupName, Session session = null )
            
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; } }


            XPCollection menuItems = new XPCollection(session, typeof(CustomMenuItem), CriteriaOperator.Parse("CompositeKeyField.PageGroupName='" + pageGroupName + "'"));
            return menuItems;
        }

        public static CustomMenuItem GetByMenuItemName(string menuItemName, Session session = null)

        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; } }


            XPCollection menuItems = new XPCollection(session, typeof(CustomMenuItem), CriteriaOperator.Parse("CompositeKeyField.MenuItemName='" + menuItemName + "'"));
            if (menuItems.Count > 0)
                return menuItems[0] as CustomMenuItem;
            return null;
        }

        public CustomMenuItem() : base(new Session()) { }
        public CustomMenuItem(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
