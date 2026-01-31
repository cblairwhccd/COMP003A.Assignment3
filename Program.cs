namespace COMP003A.Assignment3;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Academic & Personal Readiness Evaluator ===\n");
        
        /* Prompt for birth year */
        int currentYear = DateTime.Now.Year;
        Console.WriteLine($"Current Year: {currentYear}");
        Console.Write("Enter your birth year: ");
        int birthYear = int.Parse(Console.ReadLine());
        
        /* Calculate age for readiness category */
        int age = currentYear - birthYear;
        Console.WriteLine($"\nCalculated Age: {age}");
    }
}