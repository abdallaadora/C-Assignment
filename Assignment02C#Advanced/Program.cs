using FixedSizeList;
using System.Collections;

namespace Assignment02C_Advanced
{
    internal class Program
    {
        #region Q7
        static void RemoveOddNumbers(ArrayList list)
        {
            if (list is not null && list.Count > 0)
            {
                for (int i = list.Count - 1; i >= 0; i--)
                {
                    if (list[i]?.GetType() == typeof(int) && (int?)list[i] % 2 != 0)
                    {
                        list.RemoveAt(i);
                    }
                }
            }
        }
        #endregion

        #region Q6
        static int[] RemoveDuplicate(int[] arr)
        {
            int index = 0;
            int[] unique = new int[arr.Length];
            for (int i = 0; i < arr.Length; i++)
            {
                bool exists = false;
                for (int j = 0; j < arr.Length; j++)
                {
                    if (arr[i] == unique[j])
                    {
                        exists = true;
                        break;
                    }
                }
                if (!exists)
                {
                    unique[index] = arr[i];
                    index++;
                }
            }
            return unique;
        }

        static int[] RemoveDuplicateV02(int[] arr)
        {
            List<int> unique = new List<int>();
            for (int i = 0; i < arr.Length; i++)
            {
                if (!unique.Contains(arr[i])) //If unique.Contains(arr[i]) == True ya3ni hwa mwgod
                {
                    unique.Add(arr[i]);
                }
            }

            return unique.ToArray();
        }

        #endregion

        #region Q5
        static bool IsPalindrome(int[] arr)
        {
            int start = 0;
            for (int i = arr.Length - 1; start < i; i--)
            {
                if (arr[i] != arr[start])
                {
                    return false;
                }
                start++;
            }
            return true;
        }
        #endregion

        #region Q1
        //static void ReverseV02(ArrayList arr)
        //{
        //    if (arr is not null && arr.Count > 0)
        //    {
        //        int index = 0;
        //        int end = arr.Count - 1;
        //        while(index < end)
        //        {
        //            int temp = (int?) arr[index] ?? 0;
        //            arr[index] = arr[end];
        //            arr[end] = temp;
        //            end--;
        //            index++;

        //        }
        //        //for (int i = arr.Count - 1; i >= 0; i--)
        //        //{
        //        //    // 1 ,2 ,3 ,4 ,5

        //        //    //arr.Insert(index, arr[i]);
        //        //    //index++;
        //        //    //arr.RemoveAt(i);
        //        //    //5,1,2,3,4,5
        //        //    //1 ,2 ,3 ,4 ,5
        //        //    //arr[0] = arr[4] ==> 1:5
        //        //    // 0:4 ==> 1:3 ==> 2:2 ==> 3:1 ==> 4:0
        //        //    int temp = (int?)arr[index] ?? 0;
        //        //    arr[index] = arr[i];
        //        //    arr[i] = temp;
        //        //    index++;
        //        //}
        //    }
        //}
        #endregion
        static void Main(string[] args)
        {
            #region Q1
            //ArrayList arr = new ArrayList(new int[] { 1, 2, 3, 4, 5 });
            //foreach (int i in arr)
            //{
            //    Console.Write($"{i} ");
            //}
            //ReverseV02(arr);
            //Console.WriteLine();
            //foreach (int i in arr)
            //{
            //    Console.Write($"{i} ");

            //}
            #endregion

            #region Q2

            //List<int> numbers = new List<int>(new int[] { 1, 2, 3, 4 ,5 ,6 ,7 ,8 ,9 ,10 });
            //List<int> evenNumbers = new List<int>() ;
            //for (int i = 0; i < numbers.Count; i++)
            //    if (numbers[i] % 2 == 0)
            //        evenNumbers.Add(numbers[i]);

            //foreach (int item in evenNumbers)
            //{
            //    Console.Write($"{item} ");  
            //}
            #endregion

            #region Q3 && Q4
            //FixedSizeList<int> fixedSizeList = new FixedSizeList<int>(3);

            //fixedSizeList.Add(11);
            //fixedSizeList.Add(5);
            //fixedSizeList.Add(3);

            ////fixedSizeList.Add(11);

            //Console.WriteLine(fixedSizeList.Get(2));
            ////Console.WriteLine(fixedSizeList.Get(3));
            //Console.WriteLine();
            //Console.WriteLine(fixedSizeList.BigeerThanX(1));
            //Console.WriteLine(fixedSizeList.BigeerThanX(5));
            //Console.WriteLine(fixedSizeList.BigeerThanX(13));
            #endregion

            #region ََQ5
            //int[] arr = new int[5];
            //Console.WriteLine("Please Enter A 5 Numbers");
            ////bool isNumber;
            //for (int i = 0; i < arr.Length; i++)
            //{
            //    do
            //    {
            //        Console.Write($"Please Enter The Number {i + 1} :   ");
            //        //isNumber = int.TryParse(Console.ReadLine(), out arr[i]);
            //    } while (!int.TryParse(Console.ReadLine(), out arr[i]));

            //}

            //Console.WriteLine($"The Array IsPalindrome : {IsPalindrome(arr)}");
            #endregion

            #region Q6
            //int[] numbers = { 1, 2, 3, 4, 5, 1, 4 };
            //int[] unique = RemoveDuplicate(numbers);
            //int[] unique02 = RemoveDuplicateV02(numbers);

            //foreach (int i in unique)
            //    Console.Write($"{i} ");

            //Console.WriteLine();
            //foreach (int i in unique02)
            //    Console.Write($"{i} ");
            #endregion

            #region Q7
            //ArrayList list = new ArrayList(new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 });

            //RemoveOddNumbers(list);
            //foreach (var item in list)
            //{
            //    Console.Write($"{item} ");
            //}
            #endregion
        }
    }
}
