namespace UniversityRoomBookingSystem.Models
{
   
    public class BookingData
    {
        public string BookingID { get; set; }
        public string RoomID { get; set; }
        public string LecturerName { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
    }
}
