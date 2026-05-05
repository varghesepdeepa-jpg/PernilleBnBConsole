using PernilleBnBConsole.Services;
using PernilleBnBConsole.Models;


// ── Bootstrap ────────────────────────────────────────────────────────────────
var roomRepo = new RoomRepository();
var bookingService = new BookingService(roomRepo);

Console.WriteLine("╔══════════════════════════════════════════╗");
Console.WriteLine("║   Pernille's Bed & Breakfast – Skagen    ║");
Console.WriteLine("╚══════════════════════════════════════════╝");
Console.WriteLine();

bool running = true;
while (running)
{
    Console.WriteLine("─── Main Menu ───────────────────────────────");
    Console.WriteLine(" 1. List all rooms");
    Console.WriteLine(" 2. Check room availability");
    Console.WriteLine(" 3. Get cost estimate");
    Console.WriteLine(" 4. Make a booking");
    Console.WriteLine(" 5. Cancel a booking");
    Console.WriteLine(" 6. List all bookings");
    Console.WriteLine(" 0. Exit");
    Console.Write("Choose: ");
    var choice = Console.ReadLine()?.Trim();
    Console.WriteLine();

    switch (choice)
    {
        // ── 1. All rooms (No string interpolation) ─────────────────
        case "1":
            Console.WriteLine("── Rooms at Pernille's B&B ──");
            foreach (Room r in roomRepo.GetAllRooms())
            {
                Console.WriteLine("  " + r.ToString());
            }
            break;

        // ── 2. Availability (No Tuples) ────────────────────────────
        case "2":
            DateOnly checkInSearch, checkOutSearch;
            if (ReadDates(out checkInSearch, out checkOutSearch))
            {
                List<Room> available = bookingService.GetAvailableRooms(checkInSearch, checkOutSearch).ToList();
                if (available.Count == 0)
                    Console.WriteLine("  No rooms available.");
                else
                    Console.WriteLine(string.Format("  {0} room(s) available:", available.Count));

                foreach (Room r in available)
                {
                    Console.WriteLine("  → " + r.ToString());
                }
            }
            break;

        // ── 3. Cost Estimate ───────────────────────────────────────
        case "3":
            Console.Write("  Room number (1-4): ");
            int selectedRoomNumber;
            if (!int.TryParse(Console.ReadLine(), out selectedRoomNumber)) break;

            DateOnly checkInDate, checkOutDate;
            if (ReadDates(out checkInDate, out checkOutDate))
            {
                try
                {
                    decimal cost = bookingService.CalculateCost(selectedRoomNumber, checkInDate, checkOutDate);
                    int nights = checkOutDate.DayNumber - checkInDate.DayNumber;
                    // Ancient string.Format
                    Console.WriteLine(string.Format("  Estimated cost: {0} night(s) × {1} SEK = {2} SEK",
                        nights, roomRepo.GetRoomByNumber(selectedRoomNumber).PricePerNight, cost));
                }
                catch (Exception ex)
                {
                    Console.WriteLine("  Error: " + ex.Message);
                }
            }
            break;

        // ── 4. Make a Booking ──────────────────────────────────────
        case "4":
            Console.Write("  First name: ");
            string fn = Console.ReadLine();
            Console.Write("  Last name: ");
            string ln = Console.ReadLine();
            Guest guest = new Guest(fn, ln, "", "");

            Console.Write("  Room number (1-4): ");
            int selectedRoomId;
            if (!int.TryParse(Console.ReadLine(), out selectedRoomId)) break;

            DateOnly bookingStart, bookingEnd;
            if (ReadDates(out bookingStart, out bookingEnd))
            {
                try
                {
                    Booking b = bookingService.CreateBooking(guest, selectedRoomId, bookingStart, bookingEnd, false);
                    Console.WriteLine("\n  ✓ Booking confirmed!\n  " + b.ToString());
                }
                catch (Exception ex) { Console.WriteLine("  ✗ " + ex.Message); }
            }
            break;

        case "0":
            running = false;
            break;
    }
}


// ── Helpers (Old way uses 'out' parameters instead of Tuples) ───────
static bool ReadDates(out DateOnly checkIn, out DateOnly checkOut)
{
    checkIn = default(DateOnly);
    checkOut = default(DateOnly);

    Console.Write("  Check-in  (yyyy-MM-dd): ");
    if (!DateOnly.TryParse(Console.ReadLine(), out checkIn)) return false;

    Console.Write("  Check-out (yyyy-MM-dd): ");
    if (!DateOnly.TryParse(Console.ReadLine(), out checkOut)) return false;

    return true;
}
