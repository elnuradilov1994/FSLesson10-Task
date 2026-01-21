using FSLesson10_Task.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace FSLesson10_Task.Models
{
    public class MyList<T>
    {
        public T[] values = new T[0];

        public void Add(T item)
        {
            Array.Resize(ref values, values.Length+1);
            values[values.Length-1] = item;
        }


       
        public void Remove(T item) 
        {
            T[] newValues = new T[0];
            bool find = false;  

            for (int i = 0; i < values.Length; i++)
            {
                if (values[i].Equals(item))
                {
                    find = true;
                    continue;
                    
                }
                else
                {
                    Array.Resize(ref newValues, newValues.Length+1);
                    newValues[newValues.Length-1] = values[i];
                    
                }
            }

            if (!find)
            {
                throw new NotFoundException("Bu element tapilmadi");
            }

            values = newValues;
        }


        public void Clear()
        {
            T[] newValues = new T[0];

            values = newValues;
        }

        public void Contains(T item)
        {
            bool found = false;

            foreach (var it in values)
            {
                if (it.Equals(item))
                {
                    found = true;
                    break;
                }
            }

            if (!found)
            {
                throw new NotFoundException("Bu element tapilmadi");
            }
        }


        public int Count()
        {
            int count = 0;
            for(int i = 0; i<values.Length; i++)
            {
                count += 1;
            }
            return count;
        }

    }
}
