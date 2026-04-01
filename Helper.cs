using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.SqlClient;

namespace ADOday2
{
    public class Helper
    {

		public void Showstudents(SqlConnection connection)
		{
			string query = "select s.Name, s.Age, s.Address, d.Name as 'Department Name' " +
						   "from Students s join Departments d on d.id = s.DeptId";
			using (SqlCommand command = new SqlCommand(query, connection))
			{
				connection.Open();
				var reader = command.ExecuteReader();
				while (reader.Read())
				{
					Console.WriteLine($"Student name: {reader.GetString(0)}, " +
									 $"Student age: {reader.GetInt32(1)}, " +
									 $"Student address: {reader.GetString(2)}, " +
									 $"Department name: {reader.GetString(3)}");
				}
				reader.Close();
				connection.Close();
			}
		}

		public void Managestudent(SqlConnection connection)
		{
			while (true)
			{
				Showstudentswithid(connection);
				Console.WriteLine("Please enter student ID:");

				if (!int.TryParse(Console.ReadLine(), out int id))
				{
					Console.WriteLine("Invalid format. Please enter a valid ID.");
					continue;
				}

				bool exists = SearchStudent(connection, id);
				if (exists)
				{
					Console.WriteLine("Please enter 1 to update or 0 to delete:");
					if (!int.TryParse(Console.ReadLine(), out int choice))
					{
						Console.WriteLine("Invalid choice.");
						continue;
					}

					if (choice == 1)
					{
						Updatestudent(connection, id);
					}
					else if (choice == 0)
					{
						Deletestudent(connection, id);
					}
					else
					{
						Console.WriteLine("Invalid choice.");
						continue;
					}
					break;
				}
				else
				{
					Console.WriteLine("No student with that ID.");
					Console.WriteLine("Do you want to try again? (y/n)");
					string response = Console.ReadLine();
					if (response?.ToLower() != "y")
						break;
				}
			}
		}

		public void Showstudentswithid(SqlConnection connection)
		{
			string query = "select id from Students";
			using (SqlCommand command = new SqlCommand(query, connection))
			{
				connection.Open();
				var reader = command.ExecuteReader();
				Console.WriteLine("Existing Student IDs:");
				while (reader.Read())
				{
					Console.WriteLine(reader.GetInt32(0));
				}
				reader.Close();
				connection.Close();
			}
		}

		public void Deletestudent(SqlConnection connection, int id)
		{
			string query = "delete from Students where id=@id";
			using (SqlCommand command = new SqlCommand(query, connection))
			{
				command.Parameters.AddWithValue("@id", id);
				connection.Open();
				int rowsAffected = command.ExecuteNonQuery();
				connection.Close();
				Console.WriteLine($"{rowsAffected} student(s) deleted.");
			}
		}

		public void Updatestudent(SqlConnection connection, int currentId)
		{
			Console.WriteLine("\n=== Update Student ===");
			Console.WriteLine("What would you like to update?");
			Console.WriteLine("0: Update Name");
			Console.WriteLine("1: Update Age");
			Console.WriteLine("2: Update Address");
			Console.WriteLine("3: Update Department ID");
			Console.WriteLine("4: Update Student ID");
			Console.Write("Enter your choice: ");

			if (!int.TryParse(Console.ReadLine(), out int choice))
			{
				Console.WriteLine("Invalid choice.");
				return;
			}

			switch (choice)
			{
				case 0:
					Console.Write("Enter new name: ");
					string name = Console.ReadLine();
					if (!string.IsNullOrWhiteSpace(name))
					{
						string query = "update Students set name=@name where id=@id";
						using (SqlCommand command = new SqlCommand(query, connection))
						{
							command.Parameters.AddWithValue("@name", name);
							command.Parameters.AddWithValue("@id", currentId);
							connection.Open();
							int rows = command.ExecuteNonQuery();
							connection.Close();
							Console.WriteLine($"{rows} record(s) updated.");
						}
					}
					else
					{
						Console.WriteLine("Invalid name. Update cancelled.");
					}
					break;

				case 1: // Update Age
					Console.Write("Enter new age: ");
					if (int.TryParse(Console.ReadLine(), out int age))
					{
						string query = "update Students set age=@age where id=@id";
						using (SqlCommand command = new SqlCommand(query, connection))
						{
							command.Parameters.AddWithValue("@age", age);
							command.Parameters.AddWithValue("@id", currentId);
							connection.Open();
							int rows = command.ExecuteNonQuery();
							connection.Close();
							Console.WriteLine($"{rows} record(s) updated.");
						}
					}
					else
					{
						Console.WriteLine("Invalid age. Update cancelled.");
					}
					break;

				case 2: // Update Address
					Console.Write("Enter new address: ");
					string address = Console.ReadLine();
					if (!string.IsNullOrWhiteSpace(address))
					{
						string query = "update Students set address=@address where id=@id";
						using (SqlCommand command = new SqlCommand(query, connection))
						{
							command.Parameters.AddWithValue("@address", address);
							command.Parameters.AddWithValue("@id", currentId);
							connection.Open();
							int rows = command.ExecuteNonQuery();
							connection.Close();
							Console.WriteLine($"{rows} record(s) updated.");
						}
					}
					else
					{
						Console.WriteLine("Invalid address. Update cancelled.");
					}
					break;

				case 3: // Update Department ID
					Console.Write("Enter new department ID: ");
					if (int.TryParse(Console.ReadLine(), out int deptId))
					{
						if (SearchDepartment(connection, deptId))
						{
							string query = "update Students set deptid=@deptid where id=@id";
							using (SqlCommand command = new SqlCommand(query, connection))
							{
								command.Parameters.AddWithValue("@deptid", deptId);
								command.Parameters.AddWithValue("@id", currentId);
								connection.Open();
								int rows = command.ExecuteNonQuery();
								connection.Close();
								Console.WriteLine($"{rows} record(s) updated.");
							}
						}
						else
						{
							Console.WriteLine("Department ID not found. Update cancelled.");
						}
					}
					else
					{
						Console.WriteLine("Invalid department ID. Update cancelled.");
					}
					break;

				case 4: // Update Student ID
					Console.Write("Enter new student ID: ");
					if (int.TryParse(Console.ReadLine(), out int newId))
					{
						if (!SearchStudent(connection, newId))
						{
							string query = "update Students set id=@newid where id=@oldid";
							using (SqlCommand command = new SqlCommand(query, connection))
							{
								command.Parameters.AddWithValue("@newid", newId);
								command.Parameters.AddWithValue("@oldid", currentId);
								connection.Open();
								int rows = command.ExecuteNonQuery();
								connection.Close();
								Console.WriteLine($"{rows} record(s) updated.");
							}
						}
						else
						{
							Console.WriteLine("New ID already exists. Update cancelled.");
						}
					}
					else
					{
						Console.WriteLine("Invalid ID. Update cancelled.");
					}
					break;

				default:
					Console.WriteLine("Invalid choice. Update cancelled.");
					break;
			}
		}

