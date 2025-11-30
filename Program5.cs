using System;

// Step 1: Define the custom exception
public class InvalidMarksException : Exception
{
    public InvalidMarksException(string message) : base(message)
    {
    }
}

// Step 2: Define the Student class
public class Student
{
    public string Name { get; set; }
    public int Marks { get; set; }

    public void SetMarks(int marks)
    {
        if (marks < 0 || marks > 100)
        {
            throw new InvalidMarksException("Marks must be between 0 and 100.");
        }
        Marks = marks;
    }
}

// Step 3: Demonstrate validation and handling in Main()
class Program5
{
    static void Main()
    {
        try
        {
            Console.Write("Enter student name: ");
            string name = Console.ReadLine();

            Console.Write("Enter marks (0–100): ");
            int marks = Convert.ToInt32(Console.ReadLine());

            Student student = new Student { Name = name };
            student.SetMarks(marks);

            Console.WriteLine($"\nStudent: {student.Name}");
            Console.WriteLine($"Marks: {student.Marks}");
            Console.WriteLine("Marks recorded successfully!");
        }
        catch (InvalidMarksException ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
        catch (FormatException)
        {
            Console.WriteLine("Invalid input. Please enter numeric marks.");
        }
        finally
        {
            Console.WriteLine("Validation process completed.");
        }
    }
}
