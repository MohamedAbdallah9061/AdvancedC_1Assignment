using System;
using System.Collections.Generic;
using System.Text;

namespace AdvancedC_1Assignment
{
    public class Container<T> :BaseContainer
    {
        private T? item;

        public void add (T item)
        {
            this.item = item;
        }

        public T getItem() => item!;
    }   
}
