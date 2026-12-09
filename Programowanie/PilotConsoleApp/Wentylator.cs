using System;
using System.Collections.Generic;
using System.Text;

namespace PilotConsoleApp
{
    class Wentylator : Urzadzenie
    {
        public int Bieg = 1;

        public override void ZwiekszUstawienie()
        {
            if (CzyWlaczone == true)
            {
                if (Bieg < 3)
                {
                    Bieg = Bieg + 1;
                }

                Console.WriteLine("Bieg wentylatora: " + Bieg);
            }
            else
            {
                Console.WriteLine("Wentylator jest wylaczony.");
            }
        }
    }
}
