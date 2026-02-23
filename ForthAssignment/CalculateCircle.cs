using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ForthAssignment
{
    public class CalculateCircle
    {
       
        public static void CalculateCircle01(double radius, out double area,out double circumference)
        {
            area = Math.PI * Math.Pow(radius,2) ;

            circumference = 2 * Math.PI * radius ;
        }
    }
}
