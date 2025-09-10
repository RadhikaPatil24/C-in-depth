using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Transaction_simulator
{
    public class simulator
    {
        public static void SimulatorMain()
        {
            try
            {
                TransactionManager manager = new TransactionManager();
                manager.RunTransaction();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception: {ex.Message}");
                Console.WriteLine($"StackTrace: {ex.StackTrace}");
            }
        }
    }
}
