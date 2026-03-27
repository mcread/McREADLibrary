using System;
using System.Data;
using McREAD.Types.HotelResort;

namespace McREAD.Types.HotelResort.DTO
{
    public class RoomStatusDTO
    {
        public int RoomStatusId { get; set; }
        public string RoomStatusDescription { get; set; }
     //   public XPCollection<Room> resort_Rooms { get; set; }
    }

    public static class RoomStatusMapper
    {
        public static RoomStatusDTO MapToDTO(RoomStatus persistentObject)
        {
            if (persistentObject == null) return null;

            return new RoomStatusDTO
            {
                RoomStatusId = persistentObject.RoomStatusId,
                RoomStatusDescription = persistentObject.RoomStatusDescription,
               // resort_Rooms = persistentObject.resort_Rooms,
            };
        }
    }
}
