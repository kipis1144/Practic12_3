using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practic12_3
{
    internal class ObjectCounter
    {
        static int counter = 0;

        public ObjectCounter()
        {
            counter++;
        }
        public void numberCounted() {
            Console.WriteLine(counter);
        }
    }
}
