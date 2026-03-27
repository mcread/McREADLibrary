using System;
using System.Data;
using DevExpress.Xpo;
using McREAD.Types.HotelResort;

namespace McREAD.Types.HotelResort.DTO
{
    public class RoomOccupancyViewDTO
    {
        public int OccupancyId { get; set; }
        public int BookingId { get; set; }
        public string CustomerName { get; set; }
        public string CheckInDate { get; set; }
        public string RoomName { get; set; }
        public string RoomStatusDescription { get; set; }
        public string CheckOutDate { get; set; }
        public int NumberOfAdult { get; set; }
        public int NumberOfChildren { get; set; }
        public string ContactNumber { get; set; }
        public string CustomerEmail { get; set; }
        public bool IsCheckIn { get; set; }
        public string SpecialNote { get; set; }
    }

    public static class RoomOccupancyViewMapper
    {
        public static RoomOccupancyViewDTO MapToDTO(RoomOccupancyView persistentObject)
        {
            if (persistentObject == null) return null;

            return new RoomOccupancyViewDTO
            {
                OccupancyId = persistentObject.OccupancyId,
                BookingId = persistentObject.BookingId,
                CustomerName = persistentObject.CustomerName,
                CheckInDate = persistentObject.CheckInDate.ToString("yyyy/MM/dd"),
                RoomName = persistentObject.RoomName,
                RoomStatusDescription = persistentObject.RoomStatusDescription,
                CheckOutDate = persistentObject.CheckOutDate.ToString("yyyy/MM/dd"),
                NumberOfAdult = persistentObject.NumberOfAdult,
                NumberOfChildren = persistentObject.NumberOfChildren,
                ContactNumber = persistentObject.ContactNumber,
                CustomerEmail = persistentObject.CustomerEmail,
                IsCheckIn = persistentObject.IsCheckIn,
                SpecialNote = persistentObject.SpecialNote,
            };
        }

        public static RoomOccupancyViewDTO MapToDTO(DataViewRecord dvr)
        {
            if (dvr == null) return null;

            var dv = new RoomOccupancyViewDTO();

            dv.BookingId = Convert.ToInt32(dvr["BookingId"]);
            dv.CustomerName = Convert.ToString(dvr["CustomerName"]);
            dv.CheckInDate = Convert.ToDateTime(dvr["CheckInDate"]).ToString("yyyy/MM/dd HH:mm");
            dv.RoomName = Convert.ToString(dvr["RoomName"]);
            if (!Convert.IsDBNull(dvr["RoomStatusDescription"]))
                dv.RoomStatusDescription = Convert.ToString(dvr["RoomStatusDescription"]);
            if (!Convert.IsDBNull(dvr["CheckOutDate"]))
                dv.CheckOutDate = Convert.ToString(dvr["CheckOutDate"]);
            if (!Convert.IsDBNull(dvr["NumberOfAdult"]))
                dv.NumberOfAdult = Convert.ToInt32(dvr["NumberOfAdult"]);
            if (!Convert.IsDBNull(dvr["NumberOfChildren"]))
                dv.NumberOfChildren = Convert.ToInt32(dvr["NumberOfChildren"]);
            if (!Convert.IsDBNull(dvr["ContactNumber"]))
                dv.ContactNumber = Convert.ToString(dvr["ContactNumber"]);
            if (!Convert.IsDBNull(dvr["CustomerEmail"]))
                dv.CustomerEmail = Convert.ToString(dvr["CustomerEmail"]);

            dv.IsCheckIn = Convert.ToBoolean(dvr["IsCheckIn"]);
            if (!Convert.IsDBNull(dvr["SpecialNote"]))
                dv.SpecialNote = Convert.ToString(dvr["SpecialNote"]);

            return dv;
        }


    }
}
