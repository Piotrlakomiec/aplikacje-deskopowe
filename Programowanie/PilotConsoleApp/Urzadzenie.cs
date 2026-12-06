using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;
abstract class Urzadzenie
{
    public bool CzyWlaczone = false;

    public void Wlacz()
    {
        CzyWlaczone = true;
        Console.WriteLine("Urządzenie włączone.");
    }

    public void Wylacz()
    {
        CzyWlaczone = false;
        Console.WriteLine("Urządzenie wyłączone.");
    }

    public abstract void ZwiekszUstawienie();
}
