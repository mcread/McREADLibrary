using System;
using System.Data;
using McREAD.Types.HotelResort;

namespace McREAD.Types.HotelResort.DTO
{
    public class FoodSetDTO
    {
        public int FoodSetId { get; set; }
        public string FoodSetName { get; set; }
        public decimal UnitPrice { get; set; }
        public int StockInventoryId { get; set; }
    //    public XPCollection<Catering> Caterings { get; set; }
     //   public XPCollection<FoodSetDetail> FoodSetDetails { get; set; }
    }

    public static class FoodSetMapper
    {
        public static FoodSetDTO MapToDTO(FoodSet persistentObject)
        {
            if (persistentObject == null) return null;

            return new FoodSetDTO
            {
                FoodSetId = persistentObject.FoodSetId,
                FoodSetName = persistentObject.FoodSetName,
                UnitPrice = persistentObject.UnitPrice,
                StockInventoryId = persistentObject.StockInventoryId,
                //Caterings = persistentObject.Caterings,
               // FoodSetDetails = persistentObject.FoodSetDetails,
            };
        }
    }
}
