using System.Collections;

namespace Sem2_Neupauer.Models
{
    public class POIID : DynamicHash.IData<POIID>
    {
        public int Adress { get; set; }
        public int Id { get; set; }

        public POIID()
        {
            Adress = -1;
            Id = 0;
        }

        public POIID(int adress, int id)
        {
            Adress = adress;
            Id = id;
        }

        public POIID(POIID anotherModel)
        {
            Adress = anotherModel.Adress;
            Id = anotherModel.Id;
        }

        public bool Equals(POIID data)
        {
            return Id == data.Id;
        }

        public POIID Instance()
        {
            return new POIID(this);
        }

        public BitArray GetHash()
        {
            return new BitArray(BitConverter.GetBytes(Id));
        }

        public int GetSize()
        {
            return sizeof(int) * 2;
        }

        public byte[] ToByteList()
        {
            List<byte> list = new List<byte>();
            list.AddRange(BitConverter.GetBytes(Id));
            list.AddRange(BitConverter.GetBytes(Adress));
            return list.ToArray();
        }

        public void FromByteList(byte[] list, int position = 0)
        {
            Id = BitConverter.ToInt32(list, position);
            position += sizeof(int);
            Adress = BitConverter.ToInt32(list, position);
        }

        public string GetString()
        {
            return $"Id: {Id}, Adress: {Adress}";
        }
    }
}
