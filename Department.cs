using System;
using System.Collections.Generic;
using System.Text;

namespace ADOday2
{
    public  class Department
    {
		public int Id { get; set; }
		public string Name { get; set; }
        public Department()
        {
            
        }
        public Department(int id ,string name)
        {
            Id = id;
            Name = name;
            
        }

    }
}
