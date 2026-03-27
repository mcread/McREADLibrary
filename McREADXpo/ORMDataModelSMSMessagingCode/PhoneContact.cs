using System;
using DevExpress.Xpo;
using DevExpress.Xpo.Metadata;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using DevExpress.Xpo.DB;

namespace Enterprise.Types.Generated.XPO.SMSMessaging
{

    public partial class PhoneContact
    {
        public PhoneContact(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }




        public static int GetRowCount(Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            var rows = session.ExecuteScalar("Select Count(*) from PhoneContact");
            return Convert.ToInt32(rows);
        }

        public static XPCollection GetAll(Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // string criteria = "VoucherId=" + VoucherId.ToString();

            return new XPCollection(session, typeof(PhoneContact));
        }
        public static PhoneContact GetByPhoneContactId(string id, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            return session.GetObjectByKey(typeof(PhoneContact), id) as PhoneContact;
        }


        public static XPDataView GetLookUpOfficeBranches()
        {
            var xpDataViewLookup = new XPDataView();
            var xpDataViewPropertyPhoneNumber = new DataViewProperty();
            var xpDataViewPropertyAlias = new DataViewProperty();
            var xpDataViewPropertyBranchId = new DataViewProperty();

            xpDataViewPropertyPhoneNumber.Name = "PhoneNumber";
            xpDataViewPropertyPhoneNumber.ValueType = typeof(string);
            xpDataViewPropertyAlias.Name = "PhoneNumberAlias";
            xpDataViewPropertyAlias.ValueType = typeof(string);
            xpDataViewPropertyBranchId.Name = "BranchId";
            xpDataViewPropertyBranchId.ValueType = typeof(int?);

            xpDataViewLookup.Properties.AddRange(new DevExpress.Xpo.DataViewProperty[] { xpDataViewPropertyPhoneNumber, xpDataViewPropertyAlias, xpDataViewPropertyBranchId });

            SelectedData resultSet = new Session().ExecuteQuery(" SELECT PhoneContact.PhoneNumber, PhoneContact.PhoneNumberAlias, PhoneNumber.BranchId FROM PhoneContact ");

            xpDataViewLookup.LoadData(resultSet);
            return xpDataViewLookup;

        }

    }

}
