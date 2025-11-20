using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace rettangoloFormattable
{
    internal class Rettangolo : IFormattable
    {

        public double l1 { get; set; }
        public double l2 { get; set; }

        public Rettangolo(){}

        public Rettangolo(double latoMinore, double latoMaggiore)
        {

            l1 = latoMinore;
            l2 = latoMaggiore;

        }

        public static double CalcoloArea(int lato, int altroLato)
        {

            return lato * altroLato;

        }

        public static double CalcoloPerimetro(int lato, int altroLato)
        {
            return (lato * 2) + (altroLato * 2);
        }

        public override string ToString()
        {
            return string.Format("{0} x {1}", l1, l2);
        }

        public string ToString(string format, IFormatProvider formatProvider)
        {

            switch (format)
            {
                case null:

                case "":

                case f:

                case a:

                case p:

                default:
                    throw new FormatException("formato non valido")


            }



        }

    }
}
