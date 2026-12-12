using System.Collections;

namespace HeapFile
{
    public interface IData<T> : IRecord
    {
        bool Equals(T data);
        T Instance();
        BitArray GetHash();
    }
}
