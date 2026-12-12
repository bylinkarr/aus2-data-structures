namespace DynamicHash
{
    public interface IRecord
    {
        int GetSize();
        byte[] ToByteList();
        void FromByteList(byte[] list, int position = 0);
        string GetString();
    }
}
