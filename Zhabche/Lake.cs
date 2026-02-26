using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zhabche
{
    public class Lake : IEnumerable<int>
    {
        private List<int> stones;

        public Lake(IEnumerable<int> stones)
        {
            this.stones = new List<int>(stones);
        }

        public IEnumerator<int> GetEnumerator()
        {



            for (int i = 0; i < this.stones.Count; i += 2)
                yield return this.stones[i];


            int lastOdd = this.stones.Count % 2 == 0
                ? this.stones.Count - 1
                : this.stones.Count - 2;

            for (int i = lastOdd; i >= 1; i -= 2)
                yield return this.stones[i];
        }

        IEnumerator IEnumerable.GetEnumerator() => this.GetEnumerator();
    }
}
