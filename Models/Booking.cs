namespace UniversityRoomBookingSystem.Models
{
    public class Booking
    {
        public string BookingID { get; private set; }
        public Room BookedRoom { get; private set; }
        public string LecturerName { get; private set; }
        public DateTime StartTime { get; private set; }
        public DateTime EndTime { get; private set; }

        public Booking(string bookingID, Room bookedRoom, string lecturerName,
                       DateTime startTime, DateTime endTime)
        {
            if(string.IsNullOrWhiteSpace(bookingID))
                throw new ArgumentException("Booking ID is required.");
            if(bookedRoom == null)
                throw new ArgumentNullException("A room must be selected.");
            if(string.IsNullOrWhiteSpace(lecturerName))
                throw new ArgumentException("Lecturer name is required.");
            if(startTime >= endTime)
                throw new ArgumentException("Start time must be before end time.");
            BookingID = bookingID;
            BookedRoom = bookedRoom;
            LecturerName = lecturerName;
            StartTime = startTime;
            EndTime = endTime;
        }

        public void DisplayBooking()
        {
            Console.WriteLine($"Booking ID: {BookingID}");
            Console.WriteLine($"Room: {BookedRoom.RoomID} - {BookedRoom.Name}");
            Console.WriteLine($"Lecturer: {LecturerName}");
            Console.WriteLine($"From: {StartTime:dd/MM/yyyy HH:mm}");
            Console.WriteLine($"To: {EndTime:dd/MM/yyyy HH:mm}");
        }
    }
}
