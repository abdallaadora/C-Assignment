using System.Collections;
using System.Collections.Generic;

namespace Assignment03C_Advanced
{
    internal class Program
    {
        #region Q01
        static void ReverseQueue(Queue q)
        {
            Stack temp = new Stack(q);
            q.Clear();
            while (temp.Count > 0)
            {
                q.Enqueue(temp.Pop());
            }

        }
        #endregion

        #region Q02
        static bool IsBalanced(string input)
        {
            Stack stack = new Stack();
            foreach (char c in input)
            {
                if (c == '(' || c == '{' || c == '[')
                    stack.Push(c);
                else if (c == ')' || c == '}' || c == ']')
                {
                    if (stack.Count == 0) return false;
                    char? last = (char?)stack.Pop();

                    if ((c == ')' && last == '(') ||
                        (c == '}' && last == '{') ||
                        (c == ']' && last == '['))
                    {
                        return true;
                    }

                }
            }
            return stack.Count == 0;

        }
        #endregion
        static void Main(string[] args)
        {
            #region Q01
            //Queue q = new Queue();
            //q.Enqueue(1);
            //q.Enqueue(2);
            //q.Enqueue(3);
            //q.Enqueue(4);
            //foreach (var item in q)
            //    Console.Write($"{item} ");
            //Console.WriteLine($"\n----------------------");
            //ReverseQueue(q);
            //foreach (var item in q)
            //    Console.Write($"{item} ");

            #endregion

            #region Q02
            //Stack stack = new Stack();
            ////[()]{}
            //stack.Push("[");
            //stack.Push("(");
            //stack.Push(")");
            //stack.Push("]");
            //stack.Push("{");
            //stack.Push("}");

            ////foreach (var item in stack)
            ////{
            ////    Console.Write($"{item} ");

            ////}

            //Console.WriteLine(IsBalanced(Console.ReadLine()));

            #endregion
        }
    }
}
