using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment1oopConsoleApp
{
    public class HiringDate
    {
        #region q2
        // 2.Develop a Class to represent the Hiring Date Data:
        // consisting of fields to hold the day, month and Years.

        #region Attributes


        private int day;
        private int month;
        private int year;

        #endregion

        #region Constructor

        public HiringDate()
        {

        }


        public HiringDate(int _day, int _month, int _year)
        {
            Day = _day;
            Month = _month;
            Year = _year;
        }

        #endregion

        #region Properties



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
            set { day = value > 2000 && value <= DateTime.Now.Year ? value : 2000; }

        }
        #endregion

        public override string ToString()
        {
            return $"{day}/{month}/{year}";
        }

        #endregion
    }
}
