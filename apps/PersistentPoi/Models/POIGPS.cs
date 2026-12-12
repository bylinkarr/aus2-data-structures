using System.Globalization;
using System.Collections;

namespace Sem2_Neupauer.Models
{
    public class POIGPS : DynamicHash.IData<POIGPS>
    {
        public GPSPosition Position { get; set; }
        public int ValidCount { get; set; }
        public int Id1 { get; set; }
        public int Adress1 { get; set; } = -1;
        public int Id2 { get; set; }
        public int Adress2 { get; set; } = -1;

        public POIGPS()
        {
            Position = new GPSPosition(0, 0);
        }

        public POIGPS(GPSPosition position)
        {
            Position = new GPSPosition(position);
        }

        public POIGPS(POIGPS anotherModel)
        {
            Position = new GPSPosition(anotherModel.Position);
            ValidCount = anotherModel.ValidCount;
            Id1 = anotherModel.Id1;
            Adress1 = anotherModel.Adress1;
            Id2 = anotherModel.Id2;
            Adress2 = anotherModel.Adress2;
        }

        public bool Equals(POIGPS data)
        {
            return Position.Latitude == data.Position.Latitude && Position.Longitude == data.Position.Longitude;
        }

        public POIGPS Instance()
        {
            return new POIGPS(this);
        }

        public int GetSize()
        {
            return sizeof(double) * 2 + sizeof(int) * 5;
        }

        public BitArray GetHash()
        {
            double latitude = Position.Latitude;
            double longitude = Position.Longitude;
            // Kladna aj zaporna nula musia mat rovnaky hash.
            if (latitude == 0)
            {
                latitude = 0;
            }
            if (longitude == 0)
            {
                longitude = 0;
            }

            List<byte> list = new List<byte>();
            byte[] latitudeBytes = BitConverter.GetBytes(latitude);
            byte[] longitudeBytes = BitConverter.GetBytes(longitude);
            for (int i = 0; i < sizeof(double); i++)
            {
                list.Add(latitudeBytes[i]);
                list.Add(longitudeBytes[i]);
            }
            return new BitArray(list.ToArray());
        }

        public bool Add(int id, int adress)
        {
            if (ValidCount == 2)
            {
                return false;
            }

            if (ValidCount == 0)
            {
                Id1 = id;
                Adress1 = adress;
            }
            else
            {
                Id2 = id;
                Adress2 = adress;
            }

            ValidCount++;
            return true;
        }

        public bool Remove(int id)
        {
            if (ValidCount > 0 && Id1 == id)
            {
                Id1 = Id2;
                Adress1 = Adress2;
            }
            else if (ValidCount != 2 || Id2 != id)
            {
                return false;
            }

            Id2 = 0;
            Adress2 = -1;
            ValidCount--;
            if (ValidCount == 0)
            {
                Id1 = 0;
                Adress1 = -1;
            }

            return true;
        }

        public byte[] ToByteList()
        {
            List<byte> list = new List<byte>();
            list.AddRange(BitConverter.GetBytes(Position.Latitude));
            list.AddRange(BitConverter.GetBytes(Position.Longitude));
            list.AddRange(BitConverter.GetBytes(ValidCount));
            list.AddRange(BitConverter.GetBytes(Id1));
            list.AddRange(BitConverter.GetBytes(Adress1));
            list.AddRange(BitConverter.GetBytes(Id2));
            list.AddRange(BitConverter.GetBytes(Adress2));
            return list.ToArray();
        }

        public void FromByteList(byte[] list, int position = 0)
        {
            double latitude = BitConverter.ToDouble(list, position);
            position += sizeof(double);
            double longitude = BitConverter.ToDouble(list, position);
            position += sizeof(double);
            Position = new GPSPosition(latitude, longitude);
            ValidCount = BitConverter.ToInt32(list, position);
            position += sizeof(int);
            Id1 = BitConverter.ToInt32(list, position);
            position += sizeof(int);
            Adress1 = BitConverter.ToInt32(list, position);
            position += sizeof(int);
            Id2 = BitConverter.ToInt32(list, position);
            position += sizeof(int);
            Adress2 = BitConverter.ToInt32(list, position);
        }

        public string GetString()
        {
            string gps = Position.Latitude.ToString("F5", CultureInfo.InvariantCulture) + ", " + Position.Longitude.ToString("F5", CultureInfo.InvariantCulture);
            return $"GPS: {gps}, ValidCount: {ValidCount}, [Id: {Id1}, Adress: {Adress1}], [Id: {Id2}, Adress: {Adress2}]";
        }
    }
}
