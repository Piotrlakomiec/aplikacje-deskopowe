using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace PilotConsoleApp
{
    internal abstract class Urzadzenie
    {
        public bool power = false;
        public void Wlacz()
        {
            power = true;
        }
        public void Wylacz()
        {
            power = false;
        }
        public abstract void ZwiekszUstawienie();
    }
}
