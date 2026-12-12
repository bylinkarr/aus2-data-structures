using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Xml.Linq;
using HeapFile;

namespace NeupauerPeterAUS.Models
{
    public class ServiceVisit : IRecord
    {
        public long VisitDate = 0;
        public double Price = 0;
        public string[] Desc;
        public int ValidCount = 0;

        public ServiceVisit(long visitDate, double price, string desc)
        {
            VisitDate = visitDate;
            Price = price;
            ValidCount = 0;
            Desc = new string[10];
            for (int i = 0; i < 10; i++)
            {
                Desc[i] = desc;
            }
        }
        public ServiceVisit(ServiceVisit anotherModel)
        {
            VisitDate = anotherModel.VisitDate;
            Price = anotherModel.Price;
            Desc = new string[10];
            
            for (int i = 0; i < 10; i++)
            {
                Desc[i] = anotherModel.Desc[i];
            }
            ValidCount = anotherModel.ValidCount;
        }

        public ServiceVisit(UIModels.ServiceVisitUI serviceVisitUI)
        {
            VisitDate = new DateTimeOffset(serviceVisitUI.Date).ToUnixTimeSeconds();
            Price = serviceVisitUI.Price;

            Desc = new string[10];
            string[] newDesc = serviceVisitUI.Desc.Split(' ');
            for (int i = 0;i <10;i++)
            {
                if(i >= newDesc.Length)
                {
                    Desc[i] = "A";
                    continue;
                }
                if (newDesc[i].Length >20)
                {
                    newDesc[i].Substring(0,20);
                    
                }
                Desc [i] = newDesc[i];
                ValidCount++;
            }
        }
        public void FromByteList(byte[] list, int position = 0)
        {
            int pPosition = position;

            // Načítanie VisitDate (8 bajtov)
            VisitDate = BitConverter.ToInt64(list, pPosition);
            pPosition += sizeof(long);

            // Načítanie Price (8 bajtov)
            Price = BitConverter.ToDouble(list, pPosition);
            pPosition += sizeof(double);

            ValidCount = BitConverter.ToInt32(list, pPosition);
            pPosition += sizeof(int);
            // Načítanie Desc (10 reťazcov, každý max 20 znakov)
            for (int i = 0; i < 10; i++)
            {
                int aString = BitConverter.ToChar(list, pPosition);
                pPosition += sizeof(char);
                string s = Encoding.Unicode.GetString(list, pPosition, 40).Substring(0, aString);
                pPosition += 40;
                Desc[i] = s;
            }
        }

        public int GetSize()
        {
            return 10*21*sizeof(char) + sizeof(double) + sizeof(int) + sizeof(long);
        }

        public ServiceVisit Instance()
        {
            return new ServiceVisit(this);
        }

        public string GetString()
        {
            string toReturn = $"Valid count of Desc :{ValidCount} , Datum: {VisitDate} , Price: {Price}  Desc : ";
            foreach (string s in Desc)
            {
                toReturn += s  + " ; ";
            }
            return  toReturn;
        }

        public byte[] ToByteList()
        {
            List<byte> list = new List<byte>();

            // Pridanie VisitDate (8 bajtov)
            list.AddRange(BitConverter.GetBytes(VisitDate));

            // Pridanie Price (8 bajtov)
            list.AddRange(BitConverter.GetBytes(Price));

            list.AddRange(BitConverter.GetBytes(ValidCount));
            // Pridanie Desc (10 reťazcov, každý max 20 znakov)
            foreach (string desc in Desc)
            {
                char[] chars = desc.ToCharArray(); // Zabezpečíme, že null sa spracuje ako prázdny reťazec

                // Pridáme dĺžku reťazca (char, 2 bajty)
                list.AddRange(BitConverter.GetBytes((char)chars.Length));

                // Pridáme každý znak ako 2 bajty (char)
                foreach (char c in chars)
                {
                    list.AddRange(BitConverter.GetBytes(c));
                }

                // Doplníme prázdne znaky, aby celková dĺžka bola presne 20 znakov
                while (chars.Length < 20)
                {
                    list.AddRange(BitConverter.GetBytes('A'));
                    chars = chars.Append('A').ToArray(); // Append for consistency
                }
            }

            return list.ToArray();
        }
    }
}
