using System;
using System.Diagnostics;

class Rozgrywka
{
    private Ustawienia ustawienia;
    private HallOfFame hof;
    private Random rand = new Random();

    private string[] zaDuzoPL = { "Za duzo! Sprobuj mniejsza liczbe.", "Ups, to za wysoko!", "Nie, liczba jest mniejsza.", "Za duza! Zmniejsz troche.", "Chyba przesadziles, celuj nizej!" };
    private string[] zaDuzoEN = { "Too much! Try a smaller number.", "Oops, too high!", "No, the number is smaller.", "Too big! Decrease it.", "Overestimated! Aim lower." };

    private string[] zaMaloPL = { "Za malo! Sprobuj wieksza liczbe.", "Nie, liczba jest wieksza.", "Za nisko! Podnies troche.", "Za mala! Sprobuj wyzej.", "Za malo! Wybierz cos wiekszego." };
    private string[] zaMaloEN = { "Too little! Try a bigger number.", "No, the number is larger.", "Too low! Raise it a bit.", "Too small! Try higher.", "Underestimated! Go higher." };

    public Rozgrywka(Ustawienia u, HallOfFame h)
    {
        ustawienia = u;
        hof = h;
    }

    public void Rozpocznij()
    {
        Console.Clear();
        string j = ustawienia.Jezyk;

        if (j == "PL")
        {
            Console.WriteLine("WYBIERZ TRYB GRY:");
            Console.WriteLine("1. Standardowa gra");
            Console.WriteLine("2. Nowa Gra Plus (Liczba zmienia sie co 6-8 strzalow)");
            Console.Write("Wybor: ");
        }
        else
        {
            Console.WriteLine("CHOOSE GAME MODE:");
            Console.WriteLine("1. Standard Game");
            Console.WriteLine("2. New Game Plus (Number shifts every 6-8 shots)");
            Console.Write("Choice: ");
        }

        int tryb;
        while (true)
        {
            string wejscie = Console.ReadLine();
            if (int.TryParse(wejscie, out tryb) && (tryb == 1 || tryb == 2))
            {
                break;
            }
            Console.Write(j == "PL" ? "Wpisz 1 lub 2: " : "Enter 1 or 2: ");
        }
        bool czyNGP = (tryb == 2);

        Console.Clear();
        if (j == "PL")
        {
            Console.WriteLine("WYBIERZ POZIOM TRUDNOSCI:");
            Console.WriteLine("1. Latwy (1-50)");
            Console.WriteLine("2. Sredni (1-100)");
            Console.WriteLine("3. Trudny (1-250)");
            Console.Write("Wybor: ");
        }
        else
        {
            Console.WriteLine("CHOOSE DIFFICULTY:");
            Console.WriteLine("1. Easy (1-50)");
            Console.WriteLine("2. Medium (1-100)");
            Console.WriteLine("3. Hard (1-250)");
            Console.Write("Choice: ");
        }

        int poziomWybor;
        while (true)
        {
            string wejscie = Console.ReadLine();
            if (int.TryParse(wejscie, out poziomWybor) && poziomWybor >= 1 && poziomWybor <= 3)
            {
                break;
            }
            Console.Write(j == "PL" ? "Wpisz 1, 2 lub 3: " : "Enter 1, 2 or 3: ");
        }
        int zakres = 100;
        string nazwaPoziomu = "sredni";

        if (poziomWybor == 1) { zakres = 50; nazwaPoziomu = "latwy"; }
        else if (poziomWybor == 2) { zakres = 100; nazwaPoziomu = "sredni"; }
        else if (poziomWybor == 3) { zakres = 250; nazwaPoziomu = "trudny"; }

        int maksProb = 999999;
        if (!czyNGP && ustawienia.CzyPytacOZaklad)
        {
            if (j == "PL") Console.Write("Podaj maksymalna liczbe prob dla zakladu: ");
            else Console.Write("Enter maximum allowed attempts for the bet: ");
            maksProb = int.Parse(Console.ReadLine());
        }

        PetlaGry(zakres, nazwaPoziomu, czyNGP, maksProb);
    }

    private void PetlaGry(int zakres, string nazwaPoziomu, bool czyNGP, int maksProb)
    {
        string j = ustawienia.Jezyk;
        int wylosowana = rand.Next(1, zakres + 1);
        int licznikProb = 1;
        int strzal = -1;

        int interwalNGP = rand.Next(6, 9);

        Console.Clear();
        if (j == "PL") Console.WriteLine($"Zgadnij liczbe od 1 do {zakres}!");
        else Console.WriteLine($"Guess the number from 1 to {zakres}!");

        Stopwatch stoper = new Stopwatch();
        stoper.Start();

        while (strzal != wylosowana)
        {
            if (licznikProb > maksProb)
            {
                stoper.Stop();
                if (j == "PL") Console.WriteLine("\nPrzegrales zaklad! Przekroczyles limit prob.");
                else Console.WriteLine("\nYou lost the bet! Exceeded maximum attempts.");
                Console.ReadLine();
                return;
            }

            if (j == "PL") Console.Write($"To twoja {licznikProb} proba. Twoj strzal: ");
            else Console.Write($"Attempt {licznikProb}. Your guess: ");

            string wejscie = Console.ReadLine();
            if (!int.TryParse(wejscie, out strzal))
            {
                if (j == "PL") Console.WriteLine("To nie jest liczba!");
                else Console.WriteLine("That's not a number!");
                continue;
            }

            if (strzal > wylosowana)
            {
                int los = rand.Next(5);
                Console.WriteLine(j == "PL" ? zaDuzoPL[los] : zaDuzoEN[los]);
            }
            else if (strzal < wylosowana)
            {
                int los = rand.Next(5);
                Console.WriteLine(j == "PL" ? zaMaloPL[los] : zaMaloEN[los]);
            }
            else
            {
                stoper.Stop();
                double sekundy = stoper.Elapsed.TotalSeconds;

                Console.ForegroundColor = ConsoleColor.Green;
                if (j == "PL") Console.WriteLine($"\nBrawo! Trafiles w {licznikProb} probach! Czas: {sekundy:F1}s");
                else Console.WriteLine($"\nCongratulations! You got it in {licznikProb} attempts! Time: {sekundy:F1}s");
                Console.ResetColor();

                if (j == "PL") Console.Write("Podaj swoje imie: ");
                else Console.Write("Enter your name: ");
                string imie = Console.ReadLine();
                if (string.IsNullOrEmpty(imie)) imie = "Gracz";

                hof.DodajWynik(new Wynik(imie, licznikProb, sekundy, nazwaPoziomu, czyNGP));
                break;
            }

            if (czyNGP && licznikProb % interwalNGP == 0)
            {
                wylosowana = rand.Next(1, zakres + 1);
                interwalNGP = rand.Next(6, 9);
                Console.ForegroundColor = ConsoleColor.Yellow;
                if (j == "PL") Console.WriteLine("!! Ukryta liczba zostala przelosowana !!");
                else Console.WriteLine("!! The hidden number has been reshuffled !!");
                Console.ResetColor();
            }

            licznikProb++;
        }

        if (j == "PL") Console.WriteLine("Nacisnij Enter, aby wrocic do menu...");
        else Console.WriteLine("Press Enter to return to menu...");
        Console.ReadLine();
    }
}