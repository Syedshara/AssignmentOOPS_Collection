using HRLib;

namespace HRAPP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Trainee trainee = new Trainee();
            // Console.WriteLine(trainee);

            // ConfirmEmployee employee = new ConfirmEmployee();
            // Console.WriteLine(employee);

            try
            {
                Trainee trainee = new Trainee("SYED", "chennai", 22, 1500);
                Console.WriteLine(trainee);

                ConfirmEmployee employee = new ConfirmEmployee("Syed", "Chennai", 1000, "CyberSecurity");
                Console.WriteLine(employee);

            }

            catch(ExceptionBasicPay ex)
            {
                Console.WriteLine(ex.Message);
            }

            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Console.WriteLine("Successfully");
            }
          

           


        }
    }
}