		public void insertintostudent(SqlConnection connection)
		{
			string query = "insert into Students (Id, Name, Age, Address, DeptId) values (@id, @name, @age, @address, @DeptId)";
			using (SqlCommand command = new SqlCommand(query, connection))
			{
				connection.Open();

				// Get and validate ID
				while (true)
				{
					Console.WriteLine("Enter student id:");
					if (!int.TryParse(Console.ReadLine(), out int id))
					{
						Console.WriteLine("Invalid ID format. Please enter a valid number.");
						continue;
					}

					bool existingStudent = SearchStudent(connection, id);
					if (existingStudent)
					{
						Console.WriteLine("That ID already exists. Please enter a different ID.");
						continue;
					}
					command.Parameters.AddWithValue("@id", id);
					break;
				}

				// Get and validate Name
				while (true)
				{
					Console.WriteLine("Enter student name:");
					string name = Console.ReadLine();
					if (string.IsNullOrWhiteSpace(name))
					{
						Console.WriteLine("Name cannot be empty. Please enter a valid name.");
						continue;
					}
					command.Parameters.AddWithValue("@name", name);
					break;
				}

				// Get and validate Age
				while (true)
				{
					Console.WriteLine("Enter student age:");
					if (!int.TryParse(Console.ReadLine(), out int age))
					{
						Console.WriteLine("Invalid age. Please enter a valid number.");
						continue;
					}
					command.Parameters.AddWithValue("@age", age);
					break;
				}

				// Get and validate Address
				while (true)
				{
					Console.WriteLine("Enter student address:");
					string address = Console.ReadLine();
					if (string.IsNullOrWhiteSpace(address))
					{
						Console.WriteLine("Address cannot be empty. Please enter a valid address.");
						continue;
					}
					command.Parameters.AddWithValue("@address", address);
					break;
				}

				// Get and validate Department ID
				while (true)
				{
					Console.WriteLine("Enter student department ID:");
					if (!int.TryParse(Console.ReadLine(), out int deptId))
					{
						Console.WriteLine("Invalid department ID format. Please enter a valid number.");
						continue;
					}

					bool departmentExists = SearchDepartment(connection, deptId);
					if (!departmentExists)
					{
						Console.WriteLine("No department with that ID. Please enter a valid department ID.");
						continue;
					}
					command.Parameters.AddWithValue("@DeptId", deptId);
					break;
				}

				int rowsAffected = command.ExecuteNonQuery();
				connection.Close();
				Console.WriteLine($"{rowsAffected} student(s) inserted successfully!");
			}
		}

		public bool SearchStudent(SqlConnection connection, int id)
		{
			string query = "select id from Students where id=@id";
			using (SqlCommand command = new SqlCommand(query, connection))
			{
				command.Parameters.AddWithValue("@id", id);
				connection.Open();
				var x = command.ExecuteScalar();
				connection.Close();
				return x != null;
			}
		}

		public bool SearchDepartment(SqlConnection connection, int id)
		{
			string query = "select id from Departments where id=@id";
			using (SqlCommand command = new SqlCommand(query, connection))
			{
				command.Parameters.AddWithValue("@id", id);
				connection.Open();
				var x = command.ExecuteScalar();
				connection.Close();
				return x != null;
			}
		}



	}
}
  
