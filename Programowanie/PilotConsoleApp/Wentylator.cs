using System;
using System.Collections.Generic;
using System.Text;

namespace PilotConsoleApp
{
    internal class Wentylator : Urzadzenie
    {
        public int gear = 1;

        public override void ZwiekszUstawienie()
        {
            if (power == true)
            {
                if (gear < 4)
                {
                    gear = gear + 1;
                }
            }
        }
    }
}
