using System; // Allows us to use basic system functions like Console

// Define a namespace for organization
namespace MathConsoleApp
{
    // Create a class named MathOperations
    class MathOperations
    {
        // Create a void method that takes two integers as parameters
        public void PerformOperation(int firstNumber, int secondNumber)
        {
            // Perform a math operation on the first integer (example: multiply by 2)
            int result = firstNumber * 2;

            // Display the result of the math operation
            Console.WriteLine("Result of first number after operation: " + result);

            // Display the second integer to the screen
            Console.WriteLine("Second number is: " + secondNumber);
        }
    }

    // Main program class
    class Program
    {
        // Entry point of the application
        static void Main(string[] args)
        {
            // Instantiate the MathOperations class
            MathOperations mathObj = new MathOperations();

            // Call the method normally by passing two integers
            mathObj.PerformOperation(5, 10);

            // Call the method again using named parameters
            mathObj.PerformOperation(firstNumber: 7, secondNumber: 20);

            // Pause the console so output stays visible
            Console.ReadLine();
        }
    }
}