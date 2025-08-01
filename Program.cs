using System;
using System.Text;

namespace task3_c_
{
    internal class Program
    {
        //  Main
        class Sample
        {
            public int Number;
        }

        static void Main()
        {
            //problem1
            Console.Write("Enter a number: ");
            string input = Console.ReadLine();

            try
            {
                int number1 = int.Parse(input);
                Console.WriteLine("Parsed using int.Parse: " + number1);
            }
            catch (Exception ex)
            {
                Console.WriteLine("int.Parse Exception: " + ex.Message);
            }

            try
            {
                int number2 = Convert.ToInt32(input);
                Console.WriteLine("Converted using Convert.ToInt32: " + number2);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Convert.ToInt32 Exception: " + ex.Message);
            }

            //problem2
            Console.Write("Enter a number: ");
            string x = Console.ReadLine();

            bool isValid = int.TryParse(x, out int result);

            if (isValid)
            {
                Console.WriteLine("Valid number: " + result);
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a valid integer.");
            }

            //problem3
            object obj;

            obj = 42;
            Console.WriteLine("int value: 42");
            Console.WriteLine("GetHashCode: " + obj.GetHashCode());

            obj = "Hello World";
            Console.WriteLine("\nstring value: \"Hello World\"");
            Console.WriteLine("GetHashCode: " + obj.GetHashCode());

            obj = 3.14;
            Console.WriteLine("\ndouble value: 3.14");
            Console.WriteLine("GetHashCode: " + obj.GetHashCode());

            //problem4
            Sample objA = new Sample();
            objA.Number = 10;

            Sample objB = objA;

            objA.Number = 99;

            Console.WriteLine("objB.Number: " + objB.Number);



            //problem5
            string strBefore = "Welcome ";
            Console.WriteLine("Before concatenation GetHashCode: " + strBefore.GetHashCode());

            strBefore += "Hi Willy";
            Console.WriteLine("After concatenation GetHashCode: " + strBefore.GetHashCode());


            //problem6
           
            StringBuilder sb = new StringBuilder("Hi Willy");
            Console.WriteLine("Before append GetHashCode: " + sb.GetHashCode());

            sb.Append(" - How are you?");
            Console.WriteLine("After append GetHashCode: " + sb.GetHashCode());



            //problem7
            Console.Write("Enter first number: ");
            int input1 = int.Parse(Console.ReadLine());

            Console.Write("Enter second number: ");
            int input2 = int.Parse(Console.ReadLine());

            int sum = input1 + input2;

            // 1. Concatenation
            Console.WriteLine("Sum is " + sum);

            // 2. Composite formatting
            Console.WriteLine(string.Format("Sum is {0}", sum));

            // 3. String interpolation
            Console.WriteLine($"Sum is {sum}");



            //problem8
            StringBuilder sbText = new StringBuilder("Welcome");

            sbText.Append(" to the club");
            Console.WriteLine("After Append: " + sbText.ToString());

            sbText.Replace("club", "team");
            Console.WriteLine("After Replace: " + sbText.ToString());

            sbText.Insert(0, "Hi! ");
            Console.WriteLine("After Insert: " + sbText.ToString());

            sbText.Remove(0, 4);
            Console.WriteLine("After Remove: " + sbText.ToString());



        }
    }
}
