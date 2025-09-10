using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Transaction_simulator
{
    class Processor
    {
        public void Process()
        {
            Console.WriteLine("Processing...");
            throw new InvalidOperationException("Error in Process");
        }
    }

}
