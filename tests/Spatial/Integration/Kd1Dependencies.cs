// The imported KDTree1 references CustomAlgorithms, which was not included.
// Supply the two required helpers without changing the imported tree sources.
namespace CustomAlgorithms.Extensions
{
    internal static class StringExtensions
    {
        public static string Repeat(this string value, int count)
        {
            return string.Concat(Enumerable.Repeat(value, count));
        }
    }
}

namespace CustomAlgorithms.Statistics
{
    internal static class Medians
    {
        public static T QuickSelect<T>(T[] data, int start, int end, int index, Comparison<T> comparison)
        {
            // Only used by the imported bulk-build API; the tester uses Add.
            Array.Sort(data, start, end - start + 1, Comparer<T>.Create(comparison));
            return data[index];
        }
    }
}
