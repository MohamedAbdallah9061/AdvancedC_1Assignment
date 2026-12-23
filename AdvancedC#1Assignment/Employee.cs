using System;
using System.Collections.Generic;
using System.Text;

namespace AdvancedC_1Assignment
{
    internal class Employee:IEntity
    {
        string name; 
        double Salary;
        public Employee() { }
        public Employee getItemById(int id)
        {
            return new Employee("hello", 9009);
        }
        public Employee(string name,double Salary)
        {
            this.name = name;
            this.Salary = Salary;
        }

        public override string ToString()
        {

            return $"Name: {name} \n Salary : {Salary}";

        }

     
    }
}
