namespace UniversityRoomBookingSystem.Models
{
    public class LectureTheatre : Room
    {
        public override string RoomType => "Lecture Theatre";

        public LectureTheatre(string roomID, string name, int capacity, List<string> equipment)
            : base(roomID, name, capacity, equipment) { }
    }
}
