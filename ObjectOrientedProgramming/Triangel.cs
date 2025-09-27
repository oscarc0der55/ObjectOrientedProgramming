using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObjectOrientedProgramming
{
    public class Triangel
    {
        //The variables of the triangle class, they are public so they can be easily accessed anywhere 
        public int _base {get; set;}
        public int _height { get; set; }

        public int _depth { get; set; }
        public double _area { get; set; }
        public Triangel()
        {
            int b = _base;
            int h = _height;
            double getArea = GetArea();
        }
        //The method on how to get a circles area, doesn't get used despite many tries to make it work
        public double GetArea()
        {
            double area = (_base * _height) / 2;
            return area;
        }
        //The method on how to get a circles perimeter, doesn't get used
        public double GetPerimeter()
        {
            double perimeter = _base + _height + _depth;
            return perimeter;
        }
        //The method on how to get a volume for a pyramid, doesn't get used 
        public double GetVolume()
        {
            double area = (_base * _height) / 2;
            double volume = (area * _height) / (1/3);
            return volume;
        }
    }
}
