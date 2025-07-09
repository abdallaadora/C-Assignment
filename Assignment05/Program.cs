namespace Assignment05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 19-Write a program that prints an identity matrix using for loop, in other words takes a value n from the user and shows the identity table of size n * n.
            //bool isNumber;
            //int num;
            //do
            //{
            //    Console.Write("Please Enter The identity Matrix Size:  ");
            //    isNumber = int.TryParse(Console.ReadLine(), out num);
            //} while (!isNumber);

            //for (int i = 0; i < num; i++ )
            //{
            //    for(int j = 0; j < num; j++ )
            //    {
            //        Console.Write(j == i ? " 1 " : " 0 ");
            //    }
            //    Console.WriteLine();
            //}

            #endregion

            #region 20-Write a program in C# Sharp to find the sum of all elements of the array.
            //bool isNumber;
            //int sum = 0 , n;

            //do {
            //    Console.Write("Please Enter The Array Size :  ");
            //    isNumber = int.TryParse(Console.ReadLine(), out n );  
            //} while (!isNumber);

            //int[] arr = new int[n];

            ////Console.WriteLine(arr.Length);
            //for(int i = 0; i < arr.Length; i++)
            //{
            //    do
            //    {
            //        Console.Write("Please Enter The Array Elements :  ");
            //        isNumber = int.TryParse(Console.ReadLine(), out arr[i]);
            //    } while (!isNumber);

            //    sum += arr[i];
            //}
            //Console.WriteLine($"Sum = {sum}");

            ////for(int i = 0; i < arr.Length; i++)
            ////{
            ////    Console.WriteLine($" {arr[i]} ");
            ////}
            #endregion

            #region 21-Write a program in C# Sharp to merge two arrays of the same size sorted in ascending order.

            #endregion

            #region 22-Write a program in C# Sharp to count the frequency of each element of an array.
            //int[] arr = [10, 10, 10, 20, 20, 20, 3, 4, 5];
            //int[] repeat = new int[arr.Length];

            //for (int i = 0; i < arr.Length; i++ )
            //{
            //  if (Array.IndexOf(repeat  , arr[i]) >= 0)
            //    {
            //        continue;
            //    }
            //    int count = 0 ;
            //    Nullable<int> num = null;
            //    for (int j = 0; j < arr.Length; j++)
            //    {

            //        if (arr[i] == arr[j]) { 
            //            count++;
            //            repeat[i] = arr[i];
            //            num = arr[i];
            //        }
            //    }
            //    Console.WriteLine(count > 2 ? $"The Number {num} Is Repeated : {count} Times" : null );

            //}
            #endregion

            #region 23-Write a program in C# Sharp to find maximum and minimum element in an array
            //int[] arr = [10, 9, -1, -5, 3, -99, 99,500];
            //int max = arr[0], min = arr[0];

            //for (int i = 0; i < arr.Length; i++)
            //{

            //    if (arr[i] > max) max = arr[i];
            //    if (arr[i] < min) min = arr[i];

            //}

            //Console.WriteLine($"The Maximum Element : {max} \nThe Minimum Element : {min}");
            #endregion

            #region 24-Write a program in C# Sharp to find the second largest element in an array.
            //int[] arr = [10, 9, -1, -5, 3, -99, 99,500,498];
            //Array.Sort(arr);
            ////foreach (int i in arr) {
            ////    Console.WriteLine(i);
            ////}
            //int secMax = arr[arr.Length - 2];
            //Console.WriteLine($"the second largest element is : {secMax}");
            #endregion

            #region 25-Consider an Array of Integer values with size N, having values as in this Example
            //bool isNumber;
            //int n;
            ////Get Array Size
            //do
            //{
            //    Console.Write("Please Enter The Array Size :  ");
            //    isNumber = int.TryParse(Console.ReadLine(), out n); 
            //} while (!isNumber);
            //if (n == 0) return;
            //int[] arr = new int[n];
            //int[] isVisit = new int[n] ;
            ////Get Array Elemnts
            //for (int i = 0; i < arr.Length; i++)
            //{
            //    do
            //    {
            //        Console.Write($"Please Enter Elements Value({i + 1}) :  ");
            //        isNumber = int.TryParse(Console.ReadLine(), out arr[i]);
            //    } while (!isNumber);
            //}
            ////Get Longest Distance 
            //for (int i = 0; i < arr.Length; i++ )
            //{
            //    //check if The Number repeat or not 
            //    if (Array.IndexOf(isVisit , arr[i]) >= 0 && arr[i] != 0 ){
            //        continue;
            //    }
            //    int distance = 0;
            //    for (int j = 0; j < arr.Length; j++) {

            //        if (arr[i] == arr[j])
            //        {
            //            int fIndex = Array.IndexOf(arr, arr[i]);
            //            int lIndex = Array.LastIndexOf(arr, arr[i]);
            //            distance = lIndex - fIndex - 1;
            //            isVisit[i] = arr[i];
            //            //If He Found The Number Take Our From This Loop
            //            continue;
            //        }
            //    }
            //   if(distance > 0)
            //        Console.WriteLine($"The Distance For Number {arr[i]} is : {distance}");
            //}
            #endregion

            #region 26-Given a list of space separated words, reverse the order of the words.
            //  Console.Write("Please Enter :   ");
            //  string? input = Console.ReadLine() ;
            //  string[] word = input.Split(' ');
            //  Array.Reverse(word);
            //foreach (string n in word)
            //  {
            //      Console.Write($" {n} ");
            //  }
            #endregion

            #region 27-Write a program to create two multidimensional arrays of same size. Accept value from user and store them in first array. Now copy all the elements of first array on second array and print second array.
            //bool isNumber;
            //int rows, cols;
            ////Get Rows Number
            //do
            //{
            //    Console.Write("Please Enter The Rows Number :   ");
            //    isNumber = int.TryParse(Console.ReadLine(), out rows);
            //} while (!isNumber);
            ////Get Cols Number
            //do
            //{
            //    Console.Write("Please Enter The Columns Number :   ");
            //    isNumber = int.TryParse(Console.ReadLine(), out cols);
            //} while (!isNumber);
            //int[,] arrBase = new int[rows, cols];
            //int[,] arrCopy = new int[rows, cols];
            ////Get Elements Value
            //for (int i = 0; i < rows; i++)
            //{
            //    for (int j = 0; j < cols; j++)
            //    {
            //        do
            //        {
            //            Console.Write($"Please Enter The Element Value For Row({i + 1}) And Column({j + 1}) :  ");
            //            isNumber = int.TryParse(Console.ReadLine(), out arrBase[i, j]);
            //        } while (!isNumber);

            //    }
            //}
            //Console.Clear();
            ////Copy Arr
            //for (int i = 0; i < cols; i++) { 

            //    for (int j = 0; j < rows; j++ ) {

            //        arrCopy[i ,j] = arrBase[i , j];
            //    }
            //}
            ////
            //for (int i = 0; i < cols; i++)
            //{

            //    for (int j = 0; j < rows; j++)
            //    {

            //        Console.Write($"{arrCopy[i, j]} ");
            //    }
            //    Console.WriteLine();

            //}
            #endregion

            #region 28-Write a Program to Print One Dimensional Array in Reverse Order
            //int[] arr = [1, 2, 3, 4, 5, 6];

            //for(int i = arr.Length - 1; i >= 0; i--)
            //{
            //    Console.Write($"{arr[i]} ");
            //}
            #endregion

        }
    }
}
