using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment03OOP.Part_02Q01
{
    internal class Circle : ICircle, IShape
    {
        public double Area { get ; set ; }
        public int Radius { get; set; }

        float pi = 3.14f;
        public Circle(int radius)
        {
            Radius = radius; 
            Area = Radius * Radius * pi;
        }

        public void DisplayShapeInfo()
        {
            Console.WriteLine("Shape==> Circle");
            Console.WriteLine($"The Radius = {Radius}");
            Console.WriteLine($"The Area = {Area}");
        }
    }
}
