using System;
using System.Collections.Generic;
using System.Text;

namespace FSLesson10_Task.Exceptions
{
    public class AgeException:Exception
    {
        public AgeException():base()
        {
            
        }
        public AgeException(string message) : base(message)
        {

        }
    }
}
