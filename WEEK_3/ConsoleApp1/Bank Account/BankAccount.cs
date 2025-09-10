using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ConsoleApp1.Bank_Account
{
    internal class BankAccount
    {
        
        private decimal balance;
        private readonly object balanceLock = new object();

        public BankAccount(decimal initialBalance)
        {
            balance = initialBalance;
        }

        public void WithdrawUsingLock(decimal amount, int threadId)
        {
            lock (balanceLock)
            {
                if (balance >= amount)
                {
                    Console.WriteLine($"Thread {threadId}: Withdraw Success");
                    balance -= amount;
                }
                else
                {
                    Console.WriteLine($"Thread {threadId}: Withdraw Failed - Insufficient Funds");
                }
            }
        }

        public void WithdrawUsingMonitor(decimal amount, int threadId)
        {
            bool lockTaken = false;
            try
            {
                Monitor.Enter(balanceLock, ref lockTaken);
                if (balance >= amount)
                {
                    Console.WriteLine($"Thread {threadId}: Withdraw Success");
                    balance -= amount;
                }
                else
                {
                    Console.WriteLine($"Thread {threadId}: Withdraw Failed - Insufficient Funds");
                }
            }
            finally
            {
                if (lockTaken)
                    Monitor.Exit(balanceLock);
            }
        }

        public decimal GetBalance()
        {
            lock (balanceLock)
            {
                return balance;
            }
        }
    }
}
