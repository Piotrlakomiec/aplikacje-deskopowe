using Exam1ConsoleApp;

        Console.WriteLine("Liczba zarejestrowanych osób: " + Osoba.instance);

        Osoba osoba1 = new Osoba();

        Console.Write("Podaj ID: ");
        int id = int.Parse(Console.ReadLine());

        Console.Write("Podaj imię: ");
        string imie = Console.ReadLine();

        Osoba osoba2 = new Osoba(id, imie);
        Osoba osoba3 = new Osoba(osoba2);

        osoba1.Przywitaj("Jan");
        osoba2.Przywitaj("Jan");
        osoba3.Przywitaj("Jan");

        Console.WriteLine("Liczba zarejestrowanych osób: " + Osoba.instance);