using System;
using System.Collections.Generic;

namespace programmering2
{

}
using System;
using System.Collections.Generic;

namespace programmering2
{
    class Program
    {
        static void Main(string[] args)
        {
            SkrivVelkomst();
            SjekkTall();
            LesFemTall();
            LesNavnOgSkrivStore();
            LesTallTilStopOgSummer();
        }

        // 1. Metode som leser inn navn og skriver velkomstmelding
        static void SkrivVelkomst()
        {
            Console.Write("Skriv inn navnet ditt: ");
            string navn = Console.ReadLine();
            Console.WriteLine($"Velkommen, {navn}!");
        }

        // 2. Metode som leser inn et tall og sjekker om det er positivt, negativt eller null
        static void SjekkTall()
        {
            Console.Write("Skriv inn et tall: ");
            int tall = int.Parse(Console.ReadLine());

            if (tall > 0)
                Console.WriteLine("Tallet er positivt.");
            else if (tall < 0)
                Console.WriteLine("Tallet er negativt.");
            else
                Console.WriteLine("Tallet er null.");
        }

        // 3. Metode som leser inn fem heltall og skriver dem ut
        static void LesFemTall()
        {
            int[] tallArray = new int[5];

            for (int i = 0; i < 5; i++)
            {
                Console.Write($"Skriv inn tall {i + 1}: ");
                tallArray[i] = int.Parse(Console.ReadLine());
            }

            Console.WriteLine("De innskrevne tallene er:");
            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine(tallArray[i]);
            }
        }

        // 4. Metode som leser inn et antall navn, lagrer i array, og skriver dem ut med store bokstaver
        static void LesNavnOgSkrivStore()
        {
            Console.Write("Hvor mange navn vil du skrive inn? ");
            int antall = int.Parse(Console.ReadLine());

            string[] navnArray = new string[antall];

            for (int i = 0; i < antall; i++)
            {
                Console.Write($"Skriv inn navn {i + 1}: ");
                navnArray[i] = Console.ReadLine();
            }

            Console.WriteLine("Navnene i store bokstaver:");
            for (int i = 0; i < antall; i++)
            {
                Console.WriteLine(navnArray[i].ToUpper());
            }
        }

        // 5. Metode som leser inn tall til brukeren skriver "stop", deretter skriver ut summen
        static void LesTallTilStopOgSummer()
        {
            List<int> tallListe = new List<int>();

            while (true)
            {
                Console.Write("Skriv inn et tall (eller 'stop' for å avslutte): ");
                string input = Console.ReadLine();

                if (input.ToLower() == "stop")
                {
                    break;
                }

                if (int.TryParse(input, out int tall))
                {
                    tallListe.Add(tall);
                }
                else
                {
                    Console.WriteLine("Ugyldig tall, prøv igjen.");
                }
            }

            int sum = 0;
            foreach (int tall in tallListe)
            {
                sum += tall;
            }

            Console.WriteLine($"Summen av tallene er: {sum}");
        }
    }
}
