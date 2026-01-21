using System;
using System.Collections.Generic;
using System.Text;

namespace FSLesson10_Task.Exceptions
{
    public class NotFoundException:Exception
    {
        public NotFoundException():base()
        {
            
        }

        public NotFoundException(string message) : base(message)
        {

        }
    }
}
