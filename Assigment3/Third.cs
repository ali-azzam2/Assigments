using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment3
{
    class Duration
    {
        int hours;
        int minutes;
        int seconds;

        public Duration(int s)
        {
            int m = 60;
            int h = 60 * m;
            hours = s / h;
            s %= h;
            minutes = s / m;
            s %= m;
            seconds = s;
        }

        public Duration(int hours, int minutes, int seconds)
        {
            this.hours = hours;
            this.minutes = minutes;
            this.seconds = seconds;
        }


        public override string ToString()
        {
            return $"{hours} Hours, {minutes} Minutes, {seconds} Seconds";
        }

        public static Duration operator +(Duration left, Duration right)
        {
            return new Duration(left.hours + right.hours, left.minutes + right.minutes, left.seconds + right.seconds);
          
        }
        public static Duration operator ++(Duration d)
        {
            if(d is null)
                return new Duration(60);
            return new Duration(d.hours, d.minutes + 1, d.seconds);

        }
        public static Duration operator --(Duration d)
        {
            if (d is null)
                return new Duration(0);
            return new Duration(d.hours, d.minutes - 1, d.seconds);

        }

        public static bool operator <(Duration left, Duration right)
        {
            if(left.hours <  right.hours)
                return left.hours < right.hours;
            else if(left.minutes < right.minutes)
                return left.minutes < right.minutes;
            else
                return left.seconds < right.seconds;

        }
        public static bool operator >(Duration left, Duration right)
        {
            if (left.hours > right.hours)
                return left.hours > right.hours;
            else if (left.minutes > right.minutes)
                return left.minutes > right.minutes;
            else                    
                return left.seconds > right.seconds;

        }
        public static bool operator >=(Duration left, Duration right)
        {
            if (left.hours >= right.hours)
                return left.hours >= right.hours;
            else if (left.minutes >= right.minutes)
                return left.minutes >= right.minutes;
            else
                return left.seconds >= right.seconds;

        }
        public static bool operator <=(Duration left, Duration right)
        {
            if(left.hours <= right.hours)
                return left.hours <= right.hours;
            else if (left.minutes <= right.minutes)
                return left.minutes <= right.minutes;
            else
                return left.seconds <= right.seconds;

        }

        public static explicit operator DateTime(Duration d)
        {
            return new DateTime()
            {

            };

        }

    }
    internal class Third
    {
    }
}
