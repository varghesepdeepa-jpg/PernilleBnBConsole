using PernilleBnBConsole.Interface;
using PernilleBnBConsole.Models;

namespace PernilleBnBConsole.Services;

public class BookingService : IBookingService
{

    private const int TotalParkingSpaces = 2;

    private readonly IRoomRepository _roomRepo;
    private readonly List<Booking> _bookings = new List<Booking>();

    public BookingService(IRoomRepository roomRepo)
    {
        _roomRepo = roomRepo;
    }

    // ── Availability ──────────────────────────────────────────────────────────

    public bool IsRoomAvailable(int roomNumber, DateOnly checkIn, DateOnly checkOut)
    {
        foreach (Booking booking in _bookings)
        {
            if (booking.Room.RoomNumber == roomNumber)
            {
                if (booking.Status != BookingStatus.Cancelled)
                {
                    if (booking.CheckIn < checkOut && booking.CheckOut > checkIn)
                    {
                        return false; // Room is already booked in this period
                    }
                }
            }
        }
        return true; // No overlap found, room is available
    }

    public IEnumerable<Room> GetAvailableRooms(DateOnly checkIn, DateOnly checkOut)
    {
        List<Room> availableRooms = new List<Room>();

        foreach (Room room in _roomRepo.GetAllRooms())
        {
            if (IsRoomAvailable(room.RoomNumber, checkIn, checkOut))
            {
                availableRooms.Add(room);
            }
        }

        return availableRooms;
    }

    // ── Parking ───────────────────────────────────────────────────────────────

    public int ParkingSpacesUsed(DateOnly checkIn, DateOnly checkOut)
    {
        int count = 0;

        foreach (Booking booking in _bookings)
        {
            if (booking.ParkingRequested == true)
            {
                if (booking.Status != BookingStatus.Cancelled)
                {
                    if (booking.CheckIn < checkOut && booking.CheckOut > checkIn)
                    {
                        count++;
                    }
                }
            }
        }

        return count;
    }

    public bool IsParkingAvailable(DateOnly checkIn, DateOnly checkOut)
    {
        int spacesUsed = ParkingSpacesUsed(checkIn, checkOut);

        if (spacesUsed < TotalParkingSpaces)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    // ── Booking ───────────────────────────────────────────────────────────────

    public Booking CreateBooking(Guest guest, int roomNumber, DateOnly checkIn, DateOnly checkOut, bool requestParking = false)
    {
        Room room = _roomRepo.GetRoomByNumber(roomNumber);

        if (room == null)
        {
            throw new ArgumentException("Room " + roomNumber + " does not exist.");
        }

        if (IsRoomAvailable(roomNumber, checkIn, checkOut) == false)
        {
            throw new InvalidOperationException("Room " + roomNumber + " is not available from " + checkIn + " to " + checkOut + ".");
        }

        if (requestParking == true)
        {
            if (IsParkingAvailable(checkIn, checkOut) == false)
            {
                throw new InvalidOperationException("No parking spaces are available for the requested period.");
            }
        }

        Booking booking = new Booking(guest, room, checkIn, checkOut, requestParking);
        booking.Confirm();
        _bookings.Add(booking);

        return booking;
    }

    public bool CancelBooking(int bookingId)
    {
        Booking booking = GetBookingById(bookingId);

        if (booking == null)
        {
            return false;
        }

        if (booking.Status == BookingStatus.Cancelled)
        {
            return false;
        }

        booking.Cancel();
        return true;
    }

    // ── Cost estimate ─────────────────────────────────────────────────────────

    public decimal CalculateCost(int roomNumber, DateOnly checkIn, DateOnly checkOut)
    {
        Room room = _roomRepo.GetRoomByNumber(roomNumber);

        if (room == null)
        {
            throw new ArgumentException("Room " + roomNumber + " does not exist.");
        }

        int nights = checkOut.DayNumber - checkIn.DayNumber;

        if (nights <= 0)
        {
            throw new ArgumentException("Check-out must be after check-in.");
        }

        decimal totalCost = nights * room.PricePerNight;
        return totalCost;
    }

    // ── Query helpers ─────────────────────────────────────────────────────────

    public IReadOnlyList<Booking> GetAllBookings()
    {
        return _bookings;
    }

    public Booking GetBookingById(int id)
    {
        foreach (Booking booking in _bookings)
        {
            if (booking.BookingId == id)
            {
                return booking;
            }
        }
        return null;
    }

    public IEnumerable<Booking> GetBookingsForGuest(string email)
    {
        List<Booking> guestBookings = new List<Booking>();

        foreach (Booking booking in _bookings)
        {
            if (booking.Guest.Email.ToLower() == email.ToLower())
            {
                guestBookings.Add(booking);
            }
        }

        return guestBookings;
    }
}