using Payment_System.Abstract_Class;
using System;
using System.Collections.Generic;
using System.Text;

namespace Payment_System.Classes
{
    internal class CashPayment : PaymentMethod
    {
        //implement of abstract method

        public override void Pay()
        {
            Console.WriteLine($" Paying {Amount} in Cach\n");
        }

        // chaining constructor
        public CashPayment(decimal amount) : base(amount)
        {

        }
    }
}
