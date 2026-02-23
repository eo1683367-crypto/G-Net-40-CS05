using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ForthAssignment
{
    public class StudentGradeCalculator
    {

        public static void GetGrade(int[] arrScore)
        {
            for(int i = 0; i < arrScore.Length; i++)
            {
                Grade grade;

                if (arrScore[i] >= 90)
                    grade = Grade.A;
                else if (arrScore[i] >= 80)
                    grade = Grade.B;
                else if (arrScore[i] >= 70)
                    grade = Grade.C;
                else if (arrScore[i] >= 60)
                    grade = Grade.D;
                else
                    grade = Grade.F;


                Console.WriteLine($"Student {i + 1} : {arrScore[i]} -> Grade : {grade}");

            }


        }


        public static double CalculateAverage(int[] arrScore)
        {
            double sumTotalScored = 0 ;
            foreach (int i in arrScore)
            {
                sumTotalScored += i;
            }
                return sumTotalScored / arrScore.Length;


        }

        public static void GetMinMax(int[] arr, out int min, out int max)
        {
            min = arr[0];
            max = arr[0];

            foreach (int i in arr)
            {
                if (i < min)
                    min = i;

                if(i > max)
                    max = i;
            }
        }
    }
}
