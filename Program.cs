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
        Console.WriteLine($"\nReadiness Status: {readinessStatus}\n");

        /* Prompt and show guidance */
        Console.WriteLine("Select a guidance option:");
        Console.WriteLine("1 - Academic Planning");
        Console.WriteLine("2 - Personal Planning");
        Console.WriteLine("3 - Career Planning");
        Console.Write("Enter choice: ");
        string guidance = null;
        string option = Console.ReadLine();
        switch (option)
        {
            case "1":
                guidance = "Meet with an academic advisor to plan your next term.";
                break;
            case "2":
                guidance = "Meet with a counselor (100 building) for further advice.";
                break;
            case "3":
                guidance = "Visit the WIN center (900 building) for career advice and resources.";
                break;
            default:
                Console.WriteLine("\nInvalid selection.");
                break;
        }
        if (guidance != null)
        {
            Console.WriteLine($"\nGuidance:\n{guidance}");
        }
    }
}