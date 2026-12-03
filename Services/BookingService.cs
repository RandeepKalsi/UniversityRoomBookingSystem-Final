using UniversityRoomBookingSystem.Interfaces;
using UniversityRoomBookingSystem.Models;

namespace UniversityRoomBookingSystem.Services
{
    public class BookingService : IBookable
    {
        private List<Booking> bookings = new List<Booking>();
        private readonly Logger logger;

        public BookingService(Logger logger) { this.logger = logger; }

        public bool IsAvailable(string roomID, DateTime startTime, DateTime endTime)
        {
            if (startTime >= endTime) return false;

            return !bookings.Any(booking =>
                booking.BookedRoom.RoomID.Equals(roomID, StringComparison.OrdinalIgnoreCase) &&
                startTime < booking.EndTime && endTime > booking.StartTime);
        }

        public bool CreateBooking(string bookingID, Room room, string lecturerName,
                                  DateTime startTime, DateTime endTime)
        {
            if (string.IsNullOrWhiteSpace(bookingID) ||
                string.IsNullOrWhiteSpace(lecturerName) || room == null)
            {
                Console.WriteLine("Please enter valid booking details.");
                return false;
            }

            if (startTime <= DateTime.Now || endTime <= startTime)
            {
                Console.WriteLine("Choose a future start time and an end time after it.");
                return false;
            }

            if (bookings.Any(b => b.BookingID.Equals(
                bookingID, StringComparison.OrdinalIgnoreCase)))
            {
                Console.WriteLine("That booking ID is already in use.");
                return false;
            }

            if (!IsAvailable(room.RoomID, startTime, endTime))
            {
                Console.WriteLine("That room is already booked for that time.");
                return false;
            }

            bookings.Add(new Booking(bookingID, room, lecturerName, startTime, endTime));
            logger.Log("Created booking " + bookingID);
            Console.WriteLine("Booking created successfully.");
            return true;
        }

        public void ViewBookings()
        {
            if (bookings.Count == 0) { Console.WriteLine("No bookings found."); return; }
            foreach (Booking booking in bookings)
            {
                Console.WriteLine("\n-------------------------");
                booking.DisplayBooking();
            }
        }

        public Booking SearchBooking(string bookingID)
        {
            return bookings.FirstOrDefault(b =>
                b.BookingID.Equals(bookingID ?? "", StringComparison.OrdinalIgnoreCase));
        }

        public List<Booking> GetAllBookings() => new List<Booking>(bookings);

        public void LoadBookings(List<Booking> savedBookings)
        {
            bookings = savedBookings ?? new List<Booking>();
        }
    }
}
