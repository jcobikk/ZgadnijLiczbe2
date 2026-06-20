using System;
using System.Collections.Generic;

class HallOfFame
{
    private List<Wynik> listaWynikow = new List<Wynik>();

    public bool CzyPusta()
    {
        return listaWynikow.Count == 0;
    }

    public void DodajWynik(Wynik nowy)
    {
        listaWynikow.Add(nowy);
        SortujWyniki();
    }

    public void Wyczysc()
    {
        listaWynikow.Clear();
    }

    private void SortujWyniki()
    {
        for (int i = 0; i < listaWynikow.Count; i++)
        {
            for (int j = 0; j < listaWynikow.Count - 1; j++)
            {
                bool zamien = false;

                if (listaWynikow[j].Proby > listaWynikow[j + 1].Proby)
                {
                    zamien = true;
                }
                else if (listaWynikow[j].Proby == listaWynikow[j + 1].Proby)
                {
                    if (listaWynikow[j].CzasWSekundach > listaWynikow[j + 1].CzasWSekundach)
                    {
                        zamien = true;
                    }
                }

                if (zamien)
                {
                    Wynik temp = listaWynikow[j];
                    listaWynikow[j] = listaWynikow[j + 1];
                    listaWynikow[j + 1] = temp;
                }
            }
        }
    }

    public void Wyswietl(string jezyk, string filtrPoziomu = null)
    {
        Console.Clear();
        if (jezyk == "PL")
        {
            Console.WriteLine("=== HALL OF FAME ===");
            if (filtrPoziomu != null) Console.WriteLine($"Poziom: {filtrPoziomu.ToUpper()}");
        }
        else
        {
            Console.WriteLine("=== HALL OF FAME ===");
            if (filtrPoziomu != null) Console.WriteLine($"Difficulty: {filtrPoziomu.ToUpper()}");
        }

        int wyswietlone = 0;
        for (int i = 0; i < listaWynikow.Count; i++)
        {
            if (wyswietlone >= 5) break; 

            Wynik w = listaWynikow[i];


            if (filtrPoziomu != null && w.PoziomTrudnosci != filtrPoziomu)
            {
                continue;
            }

            string ngpTag = w.CzyNowaGraPlus ? " [NEW GAME PLUS]" : "";

            if (w.CzyNowaGraPlus)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
            }

            if (jezyk == "PL")
            {
                Console.WriteLine($"{wyswietlone + 1}. {w.Imie} - {w.Proby} pr. | {w.CzasWSekundach:F1}s | ({w.PoziomTrudnosci}){ngpTag}");
            }
            else
            {
                Console.WriteLine($"{wyswietlone + 1}. {w.Imie} - {w.Proby} att. | {w.CzasWSekundach:F1}s | ({w.PoziomTrudnosci}){ngpTag}");
            }

            Console.ResetColor();
            wyswietlone++;
        }

        if (wyswietlone == 0)
        {
            Console.WriteLine(jezyk == "PL" ? "Brak wynikow." : "No records.");
        }
        Console.WriteLine("------------------------------------");
    }
}