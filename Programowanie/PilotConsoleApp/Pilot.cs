using System;
using System.Collections.Generic;
using System.Text;

namespace PilotConsoleApp
{
    class Pilot
    {
        private Urzadzenie urzadzenie;

        public Pilot(Urzadzenie urzadzenie)
        {
            this.urzadzenie = urzadzenie;
        }

        public void WybierzUrzadzenie(Urzadzenie urzadzenie)
        {
            this.urzadzenie = urzadzenie;
        }

        public void Wlacz()
        {
            urzadzenie.Wlacz();
        }

        public void Wylacz()
        {
            urzadzenie.Wylacz();
        }

        public void Zwieksz()
        {
            urzadzenie.ZwiekszUstawienie();
        }
    }
}
