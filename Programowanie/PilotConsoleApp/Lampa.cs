using System;
using System.Collections.Generic;
using System.Text;

class Lampa : Urzadzenie
{
    public int Jasnosc = 25;

    public override void ZwiekszUstawienie()
    {
        if (CzyWlaczone == true)
        {
            if (Jasnosc < 100)
            {
                Jasnosc = Jasnosc + 25;
            }

            Console.WriteLine("Jasność lampy: " + Jasnosc + "%");
        }
        else
        {
            Console.WriteLine("Lampa jest wyłączona.");
        }
    }
}


