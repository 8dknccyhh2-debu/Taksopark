using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Taksopark
{
    internal class Car
    {
        public string Number;

        public Car(string number)
        {
            Number = number;
        }

        public string GetInfo()
        {
            return Number;
        }
    }
}