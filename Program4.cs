using System;

// Step 1: Define the custom exception
public class InsufficientBalanceException : Exception
{
    public InsufficientBalanceException(string message) : base(message)
    {
    }
}

class Program4
{
    static void Main4()
    {
        double balance = 5000; // Example account balance

        try
        {
            Console.WriteLine("Your current balance is: " + balance);
            Console.Write("Enter the amount to withdraw: ");
            double withdrawal = Convert.ToDouble(Console.ReadLine());

            // Step 2: Check condition and throw exception if needed
            if (withdrawal > balance)
            {
                throw new InsufficientBalanceException("Insufficient balance! Withdrawal amount exceeds available funds.");
            }

            // Step 3: Deduct and display remaining balance
            balance -= withdrawal;
            Console.WriteLine("Withdrawal successful!");
            Console.WriteLine("Remaining balance: " + balance);
        }
        catch (InsufficientBalanceException ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
        catch (FormatException)
        {
            Console.WriteLine("Invalid input. Please enter a numeric amount.");
        }
        finally
        {
            Console.WriteLine("Transaction completed.");
        }
    }
}

