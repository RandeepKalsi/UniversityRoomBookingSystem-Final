namespace UniversityRoomBookingSystem.Interfaces
{
    public interface IBookable
    {
        bool IsAvailable(string roomID, DateTime startTime, DateTime endTime);
    }
}
