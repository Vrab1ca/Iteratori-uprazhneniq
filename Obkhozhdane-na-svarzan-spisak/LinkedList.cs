using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Obkhozhdane_na_svarzan_spisak
{
    public class LinkedList<T> : IEnumerable<T>
    {
        private class Node
        {
            public T Value { get; set; }
            public Node Next { get; set; }

            public Node(T value)
            {
                Value = value;
                Next = null;
            }
        }

        private Node head;
        private Node tail;

        public int Count { get; private set; }

        public void Add(T value)
        {
            var node = new Node(value);
            if (head == null)
            {
                head = tail = node;
            }
            else
            {
                tail.Next = node;
                tail = node;
            }
            Count++;
        }

        public bool Remove(T value)
        {
            if (head == null) return false;

            if (head.Value.Equals(value))
            {
                head = head.Next;
                if (head == null) tail = null;
                Count--;
                return true;
            }

            var current = head;
            while (current.Next != null)
            {
                if (current.Next.Value.Equals(value))
                {
                    if (current.Next == tail) tail = current;
                    current.Next = current.Next.Next;
                    Count--;
                    return true;
                }
                current = current.Next;
            }

            return false;
        }

        public IEnumerator<T> GetEnumerator()
        {
            var current = head;
            while (current != null)
            {
                yield return current.Value;
                current = current.Next;
            }
        }

        IEnumerator IEnumerable.GetEnumerator() => this.GetEnumerator();
    }
}
