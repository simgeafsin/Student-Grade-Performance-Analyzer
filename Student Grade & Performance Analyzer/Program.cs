using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Student_Grade___Performance_Analyzer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] grades = { 23, 14, 57, 98, 65, 100, 36, 86, 72, 49, 25, 46, 81, 19 };
            Array.Sort(grades);

            for (int i = 0; i < grades.Length; i++)
            {
                Console.WriteLine(grades[i]);
            }

            int sum = 0;
            for (int i = 0; i < grades.Length; i++)
            {
                sum += grades[i]; 
            }
            float average = (float)sum / grades.Length;
            Console.WriteLine("Average: " + $"{average:F2}");
            

            int maxgrade, mingrade;
            maxgrade = grades[0];
            mingrade = grades[0];

            for (int j = 0; j < grades.Length; j++)
            {
                if (grades[j] > maxgrade)
                {
                    maxgrade = grades[j];
                }
            }
            Console.WriteLine("Max grade is" + " "+ maxgrade);

            for (int k = 0; k < grades.Length; k++)
            {
                if (grades[k] < mingrade)
                {
                    mingrade = grades[k];
                }
            }
            Console.WriteLine("Min  grade is" + " " + mingrade);

            Console.ReadLine();


        }
    }
}
