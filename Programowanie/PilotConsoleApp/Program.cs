using PilotConsoleApp;


Lampa lampa = new Lampa();
Wentylator wentylator = new Wentylator();

Pilot pilot = new Pilot(lampa);

pilot.Wlacz();
pilot.Zwieksz();
pilot.Wylacz();
pilot.Zwieksz();
pilot.Wlacz();

pilot.WybierzUrzadzenie(wentylator);

pilot.Wlacz();
pilot.Zwieksz();
pilot.Zwieksz();
pilot.Zwieksz();

pilot.WybierzUrzadzenie(lampa);

pilot.Zwieksz();
