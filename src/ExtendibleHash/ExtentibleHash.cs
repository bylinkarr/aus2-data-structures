using HeapFile;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
namespace NeupauerPeterAUS.Hash
{
    public class ExtentibleHash<T> where T : IData<T>
    {
        private List<int> ListOfAddresses;
        private List<int> ListOfValidCount;
        private List<int> ListOfDepths;

        public ExtentibleHash(string fileName1, string fileName2, int cluster, T data)
        {
            ExBlock = new ExtendBlock<T>(data, cluster);
            ReplacementBlock = new ExtendBlock<T>(data, cluster);
            ReplacementBlock2 = new ExtendBlock<T>(data, cluster);
            ReplacementBlock3 = new ExtendBlock<T>(data, cluster);

            File = new FileStream(fileName1, FileMode.OpenOrCreate, FileAccess.ReadWrite);
            FileCor  = new FileStream(fileName2, FileMode.OpenOrCreate, FileAccess.ReadWrite);
            ListOfAddresses = new List<int>();
            ListOfDepths = new List<int>();
            ListOfValidCount = new List<int>();

        }

        public int Insert(T data)
        {

            if (ListOfAddresses.Count == 0)
            {
                ExBlock.ValidCount = 0;
                ExBlock.Records[ExBlock.ValidCount] = data.Instance();
                ExBlock.ValidCount++;
                ListOfAddresses.Add((int)File.Length);
                ListOfValidCount.Add(1);
                ListOfDepths.Add(0);
                WriteIntoFile(ExBlock.ToByteList(), ExBlock.GetSize(), (int)File.Length);
                return (int)File.Length - ExBlock.GetSize();
            }
            BitArray bitData = data.GetHash();
            int index = CalculateIndex(bitData);
            int indexOne = 0;
            int adressfound = -1;
            adressfound = ListOfAddresses[index];
            
            if (adressfound < 0)
            {
                return HandleNegativeAdress(data,adressfound,index);
               
            }
            FillExBlock(adressfound);
            if (ExBlock.ValidCount == ExBlock.Records.Count())
            {
                while (true)
                {
                    bool yes = false;
                    if (ExBlock.Depth == Depth)
                    {
                        List<int> NewList = new List<int>(ListOfAddresses.Count);
                        foreach (int item in ListOfAddresses)
                        {
                            NewList.Add(item);
                            NewList.Add(item);
                        }

                        ListOfAddresses = NewList;
                        NewList = new List<int>(ListOfAddresses.Count);
                        foreach (int item in ListOfDepths)
                        {
                            NewList.Add(item);
                            NewList.Add(item);
                        }
                        ListOfDepths = NewList;
                        NewList = new List<int>(ListOfAddresses.Count);
                        foreach (int item in ListOfValidCount)
                        {
                            NewList.Add(item);
                            NewList.Add(item);
                        }
                        ListOfValidCount = NewList;
                        Depth = Depth + 1;
                        ReplacementBlock.Depth = Depth;
                        ExBlock.Depth = Depth;
                        index = index * 2;
                        indexOne = index + 1;
                    } else
                    {
                        yes = true;
                       
                        ExBlock.Depth += 1;
                        ReplacementBlock.Depth = ExBlock.Depth;
                    }
                    ReplacementBlock.ValidCount = 0;
                    int count = ExBlock.ValidCount;
                    ReplacementBlock2 = new ExtendBlock<T>(ExBlock);
                    int position = 0;
                    for (int i = 0; i < count; i++)
                    {
                        BitArray recordBits = ReplacementBlock2.Records[i].GetHash();
                        if (recordBits[ExBlock.Depth - 1])
                        {
                            ReplacementBlock.Records[ReplacementBlock.ValidCount] = ReplacementBlock2.Records[i].Instance();
                            ReplacementBlock.ValidCount++;
                        } else 
                        {
                            ExBlock.Records[position] = ReplacementBlock2.Records[i].Instance();
                            position++;
                        }
                    }
                    ExBlock.ValidCount = position;

                    if (ExBlock.ValidCount == 0)
                    {
                        if (bitData[ExBlock.Depth - 1])
                        {
                            if (yes)
                            {
                                int num1 = Depth - (ExBlock.Depth -1);
                                int devided = ListOfAddresses.Count / 2;
                                int on2 = 1 << num1;

                                if (index >= devided)
                                {
                                    if (index != devided)
                                    {
                                        int numbero = index - devided;
                                        int rolling = numbero / on2;
                                        index = rolling * on2 + devided;
                                    }
                                }
                                else
                                {
                                    int numbero = devided - index;
                                    int rolling = numbero / on2;
                                    index = (index / on2) * on2;
                                }
                                for (int i = 0; i < on2/2; i++)
                                {
                                    ListOfAddresses[index] = -1 * ReplacementBlock.Depth;
                                    ListOfValidCount[index] = ExBlock.ValidCount;
                                    ListOfDepths[index] = ExBlock.Depth;
                                    index++;
                                }
                                for (int i = 0; i < on2 / 2; i++)
                                {
                                    ListOfAddresses[index] = adressfound;
                                    ListOfValidCount[index] = ReplacementBlock.ValidCount;
                                    ListOfDepths[index] = ReplacementBlock.Depth;
                                    index++;
                                }    
                            }
                            else
                            {
                                ListOfAddresses[index] = -1 * ReplacementBlock.Depth;
                                ListOfValidCount[index] = ExBlock.ValidCount;
                                ListOfDepths[index] = ExBlock.Depth;
                                ListOfAddresses[indexOne] = adressfound;
                                ListOfValidCount[indexOne] = ReplacementBlock.ValidCount;
                                ListOfDepths[indexOne] = ReplacementBlock.Depth;
                            }
                            index = CalculateIndex(bitData);
                            if (ListOfAddresses[index] > -1)
                                adressfound = ListOfAddresses[index];
                            else
                            {
                                int free = TryFindFreeBlock();
                                adressfound = free > -1 ? free : (int)File.Length;
                            }
                            ExBlock = new ExtendBlock<T>(ReplacementBlock);
                            continue;
                        }
                        else
                        {
                            ExBlock.Records[ExBlock.ValidCount] = data.Instance();
                            ExBlock.ValidCount++;
                            int toReturnAdress = FreeBlock == -1 ? (int)File.Length : FreeBlock;
                            DevideAdresses(yes, index, indexOne, adressfound);
                            WriteIntoFile(ReplacementBlock.ToByteList(), ExBlock.GetSize(), toReturnAdress);
                            WriteIntoFile(ExBlock.ToByteList(), ExBlock.GetSize(), adressfound);
                            return adressfound;
                        }
                    }
                    else if (ReplacementBlock.ValidCount == 0)
                    {
                        if (bitData[ExBlock.Depth - 1])
                        {
                            ReplacementBlock.Records[ReplacementBlock.ValidCount] = data.Instance();
                            ReplacementBlock.ValidCount++;
                            int toReturnAdress = FreeBlock == -1 ? (int)File.Length : FreeBlock;
                            DevideAdresses(yes, index, indexOne, adressfound);
                            WriteIntoFile(ExBlock.ToByteList(), ExBlock.GetSize(), adressfound);
                            WriteIntoFile(ReplacementBlock.ToByteList(), ExBlock.GetSize(), toReturnAdress);                
                            return toReturnAdress;
                            
                        }
                        else 
                        {
                            if(ExBlock.ValidCount <ExBlock.Records.Count)
                            {
                                ExBlock.Records[ExBlock.ValidCount] = data.Instance();
                                ExBlock.ValidCount++;
                                ListOfValidCount[index]++;
                                WriteIntoFile(ExBlock.ToByteList(), ExBlock.GetSize(), adressfound);
                                return adressfound;
                            }
                            else
                            {
                                if (yes)
                                {
                                    int num1 = Depth - (ExBlock.Depth - 1);
                                    int devided = ListOfAddresses.Count / 2;
                                    int on2 = 1 << num1;

                                    if (index >= devided)
                                    {
                                        if (index != devided)
                                        {
                                            int numbero = index - devided;
                                            int rolling = numbero / on2;
                                            index = rolling * on2 + devided;
                                        }
                                    }
                                    else
                                    {
                                        int numbero = devided - index;
                                        int rolling = numbero / on2;
                                        index = (index / on2) * on2;
                                    }
                                    for (int i = 0; i < on2 / 2; i++)
                                    {
                                        ListOfAddresses[index] = -1 * ReplacementBlock.Depth;
                                        ListOfValidCount[index] = ExBlock.ValidCount;
                                        ListOfDepths[index] = ExBlock.Depth;
                                        index++;
                                    }
                                    for (int i = 0; i < on2 / 2; i++)
                                    {
                                        ListOfAddresses[index] = adressfound;
                                        ListOfValidCount[index] = ReplacementBlock.ValidCount;
                                        ListOfDepths[index] = ReplacementBlock.Depth;
                                        index++;
                                    }
                                }
                                else
                                {
                                    ListOfAddresses[index] = -1 * ReplacementBlock.Depth;
                                    ListOfValidCount[index] = ExBlock.ValidCount;
                                    ListOfDepths[index] = ExBlock.Depth;
                                    ListOfAddresses[indexOne] = adressfound;
                                    ListOfValidCount[indexOne] = ReplacementBlock.ValidCount;
                                    ListOfDepths[indexOne] = ReplacementBlock.Depth;
                                }
                                index = CalculateIndex(bitData);
                                if (ListOfAddresses[index] > -1)
                                    adressfound = ListOfAddresses[index];
                                else
                                {
                                    int free = TryFindFreeBlock();
                                    adressfound = free > -1 ? free : (int)File.Length;
                                }
                                ExBlock = new ExtendBlock<T>(ExBlock);
                            }
                        }
                    }
                    else
                    {
                        int toReturnAdress = -1;
                        if (bitData[ExBlock.Depth - 1])
                        {
                            ReplacementBlock.Records[ReplacementBlock.ValidCount] = data.Instance();
                            ReplacementBlock.ValidCount++;
                            toReturnAdress = FreeBlock == -1 ? (int)File.Length : FreeBlock;
                            DevideAdresses(yes, index, indexOne, adressfound);
                            WriteIntoFile(ReplacementBlock.ToByteList(), ExBlock.GetSize(), toReturnAdress);

                        }
                        else
                        {
                            ExBlock.Records[ExBlock.ValidCount] = data.Instance();
                            ExBlock.ValidCount++;
                            toReturnAdress = FreeBlock == -1 ? (int)File.Length : FreeBlock;
                            DevideAdresses(yes, index, indexOne, adressfound);
                            WriteIntoFile(ReplacementBlock.ToByteList(), ExBlock.GetSize(), toReturnAdress);
                            toReturnAdress = adressfound;

                        }
                        WriteIntoFile(ExBlock.ToByteList(), ExBlock.GetSize(), adressfound);
                        return toReturnAdress;
                    }
                }
            }
            else
            {
                ExBlock.Records[ExBlock.ValidCount] = data.Instance();
                ExBlock.ValidCount++;
                ListOfValidCount[index]++;
                WriteIntoFile(ExBlock.ToByteList(), ExBlock.GetSize(), adressfound);
                return adressfound;
            }
        }
        private int HandleNegativeAdress(T data,int adressfound, int index)
        {
            ExBlock.Depth = adressfound / -1;
            ExBlock.ValidCount = 0;
            ExBlock.Records[ExBlock.ValidCount] = data.Instance();
            ExBlock.ValidCount++;
            int num = ListOfAddresses.Count() / (1 << ExBlock.Depth);
            int num1 = Depth - (ExBlock.Depth - 1);
            int devided = ListOfAddresses.Count / 2;
            int on2 = 1 << num1;
            if (index >= devided)
            {
                if (index != devided)
                {
                    int numbero = index - devided;
                    int rolling = numbero / on2;
                    index = rolling * on2 + devided;
                }
            }
            else
            {
                int numbero = devided - index;
                int rolling = numbero / on2;
                index = (index / on2) * on2;
            }
            int freeBlock = TryFindFreeBlock();
            if (freeBlock > -1)
            {
                for (int i = 0; i < num; i++)
                {
                    ListOfAddresses[index] = freeBlock;
                    ListOfValidCount[index] = 1;
                    ListOfDepths[index] = ExBlock.Depth;
                    index += 1;
                }
                WriteIntoFile(ExBlock.ToByteList(), ExBlock.GetSize(), freeBlock);
                return freeBlock;
            }
            else
            {
                for (int i = 0; i < num; i++)
                {
                    ListOfAddresses[index] = (int)File.Length;
                    ListOfValidCount[index] = 1;
                    ListOfDepths[index] = ExBlock.Depth;

                    index += 1;
                }
                WriteIntoFile(ExBlock.ToByteList(), ExBlock.GetSize(), (int)File.Length);
                return (int)File.Length - ExBlock.GetSize();
            }
        }
        private int TryFindFreeBlock()
        {
            if (FreeBlock > -1)
            {
                int adressToReturn = FreeBlock;
                byte[] list;
                list = ReadFromFile(ExBlock.GetSize(), FreeBlock);
                ReplacementBlock2.FromByteList(list);
                FreeBlock = ReplacementBlock2.Next;
                ReplacementBlock2.Next = -1;
                if (ReplacementBlock2.Next >= 0)
                {
                    list = ReadFromFile(ReplacementBlock2.GetSize(),FreeBlock);
                    ReplacementBlock3.FromByteList(list);
                    ReplacementBlock3.Prev = -1;
                    WriteIntoFile(ReplacementBlock2.ToByteList(),ReplacementBlock.GetSize(), FreeBlock);
                }
                return adressToReturn;
            }
            return -1;
        }

