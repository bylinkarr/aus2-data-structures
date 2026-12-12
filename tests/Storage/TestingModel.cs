using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;
using DynamicHash;
using static System.Net.Mime.MediaTypeNames;

namespace Tester
{
    public class TestingModel : IData<TestingModel>, HeapFile.IData<TestingModel>
    {
        public TestingModel(string name, string surcname, int id, string ecv)
        {
            Name = name;
            SurName = surcname;
            Id = id;
            ECV = ecv;

        }
        public TestingModel(TestingModel anotherModel)
        {
            Name = anotherModel.Name;
            SurName = anotherModel.SurName;
            Id = anotherModel.Id;
            ECV = anotherModel.ECV;
        }
        public string Name { get; set; } //15 znakov
        public string SurName { get; set; } // 20 znakov
        public int Id { get; set; }
        public string ECV { get; set; } // 10 znakov


        public bool Equals(TestingModel data)
        {
            if (String.Compare(data.Name, this.Name) == 0 && String.Compare(data.SurName, this.SurName) == 0 && this.Id == data.Id && String.Compare(data.ECV, this.ECV) == 0)
            {
                return true;
            }
            else return false;
        }

        public TestingModel Instance()
        {
            return new TestingModel(this);
        }

        public int GetSize()
        {
            int s = sizeof(int) + sizeof(char) * 48;
            return s;
        }

        public byte[] ToByteList()
        {
            char[] chars =  Name.ToCharArray();
            List<byte> list = new List<byte>();
            list.AddRange(BitConverter.GetBytes((char)chars.Length));
            foreach (char c in chars)
            {
                list.AddRange(BitConverter.GetBytes(c));
            }
            while (list.Count < 32)
            {
                list.AddRange(BitConverter.GetBytes('A'));
            }
            chars = SurName.ToCharArray();
            list.AddRange(BitConverter.GetBytes((char)chars.Length));
            foreach (char c in chars)
            {
                list.AddRange(BitConverter.GetBytes(c));
            }
            while (list.Count < 74)
            {
                list.AddRange(BitConverter.GetBytes('A'));
            }
            chars = ECV.ToCharArray();
            list.AddRange(BitConverter.GetBytes((char)chars.Length));
            foreach (char c in chars)
            {
                list.AddRange(BitConverter.GetBytes(c));
            }
            while (list.Count < 96)
            {
                list.AddRange(BitConverter.GetBytes('A'));
            }
            list.AddRange(BitConverter.GetBytes(Id));
            return list.ToArray();    
        }

        public void FromByteList(byte[] list, int position = 0)
        {
            int pPosition = position;
            int aString = BitConverter.ToChar(list, pPosition);
            pPosition += sizeof(char);
            Name = Encoding.Unicode.GetString(list, pPosition, 30).Substring(0, aString);
            pPosition += 30;
            aString = BitConverter.ToChar(list, pPosition);
            pPosition += sizeof(char);
            SurName = Encoding.Unicode.GetString(list, pPosition, 40).Substring(0, aString);
            pPosition += 40;
            aString = BitConverter.ToChar(list, pPosition);
            pPosition += sizeof(char);
            ECV = Encoding.Unicode.GetString(list, pPosition, 20).Substring(0, aString);
            pPosition += 20;
            Id = BitConverter.ToInt32(list, pPosition);
        }

        public BitArray GetHash()
        {
            return new BitArray(BitConverter.GetBytes(Id));
        }

        public string GetString()
        {
            return $"Id: {Id}, Name: {Name}, SurName: {SurName}, ECV: {ECV}";
        }
    }
}
