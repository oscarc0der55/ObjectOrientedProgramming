using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObjectOrientedProgramming
{
    public class Circle
    {
        //The circle class variable
        public int _radius { get; set; }
       
        //The constructor that defines the variable and the methods
        public Circle()
        {
            int r = _radius;
            double getArea = GetArea();
            double getPerimeter = GetPerimeter();
            double getVolume = GetVolume();

        }
        //The method to get the triangles area from user input
        public double GetArea()
        {
            double area = _radius * _radius * Math.PI;
            return area;

        }

        //A circles diameter is just the circles radius * 2, so it can have an extra line
        public double GetPerimeter()
        {
            double perimeter = _radius * 2 * Math.PI;
            return perimeter;
        }

        //The volume method, was a bit tricky considering I would get smaller results when I had (4/3) * Math.Pow
        public double GetVolume()
        {
            //Math.Pow is just a fancier way than to say _radius * _radius * _radius
            double volume = (4  * Math.Pow(_radius, 3) * Math.PI) / 3;
            return volume;

        }
    }
}
