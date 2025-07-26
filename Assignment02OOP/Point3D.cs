using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment02OOP
{
    internal class Point3D:IComparable<Point3D> , ICloneable
    {
        #region Property
        public int X { get; set; }
        public int Y { get; set; }

        public int Z { get; set; }
        #endregion

        #region Constructors
        public Point3D(int x, int y, int z)
        {
            this.X = x;
            this.Y = y;
            this.Z = z;
        }

        public Point3D(int x) : this(x, 0, 0)
        {

        }

        public Point3D(int x, int y) : this(x, y, 0)
        {

        }
        #endregion

        #region Method

        public override string ToString()
        {
            return $"Point Coordinates:({X} , {Y} , {Z})";
        }

        public int CompareTo(Point3D? other)
        {
            int compare = X.CompareTo(other?.X);
            if (compare != 0)
                return compare;
            else
                return Y.CompareTo(other?.Y);
        }

        public object Clone()
        {
            //throw new NotImplementedException();
            return new Point3D(X, Y, Z); 
        }

        #endregion

    }
    }
