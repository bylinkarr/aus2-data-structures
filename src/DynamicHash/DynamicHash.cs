using System.Collections;

namespace DynamicHash
{
    public class DynamicHash<T>
        where T : IData<T>
    {
        private TrieNode Root;
        private Block<T> DynBlock;
        private FileStream File;
        private FileStream FileCor;
        private Block<T> DynBlockLeftNew;
        private Block<T> DynBlockRightNew;
        private List<int> ListOfFreeBlocks = new List<int>();
        public DynamicHash(string fileName, int cluster, T data)
        {
            if (data.GetSize() <= 0 || cluster < sizeof(int) + data.GetSize())
            {
                throw new ArgumentException("Blok musí obsahovať aspoň jeden záznam.");
            }

            DynBlock = new Block<T>(data, cluster);
            DynBlockLeftNew = new Block<T>(data, cluster);
            DynBlockRightNew = new Block<T>(data, cluster);
            File = new FileStream(fileName, FileMode.OpenOrCreate, FileAccess.ReadWrite);
            FileCor = new FileStream(fileName + ".cor", FileMode.OpenOrCreate, FileAccess.ReadWrite);
            Root = new TrieNode();
            LoadCor();  
        }

        public DynamicHash(string fileName1, string fileName2, int cluster, T data)
        {
            if (data.GetSize() <= 0 || cluster < sizeof(int) + data.GetSize())
            {
                throw new ArgumentException("Blok musí obsahovať aspoň jeden záznam.");
            }

            DynBlock = new Block<T>(data, cluster);
            DynBlockLeftNew = new Block<T>(data, cluster);
            DynBlockRightNew = new Block<T>(data, cluster);
            File = new FileStream(fileName1, FileMode.OpenOrCreate, FileAccess.ReadWrite);
            FileCor = new FileStream(fileName2, FileMode.OpenOrCreate, FileAccess.ReadWrite);
            Root = new TrieNode();
            try
            {
                LoadCor();
            }
            catch
            {
                File.Close();
                FileCor.Close();
                throw;
            }
        }

        public bool Delete(T data)
        {
            BitArray bitData = data.GetHash();
            int depth = 0;
            TrieNode? node = FindTrieLeaf(bitData, ref depth);
            if (node == null || node.Adress == -1)
            {
                return false;
            }

            FillDynBlock(node.Adress);
            for (int i = 0; i < DynBlock.ValidCount; i++)
            {
                if (data.Equals(DynBlock.Records[i]))
                {
                    int lastIndex = DynBlock.ValidCount - 1;
                    if (i != lastIndex)
                    {
                        DynBlock.Records[i] = DynBlock.Records[lastIndex].Instance();
                    }

                    DynBlock.ValidCount--;
                    node.ValidCount = DynBlock.ValidCount;
                    if (DynBlock.ValidCount == 0)
                    {
                        int foundAdress = node.Adress;
                        node.Adress = -1;
                        CheckEmptyBlock(foundAdress);
                    }

                    node = CheckMerge(node);
                    if (node.Adress != -1)
                    {
                        WriteIntoFile(DynBlock.ToByteList(), DynBlock.GetSize(), node.Adress);
                    }

                    return true;
                }
            }

            return false;
        }

        public int Insert(T data)
        {
            BitArray bitData = data.GetHash();
            int depth = 0;
            TrieNode? node = FindTrieLeaf(bitData, ref depth);
            if (node == null)
            {
                return -1;
            }

            TrieNode originalNode = node;
            int foundAdress = node.Adress;
            if (foundAdress == -1)
            {
                DynBlock.ValidCount = 1;
                DynBlock.Records[0] = data.Instance();
                node.ValidCount++;
                foundAdress = TryFindFreeBlock();
                node.Adress = foundAdress;
                WriteIntoFile(DynBlock.ToByteList(), DynBlock.GetSize(), foundAdress);
                return foundAdress;
            }

            FillDynBlock(foundAdress);
            for (int i = 0; i < DynBlock.ValidCount; i++)
            {
                if (data.Equals(DynBlock.Records[i]))
                {
                    return -1;
                }
            }

            while (true)
            {
                if (DynBlock.ValidCount == DynBlock.Records.Count)
                {
                    if (depth >= bitData.Count)
                    {
                        originalNode.LeftChild = null;
                        originalNode.RightChild = null;
                        originalNode.Adress = foundAdress;
                        originalNode.ValidCount = DynBlock.ValidCount;
                        Console.WriteLine("[DynamicHash] Insert >> Out of bits in hash");
                        return -1;
                    }

                    node.ValidCount = 0;
                    node.Adress = -1;
                    node.LeftChild = new TrieNode();
                    node.LeftChild.Parent = node;
                    node.RightChild = new TrieNode();
                    node.RightChild.Parent = node;
                    DynBlockLeftNew = new Block<T>(DynBlock);
                    DynBlockRightNew = new Block<T>(DynBlock);
                    foreach (T item in DynBlock.Records)
                    {
                        BitArray recordBits = item.GetHash();
                        if (recordBits[depth])
                        {
                            DynBlockRightNew.Records[DynBlockRightNew.ValidCount] = item.Instance();
                            DynBlockRightNew.ValidCount++;
                        }
                        else
                        {
                            DynBlockLeftNew.Records[DynBlockLeftNew.ValidCount] = item.Instance();
                            DynBlockLeftNew.ValidCount++;
                        }
                    }

                    if (bitData[depth])
                    {
                        if (DynBlockRightNew.ValidCount == DynBlockRightNew.Records.Count)
                        {
                            depth++;
                            node = node.RightChild;
                        }
                        else
                        {
                            DynBlockRightNew.Records[DynBlockRightNew.ValidCount] = data.Instance();
                            DynBlockRightNew.ValidCount++;
                            node.LeftChild.ValidCount = DynBlockLeftNew.ValidCount;
                            node.LeftChild.Adress = foundAdress;
                            WriteIntoFile(DynBlockLeftNew.ToByteList(), DynBlock.GetSize(), foundAdress);
                            foundAdress = TryFindFreeBlock();
                            node.RightChild.ValidCount = DynBlockRightNew.ValidCount;
                            node.RightChild.Adress = foundAdress;
                            WriteIntoFile(DynBlockRightNew.ToByteList(), DynBlock.GetSize(), foundAdress);
                            return foundAdress;
                        }
                    }
                    else
                    {
                        if (DynBlockLeftNew.ValidCount == DynBlockLeftNew.Records.Count)
                        {
                            depth++;
                            node = node.LeftChild;
                        }
                        else
                        {
                            DynBlockLeftNew.Records[DynBlockLeftNew.ValidCount] = data.Instance();
                            DynBlockLeftNew.ValidCount++;
                            node.LeftChild.ValidCount = DynBlockLeftNew.ValidCount;
                            node.LeftChild.Adress = foundAdress;
                            WriteIntoFile(DynBlockLeftNew.ToByteList(), DynBlock.GetSize(), foundAdress);
                            int adress = TryFindFreeBlock();
                            node.RightChild.ValidCount = DynBlockRightNew.ValidCount;
                            node.RightChild.Adress = adress;
                            WriteIntoFile(DynBlockRightNew.ToByteList(), DynBlock.GetSize(), adress);
                            return foundAdress;
                        }
                    }
                }
                else
                {
                    DynBlock.Records[DynBlock.ValidCount] = data.Instance();
                    DynBlock.ValidCount++;
                    node.ValidCount++;
                    WriteIntoFile(DynBlock.ToByteList(), DynBlock.GetSize(), foundAdress);
                    return foundAdress;
                }
            }
        }

        public bool Find(ref T data)
        {
            BitArray bitData = data.GetHash();
            int depth = 0;
            TrieNode? node = FindTrieLeaf(bitData, ref depth);
            if (node != null && node.Adress != -1)
            {
                FillDynBlock(node.Adress);
                for (int i = 0; i < DynBlock.ValidCount; i++)
                {
                    if (data.Equals(DynBlock.Records[i]))
                    {
                        data = DynBlock.Records[i].Instance();
                        return true;
                    }
                }

                return false;
            }
            else
            {
                return false;
            }
        }

        public TrieNode? FindTrieLeaf(BitArray bitData, ref int depth)
        {
            TrieNode? node = Root;
            int index = 0;
            while (node != null)
            {
                if (node.LeftChild == null && node.RightChild == null)
                {
                    depth = index;
                    return node;
                }

                if (!bitData[index])
                {
                    node = node.LeftChild;
                }
                else
                {
                    node = node.RightChild;
                }

                index++;
            }

            Console.WriteLine("[DynamicHash] FindTrieLief >> Node is null.");
            return null;
        }

        private int TryFindFreeBlock()
        {
            if (ListOfFreeBlocks.Count > 0)
            {
                int index = ListOfFreeBlocks.Count - 1;
                int adress = ListOfFreeBlocks[index];
                ListOfFreeBlocks.RemoveAt(index);
                return adress;
            }

            return (int)File.Length;
        }

        private void CheckEmptyBlock(int foundAdress)
        {
            ListOfFreeBlocks.Add(foundAdress);
            int countOfBytes = DynBlock.GetSize();
            long newLength = File.Length;
            while (newLength >= countOfBytes)
            {
                int adress = (int)(newLength - countOfBytes);
                int index = ListOfFreeBlocks.IndexOf(adress);
                if (index == -1)
                {
                    break;
                }

                int lastIndex = ListOfFreeBlocks.Count - 1;
                ListOfFreeBlocks[index] = ListOfFreeBlocks[lastIndex];
                ListOfFreeBlocks.RemoveAt(lastIndex);
                newLength -= countOfBytes;
            }

            if (newLength != File.Length)
            {
                File.SetLength(newLength);
            }
        }

        private TrieNode CheckMerge(TrieNode node)
        {
            while (node.Parent != null)
            {
                TrieNode parent = node.Parent;
                TrieNode? brother;
                if (parent.LeftChild == node)
                {
                    brother = parent.RightChild;
                }
                else
                {
                    brother = parent.LeftChild;
                }

                if (brother == null || brother.LeftChild != null || brother.RightChild != null)
                {
                    break;
                }

                int count = node.ValidCount + brother.ValidCount;
                if (count > DynBlock.Records.Count)
                {
                    break;
                }

                int foundAdress = node.Adress;
                int brotherAdress = brother.Adress;
                int adress = -1;
                if (count == 0)
                {
                    DynBlock.ValidCount = 0;
                }
                else if (node.ValidCount == 0)
                {
                    adress = brotherAdress;
                    FillDynBlock(adress);
                }
                else if (brother.ValidCount == 0)
                {
                    adress = foundAdress;
                }
                else
                {
                    adress = foundAdress;
                    byte[] list = ReadFromFile(DynBlockRightNew.GetSize(), brotherAdress);
                    DynBlockRightNew.FromByteList(list);
                    for (int i = 0; i < DynBlockRightNew.ValidCount; i++)
                    {
                        DynBlock.Records[DynBlock.ValidCount] = DynBlockRightNew.Records[i].Instance();
                        DynBlock.ValidCount++;
                    }
                }

                parent.Adress = adress;
                parent.ValidCount = count;
                parent.LeftChild = null;
                parent.RightChild = null;
                if (foundAdress != -1 && foundAdress != adress)
                {
                    CheckEmptyBlock(foundAdress);
                }

                if (brotherAdress != -1 && brotherAdress != adress)
                {
                    CheckEmptyBlock(brotherAdress);
                }

                node = parent;
            }

            return node;
        }

        private void FillDynBlock(int adress)
        {
            byte[] list;
            list = ReadFromFile(DynBlock.GetSize(), adress);
            DynBlock.FromByteList(list);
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
            int position = 0;
            while (position < size)
            {
                int count = File.Read(list, position, size - position);
                if (count == 0)
                {
                    throw new EndOfStreamException("V súbore chýba časť bloku.");
                }

                position += count;
            }

            return list;
        }

        public bool Update(T data)
        {
            int depth = 0;
            TrieNode? node = FindTrieLeaf(data.GetHash(), ref depth);
            if (node == null || node.Adress == -1)
            {
                return false;
            }

            FillDynBlock(node.Adress);
            for (int i = 0; i < DynBlock.ValidCount; i++)
            {
                if (data.Equals(DynBlock.Records[i]))
                {
                    DynBlock.Records[i] = data.Instance();
                    WriteIntoFile(DynBlock.ToByteList(), DynBlock.GetSize(), node.Adress);
                    return true;
                }
            }

            return false;
        }

        public List<string> GetString()
        {
            List<string> listToReturn = new List<string>();
            listToReturn.Add("DynamicHash:");
            Block<T> block = new Block<T>(DynBlock);
            int adress = 0;
            while (adress < File.Length)
            {
                byte[] list = ReadFromFile(block.GetSize(), adress);
                block.FromByteList(list);
                if (ListOfFreeBlocks.Contains(adress))
                {
                    block.ValidCount = 0;
                }

                listToReturn.Add($"Adress: {adress}, " + block.GetString() + "\n");
                adress += block.GetSize();
            }

            return listToReturn;
        }

        public bool CheckBlocks()
        {
            int count = 0;
            List<TrieNode> nodes = new List<TrieNode>();
            nodes.Add(Root);
            while (nodes.Count > 0)
            {
                int index = nodes.Count - 1;
                TrieNode node = nodes[index];
                nodes.RemoveAt(index);
                if (node.LeftChild == null && node.RightChild == null)
                {
                    if (node.Adress != -1)
                    {
                        count++;
                    }
                }
                else
                {
                    if (node.LeftChild != null)
                    {
                        nodes.Add(node.LeftChild);
                    }

                    if (node.RightChild != null)
                    {
                        nodes.Add(node.RightChild);
                    }
                }
            }

            long expectedLength = ((long)count + ListOfFreeBlocks.Count) * DynBlock.GetSize();
            return expectedLength == File.Length;
        }

        public void SaveCor()
        {
            List<byte> list = new List<byte>();
            list.AddRange(BitConverter.GetBytes(0));
            list.AddRange(BitConverter.GetBytes(ListOfFreeBlocks.Count));
            foreach (int adress in ListOfFreeBlocks)
            {
                list.AddRange(BitConverter.GetBytes(adress));
            }

            List<TrieNode> nodes = new List<TrieNode>();
            nodes.Add(Root);
            for (int i = 0; i < nodes.Count; i++)
            {
                TrieNode node = nodes[i];
                if (node.LeftChild != null)
                {
                    list.AddRange(BitConverter.GetBytes(1));
                    nodes.Add(node.LeftChild);
                    if (node.RightChild != null)
                    {
                        nodes.Add(node.RightChild);
                    }
                }
                else
                {
                    list.AddRange(BitConverter.GetBytes(0));
                    list.AddRange(BitConverter.GetBytes(node.Adress));
                    list.AddRange(BitConverter.GetBytes(node.ValidCount));
                }
            }

            byte[] count = BitConverter.GetBytes(nodes.Count);
            for (int i = 0; i < sizeof(int); i++)
            {
                list[i] = count[i];
            }

            FileCor.Seek(0, SeekOrigin.Begin);
            FileCor.Write(list.ToArray(), 0, list.Count);
            FileCor.SetLength(list.Count);
            File.Flush();
            FileCor.Flush();
        }

        public void Close()
        {
            FileCor.Close();
            File.Close();
        }

        private byte[] ReadFromCor(int size, int adress)
        {
            byte[] list = new byte[size];
            FileCor.Seek(adress, SeekOrigin.Begin);
            int position = 0;
            while (position < size)
            {
                int count = FileCor.Read(list, position, size - position);
                if (count == 0)
                {
                    throw new EndOfStreamException("V riadiacom súbore chýbajú údaje.");
                }

                position += count;
            }

            return list;
        }

        public void LoadCor()
        {
            if (FileCor.Length > 0)
            {
                if (FileCor.Length > int.MaxValue)
                {
                    throw new InvalidDataException("Riadiaci súbor je príliš veľký.");
                }

                byte[] list = ReadFromCor((int)FileCor.Length, 0);
                int position = 0;
                int nodeCount = BitConverter.ToInt32(list, position);
                position += sizeof(int);
                int freeCount = BitConverter.ToInt32(list, position);
                position += sizeof(int);
                ListOfFreeBlocks = new List<int>(freeCount);
                for (int i = 0; i < freeCount; i++)
                {
                    ListOfFreeBlocks.Add(BitConverter.ToInt32(list, position));
                    position += sizeof(int);
                }

                Root = new TrieNode();
                List<TrieNode> nodes = new List<TrieNode>();
                nodes.Add(Root);
                for (int i = 0; i < nodeCount; i++)
                {
                    TrieNode node = nodes[i];
                    int hasChildren = BitConverter.ToInt32(list, position);
                    position += sizeof(int);
                    if (hasChildren == 1)
                    {
                        node.LeftChild = new TrieNode();
                        node.LeftChild.Parent = node;
                        node.RightChild = new TrieNode();
                        node.RightChild.Parent = node;
                        nodes.Add(node.LeftChild);
                        nodes.Add(node.RightChild);
                    }
                    else
                    {
                        node.Adress = BitConverter.ToInt32(list, position);
                        position += sizeof(int);
                        node.ValidCount = BitConverter.ToInt32(list, position);
                        position += sizeof(int);
                    }
                }
            }
        }
    }
}
