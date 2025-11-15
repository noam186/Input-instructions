using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Input_instructions
{
    internal class Program
    {
        static void Main()
        {
            targil5();
        }
        static void targil1()
        {
            Console.WriteLine("enter a number");
            int number = int.Parse(Console.ReadLine());
            int sequentialNumber1 = number + 1;
            int sequentialNumber2 = sequentialNumber1 + 1;
            Console.WriteLine("sequential number 1 = " + sequentialNumber1);
            Console.WriteLine("sequential number 2 = " + sequentialNumber2);

        }
        static void targil2()
        {
            Console.WriteLine("Enter product 1 price without purchase tax");
            int price1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter product 2 price without purchase tax");
            int price2 = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter product 3 price without purchase tax");
            int price3 = int.Parse(Console.ReadLine());
            double totalPriceWitaTax = (price1 + price2 + price3) * 1.18;
            Console.WriteLine("Price including Purchase tax = " + totalPriceWitaTax);
        }
        static void targil3()
        {
            Console.Write("Enter number of students: ");
            int students = int.Parse(Console.ReadLine());
            Console.Write("Enter math book price: ");
            double mathPrice = double.Parse(Console.ReadLine());
            Console.Write("Enter language book price: ");
            double languagePrice = double.Parse(Console.ReadLine());
            Console.Write("Enter English book price: ");
            double englishPrice = double.Parse(Console.ReadLine());
            double totalPerStudent = mathPrice + languagePrice + englishPrice;
            double totalBeforeDiscount = totalPerStudent * students;
            double totalAfterDiscount = totalBeforeDiscount * 0.85;
            Console.WriteLine("Total payment after discount: " + totalAfterDiscount);
        }
        static void targil4()
        {

        }
        static void targil5() 
        {
            Console.WriteLine("enter  a number");
            int a = int.Parse(Console.ReadLine());
            Console.WriteLine("enter b number");
            int b = int.Parse(Console.ReadLine());
            Console.WriteLine("enter  c number");
            int c = int.Parse(Console.ReadLine());
            int temp = c;
            c = b;
            b = a;
            a = temp;
            Console.WriteLine("a = " + a);
            Console.WriteLine("b = " + b);
            Console.WriteLine("c = " + c);
        }

    }
    }
