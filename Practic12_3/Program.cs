using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practic12_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ObjectCounter counter = new ObjectCounter();
            ObjectCounter counter1 = new ObjectCounter();
            ObjectCounter counter2 = new ObjectCounter();
            ObjectCounter counter3 = new ObjectCounter();
            ObjectCounter counter4 = new ObjectCounter();

            counter.numberCounted();
        }
    }
}
