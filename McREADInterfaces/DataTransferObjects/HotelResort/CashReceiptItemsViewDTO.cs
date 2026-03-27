using System;
using System.Data;
using DevExpress.Xpo;
using McREAD.Types.HotelResort;

namespace McREAD.Types.HotelResort.DTO
{
    public class CashReceiptItemsViewDTO
    {
        public string AccountName { get; set; }
        public int AccountId { get; set; }
    }

    public static class CashReceiptItemsViewMapper
    {
        public static CashReceiptItemsViewDTO MapToDTO(CashReceiptItemsView persistentObject)
        {
            if (persistentObject == null) return null;

            return new CashReceiptItemsViewDTO
            {
                AccountName = persistentObject.AccountName,
                AccountId = persistentObject.AccountId,
            };
        }

        public static CashReceiptItemsViewDTO MapToDTO(DataViewRecord persistentObject)
        {
            if (persistentObject == null) return null;

            CashReceiptItemsViewDTO dv = new CashReceiptItemsViewDTO();

            dv.AccountName = Convert.ToString(persistentObject["AccountName"]);
            dv.AccountId = (int) persistentObject["AccountId"];
            return dv;
        }
    }
}
