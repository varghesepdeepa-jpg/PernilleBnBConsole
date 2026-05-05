namespace PernilleBnBConsole.Models;

public enum BookingStatus
{
    Pending,
    Confirmed,
    Cancelled,
    CheckedIn,
    CheckedOut
}

public class Booking
{
    // ── Check-in rules: 14:00–22:30 (must give ETA if after 20:00) ──────────
    public static readonly TimeOnly CheckInOpen = new(14, 0);
    public static readonly TimeOnly CheckInClose = new(22, 30);
    public static readonly TimeOnly LateArrivalCutoff = new(20, 0);

    // ── Check-out rule: no later than 12:00 on departure day ────────────────
    public static readonly TimeOnly CheckOutLatest = new(12, 0);

    private static int _nextId = 1;

    public int BookingId { get; }
    public Guest Guest { get; }
    public Room Room { get; }
    public DateOnly CheckIn { get; }
    public DateOnly CheckOut { get; }
    public bool ParkingRequested { get; set; }
    public BookingStatus Status { get; private set; } = BookingStatus.Pending;

    // Number of nights = CheckOut − CheckIn (e.g. 3 Jan → 5 Jan = 2 nights)
    public int Nights => CheckOut.DayNumber - CheckIn.DayNumber;

    // Total cost estimate
    public decimal TotalCost => Nights * Room.PricePerNight;

    public Booking(Guest guest, Room room, DateOnly checkIn, DateOnly checkOut, bool parkingRequested = false)
    {
        if (checkOut <= checkIn)
            throw new ArgumentException("Check-out date must be after check-in date.");

        BookingId = _nextId++;
        Guest = guest;
        Room = room;
        CheckIn = checkIn;
        CheckOut = checkOut;
        ParkingRequested = parkingRequested;
    }

    public void Confirm()
    { Status = BookingStatus.Confirmed; }
    public void Cancel()
    { Status = BookingStatus.Cancelled; }
    public void CheckIn_()
    { Status = BookingStatus.CheckedIn; }
    public void CheckOut_()
    { Status = BookingStatus.CheckedOut; }

    //public override string ToString() =>
    //    $"Booking #{BookingId} | {Guest.FullName} | {Room} | " +
    //    $"{CheckIn} → {CheckOut} ({Nights} night(s)) | " +
    //    $"Total: {TotalCost} DKK | Status: {Status}" +
    //    (ParkingRequested ? " | Parking requested" : "");

    public override string ToString()
    {
        string summary = string.Format("Booking #{0} | {1} | {2} | {3} → {4} ({5} night(s)) | Total: {6} SEK | Status: {7}",
            this.BookingId,
            this.Guest.FullName,
            this.Room,
            this.CheckIn,
            this.CheckOut,
            this.Nights,
            this.TotalCost,
            this.Status);

        if (this.ParkingRequested)
        {
            summary += " | Parking requested";
        }

        return summary;
    }
}