using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace pract6
{
    public class Triad
    {
        private int first, second, third;

        public Triad(int first, int second, int third)
        {
            First = first;
            Second = second;
            Third = third;
        }

        public int First
        {
            get { return first; }
            set { first = value; }
        }

        public int Second
        {
            get { return second; }
            set { second = value; }
        }

        public int Third
        {
            get { return third; }
            set { third = value; }
        }

        public static bool operator ==(Triad triad1, Triad triad2)
        {
            return triad1.First == triad2.First &&
                   triad1.Second == triad2.Second &&
                   triad1.Third == triad2.Third;
        }

        public static bool operator !=(Triad triad1, Triad triad2)
        {
            return !(triad1 == triad2);
        }

        public static bool operator true(Triad triad)
        {
            return triad.First % 2 == 1 && triad.Second % 2 == 1 && triad.Third % 2 == 1;
        }

        public static bool operator false(Triad triad)
        {
            return triad.First % 2 == 0 || triad.Second % 2 == 0 || triad.Third % 2 == 0;
        }
    }

    public class Time : Triad
    {
        public Time(int hour, int minute, int second) : base(hour, minute, second)
        {
        }

        public int Hour
        {
            get { return First; }
            set { First = value; }
        }

        public int Minute
        {
            get { return Second; }
            set { Second = value; }
        }

        public int Second
        {
            get { return Third; }
            set { Third = value; }
        }

        public static bool operator ==(Time time1, Time time2)
        {
            return time1.Hour == time2.Hour &&
                   time1.Minute == time2.Minute &&
                   time1.Second == time2.Second;
        }

        public static bool operator !=(Time time1, Time time2)
        {
            return !(time1 == time2);
        }

        public static bool operator <(Time time1, Time time2)
        {
            if (time1.Hour != time2.Hour)
                return time1.Hour < time2.Hour;
            if (time1.Minute != time2.Minute)
                return time1.Minute < time2.Minute;
            return time1.Second < time2.Second;
        }

        public static bool operator >(Time time1, Time time2)
        {
            return time2 < time1;
        }

        public static bool operator <=(Time time1, Time time2)
        {
            return time1 == time2 || time1 < time2;
        }

        public static bool operator >=(Time time1, Time time2)
        {
            return time1 == time2 || time1 > time2;
        }
    }
}