using System.Collections;

namespace DynamicHash
{
    public interface IData<T> : IRecord
    {
        bool Equals(T data);
        T Instance();
        BitArray GetHash();
    }
}
