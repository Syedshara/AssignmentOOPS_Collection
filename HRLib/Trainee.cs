using System;
using System.Collections.Generic;
using System.Text;

namespace HRLib
{
    public class Trainee : Employee
    {

        #region Constructors
        public Trainee() : base()
        {
            NoOfDays = 0;
            RatePerDay = 1000;
        }

        public Trainee(string name , string address , int noOfDays, int ratePerDay) : base(name , address)
        {
            NoOfDays = noOfDays;
            RatePerDay = ratePerDay;
        }
        #endregion

        #region Properties
        private int noOfDays;

        public int NoOfDays
        {
            get { return noOfDays; }
            set { noOfDays = value; }
        }

        private double ratePerDay;

        public double RatePerDay
        {
            get { return ratePerDay; }
            set { ratePerDay = value; }
        }

        #endregion


        #region Methods
        public sealed override double CalculateSalary()
        {
            return RatePerDay * NoOfDays;
        }

        public override string ToString()
        {
            return base.ToString() + $" Rate per day : {RatePerDay} rupees and No of days : {NoOfDays} and salary is {CalculateSalary()}";
        }
        #endregion
    }
}
