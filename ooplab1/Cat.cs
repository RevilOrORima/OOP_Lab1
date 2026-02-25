using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ooplab1
{
    internal class Cat: Animal
    {
        public override void Vois()
        {
            Console.WriteLine("мяу-мяу");
        }
        public Cat(string name) : base(name)
        {

        }
    }
}
