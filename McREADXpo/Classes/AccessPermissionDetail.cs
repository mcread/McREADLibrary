using System;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
namespace Enterprise.Types.Generated.XPO.Enterprise
{

    public partial class AccessPermissionDetail
    {
        public static AccessPermissionDetail GetByNameAndPersonnelId(string controlName, string nameSpace, int id, Session session = null)
        {
            //if (session == null)
            //{ if (XpoDefault.Session == null) session = new Session(); else { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; } }

            session = new Session();

            var key = new CompositeKeyFieldStruct();
            key.ItemName = controlName;
            key.PersonnelId = id;
            key.Namespace = nameSpace;

            AccessPermissionDetail permissionDetail = null;

            permissionDetail = session.GetObjectByKey(typeof(AccessPermissionDetail), key) as AccessPermissionDetail;

            return permissionDetail;
        }

        public static AccessPermissionDetail GetByItemName(string itemName, string nameSpace, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else  { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}}

            string criteria = "CompositeKeyField.ItemName='" + itemName.ToString() + "' AND CompositeKeyField.Namespace='" + nameSpace+"'";
            AccessPermissionDetail accessPermissionDetail = null;
            using (Session session1 = new Session())
            {
                XPCollection accessPermissionDetailList = new XPCollection(session1, typeof(AccessPermissionDetail), CriteriaOperator.Parse(criteria));

                if (accessPermissionDetailList.Count > 0)
                {
                    accessPermissionDetail = accessPermissionDetailList[0] as AccessPermissionDetail;

                    return accessPermissionDetail;
                }
                else
                    return null;
            }
        }

        public static AccessPermissionDetail Append(string controlName, string nameSpace, int id, bool? IsVisible = null, bool? IsEnabled = null, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else  { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}}


            var accessPermissionDetail = new AccessPermissionDetail(session);
            accessPermissionDetail.CompositeKeyField.ItemName = controlName;
            accessPermissionDetail.CompositeKeyField.Namespace = nameSpace;

            accessPermissionDetail.CompositeKeyField.PersonnelId = id;
            if (IsEnabled != null)
                accessPermissionDetail.Enabled = IsEnabled;
            if (IsVisible != null)
                accessPermissionDetail.Visible = IsVisible;
            accessPermissionDetail.Save();

            return accessPermissionDetail;
        }


        public static XPCollection GetAll(Session session = null)
        {

            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else  { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}}

           // string criteria = "VoucherId=" + VoucherId.ToString();

            return new XPCollection(session, typeof(AccessPermissionDetail));
        }



        public void ClearPermission(Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else  { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}}

            session.Delete(this);
            session.PurgeDeletedObjects();
        }
        public AccessPermissionDetail() : base(new Session()) { }
        public AccessPermissionDetail(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
