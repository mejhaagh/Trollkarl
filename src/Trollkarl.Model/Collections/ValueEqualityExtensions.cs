namespace Trollkarl.Model.Collections;

/// <summary>
/// Value equality for collections, which compare by reference on their own.
/// </summary>
internal static class ValueEqualityExtensions
{
    extension<TKey, TValue>(IReadOnlyDictionary<TKey, TValue> entries)
    {
        public bool HasEqualEntries(IReadOnlyDictionary<TKey, TValue> otherEntries)
            => entries.Count == otherEntries.Count
                && entries.All(entry => otherEntries.TryGetValue(entry.Key, out var otherValue)
                    && EqualityComparer<TValue>.Default.Equals(entry.Value, otherValue));

        public int UnorderedHashCode()
            => entries.Aggregate(0, (hash, entry) => hash ^ HashCode.Combine(entry.Key, entry.Value));
    }

    extension<T>(IReadOnlySet<T> items)
        where T : notnull
    {
        public int UnorderedHashCode()
            => items.Aggregate(0, (hash, item) => hash ^ item.GetHashCode());
    }
}
