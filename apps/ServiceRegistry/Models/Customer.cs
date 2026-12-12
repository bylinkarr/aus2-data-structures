using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;
using HeapFile;
using NeupauerPeterAUS.UIModels;

namespace NeupauerPeterAUS.Models
{
    public class Customer : IData<Customer>
    {
        public Customer(string name, string surcname, int id, string ecv, ServiceVisit serviceVisit)
        {
            Name = name;
            SurName = surcname;
            Id = id;
            ECV = ecv;
            for(int i = 0; i < 5;i++)
            {
                ServiceVisit.Add(serviceVisit.Instance());
            }
            ValidCount = 0;
        }

        public Customer(Customer anotherModel, string ecv)
        {
            Name = anotherModel.Name;
            SurName = anotherModel.SurName;
            Id = anotherModel.Id;
            ECV = ecv;
            ServiceVisit = new List<ServiceVisit>(anotherModel.ServiceVisit.Count);
            for (int i = 0; i < 5; i++)
            {
               ServiceVisit.Add(anotherModel.ServiceVisit[i].Instance());
            }
            ValidCount = anotherModel.ValidCount;

        }
        public Customer(Customer anotherModel)
        {
            Name = anotherModel.Name;
            SurName = anotherModel.SurName;
            Id = anotherModel.Id;
            ECV = anotherModel.ECV;
            ServiceVisit = new List<ServiceVisit>(anotherModel.ServiceVisit.Count);
            for (int i = 0; i < 5; i++)
            {
                ServiceVisit.Add(anotherModel.ServiceVisit[i].Instance());
            }
            ValidCount = anotherModel.ValidCount;

        }

        public Customer(CustomerUI anotherModel)
        {
            Name = anotherModel.Name;
            SurName = anotherModel.SurName;
            Id = anotherModel.ID;
            ECV = anotherModel.ECV;
            ServiceVisit = new List<ServiceVisit>(5);
            for (int i = 0; i < 5; i++)
            {
                if(i >= anotherModel.ServiceVisit.Count)
                {
                    ServiceVisit.Add(new ServiceVisit(0, 0, ""));
                    continue;
                }
                ServiceVisit.Add(new ServiceVisit(anotherModel.ServiceVisit[i]));
            }
            ValidCount = anotherModel.ServiceVisit.Count;

        }
        public string Name { get; set; } //15 znakov
        public string SurName { get; set; } // 20 znakov
        public int Id { get; set; }
        public string ECV { get; set; } // 10 znakov
        public int ValidCount { get; set; }

        public List<ServiceVisit> ServiceVisit { get; set; } =  new List<ServiceVisit>(5);

        public bool Equals(Customer data)
        {
            if (this.Id == data.Id || String.Compare(data.ECV, this.ECV) == 0)
            {
                return true;
            }
            else return false;
        }

        public Customer Instance()
        {
            return new Customer(this);
        }

        public int GetSize()
        {
            int s = (2* sizeof(int)) + sizeof(char) * 48 ;
            s += ServiceVisit[0].GetSize() * ServiceVisit.Count();
            
            return s;
        }

        public byte[] ToByteList()
        {
            char[] chars = Name.ToCharArray();

            //byte[] list = new byte[GetSize()];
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

            list.AddRange(BitConverter.GetBytes(ValidCount));
            foreach (ServiceVisit serviceVisits in ServiceVisit)
            {
                list.AddRange(serviceVisits.ToByteList());
            }
            return list.ToArray();
        }

        public void FromByteList(byte[] list, int position = 0)
        {
            int aString = BitConverter.ToChar(list, position);
            position += sizeof(char);
            Name = Encoding.Unicode.GetString(list, position, 30).Substring(0, aString);
            position += 30;
            aString = BitConverter.ToChar(list, position);
            position += sizeof(char);
            SurName = Encoding.Unicode.GetString(list, position, 40).Substring(0, aString);
            position += 40;
            aString = BitConverter.ToChar(list, position);
            position += sizeof(char);
            ECV = Encoding.Unicode.GetString(list, position, 20).Substring(0, aString);
            position += 20;
            Id = BitConverter.ToInt32(list, position);
            position += sizeof(int);
            ValidCount = BitConverter.ToInt32(list, position);
            position += sizeof(int);

            foreach (ServiceVisit serviceVisits in ServiceVisit)
            {
                serviceVisits.FromByteList(list, position);
                position += serviceVisits.GetSize();
            }
            
        }

        public BitArray GetHash()
        {
            return new BitArray(new int[] { Id });
        }

        public string GetString()
        {
            string toReturn = $" Name is :{Name} SurName is : {SurName}; Id is : {Id}  ECV is : {ECV} Services : ValidCountOfServices {ValidCount} " + "  { " ;

            foreach (ServiceVisit serviceVisits in ServiceVisit)
            {
                toReturn += serviceVisits.GetString() + " ; ";
            }
            return toReturn;
        }
    }
}
