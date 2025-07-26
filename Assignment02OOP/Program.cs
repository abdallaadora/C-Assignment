
using System.Threading.Channels;
using System;
namespace Assignment02OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 2.Override the ToString Function to produce this output
            //Point3D p = new Point3D(1, 1);
            //Console.WriteLine(p);
            #endregion
            #region 3.Read from the User the Coordinates for 2 points P1, P2 (Check the input using try Pares, Parse, Convert).
            //int[] x = new int[6];
            //bool isNumber;


            //for (int i = 0; i < x.Length; i++)
            //{
            //    do
            //    {
            //        Console.Write($"Please Enter The '{i+1}' Value For Two Point3D :  ");
            //        isNumber = int.TryParse(Console.ReadLine(), out x[i]);

            //    }
            //    while (!isNumber);
            //}

            //Point3D P1 = new Point3D(x[0] , x[1] , x[2]);
            //Point3D P2 = new Point3D(x[3] , x[4] , x[5]);

            //Console.WriteLine(P1);
            //Console.WriteLine(P2);

            #endregion
            #region 5.Define an array of points and sort this array based on X & Y coordinates.
            //Point3D[] points = new Point3D[]
            //{
            //    new Point3D(2, 3, 0),
            //    new Point3D(1, 5, 0),
            //    new Point3D(2, 1, 0),
            //    new Point3D(1, 4, 0)
            //};

            //Array.Sort(points);

            //foreach (Point3D point in points)
            //{
            //    Console.WriteLine(point);
            //}
            #endregion
            #region 6.Implement ICloneable interface to be able to clone the object.
            //Point3D P = new Point3D(1, 1, 1);
            //Point3D X = (Point3D)P.Clone();
            //Console.WriteLine($"Original : {P}");
            //Console.WriteLine($"Copy : {X}");

            #endregion

            #region Second Project
            //char op;
            //int[] x = new int[2];
            //bool isNumber , isOp;


            //for (int i = 0; i < x.Length; i++)
            //{
            //    do
            //    {
            //        Console.Write($"Please Enter The {i+1} Number :  ");
            //        isNumber = int.TryParse(Console.ReadLine(), out x[i]);

            //    }
            //    while (!isNumber);
            //}
            //do
            //{
            //    Console.Write($"Please Enter The Operator (+ , - , * , / ) :  ");
            //   isOp = char.TryParse(Console.ReadLine(), out op);
                
            //}
            //while (!isOp || !(op == '+' || op == '-' || op=='*' || op=='/'));
            //Maths maths = new Maths(x[0], x[1], op);
            //Console.WriteLine(maths.Cluc());
            #endregion


        }
    }
}
