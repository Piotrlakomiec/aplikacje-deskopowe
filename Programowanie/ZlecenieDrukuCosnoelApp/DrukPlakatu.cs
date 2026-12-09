using System;

namespace ZleceniaDrukuConsoleApp
{
    class DrukPlakatu : ZlecenieDruku
    {
        public DrukPlakatu(string numer, int liczbaSztuk, decimal cenaZaSztuke)
            : base(numer, liczbaSztuk, cenaZaSztuke)
        {
        }

        public override decimal ObliczKoszt()
        {
            return base.ObliczKoszt() + 12;
        }

        public override int ObliczCzasRealizacji()
        {
            return 5 + (LiczbaSztuk * 3);
        }
    }
}



