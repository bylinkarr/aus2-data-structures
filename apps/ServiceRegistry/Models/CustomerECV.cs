using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using HeapFile;


namespace NeupauerPeterAUS.Models
{
    public class CustomerECV : IData<CustomerECV>
    {
        public int Adress { get; set; }
        public string ECV { get; set; }

        public CustomerECV(int adress, string ecv)
        {
            Adress = adress;
            ECV = ecv;

        }
        public CustomerECV(CustomerECV anotherModel)
        {
            Adress = anotherModel.Adress;
            ECV = anotherModel.ECV;
        }
        public bool Equals(CustomerECV data)
        {
            if (String.Compare(data.ECV, this.ECV) == 0)
                return true;
            else return false;
        }

        public void FromByteList(byte[] list, int position = 0)
        {
            int pPosition = position;
            int aString = BitConverter.ToChar(list, pPosition);
            pPosition += sizeof(char);
            ECV = Encoding.Unicode.GetString(list, pPosition, 20).Substring(0, aString);
            pPosition += 20;
            Adress = BitConverter.ToInt32(list, pPosition);
        }

        public BitArray GetHash()
        {
            /*  char[] chars = ECV.ToCharArray();

              List<byte> list = new List<byte>();

              list.AddRange(BitConverter.GetBytes((char)chars.Length));
              foreach (char c in chars)
              {
                  list.AddRange(BitConverter.GetBytes(c));
              }
             // list.Reverse();
              return new BitArray(list.ToArray()); */
          byte[] b =   Encoding.UTF8.GetBytes(ECV);
            b.Reverse();
            return new BitArray(b);
        }

        public int GetSize()
        {
            return sizeof(int) + 22;
        }

        public CustomerECV Instance()
        {
            return new CustomerECV(this);
        }

        public byte[] ToByteList()
        {
            char[] chars = ECV.ToCharArray();
            List<byte> list = new List<byte>();

            list.AddRange(BitConverter.GetBytes((char)chars.Length));
            foreach (char c in chars)
            {
                list.AddRange(BitConverter.GetBytes(c));
            }
            while (list.Count < 22)
            {
                list.AddRange(BitConverter.GetBytes('A'));
            }
            list.AddRange(BitConverter.GetBytes(Adress));
            return list.ToArray();
        }
        public string GetString()
        {
            return $" Adress is :{Adress} ECV is : {ECV};";
        }
    }
}
