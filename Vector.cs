using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pr15_Laptev
{
    internal class Vector
    {
        public double x1;
        public double y1;
        public double z1;

        public double x2;
        public double y2;
        public double z2;

        public Vector()
        {
        }

        public Vector(double x1, double y1, double z1, double x2, double y2, double z2)
        {
            this.x1 = x1;
            this.y1 = y1;
            this.z1 = z1;
            this.x2 = x2;
            this.y2 = y2;
            this.z2 = z2;
        }

        public double GetX()
        {
            return x2 - x1;
        }

        public double GetY()
        {
            return y2 - y1;
        }

        public double GetZ()
        {
            return z2 - z1;
        }

        public double GetLength()
        {
            double x = GetX();
            double y = GetY();
            double z = GetZ();

            return Math.Sqrt(x * x + y * y + z * z);
        }

        public Vector Add(Vector b)
        {
            double nx = this.GetX() + b.GetX();
            double ny = this.GetY() + b.GetY();
            double nz = this.GetZ() + b.GetZ();

            return new Vector(0, 0, 0, nx, ny, nz);
        }

        public Vector Sub (Vector b)
        {
            double nx = this.GetX() - b.GetX();
            double ny = this.GetY() - b.GetY();
            double nz = this.GetZ() - b.GetZ();

            return new Vector(0, 0, 0, nx, ny, nz);
        }

        public double Scalar(Vector b)
        {
            return this.GetX() * b.GetX()
                 + this.GetY() * b.GetY()
                 + this.GetZ() * b.GetZ();
        }


        public double CosAngle(Vector b)
        {
            double len1 = this.GetLength();
            double len2 = b.GetLength();

            if (len1 == 0 || len2 == 0)
            {
                return 0;
            }

            return Scalar(b) / (len1 * len2);
        }

        public override string ToString()
        {
            return "(" + GetX() + "; " + GetY() + "; " + GetZ() + ")";
        }






    }
}
