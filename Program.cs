
using System;

class Ercek
{
    public string Nev;
    public int DarabIdo;
    public int SzenIdo;
}

class Program
{
 
    static int Mintak(Ercek[] tomb) //alapbol megadott ercek letrehozasa
    {
        Ercek a = new Ercek();
        a.Nev = "Vasérc";
        a.DarabIdo = 10;
        a.SzenIdo = 80;
        tomb[0] = a;

        Ercek b = new Ercek();
        b.Nev = "Rézérc";
        b.DarabIdo = 8;
        b.SzenIdo = 80;
        tomb[1] = b;

        Ercek c = new Ercek();
        c.Nev = "Holdérc";
        c.DarabIdo = 15;
        c.SzenIdo = 60;
        tomb[2] = c;

        return 3;
    }

      

    static void Nevek(Ercek[] tomb, int db) //ercek felsorolasa
    {
        for (int i = 0; i < db; i++)
        {
            Console.WriteLine(tomb[i].Nev);
        }
    }


    static int Keres(Ercek[] tomb, int db, string nev) // ercek keresese
    {
        for (int i = 0; i < db; i++)
        {
            if (tomb[i].Nev.Trim().ToLower() == nev.Trim().ToLower())
            {
                return i;
            }
        }

        return -1;
    }

    static int SzamotKer(string kerdes, int min, int max) //szamok bekerese
    {
        int szam = 0;
        bool jo = false;

        while (jo == false)
        {
            Console.WriteLine(kerdes);
            string be = Console.ReadLine();

            if (int.TryParse(be, out szam))
            {
                if (szam >= min && szam <= max)
                {
                    jo = true;
                }
                else
                {
                    Console.WriteLine("A szám nem megfelelő!");
                }
            }
            else
            {
                Console.WriteLine("Egész számot írj be!");
            }
        }

        return szam;
    }


    static int SzenIgeny(Ercek valasztott, int darab) //szukseges szen kiszamitas
    {
        double ido = darab * valasztott.DarabIdo;

        double szen = ido / (double)valasztott.SzenIdo;

        return (int)Math.Ceiling(szen);
    }

 
    static int Felvesz(Ercek[] tomb, int db) // erc felvetel
    {
        if (db >= 10)
        {
            Console.WriteLine("Megtelt a lista!");
            return db;
        }

        string nev = "";

        while (nev.Trim() == "" || Keres(tomb, db, nev) != -1)
        {
            Console.WriteLine("Add meg az új érc nevét:");
            nev = Console.ReadLine();

            if (nev.Trim() == "")
            {
                Console.WriteLine("A név nem lehet üres!");
            }
            else if (Keres(tomb, db, nev) != -1)
            {
                Console.WriteLine("Ez az érc már szerepel!");
            }
        }

        Ercek uj = new Ercek(); 

        uj.Nev = nev.Trim();

        uj.DarabIdo = SzamotKer(
            "Egy darab olvasztási ideje (1-10000):", 1, 10000);

        uj.SzenIdo = SzamotKer(
            "Egy szén égési ideje (1-10000):", 1, 10000);

        tomb[db] = uj;

        Console.WriteLine("Sikeresen felvetted az új ércet!");

        return db + 1;
    }

   
    static void Main() //fo program
    {
        Ercek[] tomb = new Ercek[10];

        int db = Mintak(tomb);

        Random veletlen = new Random();

        string valasztas = "";

        do
        {
            Console.WriteLine();
            Console.WriteLine("Minecraft - Kohómester");
            Console.WriteLine("1 - Én választok");
            Console.WriteLine("2 - Sorsolj");
            Console.WriteLine("3 - Új elem");
            Console.WriteLine("0 - Kilépés");

            Console.Write("Választás: ");
            valasztas = Console.ReadLine();

            switch (valasztas) //sajatvalasztas
            {
             
                case "1":

                    Nevek(tomb, db);

                    Console.WriteLine("Melyiket választod? Írd be a nevét!");

                    int hely = -1;

                    while (hely == -1)
                    {
                        string nev = Console.ReadLine();

                        hely = Keres(tomb, db, nev);

                        if (hely == -1)
                        {
                            Console.WriteLine("Nincs ilyen érc! Próbáld újra!");
                        }
                    }

                    int darab = SzamotKer(
                        "Hány darab érc kerül a kohóba? (1-64)", 1, 64);

                    int szen = SzenIgeny(tomb[hely], darab);

                    Console.WriteLine(szen + " szén kell a kohóba.");

                    break;

          
                case "2": //random valasztas

                    int hely2 = veletlen.Next(db);

                    Console.WriteLine("Kisorsolt érc: " + tomb[hely2].Nev);

                    int darab2 = SzamotKer(
                        "Hány darab érc kerül a kohóba? (1-64)", 1, 64);

                    int szen2 = SzenIgeny(tomb[hely2], darab2);

                    Console.WriteLine(szen2 + " szén kell a kohóba.");

                    break;


                case "3": // uj erc csinalas

                    db = Felvesz(tomb, db);

                    break;

        
                case "0": //kilepes

                    Console.WriteLine("Viszlát!");

                    break;

              
                default: //nem jo szam

                    Console.WriteLine("Csak 0, 1, 2 vagy 3 választható!");

                    break;
            }

        } while (valasztas != "0");
    }
}

