using System;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
namespace Enterprise.Types.Generated.XPO.Timekeeping
{

    public partial class VerificationType
    {
        public static VerificationType GetByVerificationTypeId(int verificationTypeId, string SDK, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            VerificationType.CompoundKeyStruct key = new CompoundKeyStruct();
            key.VerifyTypeId = Convert.ToByte(verificationTypeId);
            key.SDK = SDK;
            return session.GetObjectByKey(typeof(VerificationType), key) as VerificationType;
        }
        public static VerificationType GetByDescription(string description, string sdk, Session session = null)
        {
            try
            {

                if (session == null)
                { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

                CriteriaOperator filter = GroupOperator.Combine(GroupOperatorType.And, new BinaryOperator("CompoundKey.SDK", sdk, BinaryOperatorType.Equal), new BinaryOperator("Description", description, BinaryOperatorType.Equal));

                // BinaryOperator filter1 = new BinaryOperator("Description", description, BinaryOperatorType.Equal);

                var obj = new XPCollection(session, typeof(VerificationType), filter);

                if (obj.Count > 0)
                    return obj[0] as VerificationType;

            }
            catch (Exception err)
            {

                System.Console.Write(err.Message);
            }
            return null;
        }

        public VerificationType() : base(new Session()) { }
        public VerificationType(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
