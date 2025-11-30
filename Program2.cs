using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


class Program2
    {
        static void Main2()
        {
            Console.Write("Enter a number: ");
            try
            {
                int num = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("You entered: " + num);
            }
            catch (FormatException)
            {
                Console.WriteLine("Invalid input format. Please enter a valid integer.");
            }
            catch (OverflowException)
            {
                Console.WriteLine("The number entered is too large or too small for an Int32.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("An unexpected error occurred: " + ex.Message);
            }
            finally
            {
                Console.WriteLine("Execution completed.");
            }
        }
    }


