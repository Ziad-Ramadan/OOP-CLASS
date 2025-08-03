using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_CLASS
{
    internal class hiringdate
    {
        private int day;
        private int year;
        private int month;

        public int Day
        {
            get { return day; }
            set { day = value > 0 && value <= 31 ? value : 1; }
        }
        public int Month
        {
            get { return month; }
            set { month = value > 0 && value <= 12 ? value : 1; }
        }
        public int Year
        {
            get { return year; }
            set { year = value >= 2000 && value <= DateTime.Now.Year ? value : 2025; }
        }
        public hiringdate(int _day, int _month,int _year) 
        {
            day = _day;
            month = _month;
            year = _year;
        }
        public override string ToString()
        { 
            return $"{day}/{month}/{year}";
        }
    }
}
