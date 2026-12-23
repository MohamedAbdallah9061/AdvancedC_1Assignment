using System;
using System.Collections.Generic;
using System.Text;

namespace AdvancedC_1Assignment
{
    internal interface IRepository<T> where T :new()
    {
      public T getItemById(int id);
    }
}
