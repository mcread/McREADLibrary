using System;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
using Enterprise.Types.GeneratedTypes.XPO;
namespace Enterprise.Types.Generated.XPO.Timekeeping
{

    public partial class VerificationMode
    {
        public static VerificationMode GetByMachineId(int checkTypeId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            return session.GetObjectByKey(typeof(VerificationMode), checkTypeId) as VerificationMode;
        }

        public static VerificationMode GetByDescription(string description, Session session = null)
        {
            try
            {
                if (session == null)
                { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

                BinaryOperator filter1 = new BinaryOperator("Description", description, BinaryOperatorType.Equal);

                var obj = new XPCollection(session, typeof(Timekeeping_UserLog), filter1);

                if (obj != null)
                    return obj[0] as VerificationMode;

            }
            catch (Exception err)
            {
                System.Console.Write(err.Message);
            }
            return null;
        }
        public VerificationMode() : base(new Session()) { }
        public VerificationMode(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
