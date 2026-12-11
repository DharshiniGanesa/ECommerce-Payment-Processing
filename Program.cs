
using System;
using System.Collections.Generic;

// Abstract Base Class
abstract class PaymentProcessor
{
    protected decimal Amount { get; set; }

    public PaymentProcessor(decimal amount)
    {
        Amount = amount;
    }

    // Abstract method
    public abstract void ProcessPayment();

    // Concrete method
    public void PrintReceipt()
    {
        Console.WriteLine("Payment Receipt");
        Console.WriteLine("Amount: Rs." + Amount);
    }
}

// Credit Card Payment
class CreditCardProcessor : PaymentProcessor
{
    public CreditCardProcessor(decimal amount) : base(amount)
    {
    }

    public override void ProcessPayment()
    {
        Console.WriteLine("Processing Credit Card Payment...");
        Console.WriteLine("Validating card details...");
        Console.WriteLine("Bank authorization successful!");
        Console.WriteLine("Credit Card Payment Successful!");
    }
}

// PayPal Payment
class PayPalProcessor : PaymentProcessor
{
    public PayPalProcessor(decimal amount) : base(amount)
    {
    }

    public override void ProcessPayment()
    {
        Console.WriteLine("Processing PayPal Payment...");
        Console.WriteLine("Checking PayPal login...");
        Console.WriteLine("Account verified successfully!");
        Console.WriteLine("PayPal Payment Successful!");
    }
}

// Main Program
class Program
{
    static void Main()
    {
        List<PaymentProcessor> payments = new List<PaymentProcessor>();

        payments.Add(new CreditCardProcessor(1500));
        payments.Add(new PayPalProcessor(2500));

        foreach (PaymentProcessor payment in payments)
        {
            Console.WriteLine("----------------------");

            payment.ProcessPayment();

            payment.PrintReceipt();
        }
    }
}
