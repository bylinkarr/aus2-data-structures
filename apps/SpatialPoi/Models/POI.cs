namespace Sem1_Neupauer.Models
{
    public class POI
    {
        public POI(int id, string name, string description, string address, GPSPosition position, long createdAt, long updatedAt)
        {
            Id = id;
            Name = name;
            Description = description;
            Address = address;
            Position = position;
            CreatedAt = createdAt;
            UpdatedAt = updatedAt;
            IsActive = true;
        }

        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Address { get; set; }
        public GPSPosition Position { get; set; }
        public long CreatedAt { get; set; }
        public long UpdatedAt { get; set; }
        public bool IsActive { get; set; }
    }
}
