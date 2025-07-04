namespace Assignment03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 1-Write a program that takes a number from the user then print yes if that number can be divided by 3 and 4 otherwise print no.
            //int num;
            //bool isNumber;
            //do {
            //    Console.Write("Please Enter A Number:   ");
            //    isNumber = int.TryParse(Console.ReadLine(), out num);
            //} while (!isNumber); 
            //if (num % 3 == 0 && num % 4 == 0)
            //{
            //    Console.WriteLine("that number can be divided by 3 and 4");
            //}else
            //{
            //    Console.WriteLine("Nooo that number can't be divided by 3 and 4");
            //}
            #endregion

            #region 2-Write a program that allows the user to insert an integer then print negative if it is negative number otherwise print positive.
            //int num;
            //bool isNumber;
            //do
            //{
            //    Console.Write("Please Enter A Number:  ");
            //    isNumber = int.TryParse(Console.ReadLine(), out num);

            //} while (!isNumber); 
            //if(num >= 0 )
            //{
            //    Console.WriteLine("positive");
            //}else
            //{
            //    Console.WriteLine("negative");
            //}
            #endregion

            #region 3-Write a program that takes 3 integers from the user then prints the max element and the min element.
            //int num1, num2, num3 , max , min;
            //bool isNumber;
            ////frist number
            //do
            //{
            //    Console.Write("Please Enter The First Number:   ");
            //    isNumber = int.TryParse(Console.ReadLine(), out num1);
            //} while (!isNumber);
            //isNumber = false; 
            ////second number
            //do
            //{
            //    Console.Write("Please Enter The Second Number:   ");
            //    isNumber = int.TryParse(Console.ReadLine(), out num2);
            //} while (!isNumber);
            //isNumber = false;
            ////third number
            //do
            //{
            //    Console.Write("Please Enter The Third  Number:   ");
            //    isNumber = int.TryParse(Console.ReadLine(), out num3);
            //} while (!isNumber);
            //max = num1;
            //min = num1; 
            ////Get Max
            //if (max < num2)
            //{
            //    max = num2;
            //}
            //if (max < num3)
            //{
            //    max = num3; 
            //}
            ////Get Min 
            //if (min > num2)
            //{
            //    min = num2;
            //}
            //if (min > num3)
            //{
            //    min = num3;
            //}

            //Console.WriteLine($"Max element = {max}");
            //Console.WriteLine($"Min element = {min}");

            #endregion

            #region 4-Write a program that allows the user to insert an integer number then check If a number is even or odd.
            //int num;
            //bool isNumber;
            //do
            //{
            //    Console.Write("Please Enter The First Number:   ");
            //    isNumber = int.TryParse(Console.ReadLine(), out num);
            //} while (!isNumber);
            //if (num % 2 == 0)
            //{
            //    Console.WriteLine("Even");
            //}else
            //{
            //    Console.WriteLine("odd");
            //}
            #endregion

            #region 5-Write a program that takes character from the user then if it is a vowel chars (a,e,I,o,u) then print (vowel) otherwise print (consonant).
            char let;
            bool isChar;
            do
            {
                Console.Write("Please Enter One Character:   ");
                isChar = char.TryParse(Console.ReadLine(), out let);
            } while (!isChar);

            if (let == 'a' || let == 'e' || let == 'i' || let == 'o' || let == 'u'
                || let == 'A' || let == 'E' || let == 'I' || let == 'O' || let == 'U'
                )
            {
                Console.WriteLine("vowel");
            }
            else  Console.WriteLine("consonant");
            
            #endregion
        }
    }
}
