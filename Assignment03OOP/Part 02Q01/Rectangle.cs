namespace Assignment03OOP.Part_02Q01
{
    internal class Rectangle : IRectangle
    {
       

        public int Width { get; set; }
        public int Lenngth { get; set; }
        public double Area { get; set; }

        public Rectangle(int width, int lenngth)
        {
            Width = width;
            Lenngth = lenngth;
            Area = width * lenngth;
        }

        public void DisplayShapeInfo()
        {
            Console.WriteLine("Shape==> Rectangle");
            Console.WriteLine($"The Width = {Width}");
            Console.WriteLine($"The Lenngth = {Lenngth}");
            Console.WriteLine($"The Area = {Area}");
        }
    }
}
