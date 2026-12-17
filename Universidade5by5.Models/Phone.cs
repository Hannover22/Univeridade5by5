using System;
using System.Collections.Generic;
using System.Text;

namespace Universidade5by5.Models
{
    public class Phone
    {
        public string Number { get; set; }
        public string Type { get; set; }

        public Phone(string number, string type)
        {
            Number = number;
            Type = type;
        }
    }
}
