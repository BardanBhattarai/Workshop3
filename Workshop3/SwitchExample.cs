using System;

namespace Workshop3
{
    class SwitchExample
    {
        public static void RunDayCheck()
        {
            Console.Write("Enter a number (1–7): ");
            int num = Convert.ToInt32(Console.ReadLine());

            switch (num)
            {
                case 1: Console.WriteLine("Monday"); break;
                case 2: Console.WriteLine("Tuesday"); break;
                case 3: Console.WriteLine("Wednesday"); break;
                case 4: Console.WriteLine("Thursday"); break;
                case 5: Console.WriteLine("Friday"); break;
                case 6: Console.WriteLine("Saturday"); break;
                case 7: Console.WriteLine("Sunday"); break;
                default: Console.WriteLine("Invalid number! Enter between 1 and 7."); break;
            }
        }
    }
}
