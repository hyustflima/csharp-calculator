using System;
using System.Globalization;
using System.Runtime.InteropServices;

namespace Calculator
{
    class Program
    {
        static void Main(string[] args)
        {

            CalcMenu();

        }



        static void CalcMenu()
        {
            Console.Clear();
            System.Console.WriteLine("Hello, Welcome to calculator program in C#!");
            System.Console.WriteLine("Please, What type of operation would like to do ? ");
            System.Console.WriteLine("Type 1 to Addition :");
            System.Console.WriteLine("Type 2 to Subtraction :");
            System.Console.WriteLine("Type 3 to Multiplication :");
            System.Console.WriteLine("Type 4 to Division :");
            System.Console.WriteLine("Type 5 to Exit :");

            System.Console.WriteLine();


            int option;
            bool isNumber;
            do
            {
                System.Console.Write("Type the number of operation :");
                isNumber = int.TryParse(Console.ReadLine(), out option);

                if (isNumber == false)
                {
                    System.Console.WriteLine("It's not a number.");
                }
                else if (option < 1 || option > 5)
                {
                    System.Console.WriteLine("The number typed is not available.");
                }



            } while (!isNumber || (option < 1 || option > 5));


            switch (option)
            {
                case 1:
                    System.Console.WriteLine("1");
                    Addition();
                    break;
                case 2:
                    System.Console.WriteLine("2");
                    Subtraction();
                    break;
                case 3:
                    System.Console.WriteLine("3");
                    Multiplication();
                    break;
                case 4:
                    System.Console.WriteLine("4");
                    Division();
                    break;
                case 5:
                    System.Environment.Exit(0);
                    break;
                default:
                    CalcMenu();
                    break;
            }

            CalcMenu();




        }

        static void Addition()
        {
            Console.Clear();
            System.Console.Write("Type the first value: ");
            double value1 = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            System.Console.Write("Type the second value: ");
            double value2 = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            double sumResult = value1 + value2;
            System.Console.WriteLine($"{value1} + {value2} = {sumResult.ToString("F2", CultureInfo.InvariantCulture)}");

            System.Console.WriteLine();
            System.Console.WriteLine("Press any key to continue");
            Console.ReadLine();


        }
        static void Subtraction()
        {
            Console.Clear();
            System.Console.Write("Type the first value: ");
            double value1 = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            System.Console.Write("Type the second value: ");
            double value2 = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            double sumResult = value1 - value2;
            System.Console.WriteLine($"{value1} - {value2} = {sumResult.ToString("F2", CultureInfo.InvariantCulture)}");

            System.Console.WriteLine();
            System.Console.WriteLine("Press any key to continue");
            Console.ReadLine();


        }
        static void Multiplication()
        {
            Console.Clear();
            System.Console.Write("Type the first value: ");
            double value1 = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            System.Console.Write("Type the second value: ");
            double value2 = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            double sumResult = value1 * value2;
            System.Console.WriteLine($"{value1} * {value2} = {sumResult.ToString("F2", CultureInfo.InvariantCulture)}");

            System.Console.WriteLine();
            System.Console.WriteLine("Press any key to continue");
            Console.ReadLine();


        }
        static void Division()
        {
            Console.Clear();
            System.Console.Write("Type the first value: ");
            double value1 = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            System.Console.Write("Type the second value: ");
            double value2 = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            double sumResult = value1 / value2;
            System.Console.WriteLine($"{value1} / {value2} = {sumResult.ToString("F2", CultureInfo.InvariantCulture)}");

            System.Console.WriteLine();
            System.Console.WriteLine("Press any key to continue");
            Console.ReadLine();


        }
    }
}

