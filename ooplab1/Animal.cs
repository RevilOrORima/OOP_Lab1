using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ooplab1
{
    internal class Animal
    {
        public string Name { get; set; }

        public virtual void Vois()
        {
            Console.WriteLine("какой-то звук");
        }

        public Animal(string name)
        {
            Name = name;
        }
    }
}
