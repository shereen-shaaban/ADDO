using System;
using System.Collections.Generic;
using System.Text;

namespace ADOday2
{
	public class Student
	{

		public int Id { get; set; }
		public string Name { get; set; }
		public int Age { get; set; }
		public string Address { get; set; }
		public int DeptID { get; set; }
		public Student() { }
		public Student(int id, string name, int age, string address, int deptId)
		{
			Id = id;
			Name = name;
			Age = age;
			Address = address;
			DeptID = deptId;
		}

	}
}
