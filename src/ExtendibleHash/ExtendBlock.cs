using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using HeapFile;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace NeupauerPeterAUS.Hash
{
    public class ExtendBlock<T> : IRecord where T : IData<T>
    {
        public ExtendBlock(T data, int cluster) 
        {
            cluster = cluster - sizeof(int) * 2;
            int number = cluster / data.GetSize();


            Remainder = cluster % data.GetSize();
            Records = new List<T>(number);
            for (int i = 0; i < number; i++)
            {
                Records.Add(data.Instance());
            }
        }

        public ExtendBlock(ExtendBlock<T> block)
        {
            Remainder = block.Remainder;
            Records = new List<T>(block.Records.Count);
            for (int i = 0; i < block.Records.Count; i++)
            {
                Records.Add(block.Records[i].Instance());
            }
            ValidCount = block.ValidCount;
            Depth = block.Depth;
            Next = block.Next;
            Prev = block.Prev;
        }

        public int Depth { get; set; } = 0;
        public int Remainder { get; set; } = 0;
        public int ValidCount { get; set; } = 0;
        public int Next { get; set; } = -1;
        public int Prev {  get; set; } = -1;
        public List<T> Records { get; set; }

        public void FromByteList(byte[] list, int position = 0)
        {
            ValidCount = BitConverter.ToInt32(list, 0);
            position += sizeof(int);
            Depth = BitConverter.ToInt32(list, position);
            position += sizeof(int);
            Next = BitConverter.ToInt32(list, position);
            position += sizeof(int);
            Prev = BitConverter.ToInt32(list, position);
            position += sizeof(int);
            for (int i = 0; i < Records.Count; i++)
            {
                Records[i].FromByteList(list, position);
                position += Records[i].GetSize();
            }
            Remainder = 0;
            while (list.Length != position)
            {
                Remainder += sizeof(char);
                position += sizeof(char);
            }
        }

        public int GetSize()
        {
            return Records.Count * Records[0].GetSize() + sizeof(int) * 4 + Remainder;
        }

        public byte[] ToByteList()
        {
            List<byte> listOfBytes = new List<byte>();
            listOfBytes.AddRange(BitConverter.GetBytes(ValidCount));
            listOfBytes.AddRange(BitConverter.GetBytes(Depth));
            listOfBytes.AddRange(BitConverter.GetBytes(Next));
            listOfBytes.AddRange(BitConverter.GetBytes(Prev));
            foreach (T record in Records)
            {
                listOfBytes.AddRange(record.ToByteList());
            }
            if (Remainder > 0)
            {
                int remainder = Remainder / 2;
                while (remainder > 0)
                {
                    listOfBytes.AddRange(BitConverter.GetBytes('A'));
                    remainder--;
                }
            }
            return listOfBytes.ToArray();
        }

        public string GetString()
        {
            string toReturn = $"ValidCount: {ValidCount} Depth: {Depth}  Next: {Next} Prev: {Prev} Records: ";
            foreach (T record in Records)
            {
                toReturn += record.GetString();
            }
            return toReturn;
        }
    }
}
