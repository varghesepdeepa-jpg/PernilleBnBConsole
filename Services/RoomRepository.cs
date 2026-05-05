
using PernilleBnBConsole.Models;
using PernilleBnBConsole.Interface;

namespace PernilleBnBConsole.Services;
 public class RoomRepository :IRoomRepository
    {
    private readonly List<Room> _rooms;

    public RoomRepository()
    {
        _rooms = new List<Room>
        {
            // Room 1 – 11 m², single, 1 single bed, TV — 550 DKK/night
            new Room(1, 11, "Single", 1, "1 single bed", 550m),
 
            // Room 2 – 14 m², double, 2 single beds, TV — 700 DKK/night
            new Room(2, 14, "Double", 2, "2 single beds", 700m),
 
            // Room 3 – 16 m², double, 1 double bed, TV — 765 DKK/night
            new Room(3, 16, "Double", 1, "1 double bed", 765m),
 
            // Room 4 – 24 m², family, 3 single beds, TV — 850 DKK/night
            new Room(4, 24, "Family", 3, "3 single beds", 850m),
        };
    }

    public IReadOnlyList<Room> GetAllRooms() => _rooms.AsReadOnly();

    //public Room? GetRoomByNumber(int roomNumber) =>
    //    _rooms.FirstOrDefault(r => r.RoomNumber == roomNumber);

    public Room GetRoomByNumber(int roomNumber)
    {
        foreach (Room room in _rooms)
        {
            if (room.RoomNumber == roomNumber)
            {
                return room;
            }
        }
        return null;
    }
}
    
