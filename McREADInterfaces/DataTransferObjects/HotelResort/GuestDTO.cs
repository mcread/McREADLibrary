using System;
using System.Data;
using McREAD.Types.HotelResort;

namespace McREAD.Types.HotelResort.DTO
{
    public class GuestDTO
    {
        public int OccupancyId { get; set; }
        public int CustomerId { get; set; }
        public int RoomId { get; set; }
        public int BookingId { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public decimal DownPaymentAmount { get; set; }
        public int NumberOfAdult { get; set; }
        public int NumberOfChildren { get; set; }
    }

    public static class GuestMapper
    {
        public static GuestDTO MapToDTO(Guest persistentObject)
        {
            if (persistentObject == null) return null;

            return new GuestDTO
            {
                OccupancyId = persistentObject.OccupancyId,
                CustomerId = persistentObject.CustomerId,
                RoomId = persistentObject.RoomId,
                BookingId = persistentObject.BookingId,
                CheckInDate = persistentObject.CheckInDate,
                CheckOutDate = persistentObject.CheckOutDate,
                DownPaymentAmount = persistentObject.DownPaymentAmount,
                NumberOfAdult = persistentObject.NumberOfAdult,
                NumberOfChildren = persistentObject.NumberOfChildren,
            };
        }
    }
}
