using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculator_Application
{
    internal class Calculator
    {
        public static void add(int a, int b)
        {
            int result = a + b;
            Console.WriteLine("Addition Result is : " + result);

        }
        public static void sub(int a, int b)
        {
            int result = a - b;
            Console.WriteLine("Subtraction Result is : " + result);
        }
        public static void Multiplication(int a, int b)
        {
            int result = a * b;
            Console.WriteLine("Multiplication Result is : " + result);

        }
        public static void Division(int a, int b)
        {
            int result = a / b;
            Console.WriteLine("Division Result is : " + result);

        }


        static void Main(string[] args)
        {
            Console.WriteLine("Enter Your First Number :");
            int num1 = int.Parse(Console.ReadLine( ));
            Console.WriteLine("Enter Your Second Number : ");
            int num2 = int.Parse(Console.ReadLine() );
            Console.WriteLine("Enter Operator (+,-,*,/)");
            String op = Console.ReadLine();

            if (op.Equals("+") )
            {
                Calculator.add(num1, num2);
            }
            else if (op.Equals("-") )
            {
                Calculator.sub(num1, num2);
            }
            else if (op.Equals("*")) 
            {
                Calculator.Multiplication(num1, num2);
            }
            else if(op.Equals("/"))
            {
                Calculator.Division(num1, num2);
                 
            }
            else
            {
                Console.WriteLine("Enter Valid Operator");
            }


        }
    }
}
