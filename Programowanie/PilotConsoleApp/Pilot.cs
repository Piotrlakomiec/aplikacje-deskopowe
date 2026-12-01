using System;
using System.Collections.Generic;
using System.Text;

namespace PilotConsoleApp
{
    internal class Pilot
    {
        private Urzadzenie urzadzenie;

        public Pilot(Urzadzenie urzadz)
        {
            urzadzenie = urzadz;
        }
        public void WybierzUrzadzenie(Urzadzenie urzadz)
        {
            urzadzenie = urzadz;
        }
        public void Wlacz()
        {
            urzadzenie.Wlacz();
        }
        public void Wylacz()
        {
            urzadzenie.Wylacz();
        }
        public void ZwiekszUstawienie()
        {
            urzadzenie.ZwiekszUstawienie();
        }
    }
}
