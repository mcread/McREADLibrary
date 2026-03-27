using System;
using System.Data;
using McREAD.Types.HotelResort;

namespace McREAD.Types.HotelResort.DTO
{
    public class CateringDTO
    {
        public int CateringId { get; set; }
        public int CustomerId { get; set; }
        public string EmailAddress { get; set; }
        public int FoodSetId { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
        public DateTime TransactionDate { get; set; }
        public DateTime EventDate { get; set; }
        public string PaymentReference { get; set; }
        public int NumberOfPeople { get; set; }
        public string ContactNumber { get; set; }
        public string SpecialNote { get; set; }
    }

    public static class CateringMapper
    {
        public static CateringDTO MapToDTO(Catering persistentObject)
        {
            if (persistentObject == null) return null;

            return new CateringDTO
            {
                CateringId = persistentObject.CateringId,
                CustomerId = persistentObject.CustomerId,
                EmailAddress = persistentObject.EmailAddress,
                FoodSetId = persistentObject.FoodSetId,
                UnitPrice = persistentObject.UnitPrice,
                TotalPrice = persistentObject.TotalPrice,
                TransactionDate = persistentObject.TransactionDate,
                EventDate = persistentObject.EventDate,
                PaymentReference = persistentObject.PaymentReference,
                NumberOfPeople = persistentObject.NumberOfPeople,
                ContactNumber = persistentObject.ContactNumber,
                SpecialNote = persistentObject.SpecialNote,
            };
        }
    }
}