        private void DevideAdresses(bool yes, int index, int indexOne, int adressfound)
        {
            int freeBlock = TryFindFreeBlock();
           
            if (yes)
            {
                int num1 = Depth - (ExBlock.Depth - 1);
                int devided = ListOfAddresses.Count / 2;
                int on2 = 1 << num1;
                if (index >= devided)
                {
                    if (index != devided)
                    {
                        int numbero = index - devided;
                        int rolling = numbero / on2;
                        index = rolling * on2 + devided;
                    }
                }
                else
                {
                    int numbero = devided - index;
                    int rolling = numbero / on2;
                    index = (index / on2) * on2;
                }
                for (int i = 0; i < on2 / 2; i++)
                {
                    ListOfAddresses[index] = adressfound;
                    ListOfValidCount[index] = ExBlock.ValidCount;
                    ListOfDepths[index] = ExBlock.Depth;

                    index++;
                }
                for (int i = 0; i < on2 / 2; i++)
                {
                    ListOfAddresses[index] =  freeBlock == -1 ? (int)File.Length : freeBlock;
                    ListOfValidCount[index] = ReplacementBlock.ValidCount;
                    ListOfDepths[index] = ReplacementBlock.Depth;
                    index++;
                }
            }
            else
            {
                ListOfAddresses[indexOne] = freeBlock == -1 ? (int)File.Length : freeBlock;
                ListOfValidCount[indexOne] = ReplacementBlock.ValidCount;
                ListOfDepths[indexOne] = ReplacementBlock.Depth;
                ListOfAddresses[index] = adressfound;
                ListOfValidCount[index] = ExBlock.ValidCount;
                ListOfDepths[index] = ExBlock.Depth;
            }
        }

