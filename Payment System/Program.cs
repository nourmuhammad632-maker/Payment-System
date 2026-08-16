using Payment_System.Abstract_Class;
using Payment_System.Classes;
using Payment_System.Interfaces;

namespace Payment_System
{
    internal class Program
    {
        static void Main(string[] args)
        { 
            //payment objects
            PaymentMethod[] payments = {
                new CreditCardPayment(1500),
                new CashPayment(300)

            };
            //loop over it
            foreach (PaymentMethod paymentMethod in payments)
            {
                paymentMethod.Pay();
                paymentMethod.PrintReceipt();
                if (paymentMethod is IRefundable refundable)
                {
                    refundable.Refund();
                   
                }
                Console.WriteLine("--------------------------------\n");

            }


        }
    }
}
