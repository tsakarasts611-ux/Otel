using System;

namespace OtelKiralamaOtomasyonu.Models
{
    public enum ReservationStatus
    {
        Active,
        CheckedIn,
        CheckedOut,
        Cancelled
    }

    public class Reservation
    {
        public int ReservationID { get; set; }
        public int CustomerID { get; set; }
        public int RoomID { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public decimal TotalPrice { get; set; }
        public DateTime CreatedAt { get; set; }
        public ReservationStatus Status { get; set; }

        public int NumberOfNights => (int)(CheckOutDate - CheckInDate).TotalDays;

        public string StatusText
        {
            get
            {
                return Status switch
                {
                    ReservationStatus.Active => "📅 Aktif",
                    ReservationStatus.CheckedIn => "🏨 Check-in Yapıldı",
                    ReservationStatus.CheckedOut => "🚪 Check-out Yapıldı",
                    ReservationStatus.Cancelled => "❌ İptal Edildi",
                    _ => "Bilinmiyor"
                };
            }
        }
    }
}