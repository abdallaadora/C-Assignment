using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment02OOP
{
    internal class Maths
    {
        public int Num1 { get; set; }
        public int Num2 { get; set; }
        public char Op { get; set; }

        public Maths(int num1, int num2, char op)
        {
            Num1 = num1;
            Num2 = num2;
            Op = op;
        }

       public int Cluc ()
        {
            int result;
            switch (Op)
            {
                case '+':
                    result = Num1 + Num2;
                    break;
                case '-':
                    result = Num1 - Num2;
                    break;
                case '*':
                    result = Num1 * Num2;
                    break;
                case '/':
                    if (Num2 == 0)
                        result = 0;
                    else result = Num1 / Num2;
                    break;
                default: result = 0;
                    break;
            }
            return result;
        }
    }
}
