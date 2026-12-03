using UniversityRoomBookingSystem.Models;
using UniversityRoomBookingSystem.Services;

namespace UniversityRoomBookingSystem
{
    internal class Program
    {
        private static void Main()
        {
            DataService dataService = new DataService();
            Logger logger = new Logger();
            RoomService roomService = new RoomService(logger);
            BookingService bookingService = new BookingService(logger);

            try
            {
                List<Room> savedRooms = dataService.LoadRooms();
                if (savedRooms.Count > 0)
                {
                    foreach (Room room in savedRooms)
                        roomService.AddRoom(room);
                    Console.WriteLine("Saved rooms loaded.");
                }
                else
                {
                    AddSampleRooms(roomService);
                    dataService.SaveRooms(roomService.GetAllRooms());
                    Console.WriteLine("Sample rooms created and saved.");
                }

                bookingService.LoadBookings(
                    dataService.LoadBookings(roomService.GetAllRooms()));

                RunMenu(roomService, bookingService, dataService);
            }
            catch (Exception ex)
            {
                logger.LogError("The application could not start correctly.", ex);
                Console.WriteLine($"Application error: {ex.Message}");
            }
        }

        private static void AddSampleRooms(RoomService service)
        {
            service.AddRoom(new StandardRoom("R101", "Tutorial Room 1", 30,
                new List<string> { "Whiteboard", "Projector" }));
            service.AddRoom(new ComputerLab("C201", "Computer Lab 1", 25,
                new List<string> { "Computers", "Projector", "Whiteboard" }, 25));
            service.AddRoom(new LectureTheatre("L301", "Main Lecture Theatre", 120,
                new List<string> { "Projector", "Microphone", "Speakers" }));
        }

        private static void RunMenu(RoomService rooms, BookingService bookings,
                                    DataService data)
        {
            bool running = true;
            while (running)
            {
                Console.WriteLine("\n===== UNIVERSITY ROOM BOOKING SYSTEM =====");
                Console.WriteLine("1. View all rooms");
                Console.WriteLine("2. Search room by ID");
                Console.WriteLine("3. Search room by name");
                Console.WriteLine("4. Sort rooms by capacity");
                Console.WriteLine("5. Check room suitability");
                Console.WriteLine("6. Create a booking");
                Console.WriteLine("7. View all bookings");
                Console.WriteLine("8. Search booking by ID");
                Console.WriteLine("9. Exit");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            rooms.ViewRooms();
                            break;
                        case "2":
                            Console.Write("Enter room ID: ");
                            Room foundById = rooms.SearchByID(Console.ReadLine());
                            if (foundById == null) Console.WriteLine("Room not found.");
                            else foundById.DisplayDetails();
                            break;
                        case "3":
                            Console.Write("Enter room name: ");
                            List<Room> foundByName = rooms.SearchByName(Console.ReadLine());
                            if (foundByName.Count == 0) Console.WriteLine("No matching rooms.");
                            foreach (Room room in foundByName) room.DisplayDetails();
                            break;
                        case "4":
                            rooms.SortByCapacity();
                            rooms.ViewRooms();
                            break;
                        case "5":
                            Console.Write("Minimum capacity required: ");
                            if (!int.TryParse(Console.ReadLine(), out int capacity) || capacity < 1)
                            {
                                Console.WriteLine("Enter a valid positive capacity.");
                                break;
                            }
                            Console.Write("Required equipment (comma-separated): ");
                            List<string> equipment = (Console.ReadLine() ?? "")
                                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                                .Select(x => x.Trim())
                                .Where(x => x.Length > 0)
                                .ToList();
                            List<Room> suitable = rooms.CheckSuitability(capacity, equipment);
                            if (suitable.Count == 0) Console.WriteLine("No suitable rooms found.");
                            foreach (Room room in suitable) room.DisplayDetails();
                            break;
                        case "6":
                            CreateBooking(rooms, bookings, data);
                            break;
                        case "7":
                            bookings.ViewBookings();
                            break;
                        case "8":
                            Console.Write("Enter booking ID: ");
                            Booking found = bookings.SearchBooking(Console.ReadLine());
                            if (found == null) Console.WriteLine("Booking not found.");
                            else found.DisplayBooking();
                            break;
                        case "9":
                            running = false;
                            Console.WriteLine("Goodbye!");
                            break;
                        default:
                            Console.WriteLine("Please choose an option from 1 to 9.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Something went wrong: {ex.Message}");
                }
            }
        }

        private static void CreateBooking(RoomService rooms, BookingService bookings,
                                          DataService data)
        {
            Console.Write("Booking ID: ");
            string bookingId = Console.ReadLine();

            Console.Write("Room ID: ");
            string roomId = Console.ReadLine();
            Room room = rooms.SearchByID(roomId);
            if (room == null)
            {
                Console.WriteLine("Room not found.");
                return;
            }

            Console.Write("Lecturer name: ");
            string lecturer = Console.ReadLine();

            Console.Write("Start date and time (e.g. 2026-12-01 10:00): ");
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime start))
            {
                Console.WriteLine("Invalid start date/time.");
                return;
            }

            Console.Write("End date and time (e.g. 2026-12-01 12:00): ");
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime end))
            {
                Console.WriteLine("Invalid end date/time.");
                return;
            }

            if (bookings.CreateBooking(bookingId, room, lecturer, start, end))
                data.SaveBookings(bookings.GetAllBookings());
        }
    }
}
