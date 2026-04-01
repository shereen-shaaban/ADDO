using Microsoft.Data.SqlClient;

namespace ADOday2
{
	internal class Program
	{
		static void Main(string[] args)
		{


			Helper helper = new Helper();
			bool continu = true;
			string connectionstring = "Data Source=localhost;Database=ADO;Trusted_Connection=True;Encrypt=True;TrustServerCertificate=True;";
			SqlConnection connection = new SqlConnection(connectionstring);

			while (continu)
			{
				Console.WriteLine("========== student management system ==========");
				Console.WriteLine("Please choose which operation do you want to do:\n1) Show students\n2) Manage students\n3) Insert student\n4) Exit");

				if (!int.TryParse(Console.ReadLine(), out int choice))
				{
					Console.WriteLine("Invalid input. Please enter a number.");
					continue;
				}

				if (choice == 1)
				{
					helper.Showstudents(connection);
				}
				else if (choice == 2)
				{
					helper.Managestudent(connection);
				}
				else if (choice == 3)
				{
					helper.insertintostudent(connection);
				}
				else if (choice == 4)
				{
					return;
				}
				else
				{
					Console.WriteLine("Invalid choice");
					Console.WriteLine("Do you want to continue? Please enter (y) for continue and (x) for exit");
					string choice2 = Console.ReadLine();
					if (choice2 == "y")
						continu = true;
					else if (choice2 == "x")
						continu = false;
				}
			}
		}
	}
}

