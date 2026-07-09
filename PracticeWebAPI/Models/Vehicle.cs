namespace ParkingSlotAllocatorAPI.Models
{
    public class Vehicle
    {
        public int Id { get; set; }

        public string VehicleNumber { get; set; }

        public VehicleType Type { get; set; }

        // NEW
        public string FloorName { get; set; }

        public DateTime EntryTime { get; set; }

        public Vehicle()
        {
        }

        public Vehicle(string number, VehicleType type)
        {
            VehicleNumber = number;
            Type = type;
            EntryTime = DateTime.Now;
        }
    }
}