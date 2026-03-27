using System;
using System.Data;
using McREAD.Types.HotelResort;


namespace McREAD.Types.HotelResort.DTO
{
    public class FoodSetDetailDTO
    {
        public int FoodSetDetailId { get; set; }
        public int FoodSetId { get; set; }
        public int FoodId { get; set; }
        public int StockInventoryId { get; set; }
    }

    public static class FoodSetDetailMapper
    {
        public static FoodSetDetailDTO MapToDTO(FoodSetDetail persistentObject)
        {
            if (persistentObject == null) return null;

            return new FoodSetDetailDTO
            {
                FoodSetDetailId = persistentObject.FoodSetDetailId,
                FoodSetId = persistentObject.FoodSetId,
                FoodId = persistentObject.FoodId,
                StockInventoryId = persistentObject.StockInventoryId,
            };
        }
    }
}
