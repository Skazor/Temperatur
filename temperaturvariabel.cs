/*Et program som leser inn en temperaturvariabel, 
og basert på grenser dere definerer selv, gir tilbakemelding i terminalen om temperaturen.
*/

/* Logic:
- Definer grenser for temperatur (f.eks. kald, lunken, varm, veldig varm)
- Les inn temperaturvariabel fra brukeren
- Bruk if-else setninger eller switch case for å sammenligne temperaturen med grensene
- Skriv ut passende melding basert på hvilken grense temperaturen faller innenfor
*/

using System;

class TemperaturVariabel
{
    static void Main(string[] args)
    {
        //grenser for temperatur
        const int kaldGrense = 0;
        const int lunkenGrense = 15;
        const int varmGrense = 25;

        // Les inn temperaturvariabel fra brukeren
        Console.Write("Skriv inn temperaturen i grader Celsius: ");
        string input = Console.ReadLine();
        int temperatur;

        // Sjekk om input er gyldig
        if (int.TryParse(input, out temperatur))
        {
            // sammenligne temperaturen med grensene
            if (temperatur < kaldGrense)
            {
                Console.WriteLine("Det er veldig kaldt ute.");
            }
            else if (temperatur >= kaldGrense && temperatur < lunkenGrense)
            {
                Console.WriteLine("Det er kaldt ute.");
            }
            else if (temperatur >= lunkenGrense && temperatur < varmGrense)
            {
                Console.WriteLine("Det er lunken ute.");
            }
            else if (temperatur >= varmGrense && temperatur < 35)
            {
                Console.WriteLine("Det er varmt ute.");
            }
            else
            {
                Console.WriteLine("Det er veldig varmt ute.");
            }
        }
        else
        {
            Console.WriteLine("Ugyldig input. Skriv inn et tall.");
        }
    }
}