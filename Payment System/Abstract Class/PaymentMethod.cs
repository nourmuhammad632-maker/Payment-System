using System;
using System.Collections.Generic;
using System.Text;

namespace Payment_System.Abstract_Class
{
    internal  abstract class PaymentMethod
    {
        public decimal Amount { get; }
        public PaymentMethod(decimal amount)
        {
            Amount = amount;
        }

        public void PrintReceipt() => Console.WriteLine($"  Receipt: {GetType().Name} paid ${Amount:N2}");
        public abstract void Pay();
        

        

    }
}
