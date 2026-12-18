using System;
using System.Collections.Generic;
using System.Text;


namespace Exam1ConsoleApp
{
    class Osoba
    {
        private int id;
        private string imie;

        public static int instance = 0;

        public Osoba()
        {
            id = 0;
            imie = "";
            instance++;
        }

        public Osoba(int Id, string Imie)
        {
            id = Id;
            imie = Imie;
            instance++;
        }

        public Osoba(Osoba innaOsoba)
        {
            id = innaOsoba.id;
            imie = innaOsoba.imie;
            instance++;
        }

        public void Przywitaj(string argument)
        {
            if (imie == "")
            {
                Console.WriteLine("Brak danych");
            }
            else
            {
                Console.WriteLine("Cześć " + argument + ", mam na imię " + imie);
            }
        }
    }
}