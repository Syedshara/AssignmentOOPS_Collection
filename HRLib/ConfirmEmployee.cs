using System;
using System.Collections.Generic;
using System.Text;

namespace HRLib
{
    public class ConfirmEmployee : Employee
    {

        #region Constructors
		public ConfirmEmployee() : base() {
			Basic = 50000.00;
			Designation = "Developer";
		}

		public ConfirmEmployee(string name , string addr , double basic , string designation): base(name, addr)
		{
			Basic = basic;
			Designation = designation;

		}
        #endregion

        #region Properties
        private double basic;

		public double Basic
		{
			get { return basic; }
			set { 
				if (value < 5000)
				{
					throw new ExceptionBasicPay("Basic should be greater than 5000");
				}
				basic = value;
			
			}
		}

		private string designation;

		public string Designation
		{
			get { return designation; }
			set { designation = value; }
		}
        #endregion

        #region Overrides
        public sealed override double CalculateSalary()
        {
			
			double hra, pf, conv;
			if (Basic >= 30000)
			{
				hra =  0.3*Basic;
				conv = 0.3 *Basic;
				pf = 0.1 * conv;

			}
			else if (Basic >= 20000)
			{
                hra = 0.2 * Basic;
                conv = 0.2 * Basic;
                pf = 0.1 * conv;
            }
			else
			{
                hra = 0.1 * Basic;
                conv = 0.1 * Basic;
                pf = 0.1 * conv;
            }



			return Basic+hra-pf+conv;
        }

        public override string ToString()
        {
            return base.ToString() + $" Basic : {Basic} , Designation : {Designation} and salary is {CalculateSalary()}";
        }

        #endregion




    }
}