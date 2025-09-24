using System;
using System.Numerics;

namespace session_44
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("enter the number");
            //int.TryParse(Console.ReadLine(), out int num);
            //if (num%3==0 &&num%4==0)
            //{
            //    Console.WriteLine("yes");
            //}
            //else{

            //    Console.WriteLine("No");
            //} --Q1

            //     Console.WriteLine("enter the number");
            //    int.TryParse(Console.ReadLine(), out int num);
            //    if (num>0)
            //    {
            //        Console.WriteLine("Positive");
            //    }
            //    else if(num<0){

            //        Console.WriteLine("Nagitive");
            //}
            //    else{
            //        Console.WriteLine("Zero");
            //    }  --Q2

            //Console.WriteLine("enter the first number");
            //  int.TryParse(Console.ReadLine(), out int num1);
            //Console.WriteLine("enter the second number");
            // int.TryParse(Console.ReadLine(), out int num2);
            //Console.WriteLine("enter the third number");
            //int.TryParse(Console.ReadLine(), out int num3);
            //if (num1 > num2 && num1 > num3 &&num2>num3)
            //{
            //    Console.WriteLine($"the max is {num1}");

            //    Console.WriteLine($"the min is {num3}");
            //}
            //else if (num2 > num1 && num2 > num3 && num1>num3)
            //{
            //    Console.WriteLine($"the max is {num2}");

            //    Console.WriteLine($"the min is {num3}");
            //}
            //else
            //{
            //    Console.WriteLine($"the max is {num3}");

            //    Console.WriteLine($"the min is {num1}");
            //}   --Q3



            //Console.WriteLine("enter the number");

            //int.TryParse(Console.ReadLine(), out int num);
            //if (num % 2 == 0)
            //{

            //    Console.WriteLine("Even");
            //}
            //else
            //{

            //    Console.WriteLine("Odd");
            //} --Q4


            //Console.WriteLine("enter the character");
            //strig chara = Console.ReadLine();
            //if(chara == "a" || "u" || "o" || "e" || "i")
            //{
            //    Console.WriteLine($"{chara} is vowel");
            //}
            //else
            //{
            //   Console.WriteLine($"{chara} is consonant");
            //} --Q5


            //Console.WriteLine("enter the number");
            //int.TryParse(Console.ReadLine(), out int num);
            //for (int i = 1; i <=num; i++)
            //{
            //    Console.WriteLine(i);
            //} --Q6


            //Console.WriteLine("enter number");
            //int.TryParse(Console.ReadLine(), out int num);

            //for (int i = 0; i <= 12; i++)
            //{
            //    Console.WriteLine($"{num * i}");
            //} --Q7


            //Console.WriteLine("enter number");
            //int.TryParse(Console.ReadLine(), out int num);
            //for (int i = 0; i < num; i += 2)
            //{

            //    Console.WriteLine($"{i}");

            //} --Q8

            //Console.WriteLine("enter num");
            //int.TryParse(Console.ReadLine(), out int num);
            //Console.WriteLine("enter power");
            //int.TryParse(Console.ReadLine(), out int power);
            //int result = 1;
            //for(int i = 1; i <= power; i++)
            //{
            //    result*= num;
            //}
            //Console.WriteLine($"{result}"); --Q9

            //int[] number = new int[5];
            //int total = 0;
            //Console.WriteLine("enter the numbers");
            //for(int i = 0; i < 5; i++)
            //{
            //    int.TryParse(Console.ReadLine(), out number[i]);
            //    total += number[i];
            //}
            //double averge = total / 5; 
            //Console.WriteLine($"{total}");
            //Console.WriteLine($"the averge ={averge}"); --Q10


            //    Console.WriteLine("Enter the month");
            //    int.TryParse(Console.ReadLine(), out int month);

            //    if (month == 1 || month == 3 || month == 5 || month == 7
            //        || month == 8 || month == 10 || month == 12)
            //    {
            //        Console.WriteLine("Days = 31");

            //    }
            //    else if (month == 4 || month == 6 || month == 9 || month == 11)
            //    {
            //        Console.WriteLine("Days = 30");
            //    }
            //    else { 
            //             Console.WriteLine("Days = 28");
            //} --Q11

            //Console.WriteLine("Enter the Number1");
            // int.TryParse(Console.ReadLine(), out int num1);
            //Console.WriteLine("Enter the number2");
            // int.TryParse(Console.ReadLine(), out int num2);
            //Console.WriteLine("Enter the operator");
            //string op = Console.ReadLine();
            //int result;
            //if (op == "*")
            //{
            //  result=  num1 * num2;
            //    Console.WriteLine($"{result}");
            //}
            //else if (op == "+")
            //{
            //    result = num1 + num2;
            //    Console.WriteLine($"{result}");
            //}
            //else if (op == "-"){
            //    result = num1 - num2;
            //    Console.WriteLine($"{result}");
            //}
            //else if (op == "/")
            //{
            //    result = num1 / num2;
            //    Console.WriteLine($"{result}");
            //}
            //else
            //{
            //  Console.WriteLine(  "invalid operator"); 
            //} //Q12

            //Console.WriteLine("Enter string");
            //string s = Console.ReadLine();
            //string reverse = " ";
            //for (int i = s.Length - 1; i >= 0; i--)
            //{
            //    reverse += s[i];

            //}
            //Console.WriteLine(reverse); --Q13

            //Console.WriteLine("Enter number");
            //int.TryParse(Console.ReadLine(), out int num);
            //int reverse = 0;
            //while (num!=0)
            //{
            //    int digit = num % 10;
            //    reverse = reverse * 10 + digit;
            //    num /= 10;

            //}
            //Console.WriteLine(reverse); --Q14

            //Console.WriteLine("enter a number to convert");
            //int.TryParse(Console.ReadLine(), out int num);
            //string binary = "";
            //while (num > 0)
            //{
            //    int rem = num % 2;
            //    binary = rem + binary;
            //    num /= 2;

            //}
            //Console.WriteLine($" the binary of {num} is {binary}"); --Q15

            //Console.WriteLine("enter x1");
            //int.TryParse(Console.ReadLine(), out int x1);
            //Console.WriteLine("enter y1");
            //int.TryParse(Console.ReadLine(), out int y1);
            //Console.WriteLine("enter x2");
            //int.TryParse(Console.ReadLine(), out int x2);
            //Console.WriteLine("enter y2");
            //int.TryParse(Console.ReadLine(), out int y2);
            //Console.WriteLine("enter x3");
            //int.TryParse(Console.ReadLine(), out int x3); 
            //Console.WriteLine("enter y3");
            //int.TryParse(Console.ReadLine(), out int y3);
            //double area = x1 * (y2 - y3) + x2 * (y3 - y1) + x3*(y1 - y2);
            //if (area == 0)
            //{
            //    Console.WriteLine("straight line");
            //}
            //else
            //{
            //    Console.WriteLine("not a straight line");
            //} --Q17

            //Console.WriteLine("enter the hours of work");
            //int.TryParse(Console.ReadLine(), out int hours);
            //if (hours >=2&& hours <= 3)
            //{
            //    Console.WriteLine("highly efficient");
            //}
            //else if (hours>2 && hours <= 3)
            //{
            //    Console.WriteLine("incraese  speed");
            //}
            //else if (hours > 4 && hours <= 5)
            //{
            //    Console.WriteLine("provided with traning to enhance speed");
            //}
            //else if (hours > 5)
            //{
            //    Console.WriteLine("leave the company");
            //}   -Q18
            //Console.WriteLine("enter the size of idintity matrix");
            //int.TryParse(Console.ReadLine(), out int size);
            //for (int i = 0; i < size; i++)
            //{
            //    for (int j = 0; j < size; j++) {
            //        if (i == j) {
            //            Console.Write("1 ");
            //        }
            //        else
            //        { 
            //            Console.Write("0 ");
            //        }

            //    }
            //    Console.WriteLine();
            //} --Q19


            //int[] arr = new int[5] {1,2,3,4,5};
            //int sum = 0;
            //for(int i = 0; i <arr.Length; i++)
            //{
            //    sum += arr[i];
            //}
            //Console.WriteLine(sum); --Q20

            //int[] arr = { 1, 2, 3, 4, 5 };
            //int max = arr[0];
            //int min = arr[0];
            //for(int i = 1; i < arr.Length; i++)
            //{
            //    if (arr[i]>max)
            //    { max = arr[i]; }
            //    if (arr[i] < min)
            //    {
            //        min = arr[i];
            //    }

            //}
            //Console.WriteLine(max);
            //Console.WriteLine(min); --Q23

            //int[] arr = { 1, 2, 3, 4, 5, 6 };
            //int firstnum = arr[0];
            //int secondnum = arr[0];
            //for(int i = 1; i < arr.Length; i++)
            //{
            //    if (arr[i] > firstnum)
            //    {
            //        firstnum = arr[i];
            //    }

            //}
            //for(int i = 0; i < arr.Length; i++)
            //{
            //    if (arr[i] > secondnum && arr[i] < firstnum)
            //    {
            //        secondnum = arr[i];
            //    }
               
            //}
            //Console.Write($"the second num is {secondnum}"); --Q24


            //int[] arr = { 7, 0, 0, 0, 5, 6, 7, 5, 0, 7, 5, 3 };
            //int max = 0;
            //for(int i=0;i<arr.Length; i++)
            //{
            //    for(int j = i+1; j < arr.Length; j++)
            //    {
            //        if (arr[i] == arr[j])
            //        {
            //            int distance = j - i - 1;
            //            if (distance > max)
            //            {
            //                max = distance;
            //            }
            //        }
            //    }

            //}
            //Console.WriteLine($"the longest is {max}"); --Q25

            //int[] arr = { 10, 20, 30, 40 };
            //for (int i = arr.Length - 1; i >= 0; i--)
            //{
            //    Console.WriteLine(arr[i]);
            //} --Q27


        }
    }
}
