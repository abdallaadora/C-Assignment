namespace FixedSizeList
{
    public class FixedSizeList<T>
    {

        T[] items;
        int count = 0;

        public FixedSizeList(int capacity)
        {
            items = new T[capacity];
        }

        public void Add(T item)
        {
            if (count >= items.Length)
            {
                throw new Exception("Out Of Range");
            }
            items[count] = item;
            count++;
        }

        public T Get(int index)
        {
            try
            {
                return items[index];
            }
            catch (IndexOutOfRangeException)
            {
                {
                    throw new Exception("Invaild Index");
                }
            }

        }

        public int BigeerThanX(int x)
        {
            int count = 0;
            if (typeof(T) == typeof(int))
            {
                for (int i = 0; i < this.count; i++)
                {
                    if (Convert.ToInt32(items[i]) > x)
                    {
                        count++;
                    }
                }

            }
            return count;
        }
    }
}
