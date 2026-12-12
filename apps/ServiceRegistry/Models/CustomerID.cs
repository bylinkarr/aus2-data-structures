using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HeapFile;


namespace NeupauerPeterAUS.Models
{
    public class CustomerID : IData<CustomerID>
    {
        public int Adress {  get; set; }
        public int Id { get; set; }

        public CustomerID(int adress, int id)
        {
            Adress = adress;
            Id = id;

        }
        public CustomerID(CustomerID anotherModel)
        {
            Adress = anotherModel.Adress;
            Id = anotherModel.Id;
        }
        public bool Equals(CustomerID data)
        {
            if (Id == data.Id)
                return true;
            else return false;
        }

        public void FromByteList(byte[] list, int position = 0)
        {
            int pPosition = position;
            Id = BitConverter.ToInt32(list, pPosition);
            pPosition += sizeof(int);
            Adress = BitConverter.ToInt32(list, pPosition);
        }

        public BitArray GetHash()
        {
            return new BitArray(BitConverter.GetBytes(Id));
        }

        public int GetSize()
        {
            return 2* sizeof(int);
        }

        public CustomerID Instance()
        {
            return new CustomerID(this);
        }

        public byte[] ToByteList()
        {
            List<byte> list = new List<byte>();

            list.AddRange(BitConverter.GetBytes(Id));
            list.AddRange(BitConverter.GetBytes(Adress));
            return list.ToArray();
        }

        public string GetString()
        {
            return $" Adress is :{Adress} Id is : {Id};";
        }
    }
}
