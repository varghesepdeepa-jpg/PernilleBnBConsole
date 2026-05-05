using PernilleBnBConsole.Models;

namespace PernilleBnBConsole.Interface
{
    public interface IBookingService
    {
        // Availability
        bool IsRoomAvailable(int roomNumber, DateOnly checkIn, DateOnly checkOut);
        IEnumerable<Room> GetAvailableRooms(DateOnly checkIn, DateOnly checkOut);

        // Parking
        bool IsParkingAvailable(DateOnly checkIn, DateOnly checkOut);
        int ParkingSpacesUsed(DateOnly checkIn, DateOnly checkOut);

        // Booking
        Booking CreateBooking(Guest guest, int roomNumber, DateOnly checkIn, DateOnly checkOut, bool requestParking = false);
        bool CancelBooking(int bookingId);

        // Cost
        decimal CalculateCost(int roomNumber, DateOnly checkIn, DateOnly checkOut);

        // Queries
        IReadOnlyList<Booking> GetAllBookings();
        Booking? GetBookingById(int id);
        IEnumerable<Booking> GetBookingsForGuest(string email);
    }
}
