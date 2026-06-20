class Wynik
{
    public string Imie { get; set; }
    public int Proby { get; set; }
    public double CzasWSekundach { get; set; }
    public string PoziomTrudnosci { get; set; }
    public bool CzyNowaGraPlus { get; set; }

    public Wynik(string imie, int proby, double czas, string poziom, bool czyNGP)
    {
        Imie = imie;
        Proby = proby;
        CzasWSekundach = czas;
        PoziomTrudnosci = poziom;
        CzyNowaGraPlus = czyNGP;
    }
}