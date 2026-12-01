using System;
using System.Collections.Generic;
using System.Text;

namespace PilotConsoleApp
{
    internal class Lampa : Urzadzenie
    {
        public int brightness = 25;

        public override void ZwiekszUstawienie()
        {
            if(power == true)
            {
                if (brightness < 100) {
                    brightness = brightness + 25;
                }
            }
        }
    }
}

