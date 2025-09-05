using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment01LINQ
{
    internal class CustamComperareString : IComparer<string>
    {
        public int Compare(string? x, string? y)
        {
            return String.Compare(x?.ToLower(), y?.ToLower());
        }
    }
}
