namespace assignment2_inheritance_q3
{
    //Assignment 3: Online Shopping Application – Interfaces
    //Problem Statement:

    //Develop a simple online shopping application supporting different payment methods and delivery options.

    //Requirements:

    //1. Create an interface IPayment with the following methods:
    //- MakePayment(double amount)
    //- DisplayPaymentDetails()
    //2. Create another interface IRefund with:
    //- ProcessRefund(double amount)
    //3. Create the following classes:
    //- CreditCard
    //- UPI
    //- NetBanking
    //4. Implement IPayment in all three classes.

    //5. Implement IRefund in CreditCard and UPI only.

    //6. Each payment class should have its own implementation of the interface methods.

    //7. Create a class Order containing:
    //- OrderId
    //- CustomerName
    //- OrderAmount
    //8. Add a method Checkout(IPayment payment) in the Order class. This method should accept any object implementing IPayment and initiate payment.

    //9. Demonstrate checkout using CreditCard, UPI and NetBanking objects.

    //10. Demonstrate refund functionality wherever supported.
    internal class Program
    {
        static void Main(string[] args)
        {
            Order order1 = new(new CreditCard(300));
            Console.WriteLine();
            Order order2 = new(new UPI(300));
            Console.WriteLine();
            Order order3 = new(new NetBanking(300));
            Console.WriteLine();
        }
    }

    public interface IPayment
    {   
        void MakePayment();
        void DisplayPaymentDetails();
        string PaymentMethodName();
    }

    public interface IRefund
    {
        void ProcessRefund();
    }

    public class CreditCard : IPayment, IRefund
    {
        bool isPaymentSuccess;
        public double Amount { get; }
        public CreditCard(double amount)
        {
            isPaymentSuccess = Random.Shared.Next(2) == 0;
            this.Amount = amount;
        }

        public void DisplayPaymentDetails()
        {
            Console.WriteLine(isPaymentSuccess ? "SUCCESS : Credit Card | Txn time = " + DateTime.Now : "FAILED : Credit Card  | Txn time = " + DateTime.Now);
        }

        public void MakePayment()
        {
            Console.WriteLine(isPaymentSuccess ? ("Credit Card Payment Created Successfull... for amount = " + Amount) : ("Credit Card Payment FAILED to create... for amount = " + Amount));
            if (!isPaymentSuccess)
            {
                ProcessRefund();
            }
        }

        public string PaymentMethodName()
        {
            return "CreditCard";
        }

        public void ProcessRefund()
        {
            Console.WriteLine("Credit Card Refund is processed for amount : " + Amount);
        }
    }
    public class UPI : IPayment, IRefund
    {
        bool isPaymentSuccess;
        private double Amount { get; }
        
        public UPI(double amount)
        {
            isPaymentSuccess = Random.Shared.Next(2) == 0;
            this.Amount = amount;
        }
      
        public void DisplayPaymentDetails()
        {
            Console.WriteLine(isPaymentSuccess ? "SUCCESS : UPI Banking | Txn time = " + DateTime.Now : "FAILED : UPI Banking | Txn time = " + DateTime.Now);
        }

        public void MakePayment()
        {
            Console.WriteLine(isPaymentSuccess ? ("UPI Payment Created Successfull... for amount = " + Amount) : ("UPI Payment FAILED to create... for amount = " + Amount));
            if (!isPaymentSuccess)
            {
                ProcessRefund();
            }
        }
        public string PaymentMethodName()
        {
            return "UPI";
        }

        public void ProcessRefund()
        {
            Console.WriteLine("UPI Refund is processed for amount : " + Amount);
        }
    }
    public class NetBanking : IPayment
    {
        private double Amount { get; }
        public NetBanking(double amount)
        {
            this.Amount = amount;
        }
        public void DisplayPaymentDetails()
        {
            Console.WriteLine("SUCCESS : Net Banking | Txn time = " + DateTime.Now);
        }

        public void MakePayment()
        {
            Console.WriteLine("Net Banking Payment Created Successfull... for amount = " + Amount);
        }
        public string PaymentMethodName()
        {
            return "NetBanking";
        }

    }

    public class Order
    {
        public int OrderId;
        public String CustomerName;
        public double OrderAmount;
        public IPayment payment;

        public Order(IPayment payment)
        {
            this.payment = payment;
            payment.DisplayPaymentDetails();
            payment.MakePayment();
            Console.WriteLine("Order has been created where payment of type " + payment.PaymentMethodName());
        }

    }

}
