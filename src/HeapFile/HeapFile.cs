using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace HeapFile
{
    public class HeapFile<T> where T : IData<T>
    {
        public HeapFile(string fileName1, string fileName2, int cluster, T data)
        {
            File = new FileStream(fileName1, FileMode.OpenOrCreate, FileAccess.ReadWrite);
            CoorFile = new FileStream(fileName2, FileMode.OpenOrCreate, FileAccess.ReadWrite);
            BlockPrev = new Block<T>(data, cluster);
            BlockNext = new Block<T>(data, cluster);
            Block = new Block<T>(data, cluster);
            if(CoorFile.Length > 0)
            {
                SetFullNotFull(ReadFromManagment(8, 0));
            }
            
        }

        public int Insert(T record)
        {
            if (File.Length == 0)
            {
                Block.ValidCount = 0;
                Block.Records[Block.ValidCount] = record.Instance();
                Block.ValidCount++;
                if (Block.ValidCount != Block.Records.Count)
                {
                    NotFullBlock = 0;
                    FreeBlock = -1;
                    List<byte> data = BitConverter.GetBytes(NotFullBlock).ToList();
                    data.AddRange(BitConverter.GetBytes(FreeBlock));
                    WriteIntoManagment(data.ToArray(), sizeof(int) * 2, 0);
                    WriteIntoFile(Block.ToByteList(), Block.GetSize(), 0);
                    return NotFullBlock;
                } else
                {
                    FreeBlock = -1;
                    NotFullBlock = -1;
                    List<byte> data = BitConverter.GetBytes(NotFullBlock).ToList();
                    data.AddRange(BitConverter.GetBytes(FreeBlock));
                    WriteIntoManagment(data.ToArray(), sizeof(int) * 2, 0);

                }
                WriteIntoFile(Block.ToByteList(), Block.GetSize(), 0);
                return 0;
            }
            else
            {
                byte[] list;
                if (NotFullBlock >= 0)
                {
                    list = ReadFromFile(Block.GetSize(), NotFullBlock);
                    Block.FromByteList(list,0);
                    Block.Records[Block.ValidCount] = record.Instance();
                    Block.ValidCount++;
                    if (Block.ValidCount == Block.Records.Count)
                    {
                        int toReturnAdress = NotFullBlock;
                        if (Block.Next >= 0)
                        {
                            NotFullBlock = Block.Next;
                            Block.Next = -1;
                            WriteIntoFile(Block.ToByteList(), Block.GetSize(), toReturnAdress);
                            list = ReadFromFile(Block.GetSize(), NotFullBlock);
                            BlockNext.FromByteList(list);
                            BlockNext.Previous = -1;
                            WriteIntoFile(BlockNext.ToByteList(), Block.GetSize(), NotFullBlock);
                        }
                        else
                        {
                            WriteIntoFile(Block.ToByteList(), Block.GetSize(), NotFullBlock);
                            NotFullBlock = -1;
                        }
                        WriteIntoManagment(BitConverter.GetBytes(NotFullBlock), 4, 0);
                        return toReturnAdress;
                    }
                    WriteIntoFile(Block.ToByteList(), Block.GetSize(), NotFullBlock);
                    return NotFullBlock;
                }
                else
                {
                    if (FreeBlock >= 0)
                    {
                        list = ReadFromFile(Block.GetSize(), FreeBlock);
                        Block.FromByteList(list);
                        Block.Records[Block.ValidCount] = record.Instance();
                        Block.ValidCount++;
                        if (Block.ValidCount != Block.Records.Count)
                        {
                            NotFullBlock = FreeBlock;
                            if (Block.Next >= 0)
                            {
                                FreeBlock = Block.Next;
                                list = ReadFromFile(Block.GetSize(), FreeBlock);
                                BlockNext.FromByteList(list);
                                BlockNext.Previous = -1;
                                WriteIntoFile(BlockNext.ToByteList(), Block.GetSize(), FreeBlock);
                                Block.Next = -1;
                            }
                            else
                            {
                                FreeBlock = -1;
                            }
                            WriteIntoFile(Block.ToByteList(), Block.GetSize(), NotFullBlock);
                            List<byte> data = BitConverter.GetBytes(NotFullBlock).ToList();
                            data.AddRange(BitConverter.GetBytes(FreeBlock));
                            WriteIntoManagment(data.ToArray(), sizeof(int) * 2, 0);
                            return NotFullBlock;
                        } 
                        else
                        {
                            int toReturn = FreeBlock;
                            if (Block.Next >= 0)
                            {
                                FreeBlock = Block.Next;
                                list = ReadFromFile(Block.GetSize(), FreeBlock);
                                BlockNext.FromByteList(list);
                                BlockNext.Previous = -1;
                                WriteIntoFile(BlockNext.ToByteList(), Block.GetSize(), FreeBlock);
                                Block.Next = -1;
                            }
                            else
                            {
                                FreeBlock = -1;
                            }
                            WriteIntoFile(Block.ToByteList(), Block.GetSize(), toReturn);
                            List<byte> data = BitConverter.GetBytes(FreeBlock).ToList();
                            WriteIntoManagment(data.ToArray(), sizeof(int), 4);
                            return toReturn;
                        }
                    }
                }

                File.Seek(0, SeekOrigin.End);
                Block.ValidCount = 0;
                Block.Records[Block.ValidCount] = record.Instance();
                Block.ValidCount++;
                if (Block.ValidCount != Block.Records.Count)
                {
                    NotFullBlock = (int)File.Position;
                    File.Write(Block.ToByteList(), 0, Block.GetSize());
                    WriteIntoManagment(BitConverter.GetBytes(NotFullBlock), 4, 0);
                    return NotFullBlock;
                } else
                {
                    int toReturn = (int)File.Position;
                    File.Write(Block.ToByteList(), 0, Block.GetSize());
                    return toReturn;
                }
            }
        }

        public int Remove(int adressToRemove, T record)
        {
            if (File.Length > adressToRemove)
            {
                byte[] list;
                list = ReadFromFile(Block.GetSize(), adressToRemove);
                Block.FromByteList(list);
                for (int i = 0; i < Block.ValidCount; i++)
                {
                    if (record.Equals(Block.Records[i]))
                    {
                        bool wasFull = Block.ValidCount == Block.Records.Count;
                        Block.ValidCount--;
                        Block.Records[i] = Block.Records[Block.ValidCount].Instance();
                        if (Block.ValidCount == 0)
                        {
                            if (File.Position == File.Length)
                            {
                                HandleBlockLinking(adressToRemove);
                                int countOfBytes = Block.GetSize();
                                if(adressToRemove == 0)
                                {
                                    File.SetLength(0);
                                    return 0;
                                }
                                while (true)
                                {
                                    list = ReadFromFile(Block.GetSize(), adressToRemove - countOfBytes);
                                    Block.FromByteList(list);

                                    if (Block.ValidCount == 0)
                                    {
                                        if (adressToRemove - countOfBytes == FreeBlock)
                                        {
                                            if (Block.Next >= 0)
                                            {
                                                list = ReadFromFile(Block.GetSize(), Block.Next);
                                                BlockNext.FromByteList(list);
                                                BlockNext.Previous = -1;
                                                WriteIntoFile(BlockNext.ToByteList(), Block.GetSize(), Block.Next);
                                                FreeBlock = Block.Next;
                                                WriteIntoManagment(BitConverter.GetBytes(FreeBlock), 4, 4);
                                            }
                                            else
                                            {
                                                FreeBlock = Block.Next;
                                                WriteIntoManagment(BitConverter.GetBytes(FreeBlock), 4, 4);
                                            }
                                        }
                                        countOfBytes += Block.GetSize();

                                        if (Block.Previous >= 0)
                                        {
                                            list = ReadFromFile(Block.GetSize(), Block.Previous);
                                            BlockPrev.FromByteList(list);
                                            BlockPrev.Next = Block.Next;
                                            if (Block.Next >= 0)
                                            {
                                                list = ReadFromFile(Block.GetSize(), Block.Next);
                                                BlockNext.FromByteList(list);
                                                BlockNext.Previous = Block.Previous;
                                                WriteIntoFile(BlockNext.ToByteList(), Block.GetSize(), Block.Next);
                                            }
                                            WriteIntoFile(BlockPrev.ToByteList(), Block.GetSize(), Block.Previous);
                                        }
                                    }
                                    else
                                    {
                                        File.SetLength(File.Length - countOfBytes);
                                        return (int)File.Length;
                                    }
                                    if (adressToRemove - countOfBytes < 0)
                                    {
                                        File.SetLength(0);
                                        CoorFile.SetLength(0);
                                        return -2;
                                    }
                                }
                            }
                            else
                            {
                                HandleBlockLinking(adressToRemove);

                                if (FreeBlock >= 0)
                                {
                                    list = ReadFromFile(Block.GetSize(), FreeBlock);
                                    BlockNext.FromByteList(list);
                                    BlockNext.Previous = adressToRemove;
                                    WriteIntoFile(BlockNext.ToByteList(), Block.GetSize(), FreeBlock);
                                    Block.Next = FreeBlock;
                                    FreeBlock = adressToRemove;
                                    WriteIntoManagment(BitConverter.GetBytes(FreeBlock), 4, 4);
                                }
                                else
                                {
                                    FreeBlock = adressToRemove;
                                    WriteIntoManagment(BitConverter.GetBytes(FreeBlock), 4, 4);
                                }
                                WriteIntoFile(Block.ToByteList(), Block.GetSize(), adressToRemove);

                                return adressToRemove;
                            }
                        }
                        else
                        {
                            if (wasFull)
                            {
                                if (NotFullBlock >= 0)
                                {
                                    list = ReadFromFile(Block.GetSize(), NotFullBlock);
                                    BlockNext.FromByteList(list);
                                    BlockNext.Previous = adressToRemove;
                                    WriteIntoFile(BlockNext.ToByteList(), Block.GetSize(), NotFullBlock);
                                }

                                Block.Previous = -1;
                                Block.Next = NotFullBlock;
                                NotFullBlock = adressToRemove;
                                WriteIntoManagment(BitConverter.GetBytes(NotFullBlock), sizeof(int), 0);
                            }

                            WriteIntoFile(Block.ToByteList(), Block.GetSize(), adressToRemove);
                            return adressToRemove;
                        }
                    }
                }
                return -1;
            }
            return -1;
        }

        private void HandleBlockLinking(int adressToRemove)
        {
            byte[] list;
            if (adressToRemove == NotFullBlock)
            {
                NotFullBlock = Block.Next;
                WriteIntoManagment(BitConverter.GetBytes(NotFullBlock), sizeof(int), 0);
            }

            if (Block.Previous >= 0)
            {
                list = ReadFromFile(Block.GetSize(), Block.Previous);
                BlockPrev.FromByteList(list);
                BlockPrev.Next = Block.Next;
                WriteIntoFile(BlockPrev.ToByteList(), Block.GetSize(), Block.Previous);
            }

            if (Block.Next >= 0)
            {
                list = ReadFromFile(Block.GetSize(), Block.Next);
                BlockNext.FromByteList(list);
                BlockNext.Previous = Block.Previous;
                WriteIntoFile(BlockNext.ToByteList(), Block.GetSize(), Block.Next);
            }

            Block.Previous = -1;
            Block.Next = -1;
        }

        public bool Find(int adress, ref T record)
        {
            if (File.Length > 0)
            {
                byte[] list;
                list = ReadFromFile(Block.GetSize(), adress);
                Block.FromByteList(list);
                for (int i = 0; i < Block.ValidCount; i++)
                {
                    if (record.Equals(Block.Records[i]))
                    {
                        record = Block.Records[i].Instance();
                        return true;
                    }
                }
            }
            return false;
        }

        public bool Update(int adress, T record)
        {
            byte[] list;
            list = ReadFromFile(Block.GetSize(), adress);
            Block.FromByteList(list);
            for (int i = 0; i < Block.ValidCount; i++)
            {
                if (record.Equals(Block.Records[i]))
                {
                    Block.Records[i] = record.Instance();
                    WriteIntoFile(Block.ToByteList(), Block.GetSize(), adress);
                    return true;
                }
            }
            return false;
        }

        private void WriteIntoManagment(byte[] toWrite,int size, int adress)
        {
            CoorFile.Seek(adress, SeekOrigin.Begin);
            CoorFile.Write(toWrite, 0, size);
        }
        public void WriteIntoFile(byte[] toWrite,int size, int adress)
        {
            File.Seek(adress, SeekOrigin.Begin);
            File.Write(toWrite, 0, size);
        }

        private byte[] ReadFromManagment(int size, int adress)
        {
            byte[] list = new byte[size];
            CoorFile.Seek(adress, SeekOrigin.Begin);
            CoorFile.Read(list, 0, size);
            return list;

        }

        public byte[] ReadFromFile(int size, int adress)
        {
            byte[] list = new byte[size];
            File.Seek(adress, SeekOrigin.Begin);
            File.Read(list, 0, size);
            return list;

        }

        private void SetFullNotFull(byte[] list)
        {
            int position = 0;
            NotFullBlock = BitConverter.ToInt32(list, 0);
            position += sizeof(int);
            FreeBlock = BitConverter.ToInt32(list, position);
        }

        public void Save()
        {
            List<byte> data = BitConverter.GetBytes(NotFullBlock).ToList();
            data.AddRange(BitConverter.GetBytes(FreeBlock));
            WriteIntoManagment(data.ToArray(), sizeof(int) * 2, 0);
            File.Flush();
            CoorFile.Flush();
        }

        public void Close()
        {
            File.Close();
            CoorFile.Close();
        }

        public int  GetLastFromFile()
        {
            return (int)File.Length;
                
        }
        public int FreeBlock { get; set; } = -1;
        public int NotFullBlock { get; set; } = -1;
        private FileStream File;
        private FileStream CoorFile;
        private Block<T> BlockPrev, BlockNext, Block;
        public Block<T>? GetBlock(int adresa)
        {
            if (File.Length > 0)
            {
                byte[] list;
                list = ReadFromFile(Block.GetSize(), adresa);
                Block.FromByteList(list);

            }
            return Block;

        }


        public List<string> GetString()
        {
            List<string> listToReturn = new List<string>() { "HeapFile:" };
            if (File.Length > 0)
            {
                int adress = 0;
                byte[] list;
                while (adress != File.Length)
                {
                    string s = "Adress: " + adress.ToString();
                    list = ReadFromFile(Block.GetSize(), adress);
                    adress += Block.GetSize();
                    Block.FromByteList(list);
                    listToReturn.Add(s + " " + Block.GetString());
                }
            }
            return listToReturn;
        }
    }
}
