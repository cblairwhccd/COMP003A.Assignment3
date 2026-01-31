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

        /* Select readiness category */
        string readinessCategory;
        if (age >= 18)
        {
            readinessCategory = "Adult";
        }
        else if (age >= 14)
        {
            readinessCategory = "High Schooler";
        }
        else
        {
            readinessCategory = "Child";
        }
        Console.WriteLine($"Readiness Category: {readinessCategory}");
        
        /* Gather more info for readiness decision */
        Console.Write("Do you have a valid ID? (yes/no): ");
        bool validID = Console.ReadLine() == "yes";
        Console.Write("Have you completed orientation? (yes/no): ");
        bool orientationComplete = Console.ReadLine() == "yes";

        string readinessStatus = "Not Ready"; /* Default is not ready */
        if (readinessCategory != "Child") /* Children are not ready for college */
        {
            if (validID && orientationComplete) /* All requirements met */
            {
                readinessStatus = "Ready";
            }
            else if (validID || orientationComplete) /* One requirement met */
            {
                readinessStatus = "Conditionally Ready";
            }
            /* Otherwise, no requirements are met; therefore, not ready */
        }
        Console.WriteLine($"\nReadiness Status: {readinessStatus}");
    }
}