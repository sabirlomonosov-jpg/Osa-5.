using System;
using System.Collections.Generic;
using System.Text;

namespace Osa_5_
{
    class Inimene
    {
        public string Nimi { get; set; }
        public int Vanus { get; set; }
        public char Sugu { get; set; } // 'M' või 'N'
        public double PikkusCm { get; set; }
        public double KaalKg { get; set; }
        public double Aktiivsustase { get; set; }


        public double ArvutaBMR()
        {
            if (char.ToUpper(Sugu) == 'M')
            {
                return 66.47 + (13.75 * KaalKg) + (5.003 * PikkusCm) - (6.755 * Vanus);
            }
            else
            {
                return 655.1 + (9.563 * KaalKg) + (1.850 * PikkusCm) - (4.676 * Vanus);
            }
        }

        public double ArvutaTDEE() => ArvutaBMR() * Aktiivsustase;
    }
}
