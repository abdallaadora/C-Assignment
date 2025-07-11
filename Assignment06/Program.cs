using System.ComponentModel;
using System.Reflection.Metadata;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Assignment06
{
    internal class Program
    {

        #region 1 - Explain the difference between passing(Value type parameters) by value and by reference then write a suitable c# example.
        //static void PassingByValue(int x, int y) {
        //    int temp = x;
        //    x = y;
        //    y = temp;
        //}

        //static void PassingByRef(ref int x,ref int y)
        //{
        //    int temp = x;
        //    x = y;
        //    y = temp;
        //}
        #endregion

        #region 2 - Explain the difference between passing(Reference type parameters) by value and by reference then write a suitable c# example.
        //static void PassingByValueInRef(int[] arr)
        //{
        //    arr[0] = 100;
        //}

        //static void PassingByRefInRef(ref int[] arr)
        //{
        //    arr[0] = 100;

        //}
        #endregion

        #region 3 - Write a c# Function that accept 4 parameters from user and return result of summation and subtracting of two numbers
        //static void SumAndSubtract4Numbers(int x , int y , int k , int z , out int sum , out int sub)
        //{
        //    sum = x + y + k + z;
        //    sub = x - y - k - z;

        //}
        #endregion

        #region 4 - Write a program in C# Sharp to create a function to calculate the sum of the individual digits of a given number.
        //static int SumDigits(int num)
        //{
        //    int sum = 0;
        //    while (num != 0)
        //    {
        //        sum += num % 10;
        //        num /= 10;
        //    }

        //    return sum;
        //}
        #endregion

        #region 5 - Create a function named "IsPrime", which receives an integer number and retuns true if it is prime, or false if it is not: C#
        //static bool IsPrime(int num) {

        //    int count = 0; 
        //    for(int i = 1; i <= num; i++)
        //    {
        //        if( num % i == 0)
        //        {
        //            count++;
        //        }
        //    }

        //    if (count == 2) return true;
        //    else return false;
        //}
        #endregion

        #region 6 - Create a function named MinMaxArray, to return the minimum and maximum values stored in an array, using reference parameters
        //static void MinMaxArray(int[] arr ,ref int minValue , ref int maxValue)
        //{
        //    if (arr == null)
        //    {
        //        Console.WriteLine("Please Check The Array");
        //        minValue = 0;
        //        maxValue = 0;
        //        return;
        //    }else
        //    {
        //        minValue = arr[0];
        //        maxValue = arr[0];
        //        for(int i = 0; i < arr.Length; i++ )
        //        {
        //            if (arr[i] > maxValue) maxValue = arr[i];
        //            if (arr[i] < minValue) minValue = arr[i];

        //        }

        //    }
        //}
        #endregion

        #region 7 - Create an iterative(non-recursive) function to calculate the factorial of the number specified as parameter
        //static int Factorial(int num)
        //{
        //    int result = 1;
        //    for (int i = 2; i <= num; i++)
        //        result *= i;

        //    return result;
        //}
        #endregion

        #region 8 - Create a function named "ChangeChar" to modify a letter in a certain position(0 based) of a string, replacing it with a different letter
        //static string ChangeChar(string letter, int position, char newChar)
        //{
        //    if (position < 0 || position >= letter.Length)
        //        return letter;

        //    string before = letter.Substring(0, position);
        //    string after = letter.Substring(position + 1);

        //    return before + newChar + after;
        //}
        #endregion



        static void Main(string[] args)
        {
            #region 1 - Explain the difference between passing(Value type parameters) by value and by reference then write a suitable c# example.
            //int x = 10, y = 20;
            //Console.WriteLine("-------------Before Useing Passing By Value----------------------");
            //Console.WriteLine($"X ==> {x}    Y==> {y}");
            //Console.WriteLine("-------------After Useing Passing By Value----------------------");
            //PassingByValue(x, y);
            //Console.WriteLine($"X ==> {x}    Y==> {y}");
            ////The Value Don't Change Because The Chang Do In PassingByValue StackFream in heap

            //Console.WriteLine("-------------Before Useing Passing By Ref----------------------");
            //Console.WriteLine($"X ==> {x}    Y==> {y}");
            //Console.WriteLine("-------------After Useing Passing By Ref----------------------");
            //PassingByRef(ref x,ref y);
            //Console.WriteLine($"X ==> {x}    Y==> {y}");
            ////The Value Change Because The Chang Do In Main StackFream 

            #endregion

            #region 2 - Explain the difference between passing(Reference type parameters) by value and by reference then write a suitable c# example.
            //int[] arr = [1, 2, 3, 4];
            //Console.WriteLine("-------------Before Useing Passing By Value----------------------");
            //Console.WriteLine(arr[0]);
            //PassingByValueInRef(arr);
            //Console.WriteLine("-------------After Useing Passing By Value----------------------");
            //Console.WriteLine(arr[0]);


            //int[] arr = [1, 2, 3, 4];
            //Console.WriteLine("-------------Before Useing Passing By Ref----------------------");
            //Console.WriteLine(arr[0]);
            //PassingByRefInRef(ref arr);
            //Console.WriteLine("-------------After Useing Passing By Ref----------------------");
            //Console.WriteLine(arr[0]);

            //The Value Chang In Two Case But Different In Stack Memory
            #endregion

            #region 3 - Write a c# Function that accept 4 parameters from user and return result of summation and subtracting of two numbers
            //int num01 = 30, num02 = 20, num03 = 10, num04 = 5;
            //SumAndSubtract4Numbers(num01,num02,num03,num04, out int sum, out int sub);
            //Console.WriteLine($"Sum = {sum}");
            //Console.WriteLine($"Subtract = {sub}");


            #endregion

            #region 4 - Write a program in C# Sharp to create a function to calculate the sum of the individual digits of a given number.
            ////int x = 123;
            ////while (x > 0)
            ////{

            ////    int y = x % 10;
            ////    Console.WriteLine(y);
            ////    x /= 10;
            ////}

            //int num = 57, num02 = 4444;
            //int sum = SumDigits(num);
            //Console.WriteLine(sum);
            //int sum02 = SumDigits(num02);
            //Console.WriteLine(sum02);
            #endregion

            #region 5 - Create a function named "IsPrime", which receives an integer number and retuns true if it is prime, or false if it is not: C#
            //int x = 13, y = 14, z = 21;
            //Console.WriteLine(IsPrime(x));//True ==> 13
            //Console.WriteLine(IsPrime(y));//Flase ==> 14
            //Console.WriteLine(IsPrime(z));//false ==> 21
            #endregion

            #region 6 - Create a function named MinMaxArray, to return the minimum and maximum values stored in an array, using reference parameters
            //int[] arr = [10, 20, 30, -99, -101, 1000, -1000, 1, 2, -1];
            //int min = 0 , max = 0 ;
            //MinMaxArray(arr, ref min, ref max);
            //Console.WriteLine($"Min : {min}");
            //Console.WriteLine($"Max : {max}");
            #endregion

            #region 7 - Create an iterative(non-recursive) function to calculate the factorial of the number specified as parameter
            //int x = 5;
            //int f = Factorial(x);
            //Console.WriteLine(f);
            #endregion

            #region 8 - Create a function named "ChangeChar" to modify a letter in a certain position(0 based) of a string, replacing it with a different letter
            //string letter = "12345"; int p = 4;
            //string change = ChangeChar(letter, p, '7');
            //Console.WriteLine(change);
            #endregion





        }
    }
}
