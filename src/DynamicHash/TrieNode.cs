namespace DynamicHash
{
    public class TrieNode
    {
        public TrieNode? Parent { get; set; } = null;
        public TrieNode? LeftChild { get; set; }
        public TrieNode? RightChild { get; set; }
        public int Adress { get; set; } = -1;
        public int ValidCount { get; set; } = 0;
    }
}
