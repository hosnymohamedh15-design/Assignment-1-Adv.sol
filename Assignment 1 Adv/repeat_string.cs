using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_1_Adv
{
    internal static class repeat_string
    {
        public static int RepeatedChar(string input)
        {
            Dictionary<char, int> counts = new Dictionary<char, int>();

            foreach (char c in input)
            {
                if (counts.ContainsKey(c))
                    counts[c]+=1;
                else
                    counts[c] = 1;
            }

            for (int i = 0; i < input.Length; i++)
            {
                if (counts[input[i]] == 1)
                    return i;
            }

            return -1;
        }
    }
}
