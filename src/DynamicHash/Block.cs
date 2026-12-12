using System;
using System.Collections.Generic;

namespace DynamicHash
{
    public class Block<T> : IRecord where T : IData<T>
    {
        public Block(T data, int cluster)
        {
            cluster = cluster - sizeof(int);
            int number = cluster / data.GetSize();
            Remainder = cluster % data.GetSize();
            Records = new List<T>(number);
            for (int i = 0; i < number; i++)
            {
                Records.Add(data.Instance());
            }
        }

        public Block(Block<T> block)
        {
            Remainder = block.Remainder;
            Records = new List<T>(block.Records.Count);
            for (int i = 0; i < block.Records.Count; i++)
            {
                Records.Add(block.Records[i].Instance());
            }

            ValidCount = 0;
        }

        public int Remainder { get; set; } = 0;
        public int ValidCount { get; set; } = 0;
        public List<T> Records { get; set; }

        public void FromByteList(byte[] list, int position = 0)
        {
            ValidCount = BitConverter.ToInt32(list, position);
            position += sizeof(int);
            for (int i = 0; i < Records.Count; i++)
            {
                Records[i].FromByteList(list, position);
                position += Records[i].GetSize();
            }

            Remainder = list.Length - position;
        }

        public int GetSize()
        {
            return Records.Count * Records[0].GetSize() + sizeof(int) + Remainder;
        }

        public byte[] ToByteList()
        {
            List<byte> listOfBytes = new List<byte>(GetSize());
            listOfBytes.AddRange(BitConverter.GetBytes(ValidCount));
            foreach (T record in Records)
            {
                listOfBytes.AddRange(record.ToByteList());
            }

            if (Remainder > 0)
            {
                int remainder = Remainder;
                while (remainder > 0)
                {
                    listOfBytes.Add((byte)'A');
                    remainder--;
                }
            }

            return listOfBytes.ToArray();
        }

        public string GetString()
        {
            string toReturn = $"ValidCount: {ValidCount}";
            for (int i = 0; i < Records.Count; i++)
            {
                toReturn += "\n" + (i + 1) + ". " + Records[i].GetString();
            }

            return toReturn;
        }
    }
}
