namespace UniversityRoomBookingSystem.Models
{
    public class StandardRoom : Room
    {
        public override string RoomType => "Standard Room";

        public StandardRoom(string roomID, string name, int capacity, List<string> equipment)
            : base(roomID, name, capacity, equipment) { }

        public override void DisplayDetails()
        {
            base.DisplayDetails();
            Console.WriteLine("Room purpose: General teaching and meetings");
        }
    }
}
