using System;

class Program
{
    public static void Main(string[] args)
    {
        string name, address, city, state, zipCode;
        int numBlenders = 0;
        double total = 0, tax = 0, dueAmmt = 0;

        Console.Write("Enter your name: ");
        name = Console.ReadLine();
                    
        Console.Write("Street address: ");
        address = Console.ReadLine();
                    
        Console.Write("City: ");
        city = Console.ReadLine();
                    
        Console.Write("State: ");
        state = Console.ReadLine();
                    
        Console.Write("Zip code: ");
        zipCode = Console.ReadLine();
                    
        Console.Write("How many magic blenders do you want to order? ");
        numBlenders = Convert.ToInt32(Console.ReadLine());

        total = numBlenders * 39.95;
        tax = total * .07;
        dueAmmt = total + tax;

        Console.Write($"\nReceipt for:\n" +
              $"{name}\n" +
              $"{address}\n" +
              $"{city}, {state} {zipCode}\n\n" +
              $"{numBlenders} blenders ordered @39.95 each\n\n" +
              $"Total:{total,10}\n" +
              $"Tax:{tax,12}\n" +
              $"----------------------------\n" +
              $"Due: {dueAmmt,11}\n");
    }
}