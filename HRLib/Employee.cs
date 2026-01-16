using System.Security.Principal;

namespace HRLib
{
    public abstract class Employee
    {
		#region Constructors
		public Employee() {
			Name = "user1";
			Address = "chennai";
            EmpNo = empCount++;

        }
		
		
		public Employee(string name,string addr) : this() { 
			Name = name;
			Address = addr;
        }

       

        #endregion


        #region Properties
        private string name;
		private static int empCount =100;

		private int empNo;

		public int EmpNo
		{
			get { return empNo; }
			private set { empNo = value; }
		}




		public string Name
		{
			get { return name; }
			set { name = value; }
		}

		private string address;

		public string Address
		{
			get { return address; }
			set { address = value; }
		}
		#endregion

		#region Methods
		public abstract Double CalculateSalary();

        public override string ToString()
        {
            return $"Employee name : {Name} with empoyee no : {EmpNo} , Address : {Address} ";
        }
        #endregion


    }
}
