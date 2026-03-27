using System;
using System.Data;
using McREAD.Types.HotelResort;

namespace McREAD.Types.HotelResort.DTO
{
    public class RoomDTO
    {
        public int RoomId { get; set; }
        public string RoomName { get; set; }
        public int RoomTypeId { get; set; }
        public int NumberOfBeds { get; set; }
        public string AmenityIds { get; set; }
        public int BranchId { get; set; }
        public int RoomStatusId { get; set; }
        public decimal RoomNightRate { get; set; }
        public decimal RoomDayRate { get; set; }
        public int InventoryId { get; set; }
        public int MaxAdult { get; set; }
        public int MaxChild { get; set; }
     }

    public static class RoomMapper
    {
        public static RoomDTO MapToDTO(HotelRoom persistentObject)
        {
            if (persistentObject == null) return null;

            return new RoomDTO
            {
                RoomId = persistentObject.RoomId,
                RoomName = persistentObject.RoomName,
                RoomTypeId = persistentObject.RoomTypeId,
                NumberOfBeds = persistentObject.NumberOfBeds,
                AmenityIds = persistentObject.AmenityIds,
                BranchId = persistentObject.BranchId,
                RoomStatusId = persistentObject.RoomStatusId,
                RoomNightRate = persistentObject.RoomNightRate,
                RoomDayRate = persistentObject.RoomDayRate,
                InventoryId = persistentObject.InventoryId,
                MaxAdult = persistentObject.MaxAdult,
                MaxChild = persistentObject.MaxChild,
            };
        }
   
    
    }
}
