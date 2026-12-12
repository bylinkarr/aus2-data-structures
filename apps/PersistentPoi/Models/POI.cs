using System.Globalization;
using System.Collections;
using System.Text;

namespace Sem2_Neupauer.Models
{
    public class POI : HeapFile.IData<POI>
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public GPSPosition Position { get; set; }
        public long CreatedAt { get; set; }
        public long UpdatedAt { get; set; }

        public POI()
        {
            Id = 0;
            Name = "";
            Description = "";
            Position = new GPSPosition(0, 0);
            CreatedAt = 0;
            UpdatedAt = 0;
        }

        public POI(int id)
        {
            Id = id;
            Name = "";
            Description = "";
            Position = new GPSPosition(0, 0);
            CreatedAt = 0;
            UpdatedAt = 0;
        }

        public POI(int id, string name, string description, GPSPosition position, long createdAt, long updatedAt)
        {
            Id = id;
            Name = name;
            Description = description;
            if (position == null)
            {
                Position = new GPSPosition(0, 0);
            }
            else
            {
                Position = new GPSPosition(position);
            }

            CreatedAt = createdAt;
            UpdatedAt = updatedAt;
        }

        public POI(POI anotherModel)
        {
            Id = anotherModel.Id;
            Name = anotherModel.Name;
            Description = anotherModel.Description;
            Position = new GPSPosition(anotherModel.Position);
            CreatedAt = anotherModel.CreatedAt;
            UpdatedAt = anotherModel.UpdatedAt;
        }

        public bool Equals(POI data)
        {
            return Id == data.Id;
        }

        public POI Instance()
        {
            return new POI(this);
        }

        public BitArray GetHash()
        {
            return new BitArray(BitConverter.GetBytes(Id));
        }

        public int GetSize()
        {
            return sizeof(int) + sizeof(double) * 2 + sizeof(long) * 2 + sizeof(short) * 2 + sizeof(char) * 22;
        }

        public byte[] ToByteList()
        {
            if (Name.Length > 10 || Description.Length > 12)
            {
                throw new ArgumentException("Názov môže mať najviac 10 a opis 12 znakov.");
            }

            List<byte> list = new List<byte>();
            list.AddRange(BitConverter.GetBytes(Id));
            list.AddRange(BitConverter.GetBytes(Position.Latitude));
            list.AddRange(BitConverter.GetBytes(Position.Longitude));
            list.AddRange(BitConverter.GetBytes(CreatedAt));
            list.AddRange(BitConverter.GetBytes(UpdatedAt));
            list.AddRange(BitConverter.GetBytes((short)Name.Length));
            int nameEnd = list.Count + sizeof(char) * 10;
            foreach (char c in Name)
            {
                list.AddRange(BitConverter.GetBytes(c));
            }
            while (list.Count < nameEnd)
            {
                list.Add(0);
            }

            list.AddRange(BitConverter.GetBytes((short)Description.Length));
            int descriptionEnd = list.Count + sizeof(char) * 12;
            foreach (char c in Description)
            {
                list.AddRange(BitConverter.GetBytes(c));
            }
            while (list.Count < descriptionEnd)
            {
                list.Add(0);
            }

            return list.ToArray();
        }

        public void FromByteList(byte[] list, int position = 0)
        {
            Id = BitConverter.ToInt32(list, position);
            position += sizeof(int);
            double latitude = BitConverter.ToDouble(list, position);
            position += sizeof(double);
            double longitude = BitConverter.ToDouble(list, position);
            position += sizeof(double);
            Position = new GPSPosition(latitude, longitude);
            CreatedAt = BitConverter.ToInt64(list, position);
            position += sizeof(long);
            UpdatedAt = BitConverter.ToInt64(list, position);
            position += sizeof(long);
            int length = BitConverter.ToInt16(list, position);
            position += sizeof(short);
            Name = Encoding.Unicode.GetString(list, position, 10 * sizeof(char)).Substring(0, length);
            position += 10 * sizeof(char);
            length = BitConverter.ToInt16(list, position);
            position += sizeof(short);
            Description = Encoding.Unicode.GetString(list, position, 12 * sizeof(char)).Substring(0, length);
        }

        public string GetString()
        {
            string gps = Position.Latitude.ToString("F5", CultureInfo.InvariantCulture) + ", " + Position.Longitude.ToString("F5", CultureInfo.InvariantCulture);
            return $"Id: {Id}, Name: {Name}, Description: {Description}, GPS: {gps}, CreatedAt: {CreatedAt}, UpdatedAt: {UpdatedAt}";
        }
    }
}
