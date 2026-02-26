using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kolekciq
{
    public class ListyIterator<T> : IEnumerable<T>
    {
        private List<T> items;
        private int currentIndex;

        public ListyIterator(IEnumerable<T> collection)
        {
            this.items = new List<T>(collection);
            this.currentIndex = 0;
        }

        public bool Move()
        {
            if (this.currentIndex + 1 < this.items.Count)
            {
                this.currentIndex++;
                return true;
            }
            return false;
        }

        public bool HasNext()
        {
            return this.currentIndex + 1 < this.items.Count;
        }

        public void Print()
        {
            if (this.items.Count == 0)
                throw new InvalidOperationException("Invalid Operation!");

            Console.WriteLine(this.items[this.currentIndex]);
        }

        public IEnumerator<T> GetEnumerator()
        {
            foreach (var item in this.items)
                yield return item;
        }

        IEnumerator IEnumerable.GetEnumerator() => this.GetEnumerator();
    }
}
