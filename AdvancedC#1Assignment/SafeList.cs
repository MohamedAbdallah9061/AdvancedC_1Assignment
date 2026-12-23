using System;
using System.Collections.Generic;
using System.Text;

namespace AdvancedC_1Assignment
{
    public class SafeList<T>
    {
        private readonly List<T> _items = new();

        public void Add(T item) => _items.Add(item);

        public T? GetOrDefault(int index)
        {
            if (index < 0 || index >= _items.Count)
            {
                // Cannot write 'return null;' if T is unconstrained, because T might be an int!
                return default; // Returns null for reference types, 0 for int, false for bool, etc.
            }

            return _items[index];
        }
    }
}
