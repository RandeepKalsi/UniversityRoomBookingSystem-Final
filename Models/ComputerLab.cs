namespace UniversityRoomBookingSystem.Models
{
    public class ComputerLab : Room
    {
        public int WorkstationCount { get; private set; }
        public override string RoomType => "Computer Lab";

        public ComputerLab(string roomID, string name, int capacity,
                           List<string> equipment, int workstationCount)
            : base(roomID, name, capacity, equipment)
        {
            if (workstationCount < 0)
                throw new ArgumentException("Workstation count cannot be negative.");

            if (workstationCount > capacity)
                throw new ArgumentException("Workstation count cannot exceed room capacity.");
            WorkstationCount = workstationCount;
        }

        public override void DisplayDetails()
        {
            base.DisplayDetails();
            Console.WriteLine($"Workstations: {WorkstationCount}");
        }
    }
}
