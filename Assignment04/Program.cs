namespace Assignment04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 6-Write a program that allows the user to insert an integer then print all numbers between 1 to that number.
            //int num;
            //bool isNumber;
            //do
            //{
            //    Console.Write("Please Enter Number :  ");
            //    isNumber = int.TryParse(Console.ReadLine(), out num);
            //} while (!isNumber);
            //for(int i = 1; i <= num; i++ )
            //{
            //    if(i == num) Console.WriteLine($"{i} ");

            //    else Console.Write($"{i} , ");  

            //}   
            #endregion


            #region 7-Write a program that allows the user to insert an integer then print a multiplication table up to 12.
            //int num;
            //bool isNumber;
            //do
            //{
            //    Console.Write("Please Enter A number:  ");
            //    isNumber = Int32.TryParse(Console.ReadLine(), out num);
            //} while (!isNumber);

            //for (int i = 1; i <= 12; i++)
            //{
            //    int result = i * num;
            //    Console.Write($" {result} ");
            //}

            #endregion

            #region 8-Write a program that allows to user to insert number then print all even numbers between 1 to this number
            //int num;
            //bool isNumber;
            //do
            //{
            //    Console.Write("Please Enter A number:  ");
            //    isNumber = Int32.TryParse(Console.ReadLine(), out num);
            //} while (!isNumber);

            //for (int i = 1; i <= num; i++ )
            //{
            //    if( i % 2 == 0 ) Console.Write($"{i} ");

            //}
            #endregion

            #region 9-Write a program that takes two integers then prints the power.
            //int numBase, numPower, result = 1;
            //bool isNumber;
            ////NumBase
            //do
            //{
            //    Console.Write("Please Enter The Base Number :   ");
            //    isNumber = int.TryParse(Console.ReadLine(), out numBase);
            //} while (!isNumber);
            //isNumber = false;
            ////NumPower
            //do
            //{
            //    Console.Write("Please Enter The Power Of Number :   ");
            //    isNumber = int.TryParse(Console.ReadLine(), out numPower);
            //} while (!isNumber);


            ////Get Result
            //if (numBase == 1)
            //{
            //    result = 1;
            //}
            //else if (numBase == 0)
            //{
            //    result = 0;
            //}
            //else
            //{
            //    for (int i = 1; i <= numPower; i++)
            //    {


            //        result *= numBase; // R = 1 * 4 '' R = 4 * 4 '' R = 16 * 4

            //    }
            //}
            //Console.WriteLine(result);

            #endregion

            #region 10-Write a program to enter marks of five subjects and calculate total, average and percentage.gion
            //int num, total = 0, avg;
            //double perSent;
            //bool isNumber;
            //for (int i = 1; i <= 5; i++)
            //{
            //    do
            //    {
            //        Console.Write($"Please Enter The Marks For Five. Subject({i}):   ");
            //        isNumber = int.TryParse(Console.ReadLine(), out num);

            //      //  Console.WriteLine(num >= 100);
            //    } while (!isNumber || num >= 101);

            //    total += num;
            //    //  Console.WriteLine(total);
            //}
            //avg = total / 5;
            //perSent = (total / 500.0) * 100;

            //Console.Clear();

            //Console.WriteLine($"Total marks = {total}");
            //Console.WriteLine($"Average Marks = {avg}");
            //Console.WriteLine($"Percentage = {perSent}");
            #endregion

            #region 11-Write a program to input the month number and print the number of days in that month.
            //bool isNumber;
            //int numOfMonth;
            //do
            //{
            //    Console.Write("Month Number : ");
            //    isNumber = int.TryParse(Console.ReadLine(), out numOfMonth);
            //} while (!isNumber);

            //if (numOfMonth == 1 || numOfMonth == 3 || numOfMonth == 5 || numOfMonth == 7
            // || numOfMonth == 8 || numOfMonth == 10 || numOfMonth == 12)  Console.WriteLine("Days in Month: 31");

            //    else if (numOfMonth == 2) Console.WriteLine("Days in Month: 28");

            //      else Console.WriteLine("Days in Month: 30");


            #endregion

            #region 12-Write a program to create a Simple Calculator.
            //bool isNumber, isOpp;
            //int num1 = 0, num2 = 0, result;
            //char operatorr;
            //for (int i = 1; i <= 2; i++)
            //{
            //    do
            //    {
            //        Console.Write($"Please Enter A Simple Calculator.  Number({i}):  ");
            //        isNumber = int.TryParse(Console.ReadLine(), out int num);

            //        if (i == 1) num1 = num;
            //        else num2 = num;

            //    } while (!isNumber);
            //}

            //do
            //{
            //    Console.Write($"Please Enter The Operator (* , × , ÷ , / , \\ , + , -  ) : ");
            //    isOpp = char.TryParse(Console.ReadLine(), out operatorr);
            //} while (!isOpp ||
            //!(operatorr == '*' || operatorr == '×' || operatorr == '÷' || operatorr == '/' || operatorr == '\\' || operatorr == '+' || operatorr == '-')
            //);

            ////switch (operatorr)
            ////{
            ////    case '*' || '×':
            ////        result = num1 * num2;
            ////        Console.WriteLine($"The Result : {result} ");
            ////        break;

            ////    case '÷' || '/' || '\\':
            ////        result = num1 / num2;
            ////        Console.WriteLine($"The Result : {result} ");
            ////        break ;
            ////}

            ////result = operatorr switch
            ////{
            ////    '*' or '×' => num1 * num2,
            ////    '/' or '÷' or '\\' => num2 != 0 ? num1 / num2 : result = 0 , Console.WriteLine("Can't divide by zero") ,
            ////    '+' => num1 + num2,
            ////    '-' => num1 - num2,
            ////    _ => result = 0 
            ////};

            //switch (operatorr)
            //{
            //    case '*':
            //    case '×':
            //        result = num1 * num2;
            //        Console.WriteLine($"The Result : {result} ");
            //        break;

            //    case '÷':
            //    case '/':
            //    case '\\':
            //        if(num2 == 0)
            //        {
            //            Console.WriteLine("Can't divide by zero");
            //            break;
            //        }
            //        else
            //        {
            //            result = num1 / num2;
            //            Console.WriteLine($"The Result : {result} ");
            //            break;
            //        }


            //    case '+':
            //                result = num1 + num2;
            //                Console.WriteLine($"The Result : {result} ");
            //                break;
            //            case '-':
            //                result = num1 - num2;
            //                Console.WriteLine($"The Result : {result} ");
            //                break;
            //            default:
            //                Console.WriteLine("Invalid operator");
            //                break;
            //            }
            #endregion

            #region 15-Write a program in C# Sharp to find prime numbers within a range of numbers.
            int start,end;
            bool isNumber;
            do
            {
                Console.Write("Please Enter A Start Number:  ");
                isNumber = Int32.TryParse(Console.ReadLine(), out start);
            } while (!isNumber);

            do
            {
                Console.Write("Please Enter A End Number:  ");
                isNumber = Int32.TryParse(Console.ReadLine(), out end);
            } while (!isNumber);

            for (int i = start + 1; i < end; i++ )
            {
                int count = 0;

                //if (i / i == 1 && i / 1 == i ) Console.WriteLine($" {i} ");
                 for (int x = 1; x <= end; x++ )
                   {
                       // if (i != x && i % x == 0) { Console.Write($" {i} ,"); }
                       if ( i % x == 0)
                       {
                         count++;
                       }

                   }

                if(count <= 2) Console.Write($" {i} ");
            }
            #endregion
        }
    }
}
