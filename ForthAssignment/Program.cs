using System.ComponentModel;
using System.Runtime.Intrinsics.X86;
using System.Xml.Linq;
using static System.Formats.Asn1.AsnWriter;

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


            //Console.Write("Please Enter A Day Number (1 - 7) : ");
            //bool isValidInput = int.TryParse(Console.ReadLine(), out int dayNumber);


            //DayOfWeek dayOfWeek = (DayOfWeek)dayNumber;

            //Console.WriteLine($"Day : {dayOfWeek}");

            //switch (dayOfWeek)
            //{
            //        case DayOfWeek.Saturday:
            //        case DayOfWeek.Friday:
            //        Console.WriteLine("It's the Weekend.");
            //        break;

            //        case DayOfWeek.Sunday:
            //        case DayOfWeek.Monday:
            //        case DayOfWeek.Tuesday:
            //        case DayOfWeek.Wednesday:
            //        case DayOfWeek.Thursday:
            //        Console.WriteLine("It's the WorkDay.");
            //        break;

            //        default:
            //        Console.WriteLine("Invalid Day Number. Please enter a number between 1 and 7.");
            //        break;
            //}



            #endregion
            #endregion


            #region Question2

            #region Part 2: Arrays Q1

            //Q1: Array Statistics
            //    Write a program that:
            //    Asks the user for the size of an integer array.
            //    Reads the elements from the user.
            //    Prints: the sum, the average, the maximum value, the minimum value, 
            //    and the array in reverse order.
            //    Hint: Do NOT use built -in methods like Array.Max().Use loops.

            //Console.Write("Enter array size : ");
            //bool isValidSize = int.TryParse(Console.ReadLine(), out int size);


            //if(!isValidSize || size <= 0)
            //{
            //    Console.WriteLine("Invalid Size. Please enter a positive integer.");
            //    return;
            //}

            //int[] arr = new int[size];

            //for (int i = 0; i < size; i++)
            //{
            //    Console.Write($"Enter Element[{i}] : ");
            //    bool isValidElement = int.TryParse(Console.ReadLine(), out int element);

            //    if (!isValidElement)
            //    {
            //        Console.WriteLine("Invalid Element. Please enter an integer.");
            //        return;
            //    }
            //    arr[i] = element;
            //}

            //int sum = arr[0];
            //double average = 0;
            //int max = arr[0];
            //int min = arr[0];
            //int[] reversedArr = new int[size];

            //for (int i = 1; i < arr.Length; i++)
            //{
            //    sum += arr[i];

            //    if (arr[i] > max)            
            //        max = arr[i];

            //    if (arr[i] < min)
            //        min = arr[i];
            //}
            //average = (double)sum / size;

            //Console.WriteLine($"sum = {sum}");
            //Console.WriteLine($"Average = {average}");
            //Console.WriteLine($"maximum value = {max}");
            //Console.WriteLine($"minimum value = {min}");

            //for (int i = 0; i < arr.Length; i++)
            //{
            //    reversedArr[i] = arr[arr.Length - 1 - i];
            //}
            //Console.Write("Reversed : ");
            //foreach (int item in reversedArr)
            //{
            //    Console.Write($"{item} , ");
            //}
            #endregion

            #region Q2

            //Q2 : Student Grades Matrix
            //     You have 3 students, each with 4 subject grades. Store them in a 2D array.
            //     Write a program that:
            //     Reads grades from the user into a [3, 4] array.
            //     Prints each student's average grade.
            //     Prints the overall class average.
            
            //int[,] studentGrades = new int[3,4];

            //double totalSumClass = 0;

            //for (int row = 0; row < studentGrades.GetLength(0);row++)
            //{
            //    for(int col = 0; col < studentGrades.GetLength(1); col++)
            //    {
            //        Console.Write($"Enter grade for Student {row + 1}, Subject {col + 1} : ");
            //        bool isValidGrade = int.TryParse(Console.ReadLine(), out  studentGrades[row,col]);

            //        if (!isValidGrade || studentGrades[row, col] < 0 || studentGrades[row, col] > 100)
            //        {
            //            Console.WriteLine("Invalid Grade. Please enter an integer between 0 and 100.");
            //            return;
            //        }
                    
            //        totalSumClass = studentGrades[row, col];

            //    }
            //}

            //for (int row = 0; row < studentGrades.GetLength(0); row++)
            //{
            //    double studentTotalGrade = 0;

            //    for(int col = 0;col < studentGrades.GetLength(1);col++)
            //    {
            //        studentTotalGrade += studentGrades[row, col];
            //    }

            //    double AvgStudentTotalGrade = studentTotalGrade / 4;

            //    Console.WriteLine($"student {row + 1} average grade = {AvgStudentTotalGrade}");
            //}

            //double classAverage = totalSumClass / 12;

            //Console.WriteLine($"overall class average = {classAverage}");

            #endregion


            #endregion


        }
    }
}
