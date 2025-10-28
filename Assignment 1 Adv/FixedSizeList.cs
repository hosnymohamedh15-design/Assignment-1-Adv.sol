using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_1_Adv
{
    internal class FixedSizeList<T>
    {
        private readonly List<T> item;
        private readonly int capacity;

        public FixedSizeList(int capacity)
        {
            if (capacity <= 0)
                throw new ArgumentException("Capacity must be greater than 0.");

            this.capacity = capacity;
            item = new List<T>(this.capacity);
        }

        public void Add(T item)
        {
            if (this.item.Count >= capacity)
                throw new InvalidOperationException("List is full. Cannot add more elements.");

            this.item.Add(item);
        }

        public T Get(int index)
        {
            if (index < 0 || index >= item.Count)
                throw new IndexOutOfRangeException("Invalid index.");

            return item[index];
        }

        public override string ToString()
        {
            return $"[{string.Join(", ", item)}]";
        }
    }
}
