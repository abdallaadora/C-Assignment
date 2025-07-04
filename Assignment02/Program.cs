namespace Assignment02
{
    internal class Program
    {

        class Point {
            public int x;
            public int y;
        }
        static void Main(string[] args)
        {
            #region 1-Write a program that allows the user to enter a number then print it.
            //bool isNumber;
            //int num;
            //do
            //{
            //    Console.WriteLine("Please Enter A Number : ");
            //   isNumber = int.TryParse(Console.ReadLine(), out  num);
            //}
            //while (!isNumber);
            //Console.WriteLine($"You Enter : {num}");
            #endregion

            #region 2-Write C# program that converts a string to an integer, but the string contains non-numeric characters. And mention what will happen 
            //string test = "abdalla";
            //int x;
            //x = Convert.ToInt32(test);
            ////Throw Exception Can't Convert "Abdalla" To Int
            #endregion

            #region 3-Write C# program that Perform a simple arithmetic operation with floating-point numbers And mention what will happen
            //int x = 10;
            //int y = 7;
            //float result = x + y;
            //Console.WriteLine($"The Result : {result}");
            //Can Convert Int To Float 
            #endregion

            #region 4-Write C# program that Extract a substring from a given string.
            //string test = "RouteC44";
            //Console.WriteLine(test.Substring(5,3));
            #endregion

            #region 5-Write C# program that Assigning one value type variable to another and modifying the value of one variable and mention what will happen
            //int x = 5, y;
            //y = x;
            //Console.WriteLine($"Y : {y} , X:{x}"); //5 , 5
            //x = 10;
            //Console.WriteLine($"Y : {y} , X:{x}");// 5 , 10
            //                                      //no change value from other variable because it in stack not in heap and valuetype
            #endregion

            #region 6-Write C# program that Assigning one reference type variable to another and modifying the object through one variable and mention what will happen
            //Point A1 = new Point() { x = 5, y = 5 };
            //Point A2 = new Point();
            //A2.x = 10; A2.y = 10;
            //Console.WriteLine("-----------Before Assign--------------------");
            //Console.WriteLine($"A1(x,y) : {A1.x} , {A1.y}  \t A2(x,y) :{A2.x} , {A2.y} ");
            //A1 = A2;
            //Console.WriteLine("-----------After Assign--------------------");
            //Console.WriteLine($"A1(x,y) : {A1.x} , {A1.y}  \t A2(x,y) :{A2.x} , {A2.y} ");
            //A1.x = 20; A1.y = 20;
            //Console.WriteLine("-----------After Change Value For A1--------------------");
            //Console.WriteLine($"A1(x,y) : {A1.x} , {A1.y}  \t A2(x,y) :{A2.x} , {A2.y} ");
            ////The another object change value 
            #endregion

            #region 7-Write C# program that take two string variables and print them as one variable 
            //Console.WriteLine("Please Enter 1st Text : ");
            //string st1 = Console.ReadLine() ?? "";
            //Console.WriteLine("Please Enter 2st Text : ");
            //string st2 = Console.ReadLine() ?? "";
            //Console.WriteLine($"You Enter : {st1} {st2}");
            #endregion

            #region 8-Which of the following statements is correct about the C#.NET code snippet given below?
            //int d;
            //d = Convert.ToInt32(!(30 < 20));
            //Console.WriteLine(d);
            ////b)	A value 1 will be assigned to d. because (30 < 20) == false and !false == true = 1 
            #endregion

            #region 9-Which of the following is the correct output for the C# code given below?
            //d)6 1
            #endregion

            #region 10-What will be the output of the C# code given below?
            //7 7 
            #endregion
        }
    }
}
