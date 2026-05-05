

namespace PernilleBnBConsole.Models
{
    public class Room
    {
        public int RoomNumber { get; }
        public int SizeM2 { get; }
        public string Type { get; }           // "Single", "Double", "Family"
        public int BedCount { get; }
        public string BedType { get; }        // e.g. "1 single bed", "1 double bed"
        public decimal PricePerNight { get; }

        // Amenities (all rooms share bathroom; all have TV and WiFi)
        public bool HasFlatScreenTV { get; } = true;
        public bool HasSharedBathroom { get; } = true;

        public Room(int roomNumber, int sizeM2, string type, int bedCount, string bedType, decimal pricePerNight)
        {
            RoomNumber = roomNumber;
            SizeM2 = sizeM2;
            Type = type;
            BedCount = bedCount;
            BedType = bedType;
            PricePerNight = pricePerNight;
        }

        // public override string ToString() =>
        //   $"Room {RoomNumber} | {Type} | {SizeM2}m² | {BedType} | {PricePerNight} DKK/night";

        public override string ToString()
        {
            return "Room " + this.RoomNumber + 
                " | " + this.Type + 
                " | " + this.SizeM2 + 
                "m² | " + this.BedType + 
                " | " + this.PricePerNight + 
                " SEK/night";
        }
    }
}

