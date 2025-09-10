using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Transaction_simulator
{
    class TransactionManager
    {
        private readonly Validator validator;
        private readonly Processor processor;
        private readonly Saver saver;

        public TransactionManager()
        {
            validator = new Validator();
            processor = new Processor();
            saver = new Saver();
        }

        public void RunTransaction()
        {
            try
            {
                validator.Validate();
                processor.Process(); // This will throw
                saver.Save();
            }
            catch
            {
                // Rethrow preserving the original stack trace
                throw;
            }
        }
    }

  
}
