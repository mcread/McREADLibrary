using System;
using System.Data;
using McREAD.Types.HotelResort;

namespace McREAD.Types.HotelResort.DTO
{
    public class FoodDTO
    {
        public int FoodId { get; set; }
        public string FoodName { get; set; }
        public int StockId { get; set; }
        public int StockInventoryId { get; set; }
     //   public XPCollection<FoodSetDetail> FoodSetDetails { get; set; }
    }

    public static class FoodMapper
    {
        public static FoodDTO MapToDTO(Food persistentObject)
        {
            if (persistentObject == null) return null;

            return new FoodDTO
            {
                FoodId = persistentObject.FoodId,
                FoodName = persistentObject.FoodName,
                StockId = persistentObject.StockId,
                StockInventoryId = persistentObject.StockInventoryId,
                //FoodSetDetails = persistentObject.FoodSetDetails,
            };
        }
    }
}
