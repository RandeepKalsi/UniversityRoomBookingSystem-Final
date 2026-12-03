using UniversityRoomBookingSystem.Models;

namespace UniversityRoomBookingSystem.Services
{
    public class RoomService
    {
        private readonly List<Room> rooms = new List<Room>();
        private readonly Logger logger;

        public RoomService(Logger logger) { this.logger = logger; }

        public void AddRoom(Room room)
        {
            if (room == null) throw new ArgumentNullException(nameof(room));
            if (SearchByID(room.RoomID) != null)
                throw new InvalidOperationException("A room with that ID already exists.");
            rooms.Add(room);
            logger.Log("Added room " + room.RoomID);
        }

        public List<Room> GetAllRooms() => new List<Room>(rooms);

        public void ViewRooms()
        {
            if (rooms.Count == 0) { Console.WriteLine("No rooms available."); return; }
            foreach (Room room in rooms) room.DisplayDetails();
        }

        public Room SearchByID(string roomID)
        {
            return rooms.FirstOrDefault(r =>
                r.RoomID.Equals(roomID ?? "", StringComparison.OrdinalIgnoreCase));
        }

        public List<Room> SearchByName(string name)
        {
            return rooms.Where(r =>
                r.Name.Contains(name ?? "", StringComparison.OrdinalIgnoreCase)).ToList();
        }

      
        public void SortByCapacity()
        {
            for (int i = 0; i < rooms.Count - 1; i++)
            {
                for (int j = 0; j < rooms.Count - i - 1; j++)
                {
                    if (rooms[j].Capacity > rooms[j + 1].Capacity)
                    {
                        Room temp = rooms[j];
                        rooms[j] = rooms[j + 1];
                        rooms[j + 1] = temp;
                    }
                }
            }
            logger.Log("Sorted rooms by capacity.");
        }

        public List<Room> CheckSuitability(int minimumCapacity, List<string> requiredEquipment)
        {
            requiredEquipment ??= new List<string>();
            return rooms.Where(room =>
                room.Capacity >= minimumCapacity &&
                requiredEquipment.All(required =>
                    room.Equipment.Any(item =>
                        item.Equals(required, StringComparison.OrdinalIgnoreCase))))
                .ToList();
        }
    }
}