        public bool Remove(T data)
        {
          return  RemoveItem(data);
        }

        public bool RemoveItem(T data)
        {
            BitArray bitData = data.GetHash();
            int index = 0;
            for (int i = 0; i < Depth; i++)
            {
                if (bitData[i])
                    index = (index << 1) + 1;
                else
                    index = (index << 1) + 0;

            }
            if (index >= ListOfAddresses.Count)
            {
                return false;
            }
            else
            {
                int adressfound = ListOfAddresses[index];
                FillExBlock(adressfound);
                for (int i = 0; i < ExBlock.ValidCount; i++)
                {
                    if (data.Equals(ExBlock.Records[i]))
                    {

                        ExBlock.ValidCount--;
                        ExBlock.Records[i] = ExBlock.Records[ExBlock.ValidCount].Instance();
 
                        int num1 = Depth - (ExBlock.Depth - 1);
                        int devided = ListOfAddresses.Count / 2;
                        int on2 = 1 << num1;
                        if (index >= devided)
                        {
                            if (index != devided)
                            {
                                int numbero = index - devided;
                                int rolling = numbero / on2;
                                index = rolling * on2 + devided;
                            }
                        }
                        else
                        {
                            int numbero = devided - index;
                            int rolling = numbero / on2;
                            index = (index / on2) * on2;
                        }
                        int movingnum = on2 / 2;
                        int indexOne = index + movingnum;
                        int adress = 0;
                        if (ListOfAddresses[index] == adressfound)
                        {

                            for (int j = 0; j < movingnum; j++)
                            {

                                ListOfValidCount[index + j]--;

                            }
                        }
                         else if (ListOfAddresses[index + movingnum] == adressfound)
                        {
                            for (int j = 0; j < movingnum; j++)
                            {

                                ListOfValidCount[index + movingnum + j]--;

                            }
                        }  

                        if (ExBlock.Depth > 1 && ListOfValidCount[index] + ListOfValidCount[index + movingnum] <= ExBlock.Records.Count && ListOfDepths[index] == ListOfDepths[index + movingnum])
                        {
                            if (ListOfAddresses[index + movingnum] == adressfound)
                            {
                                int indextwo = index;
                                index = indexOne;
                                indexOne = indextwo;
                            }
                            byte[] list;
                            list = ReadFromFile(ExBlock.GetSize(), ListOfAddresses[indexOne]);
                            adress = ListOfAddresses[indexOne];
                            ReplacementBlock.FromByteList(list);
                            for (int j = 0; j < ExBlock.ValidCount; j++)
                            {
                                ReplacementBlock.Records[ReplacementBlock.ValidCount] = ExBlock.Records[j].Instance();
                                ReplacementBlock.ValidCount++;
                            }
                            ExBlock.ValidCount = 0;
                            ExBlock.Depth--;
                            ReplacementBlock.Depth--;
                            for (int j = 0; j < on2 / 2; j++)
                            {
                                ListOfDepths[index + j]--;
                                ListOfValidCount[index + j] = ReplacementBlock.ValidCount;
                                ListOfAddresses[index + j] = ListOfAddresses[indexOne];
                            }
                            for (int j = 0; j < on2 / 2; j++)
                            {
                                ListOfDepths[indexOne + j]--;
                                ListOfValidCount[indexOne + j] = ReplacementBlock.ValidCount;
                            }
                            if (ListOfDepths.Max() != Depth)
                            {
                                //ideme  zmensovat
                                List<int> listAdress = new List<int>(ListOfAddresses.Count / 2);
                                List<int> listValidCount = new List<int>(ListOfAddresses.Count / 2);
                                List<int> listDepth = new List<int>(ListOfAddresses.Count / 2);

                                for (int j = 0; j < ListOfAddresses.Count; j +=2 )
                                {
                                    listAdress.Add(ListOfAddresses[j]);
                                    listValidCount.Add(ListOfValidCount[j]);
                                    listDepth.Add(ListOfDepths[j]);
                                    if (j == 0)
                                        j++;
                                }

                                ListOfAddresses = listAdress;
                                ListOfValidCount = listValidCount;
                                ListOfDepths = listDepth;
                                Depth--;
                            }
                            WriteIntoFile(ReplacementBlock.ToByteList(), ExBlock.GetSize(), adress);
                        }
                        else
                        {
                            if(Depth > 1 && ExBlock.ValidCount == 0)
                            {
                                if (ListOfAddresses[index] == adressfound)
                                {

                                    for (int j = 0; j < movingnum; j++)
                                    {

                                        ListOfAddresses[index + j] = -1 * ExBlock.Depth;

                                    }
                                }
                                else if (ListOfAddresses[index + movingnum] == adressfound)
                                {
                                    for (int j = 0; j < movingnum; j++)
                                    {

                                        ListOfAddresses[index + movingnum + j] = -1 * ExBlock.Depth;

                                    }
                                }
                            }   
                        }


                        return CheckEmptyBlock(adressfound, index);
                    }
                }
                return false;
            }
        }

