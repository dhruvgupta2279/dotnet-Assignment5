using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

// Step 1: Define the custom exception
public class NegativeSalaryException : Exception
{
    public NegativeSalaryException(string message) : base(message)
    {
    }
}

class Program3
{
    static void Main3()
    {
        try
        {
            Console.Write("Enter your salary: ");
            double salary = Convert.ToDouble(Console.ReadLine());

            // Step 2: Throw custom exception if salary < 0
            if (salary < 0)
            {
                throw new NegativeSalaryException("Salary cannot be negative.");
            }

            Console.WriteLine("Your salary is: " + salary);
        }
        catch (NegativeSalaryException ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
        catch (FormatException)
        {
            Console.WriteLine("Invalid input. Please enter a numeric value for salary.");
        }
        finally
        {
            Console.WriteLine("Execution completed.");
        }
    }
}
