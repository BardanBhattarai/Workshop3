using System;

namespace Workshop3
{
    class IfElseExample
    {
        public static void RunAgeCheck()
        {
            Console.Write("Enter your age: ");
            int age = Convert.ToInt32(Console.ReadLine());

            if (age < 13)
                Console.WriteLine("You are a Child.");
            else if (age < 20)
                Console.WriteLine("You are a Teenager.");
            else if (age < 60)
                Console.WriteLine("You are an Adult.");
            else
                Console.WriteLine("You are a Senior Citizen.");
        }
    }
}
