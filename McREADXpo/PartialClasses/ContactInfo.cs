using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using System;
using DevExpress.Data.Filtering;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class ContactInfo
    {
        public ContactInfo Load(Int32 contactInfoId)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, contactInfoId) as ContactInfo;

        }


        public static XPCollection GetByCustomerId(Int32 customerId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            var op1 = new BinaryOperator("CustomerId", customerId, BinaryOperatorType.Equal);
            // var op2 = new BinaryOperator("DocumentId", documentId, BinaryOperatorType.Equal);
            return new XPCollection(session, typeof(ContactInfo), op1);// GroupOperator.Combine(GroupOperatorType.And, op1, op2));

        }


        public static ContactInfo GetByContactInfoId(Int32 contactInfoId, Session session=null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            return session.GetObjectByKey(typeof(ContactInfo), contactInfoId) as ContactInfo;

        }



        public static ContactInfo Get2ndAddressByCustomer(Customer customer, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            BinaryOperator op2 = null;
            var op1 = new BinaryOperator("CustomerId", customer.CustomerId, BinaryOperatorType.Equal);
            if (customer.ContactInfoId != null)
                op2 = new BinaryOperator("ContactInfoId", Convert.ToInt32(customer.ContactInfoId), BinaryOperatorType.NotEqual);

            XPCollection contactInfoList = null;
            //string criteria = "CustomerId=" + customer.customerId.ToString();
            if (customer.ContactInfoId != null)
                contactInfoList = new XPCollection(session, typeof(ContactInfo), GroupOperator.Combine(GroupOperatorType.And, op1, op2));
            else
                contactInfoList = new XPCollection(session, typeof(ContactInfo), op1);

            if (contactInfoList.Count > 0)
                return contactInfoList[0] as ContactInfo;
            else
                return null;
        }

        // Fields...
        private int _PersonnelId;
        private int _ProviderId;
        private int _CustomerId;
        private int _ContactId;

        public int ContactId
        {
            get
            {
                return _ContactId;
            }
            set
            {
                SetPropertyValue("ContactId", ref _ContactId, value);
            }
        }


        public int CustomerId
        {
            get
            {
                return _CustomerId;
            }
            set
            {
                SetPropertyValue("CustomerId", ref _CustomerId, value);
            }
        }


        public int ProviderId
        {
            get
            {
                return _ProviderId;
            }
            set
            {
                SetPropertyValue("ProviderId", ref _ProviderId, value);
            }
        }


        public int PersonnelId
        {
            get
            {
                return _PersonnelId;
            }
            set
            {
                SetPropertyValue("PersonnelId", ref _PersonnelId, value);
            }
        }
    }
}
