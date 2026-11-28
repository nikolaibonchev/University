using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Drag
{
    public class subjects
    {
        public int key;
        public string name; // = new char[20];
        public double width;
        public double high;

        public void insert_name(string main_name)
        {
            name = main_name;
        }

        public void insert_high(double main_high)
        {
            high = main_high;
        }

        public void insert_width(double main_width)
        {
            width = main_width;
        }
    }
}


