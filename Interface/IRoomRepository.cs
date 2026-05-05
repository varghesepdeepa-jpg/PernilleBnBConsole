using PernilleBnBConsole.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace PernilleBnBConsole.Interface
{
    public interface IRoomRepository
    {
        IReadOnlyList<Room> GetAllRooms();
        Room? GetRoomByNumber(int roomNumber);
    }
}
