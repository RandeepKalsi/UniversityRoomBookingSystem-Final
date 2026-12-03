using System.Text.Json;
using UniversityRoomBookingSystem.Models;

namespace UniversityRoomBookingSystem.Services
{
    public class DataService
    {
        private readonly string dataFolder =
            Path.Combine(AppContext.BaseDirectory, "Data");

        private readonly JsonSerializerOptions options =
            new JsonSerializerOptions { WriteIndented = true };

        public DataService()
        {
            Directory.CreateDirectory(dataFolder);
        }

        private string RoomsFile => Path.Combine(dataFolder, "rooms.json");
        private string BookingsFile => Path.Combine(dataFolder, "bookings.json");

        public void SaveRooms(List<Room> rooms)
        {
            var data = rooms.Select(room => new
            {
                RoomType = room.RoomType,
                room.RoomID,
                room.Name,
                room.Capacity,
                room.Equipment,
                WorkstationCount = room is ComputerLab lab
                    ? lab.WorkstationCount : (int?)null
            }).ToList();

            File.WriteAllText(RoomsFile, JsonSerializer.Serialize(data, options));
           new Logger().Log("Rooms data saved successfully.");
        }

        public List<Room> LoadRooms()
        {
            if (!File.Exists(RoomsFile)) return new List<Room>();

            JsonDocument document;

            try
            {
                document = JsonDocument.Parse(File.ReadAllText(RoomsFile));
            }
            catch (JsonException ex)
            {
                throw new InvalidDataException(
                    "The rooms JSON file contains invalid data.", ex);
            }

            using (document)
            {

                List<Room> rooms = new List<Room>();

                foreach (JsonElement item in document.RootElement.EnumerateArray())
                {
                    string type = item.GetProperty("RoomType").GetString();
                    string id = item.GetProperty("RoomID").GetString();
                    string name = item.GetProperty("Name").GetString();
                    int capacity = item.GetProperty("Capacity").GetInt32();

                    List<string> equipment =
                        JsonSerializer.Deserialize<List<string>>(
                            item.GetProperty("Equipment").GetRawText()) ?? new List<string>();

                    Room room = type switch
                    {
                        "Standard Room" => new StandardRoom(id, name, capacity, equipment),
                        "Computer Lab" => new ComputerLab(id, name, capacity, equipment,
                            item.GetProperty("WorkstationCount").GetInt32()),
                        "Lecture Theatre" => new LectureTheatre(id, name, capacity, equipment),
                        _ => throw new InvalidDataException("Unknown room type: " + type)
                    };
                    rooms.Add(room);
                }
                return rooms;
            }
        }

        public void SaveBookings(List<Booking> bookings)
        {
            List<BookingData> data = bookings.Select(b => new BookingData
            {
                BookingID = b.BookingID,
                RoomID = b.BookedRoom.RoomID,
                LecturerName = b.LecturerName,
                StartTime = b.StartTime,
                EndTime = b.EndTime
            }).ToList();

            File.WriteAllText(BookingsFile, JsonSerializer.Serialize(data, options));
            new Logger().Log("Bookings data saved successfully.");
        }

        public List<Booking> LoadBookings(List<Room> rooms)
        {
            if (!File.Exists(BookingsFile)) return new List<Booking>();

            List<BookingData> data =
                JsonSerializer.Deserialize<List<BookingData>>(
                    File.ReadAllText(BookingsFile)) ?? new List<BookingData>();

            List<Booking> bookings = new List<Booking>();
            foreach (BookingData item in data)
            {
                Room room = rooms.FirstOrDefault(r =>
                    r.RoomID.Equals(item.RoomID, StringComparison.OrdinalIgnoreCase));

                if (room != null)
                    bookings.Add(new Booking(item.BookingID, room, item.LecturerName,
                        item.StartTime, item.EndTime));
            }
            return bookings;
        }
    }
}
