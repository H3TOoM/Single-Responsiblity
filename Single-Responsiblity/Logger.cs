using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Single_Responsiblity
{
    internal class Logger
    {
        // Logger class is responsible for logging messages
        public void Log(string message)
        {
            // Code to log messages to a file or logging system
            Console.WriteLine($"Log: {message}");
        }
    }
}
