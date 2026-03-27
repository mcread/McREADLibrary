using System;
using DevExpress.Xpo;
using DevExpress.Xpo.Metadata;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using Enterprise.Types.GeneratedTypes.XPO;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
namespace McREAD.Types.HotelResort
{

    public partial class HotelRoom
    {


        public static HotelRoom GetByRoomId(int RoomId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            return session.GetObjectByKey(typeof(HotelRoom), RoomId, true) as HotelRoom;
        }
        public static HotelRoom GetByRoomName(string roomName, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            var criteria = new BinaryOperator("RoomName", roomName, BinaryOperatorType.Equal);
            XPCollection roomList = new XPCollection(session, typeof(HotelRoom), criteria);
            if (roomList.Count > 0)
                return roomList[0] as HotelRoom;
            else
                return null;
        }

        public HotelRoom(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
