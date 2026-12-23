using System;
using System.Collections.Generic;
using System.Text;

namespace AdvancedC_1Assignment
{
    internal class EmployeeRepository:IRepository<Employee>
    {
        public Employee getItemById(int id)
        {
            return new Employee("hello", 9009);
        }
    }
}
