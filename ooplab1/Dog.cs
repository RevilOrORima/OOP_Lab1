using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ooplab1
{
    internal class Dog: Animal
    {
        public override void Vois()
        {
            Console.WriteLine("гав-гав");
        }

        public Dog(string name): base(name)
        {

        }
    }
}
