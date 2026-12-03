namespace UniversityRoomBookingSystem.Models
{
    public abstract class Room
    {
        public string RoomID { get; private set; }
        public string Name { get; private set; }
        public int Capacity { get; private set; }
        public List<string> Equipment { get; private set; }

        public abstract string RoomType { get; }

        protected Room(string roomID, string name, int capacity, List<string> equipment)
        {
            if (string.IsNullOrWhiteSpace(roomID))
                throw new ArgumentException("Room ID is required.");
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Room name is required.");
            if (capacity <= 0)
                throw new ArgumentException("Capacity must be greater than zero.");

            RoomID = roomID.Trim();
            Name = name.Trim();
            Capacity = capacity;
            Equipment = equipment ?? new List<string>();
        }

        public virtual void DisplayDetails()
        {
            Console.WriteLine($"\nRoom type: {RoomType}");
            Console.WriteLine($"Room ID: {RoomID}");
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Capacity: {Capacity}");
            Console.WriteLine($"Equipment: {string.Join(", ", Equipment)}");
        }
    }
}
