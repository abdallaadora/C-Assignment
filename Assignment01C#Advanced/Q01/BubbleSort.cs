using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment01C_Advanced.Q01
{
    internal static class BubbleSort
    {
        public static void BubbleSortV2(int[] arr)
        {
            bool swapped;
             //int step = 0;
            for (int i = 0; i < arr.Length - 1; i++)
            {
                swapped = false;
                //step++;
                for (int j = 0; j < arr.Length - i - 1; j++)
                {
                    //step++;
                    if (arr[j] > arr[j + 1])
                    {
                        //step++;
                        int temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;
                        swapped = true;
                    }
                }

                if (!swapped)
                    break;
            }
        }

    }
}
