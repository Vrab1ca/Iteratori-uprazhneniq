using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stek
{
    public class CustomStack<T> : IEnumerable<T>
    {
        private List<T> items = new List<T>();

        public void Push(T item)
        {
            this.items.Add(item);
        }

        public T Pop()
        {
            if (this.items.Count == 0)
                throw new InvalidOperationException("No elements");

            T item = this.items[this.items.Count - 1];
            this.items.RemoveAt(this.items.Count - 1);
            return item;
        }

       
        public IEnumerator<T> GetEnumerator()
        {
            for (int i = this.items.Count - 1; i >= 0; i--)
                yield return this.items[i];
        }

        IEnumerator IEnumerable.GetEnumerator() => this.GetEnumerator();
    }
}
