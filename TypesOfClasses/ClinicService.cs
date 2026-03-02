using System;
using System.Collections.Generic;
using System.Text;

namespace TypesOfClasses
{
    public class ClinicService<T>
    {
        List<T> list = new List<T>();

        public void AddToList(T item)
        {
            list.Add(item);
        }
        public List<T> GetList() 
        {
            return list; 
        }
    }
}
