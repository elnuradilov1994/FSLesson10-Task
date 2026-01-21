using FSLesson10_Task.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace FSLesson10_Task.Models
{
    public class Human
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public int Age { get; set; }


        public bool WrongAge(int age)
        {
            {
                if (age <= 0)
                {
                    throw new AgeException("Yas 0 ve ya menfi ola bilmez");
                }
                else
                {
                    age = Age;
                    return true;
                }
                    
            }

        }

    }
}
