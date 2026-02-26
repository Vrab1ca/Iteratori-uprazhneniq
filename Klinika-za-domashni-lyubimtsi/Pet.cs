using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Klinika_za_domashni_lyubimtsi
{
    public class Pet
    {
        public Pet(string name, int age, string kind)
        {
            Name = name;
            Age = age;
            Kind = kind;
        }

        public string Name { get; }
        public int Age { get; }
        public string Kind { get; }

        public override string ToString() => $"{Name} {Age} {Kind}";
    }
}
