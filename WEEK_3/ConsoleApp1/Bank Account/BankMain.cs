using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ConsoleApp1.Bank_Account
{
    internal class BankMain
    {
        public static void main()
        {
            BankAccount account = new BankAccount(1000);

            Thread[] threads = new Thread[5];
            for (int i = 0; i < threads.Length; i++)
            {
                int threadId = i + 1;
                threads[i] = new Thread(() =>
                {
                    account.WithdrawUsingLock(300, threadId);
                     // account.WithdrawUsingMonitor(300, threadId); // Try this instead of lock
                 });
                threads[i].Start();
            }

            foreach (var t in threads)
                t.Join();

            Console.WriteLine($"Final Balance: {account.GetBalance()}");
        }
    }
}
