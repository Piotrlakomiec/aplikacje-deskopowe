using ZleceniaDrukuConsoleApp;
using System;

ZlecenieDruku zlecenie1 = new DrukDokumentu("D-101", 56, (decimal)0.30);
ZlecenieDruku zlecenie2 = new DrukPlakatu("P-102", 4, (decimal)18.00);

WyswietlPodsumowanie(zlecenie1);
WyswietlPodsumowanie(zlecenie2);

void WyswietlPodsumowanie(ZlecenieDruku zlecenie)
{
    Console.WriteLine("Numer zlecenia: " + zlecenie.Numer);
    Console.WriteLine("Koszt: " + zlecenie.ObliczKoszt() + " zl");
    Console.WriteLine("Czas realizacji: " + zlecenie.ObliczCzasRealizacji() + " min");
}

