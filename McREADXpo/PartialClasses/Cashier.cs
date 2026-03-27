using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;


namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class Cashier
    {

        public static Cashier GetByCashierId(Int32 id, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            return session.GetObjectByKey(typeof(Cashier), id) as Cashier;
        }
        public static Cashier GetByPersonnelId(int personnelId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            string criteria = "PersonnelId=" + personnelId.ToString();
            XPCollection cashierList = new XPCollection(session, typeof(Cashier), CriteriaOperator.Parse(criteria));
            if (cashierList.Count > 0)
            {
                return cashierList[0] as Cashier;
            }
            else
                return null;
        }

        public static Cashier GrantCashierRole(int personnelId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            Cashier cashier = null;
            string criteria = "PersonnelId=" + personnelId.ToString();
            XPCollection cashierList = new XPCollection(session, typeof(Cashier), CriteriaOperator.Parse(criteria));
            if (cashierList.Count > 0)
            {
                cashier = cashierList[0] as Cashier;
                cashier.IsActive = true;
                cashier.GrantAccessDate = DateTime.Now;
                cashier.Save();
            }
            else
            {
                cashier = new Cashier(session);
                cashier.PersonnelId = Convert.ToInt32(personnelId);
                cashier.IsActive = true;
                cashier.GrantAccessDate = DateTime.Now;
                cashier.Save();
            }

            return cashier;
        }


        public static Cashier RevokeCashierRole(int personnelId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            Cashier cashier = null;
            string criteria = "PersonnelId=" + personnelId.ToString();
            XPCollection cashierList = new XPCollection(session, typeof(Cashier), CriteriaOperator.Parse(criteria));
            if (cashierList.Count > 0)
            {
                cashier = cashierList[0] as Cashier;
                cashier.IsActive = false;
                cashier.RevokeAccessDate = DateTime.Now;
                cashier.Save();
            }
            else
            {

            }

            return cashier;
        }
    }
}

