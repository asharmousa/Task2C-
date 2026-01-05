using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Task5_1_2026
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Task 1 
            //Console.WriteLine(" Enter 10 numbers : ");

            //int even_count = 0;
            //int odd_count = 0;
            //for (int i =0; i<=10;i++)
            //    {

            //      int x = Convert.ToInt32(Console.ReadLine());
            //            if (x < 0)
            //            {
            //                continue;
            //            }
            //            else if (x > 0)
            //            {
            //                if (x % 2 == 0)
            //                { even_count++; }
            //                else
            //                { odd_count++; }
            //            }
            //            else
            //            {
            //                break;
            //            }
            //}
            //Console.WriteLine("even numbers are :" + even_count);
            //Console.WriteLine("odd numbers are :" + odd_count);


            //Task 2
            //Console.Write("Pleas enter student’s grade  (0–100)");
            //string grade = Console.ReadLine();
            //int Grade = Convert.ToInt32(grade);
            //while (Grade < 0 || Grade > 100)
            //{
            //    Console.WriteLine("Pleas enter a valid grade  (0-100) : ");
            //    Grade = Convert.ToInt32(grade);
            //}

            //if (Grade >= 90 && Grade <= 100)
            //    Console.WriteLine("A");
            //else if (Grade >= 80 && Grade <= 89)
            //    Console.WriteLine("B");
            //else if (Grade >= 70 && Grade <= 79)
            //    Console.WriteLine("C");
            //else if (Grade >= 60 && Grade <= 69)
            //    Console.WriteLine("D");
            //else if (Grade >= 0 && Grade <= 59)
            //    Console.WriteLine("F");

            //Task3 
            while (true) 
            {
                Console.WriteLine("Enter 1 for (+), 2 for (-), 3 for (*), 4 for (/): ");
                    int operand = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Enter the first number: ");
                    int x = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Enter the second number: ");
                    double y = Convert.ToInt32(Console.ReadLine());

                switch (operand)
                {
                    case 1:
                        Console.WriteLine(" x + y = " + (x + y));
                        break;
                    case 2:
                        Console.WriteLine(" x - y = " + (x - y));
                        break;
                    case 3:
                        Console.WriteLine(" x * y = " + (x * y));
                        break;
                    case 4:
                        if (y == 0)
                            Console.WriteLine(" Error. ");
                        else
                            Console.WriteLine(" x / y = " + (x / y));
                        break;
                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
                Console.Write("Do you want to continue? (y/n): ");
                string choice = Console.ReadLine().ToLower();

                if (choice == "n")
                {
                    Console.WriteLine("Exiting program...");
                    break; // exit the loop
                }

            }

        }
    }
}
