using Payment_System.Abstract_Class;
using Payment_System.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Payment_System.Classes
{
    internal class CreditCardPayment : PaymentMethod, IRefundable
    {

        #region Implemention abstract class
        //chaining constructor
        public CreditCardPayment(decimal amount) : base(amount)
        {

        }
        //implement of abstract method

        public override void Pay()
        {
            Console.WriteLine($"\nPaying {Amount} With Credit Card\n");
            
           
        }


        #endregion
        #region Implemention interface
        // implement the IRefunable
        public void Refund()
        {
            Console.WriteLine( $"\nRefunding {Amount} To Credit Card\n");
            
        }
        #endregion

    }
}
