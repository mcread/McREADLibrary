using System;
using System.Data;
using McREAD.Types.HotelResort;

namespace McREAD.Types.HotelResort.DTO
{
    public class BookingDTO
    {
        public int BookingId { get; set; }
        public int CustomerId { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public decimal BookingAmount { get; set; }
        public DateTime TransactionDate { get; set; }
        public int NumberOfAdult { get; set; }
        public int NumberOfChildren { get; set; }
        public string PaymentImage { get; set; }
        public string PaymentReference { get; set; }
        public int RoomId { get; set; }
        public string SpecialNote { get; set; }
        public int OccupancyId { get; set; }
        public bool IsCheckIn { get; set; }
        public bool IsCheckOut { get; set; }
        public bool IsConfirmed { get; set; }
        public string CustomerEmail { get; set; }
        public string ContactNumber { get; set; }
    }

    public static class BookingMapper
    {
        public static BookingDTO MapToDTO(Booking persistentObject)
        {
            if (persistentObject == null) return null;

            return new BookingDTO
            {
                BookingId = persistentObject.BookingId,
                CustomerId = persistentObject.CustomerId,
                CheckInDate = persistentObject.CheckInDate,
                CheckOutDate = persistentObject.CheckOutDate,
                BookingAmount = persistentObject.BookingAmount,
                TransactionDate = persistentObject.TransactionDate,
                NumberOfAdult = persistentObject.NumberOfAdult,
                NumberOfChildren = persistentObject.NumberOfChildren,
                PaymentImage = persistentObject.PaymentImage,
                PaymentReference = persistentObject.PaymentReference,
                RoomId = persistentObject.RoomId,
                SpecialNote = persistentObject.SpecialNote,
                OccupancyId = persistentObject.OccupancyId,
                IsCheckIn = persistentObject.IsCheckIn,
                IsCheckOut = persistentObject.IsCheckOut,
                IsConfirmed = persistentObject.IsConfirmed,
                CustomerEmail = persistentObject.CustomerEmail,
                ContactNumber = persistentObject.ContactNumber,
            };
        }
    }
}
