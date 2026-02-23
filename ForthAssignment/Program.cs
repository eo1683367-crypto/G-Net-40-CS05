using System.ComponentModel;
using System.Diagnostics;
using System.Reflection.Metadata;
using System.Runtime.Intrinsics.X86;
using System.Security.Cryptography;
using System.Xml.Linq;
using static System.Formats.Asn1.AsnWriter;
using static System.Runtime.InteropServices.JavaScript.JSType;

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

            #region Question3


            #region Part 3: Functions (Methods)

            #region Q1 : Basic Calculator Functions

            //Part 3: Functions(Methods)
            //Q1: Basic Calculator Functions
            //Write four static methods: Add, Subtract, Multiply, Divide.
            //Each takes two double parameters and returns a double result.
            //In Main, ask the user for two numbers and an operation(+, -, *, /), then call the appropriate method and display the result.
            //Handle division by zero gracefully.


            //Console.Write("Please Enter First number = ");
            //bool isValidNum1 = int.TryParse(Console.ReadLine(), out int num1);

            //Console.Write("Please Enter second number = ");
            //bool isValidNum2 = int.TryParse(Console.ReadLine(), out int num2);

            //Console.Write("Enter your Operation (+, -, *, /) : ");
            //char @operator = char.Parse(Console.ReadLine());


            //switch (@operator)
            //{
            //    case '+':
            //        Console.WriteLine($"the result of addition {num1} + {num2} = {CalculatorFunctions.Add(num1, num2)}");
            //        break;
            //    case '-':
            //        Console.WriteLine($"the result of Subtract {num1} - {num2} = {CalculatorFunctions.Subtract(num1, num2)}");
            //        break;
            //        case '*':
            //        Console.WriteLine($"the result of Multiply {num1} * {num2} = {CalculatorFunctions.Multiply(num1, num2)}");
            //        break;
            //        case '/':
            //        try
            //        {
            //            Console.WriteLine($"the result of Divide {num1} / {num2} = {CalculatorFunctions.Divide(num1, num2)}");
            //        }
            //        catch(Exception ex)
            //        {
            //            Console.WriteLine(ex.Message);
            //        }

            //        break;

            //        default:
            //        Console.WriteLine("Invalid Operator!");
            //        break;
            //}



            #endregion

            #region Q2 : Circle Calculator with out

            //Write a method CalculateCircle that takes a double radius as input and returns
            //both the area and circumference using out parameters.
            //Call the method from Main, then print both results.

            //Console.Write("Enter the radius of circle = ");
            //bool isValidRadius = double.TryParse(Console.ReadLine(), out double radius);

            //double area, circumference;

            //CalculateCircle.CalculateCircle01(radius, out area, out circumference);
            //Console.WriteLine($"The Area Of Circle = {area}");
            //Console.WriteLine($"The Circumference Of Circle = {circumference}");

            #endregion
            #endregion
            #endregion


            #region Question4

            #region Build a mini Student Grade Manager that combines all three topics.

            //Requirements:
            //Enum: Create a Grade enum with values: A, B, C, D, F.
            //Array: Use an int[] array to store scores for 5 students.
            //Functions: Write the following methods:
            //a) Method To GetGrade returns the grade enum
            //based on score(A >= 90, B >= 80, C >= 70, D >= 60, F< 60).
            //b) Method To CalculateAverage returns the average of all scores.
            //c) Method To GetMinMax finds the min and max scores using out.
            //The program should:
            //Read 5 student scores from the user.
            //Print each student's score and corresponding letter grade.
            //Print the class average, minimum, and maximum scores.


            //int[] scores = new int[5];
            //for(int i = 0; i < scores.Length; i++)
            //{
            //    Console.Write($"Enter Score For Student {i + 1}: ");
            //    bool isValidScore = int.TryParse(Console.ReadLine(), out int score);

            //    if (!isValidScore || score < 0 || score > 100)
            //    {
            //        Console.WriteLine("Invalid Score!");
            //        return;
            //    }
            //    scores[i] = score;
            //}
            //Console.WriteLine("\n");
            //Console.WriteLine("--- Report ---");

            //StudentGradeCalculator.GetGrade(scores);
            //Console.WriteLine();

            //Console.WriteLine($"Average : {StudentGradeCalculator.CalculateAverage(scores)}");

            //int min, max;
            //StudentGradeCalculator.GetMinMax(scores, out min, out max);
            //Console.WriteLine($"Highest Score : {max}");
            //Console.WriteLine($"Lowest Score : {min}");






            #endregion
            #endregion
        }
    }
}
