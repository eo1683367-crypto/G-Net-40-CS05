namespace ForthAssignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question1
            #region Part 1: Enums
            //Q1: Day of the Week
            //    Create an enum called DayOfWeek with values: Saturday, Sunday, Monday, Tuesday, Wednesday, Thursday, Friday.
            //    Then write a program that:
            //    Asks the user to enter a day number(0–6).
            //    Converts it to the enum and prints the day name.
            //    Uses a switch statement to print whether it's a "Workday" or a "Weekend".


            Console.Write("Please Enter A Day Number (1 - 7) : ");
            bool isValidInput = int.TryParse(Console.ReadLine(), out int dayNumber);

          
            DayOfWeek dayOfWeek = (DayOfWeek)dayNumber;

            Console.WriteLine($"Day : {dayOfWeek}");

            switch (dayOfWeek)
            {
                    case DayOfWeek.Saturday:
                    case DayOfWeek.Friday:
                    Console.WriteLine("It's the Weekend.");
                    break;

                    case DayOfWeek.Sunday:
                    case DayOfWeek.Monday:
                    case DayOfWeek.Tuesday:
                    case DayOfWeek.Wednesday:
                    case DayOfWeek.Thursday:
                    Console.WriteLine("It's the WorkDay.");
                    break;

                    default:
                    Console.WriteLine("Invalid Day Number. Please enter a number between 1 and 7.");
                    break;
            }



            #endregion
            #endregion



        }
    }
}
