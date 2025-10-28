using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_1_Adv
{
    internal class Even
    {
        public static List<int> EvenNum(List<int> numbers)
        {
            return numbers.Where(n => n % 2 == 0).ToList();
        }

    }
}