        private bool  CheckEmptyBlock(int adressfound, int index)
        {
            if (ExBlock.ValidCount == 0)
            {
                if (adressfound + ExBlock.GetSize() == File.Length)
                {
                    int countOfBytes = ExBlock.GetSize();
                    while (true)
                    {
                        //nulluj az pokial nenarazis
                        if (Depth == 0)
                        {
                            File.SetLength(0);
                            ListOfAddresses.Clear();
                            ListOfDepths.Clear();
                            ListOfValidCount.Clear();
                            return true;
                        }
                        if (!ListOfAddresses.Contains(adressfound - countOfBytes))
                        {
                            byte[] list;
                            list = ReadFromFile(ExBlock.GetSize(), adressfound - countOfBytes);
                            ExBlock.FromByteList(list);
                            if (adressfound - countOfBytes == FreeBlock)
                            {
                                if (ExBlock.Next != -1)
                                {
                                    list = ReadFromFile(ExBlock.GetSize(), ExBlock.Next);
                                    ReplacementBlock.FromByteList(list);
                                    ReplacementBlock.Prev = -1;
                                    WriteIntoFile(ReplacementBlock.ToByteList(), ExBlock.GetSize(), adressfound - countOfBytes);
                                    FreeBlock = ExBlock.Next;

                                }
                                else
                                {
                                    FreeBlock = ExBlock.Next;
                                }
                            }
                            countOfBytes += ExBlock.GetSize();
                            if (ExBlock.Prev >= 0)
                            {
                                list = ReadFromFile(ExBlock.GetSize(), ExBlock.Prev);
                                ReplacementBlock.FromByteList(list);
                                ReplacementBlock.Next = ExBlock.Next;
                                if (ExBlock.Next >= 0)
                                {
                                    list = ReadFromFile(ExBlock.GetSize(), ExBlock.Next);
                                    ReplacementBlock2.FromByteList(list);
                                    ReplacementBlock2.Prev = ExBlock.Prev;
                                    WriteIntoFile(ReplacementBlock2.ToByteList(), ExBlock.GetSize(), ExBlock.Next);
                                }
                                WriteIntoFile(ReplacementBlock.ToByteList(), ExBlock.GetSize(), ExBlock.Prev);
                            }
                        }
                        else
                        {
                            if (Depth <= 1)
                            {
                                int indexToremove = ListOfAddresses.IndexOf(adressfound);
                                ListOfAddresses.RemoveAt(indexToremove);
                                ListOfValidCount.RemoveAt(indexToremove);
                                ListOfDepths.RemoveAt(indexToremove);
                                Depth = 0;
                            }
                            File.SetLength(File.Length - countOfBytes);
                            return true;
                        }

                    }
                }
                else
                {
                    if (FreeBlock >= 0)
                    {


                        byte[] list;
                        list = ReadFromFile(ExBlock.GetSize(), FreeBlock);
                        ReplacementBlock.FromByteList(list);
                        ReplacementBlock.Prev = adressfound;
                        ExBlock.Next = FreeBlock;
                        FreeBlock = adressfound;
                        WriteIntoFile(ExBlock.ToByteList(), ExBlock.GetSize(), adressfound);
                        WriteIntoFile(ReplacementBlock.ToByteList(), ExBlock.GetSize(), ExBlock.Next);
                    }
                    else
                    {
                        FreeBlock = adressfound;
                        WriteIntoFile(ExBlock.ToByteList(), ExBlock.GetSize(), adressfound);
                    }
                    if (Depth <= 1)
                    {
                        int indexToremove = ListOfAddresses.IndexOf(adressfound);
                        ListOfAddresses.RemoveAt(indexToremove);
                        ListOfValidCount.RemoveAt(indexToremove);
                        ListOfDepths.RemoveAt(indexToremove);
                        Depth = 0;
                    }

                }
            }
            else
            {
                WriteIntoFile(ExBlock.ToByteList(), ExBlock.GetSize(), adressfound);
            }
            return true;
        }

