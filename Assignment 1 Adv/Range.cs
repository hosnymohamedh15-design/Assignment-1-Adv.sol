using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_1_Adv
{
    internal class Range<T> where  T : IComparable<T>
    {
        public T? Min { get; }
        public T? Max { get; }
        public Range(T? min, T? max)
        {
            if (min != null && max != null && min.CompareTo(max) > 0)
            {
                Console.WriteLine("Error");
            }
            Min = min;
            Max = max;
        }
        public bool IsInRange(T value)
        {
            return value.CompareTo(Min) >= 0 && value.CompareTo(Max) <= 0;
        }
        public double Length()
        {
            dynamic min = Min;
            dynamic max = Max;
            return (double)(max - min);
        }
        public override string ToString()
        {
            return $"Range: [{Min}, {Max}]";
        }


        }
}
