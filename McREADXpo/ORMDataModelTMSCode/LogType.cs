using System;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
namespace Enterprise.Types.Generated.XPO.Timekeeping
{

    public partial class LogType
    {

        public static LogType GetByLogTypeId(int checkTypeId, string SDK, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            LogType.CompoundKeyStruct key = new CompoundKeyStruct();
            key.CheckType = Convert.ToByte(checkTypeId);
            key.SDK = SDK;
            return session.GetObjectByKey(typeof(LogType), key) as LogType;
        }

        public static LogType GetByDescription(string description, string sdk, Session session = null)
        {
            try
            {

                if (session == null)
                { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

                CriteriaOperator filter = GroupOperator.Combine(GroupOperatorType.And, new BinaryOperator("CompoundKey.SDK", sdk, BinaryOperatorType.Equal), new BinaryOperator("Description", description, BinaryOperatorType.Equal));

                //BinaryOperator filter1 = new BinaryOperator("Description", description, BinaryOperatorType.Equal);

                var obj = new XPCollection(session, typeof(LogType), filter);

                if (obj != null)
                    return obj[0] as LogType;

            }
            catch (Exception err)
            {
                System.Console.Write(err.Message);
            }
            return null;
        }
        public LogType() : base(new Session()) { }

        public LogType(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