        public bool Find(ref T data)
        {
            BitArray bitData = data.GetHash();
            int index = 0;
            for (int i = 0; i < Depth; i++)
            {
                if (bitData[i])
                    index = (index << 1) + 1;
                else
                    index = (index << 1) + 0;

            }
            if (index >= ListOfAddresses.Count)
            {
                return false;
            }
            else
            {
                int adressfound = ListOfAddresses[index];
                if (adressfound < 0)
                {
                    return false;
                }
                FillExBlock(adressfound);
                for (int i = 0; i < ExBlock.ValidCount; i++)
                {
                    if (data.Equals(ExBlock.Records[i]))
                    {
                        data = ExBlock.Records[i].Instance();
                        return true;
                    }
                }
                return false;
            }

        }

        public void LoadCor()
        {
            if (FileCor.Length > 0)
            {
                FileCor.Seek(0, SeekOrigin.Begin);
                byte[] list = new byte[FileCor.Length];
                FileCor.Read(list, 0, (int)FileCor.Length);
                ListOfAddresses = new List<int>(BitConverter.ToInt32(list, 0));
                int position = 4;
                ListOfValidCount = new List<int>(BitConverter.ToInt32(list, position));
                position += 4;
                ListOfDepths = new List<int>(BitConverter.ToInt32(list, position));
                position += 4;
                Depth = BitConverter.ToInt32(list, position);
                position += 4;
                FreeBlock = BitConverter.ToInt32(list, position);
                position += 4;
                int momentposition = position;
                while (position != ListOfAddresses.Capacity*4 + momentposition)
                {
                    ListOfAddresses.Add(BitConverter.ToInt32(list, position));
                    position += 4;
                }
                momentposition = position;
                while (position != ListOfValidCount.Capacity * 4 + momentposition)
                {
                    ListOfValidCount.Add(BitConverter.ToInt32(list, position));
                    position += 4;
                }
                momentposition = position;
                while (position != ListOfDepths.Capacity * 4 + momentposition)
                {
                    ListOfDepths.Add(BitConverter.ToInt32(list, position));
                    position += 4;
                }
            }
        }
        public void SaveCor()
        {
            FileCor.Seek(0, SeekOrigin.Begin);
            List<byte> list = new List<byte>(ListOfAddresses.Count * 4*3 + 20);
            list.AddRange(BitConverter.GetBytes(ListOfAddresses.Count));
            list.AddRange(BitConverter.GetBytes(ListOfValidCount.Count));
            list.AddRange(BitConverter.GetBytes(ListOfDepths.Count));
            list.AddRange(BitConverter.GetBytes(Depth));
            list.AddRange(BitConverter.GetBytes(FreeBlock));
            foreach (int index in ListOfAddresses)
            {
                list.AddRange(BitConverter.GetBytes(index));

            }
            foreach (int index in ListOfValidCount)
            {
                list.AddRange(BitConverter.GetBytes(index));

            }
            foreach (int index in ListOfDepths)
            {
                list.AddRange(BitConverter.GetBytes(index));

            }
            FileCor.Write(list.ToArray(), 0, ListOfAddresses.Count * 4*3 +20 );
            FileCor.SetLength(list.Count);
            if (ListOfAddresses.Count > 0)
            {
                int lastAddress = ListOfAddresses.Where(address => address >= 0).DefaultIfEmpty(-1).Max();
                if (lastAddress >= 0) File.SetLength(lastAddress + ExBlock.GetSize());
            }
            FileCor.Flush();
            File.Flush();
        }

