using System;

namespace OtelKiralamaOtomasyonu.Models
{
    public enum RoomType
    {
        TekKişi = 1,
        ÇiftKişi = 2,
        AileOdası = 3,
        Lüks = 4
    }

    public enum RoomStatus
    {
        Müsait,
        Dolu,
        Bakımda
    }

    public class Room
    {
        public int RoomID { get; set; }
        public string RoomNumber { get; set; }
        public RoomType RoomType { get; set; }
        public int Capacity { get; set; }
        public decimal PricePerNight { get; set; }
        public RoomStatus Status { get; set; }

        public string StatusText
        {
            get
            {
                return Status switch
                {
                    RoomStatus.Müsait => "✅ Müsait",
                    RoomStatus.Dolu => "🔴 Dolu",
                    RoomStatus.Bakımda => "🔧 Bakımda",
                    _ => "Bilinmiyor"
                };
            }
        }

        public string RoomTypeText
        {
            get
            {
                return RoomType switch
                {
                    RoomType.TekKişi => "Tek Kişi Oda",
                    RoomType.ÇiftKişi => "Çift Kişi Oda",
                    RoomType.AileOdası => "Aile Odası",
                    RoomType.Lüks => "Lüks Oda",
                    _ => "Bilinmiyor"
                };
            }
        }
    }
}