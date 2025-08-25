using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Advanced1
{
    internal class Range<T> where T : IComparable<T>
    {
        T min;
        T max;
        public Range(T min, T max)
        {
            this.min = min;
            this.max = max;
        }

        public bool IsInRange(T x) => min.CompareTo(x) <= 0 && max.CompareTo(x) >= 0;

        public T Lenght() // Searched -> I dont know how
        {
            try
            {
                dynamic x = max;
                dynamic y = min;
                return x - y + 1;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

    }
}
