
namespace Assignment01C_Advanced.Q01
{
    public class Range<T> where T : IComparable<T>
    {
        public T Min { get; set; }
        public T Max { get; set; }

        public Range(T min, T max)
        {
            if (min.CompareTo(max) > 0)
            {
                Console.WriteLine("Min should be less than or equal to Max");
                return; 
            }
            Min = min;
            Max = max;
        }

        public bool IsInRange(T value)
        {
            return  value.CompareTo(Max) <= 0 && value.CompareTo(Min) >= 0 ;
        }

        public double Length()
        {
            try
            {
                return Convert.ToDouble(Max) - Convert.ToDouble(Min);
            }
            catch
            {
                Console.WriteLine($"Type {typeof(T)} Can't Converted To Double.");
                return 0 ; 
            }
        }
    }

}
