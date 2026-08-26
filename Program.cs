using System;

class Program
{
    // Method to divide two numbers
    static float Divide(float first, float second)
    {
        if (second == 0)
        {
            throw new DivideByZeroException("Cannot divide by zero!");
        }

        return first / second;
    }

    // Method to check age
    static void CheckAge(int age)
    {
        if (age >= 17)
        {
            Console.WriteLine($"You are {age}, you can play mature games!");
        }
        else
        {
            throw new ArgumentException("Age is too young to play mature games.");
        }
    }

    static void Main(string[] args)
    {
        float myCurrentAge = 22;
        float myBirthday = 0;
        float result = 0;

        // Random number from 2 to 30
        Random r = new Random();
        int age = r.Next(2, 31);

        try
        {
            // This will cause an exception because myBirthday is 0
            result = Divide(myCurrentAge, myBirthday);

            Console.WriteLine($"Result: {result}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");

            Console.WriteLine("Please TRY to input a floating point number other than zero:");

            try
            {
                // Ask the user for another number
                myBirthday = (float)Convert.ToDouble(Console.ReadLine());

                result = Divide(myCurrentAge, myBirthday);

                Console.WriteLine($"Result: {result}");
            }
            catch (Exception ex2)
            {
                Console.WriteLine($"Error: {ex2.Message}");
            }
        }
        finally
        {
            Console.WriteLine($"Calculations completed, with result of {result}!");
        }

        // Check the random age
        try
        {
            CheckAge(age);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Age {age} is too young to play mature games.");
        }
    }
}