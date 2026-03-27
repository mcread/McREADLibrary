using System;
using System.Data;
using McREAD.Types.HotelResort;

namespace McREAD.Types.HotelResort.DTO
{
    public class RoomTypeDTO
    {
        public int RoomTypeId { get; set; }
        public string RoomTypeName { get; set; }
        //public XPCollection<Room> resort_Rooms { get; set; }
    }

    public static class RoomTypeMapper
    {
        public static RoomTypeDTO MapToDTO(RoomType persistentObject)
        {
            if (persistentObject == null) return null;

            return new RoomTypeDTO
            {
                RoomTypeId = persistentObject.RoomTypeId,
                RoomTypeName = persistentObject.RoomTypeName,
                //resort_Rooms = persistentObject.resort_Rooms,
            };
        }
    }
}
