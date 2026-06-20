using System;

class MenuGlowne
{
    private Ustawienia ustawienia = new Ustawienia();
    private HallOfFame hof = new HallOfFame();

    public void Uruchom()
    {
        int wybor = 0;
        while (wybor != 4)
        {
            Console.Clear();
            string j = ustawienia.Jezyk;

            if (j == "PL")
            {
                Console.WriteLine("===== Witaj w grze Zgadnij liczbe 2! =====");
                Console.WriteLine($"[USTAWIENIA: Jezyk={ustawienia.Jezyk}, Pytaj o zaklad={(ustawienia.CzyPytacOZaklad ? "TAK" : "NIE")}]\n");
                Console.WriteLine("1. Rozpocznij nowa gre");
                if (!hof.CzyPusta()) Console.WriteLine("2. Sprawdz aktualne Hall of Fame");
                Console.WriteLine("3. Ustawienia");
                Console.WriteLine("4. Wyjdz z aplikacji");
                Console.Write("Wybierz opcje: ");
            }
            else
            {
                Console.WriteLine("===== Welcome to Guess the Number 2! =====");
                Console.WriteLine($"[SETTINGS: Lang={ustawienia.Jezyk}, Ask for bet={(ustawienia.CzyPytacOZaklad ? "YES" : "NO")}]\n");
                Console.WriteLine("1. Start a new game");
                if (!hof.CzyPusta()) Console.WriteLine("2. Check Hall of Fame");
                Console.WriteLine("3. Settings");
                Console.WriteLine("4. Exit application");
                Console.Write("Choose option: ");
            }

            while (true)
            {
                string wejscie = Console.ReadLine();
                if (int.TryParse(wejscie, out wybor) && wybor >= 1 && wybor <= 4)
                    {
                        break;
                    }
    
                Console.Write(j == "PL" ? "Niepoprawny wybor! Podaj liczbe 1-4: " : "Invalid choice! Enter 1-4: ");
            }

            if (wybor == 1)
            {
                Rozgrywka gra = new Rozgrywka(ustawienia, hof);
                gra.Rozpocznij();
            }
            else if (wybor == 2 && !hof.CzyPusta())
            {
                PodmenuRekordow();
            }
            else if (wybor == 3)
            {
                PodmenuUstawien();
            }
        }

        Console.Clear();
        Console.WriteLine(ustawienia.Jezyk == "PL" ? "Do zobaczenia!" : "Goodbye!");
    }

    private void PodmenuUstawien()
    {
        int wyborUstawien = -1;
        while (wyborUstawien != 0)
        {
            Console.Clear();
            string j = ustawienia.Jezyk;

            if (j == "PL")
            {
                Console.WriteLine("=== USTAWIENIA Opcje ===");
                Console.WriteLine($"1. Zmien jezyk (Aktualny: {ustawienia.Jezyk})");
                Console.WriteLine($"2. Przelacz pytanie o zaklad (Aktualnie: {(ustawienia.CzyPytacOZaklad ? "TAK" : "NIE")})");
                Console.WriteLine("3. Wyczysc liste rekordow w Hall of Fame");
                Console.WriteLine("0. Powrot");
                Console.Write("Wybor: ");
            }
            else
            {
                Console.WriteLine("=== SETTINGS Options ===");
                Console.WriteLine($"1. Change language (Current: {ustawienia.Jezyk})");
                Console.WriteLine($"2. Toggle bet prompt (Current: {(ustawienia.CzyPytacOZaklad ? "YES" : "NO")})");
                Console.WriteLine("3. Clear Hall of Fame records");
                Console.WriteLine("0. Back");
                Console.Write("Choice: ");
            }

            if (!int.TryParse(Console.ReadLine(), out wyborUstawien)) continue;

            if (wyborUstawien == 1)
            {
                ustawienia.Jezyk = (ustawienia.Jezyk == "PL") ? "EN" : "PL";
            }
            else if (wyborUstawien == 2)
            {
                ustawienia.CzyPytacOZaklad = !ustawienia.CzyPytacOZaklad;
            }
            else if (wyborUstawien == 3)
            {
                if (j == "PL") Console.Write("Czy na pewno chcesz wyczyscic wyniki? (T/N): ");
                else Console.Write("Are you sure you want to clear records? (Y/N): ");

                string potw = Console.ReadLine().ToUpper();
                if (potw == "T" || potw == "Y")
                {
                    hof.Wyczysc();
                    wyborUstawien = 0;
                }
            }
        }
    }

    private void PodmenuRekordow()
    {
        int wyborRekordow = -1;
        while (wyborRekordow != 0)
        {
            string j = ustawienia.Jezyk;
            hof.Wyswietl(j);

            if (j == "PL")
            {
                Console.WriteLine("0. Powrot | 1. LATWY | 2. SREDNI | 3. TRUDNY");
                Console.Write("Wybor: ");
            }
            else
            {
                Console.WriteLine("0. Back | 1. EASY | 2. MEDIUM | 3. HARD");
                Console.Write("Choice: ");
            }

            if (!int.TryParse(Console.ReadLine(), out wyborRekordow)) continue;

            if (wyborRekordow == 1) { hof.Wyswietl(j, "latwy"); Console.ReadLine(); }
            else if (wyborRekordow == 2) { hof.Wyswietl(j, "sredni"); Console.ReadLine(); }
            else if (wyborRekordow == 3) { hof.Wyswietl(j, "trudny"); Console.ReadLine(); }
        }
    }
}