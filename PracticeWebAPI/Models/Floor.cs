namespace ParkingSlotAllocatorAPI.Models
{
    public class Floor
    {
        public string FloorName { get; set; }

        public double TotalSlots { get; set; }

        public double UsedSlots { get; set; }

        public List<Vehicle> Vehicles { get; set; } = new();

        public Floor(string name, double slots)
        {
            FloorName = name;
            TotalSlots = slots;
            UsedSlots = 0;
        }
    }
}