        public void Close()
        {
            FileCor.Close();
            File.Close();
        }

        private int CalculateIndex(BitArray bitData)
        {
            int index = 0;
            for (int i = 0; i < Depth; i++)
            {
                if (bitData[i])
                    index = (index << 1) + 1;
                else
                    index = (index << 1) + 0;

            }
            return index;
        }
        private void FillExBlock(int adress)
        {
            byte[] list;
            list = ReadFromFile(ExBlock.GetSize(), adress);
            ExBlock.FromByteList(list);
        }

        private void WriteIntoFile(byte[] toWrite, int size, int adress)
        {
            File.Seek(adress, SeekOrigin.Begin);
            File.Write(toWrite, 0, size);
        }
        private byte[] ReadFromFile(int size, int adress)
        {
            byte[] list = new byte[size];
            File.Seek(adress, SeekOrigin.Begin);
            File.Read(list, 0, size);
            return list;

        }

        private ExtendBlock<T> ExBlock;
        private ExtendBlock<T> ReplacementBlock;
        private ExtendBlock<T> ReplacementBlock2;
        private ExtendBlock<T> ReplacementBlock3;


        private FileStream File;
        private FileStream FileCor;
        public int FreeBlock { get; set; } = -1;

        public int Depth { get; set; } = 0;

        public List<string> GetString()
        {
            List<string> listToReturn = new List<string>() { "HashFile: BlockFactor is " + ExBlock.Records.Count };
            if (File.Length > 0)
            {
                int i = 1;
                int adress = 0;
                byte[] list;
                while (adress != File.Length)
                {
                    
                    list = ReadFromFile(ExBlock.GetSize(), adress);
                    adress += ExBlock.GetSize();
                    ExBlock.FromByteList(list);
                    string str = i + " : " + ExBlock.GetString();
                    listToReturn.Add(str);
                    i++;
                }
            }
             string s = "Adresar : ";
            foreach (int pos in ListOfAddresses)
            {
                s += pos.ToString() + ", ";
            }
            listToReturn.Add(s); 
            return listToReturn;
        }
    }
}
