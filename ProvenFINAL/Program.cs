using System;
using System.Collections.Generic;
using System.IO;

namespace ProvenFINAL
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Dette er mine svar til C# prøven. Skriv nummeret på oppgaven du vil kalle. ");

            while (true)
            {
                Console.Write("Velg immellom å skrive 1-15 (bonusdel er oppgave 15):  ");

                if (!int.TryParse(Console.ReadLine(), out int oppgave)) // looper programmet
                {
                    Console.WriteLine("Ugyldig input, prøv igjen.");
                    continue;
                }

                if (oppgave == 0)
                {
                    Console.WriteLine("Programmet avsluttes. Ha en fin dag!");
                    break; // avslutter løkka og programmet
                }

                switch (oppgave)
                {
                    case 1:
                        oppgave1();
                        break;
                    case 2:
                        oppgave2();
                        break;
                    case 3:
                        oppgave3();
                        break;
                    case 4:
                        oppgave4();
                        break;
                    case 5:
                        oppgave5();
                        break;
                    case 6:
                        oppgave6();
                        break;
                    case 7:
                        oppgave7();
                        break;
                    case 8:
                        oppgave8();
                        break;
                    case 9:
                        oppgave9();
                        break;
                    case 10:
                        oppgave10();
                        break;
                    case 11:
                        oppgave11();
                        break;
                    case 12:
                        oppgave12();
                        break;
                    case 13:
                        oppgave13();
                        break;
                    case 14:
                        oppgave14();
                        break;
                    case 15:
                        bonusdel();
                        break;

                    default:
                        Console.WriteLine("Ugyldig valg.");
                        break;
                }
            }

        }


        // del 1 er oppgave 1-3.
        //del 2 er oppgave 5-9.
        // del 3 er oppgave 10-14.

       
        static void oppgave1()
        {
            // if setning
            int tall = 11;
            if (tall > 10)
            {
                Console.WriteLine("Tallet er stort");
            }
        }

        static void oppgave2()
        {
            // for løkke
            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine(i + 1);
            }
        }
        
        static void oppgave3()
        {
            // metode uten paramenter
            string Verden = "Hei, verden!";
            Console.WriteLine(Verden);
        }
        static void oppgave4()
        {
            // array utskrift
            string[] navn = { "Arly", "Arthur", "Nathalie" };
            foreach (string n in navn)
            {
                Console.WriteLine(n);
            }
        }

        // del 2

        static void oppgave5()
        {
            //if else
            Console.WriteLine("Skriv inn et tall: ");
            int tall = Convert.ToInt32(Console.ReadLine());
            if (tall < 0)
            {
                Console.WriteLine("Tallet er negativt.");
            }
            else if (tall > 0)
            {

                Console.WriteLine("Tallet er positivt.");
            }
            else
            {
                Console.WriteLine("Tallet er null.");
            }

        }

        static void oppgave6()
        {
            // while løkke
            int teller = 5;
            while (teller > 0)
            {
                Console.WriteLine(teller);
                teller--;
            }
        }
        static void oppgave7()
        {
            // metode med parameter
            kvadratAvTall(2);

        }
        static void kvadratAvTall(int tall)
        {
            int kvadrat = tall * tall;
            Console.WriteLine("Kvadratet av " + tall + " er: " + kvadrat);
        }

        static void oppgave8()
        {

            // for løkke med betingelse

            for (int i = 1; i <= 10; i++)
            {
                if (i % 2 == 0)
                {
                    Console.WriteLine(i + " er et partall.");
                }
            }
        }

        static void oppgave9()
        {
            //array summering
            int[] tallListe = { 3, 7, 2, 9 };
            int sum = 0;
            foreach (int tall in tallListe)
            {
                sum += tall;
            }
            Console.WriteLine("Summen av alle tallene i listen er: " + sum);
        }
        // del 3
        static void oppgave10()
        {
            // nestede løkker
            for (int i = 0; i < 2; i++)
            {
                for (int j = 0; j < 2; j++)
                {
                    Console.Write(i);
                    Console.WriteLine(j);
                }
            }
        }
        static void oppgave11()
        {
            // metode med if/else-logikk

            int tall = 5;
            if (tall > 0)
            {
                Console.WriteLine("Tallet er positivt.");
            }
            else if (tall < 0)
            {
                Console.WriteLine("Tallet er negativt.");
            }
            else
            {
                Console.WriteLine("Tallet er null.");
            }
        }

        static void oppgave12()
        {
            // rekursiv metode 
            int tall = 3;
            int resultat = Fakultet(tall);
            int Fakultet(int n)
            {
                if (n == 0 || n == 1)
                {
                    return 1;
                }
                else
                {
                    return n * Fakultet(n - 1);
                }
            }
            Console.WriteLine("Fakultet av " + tall + " er: " + resultat);

        }

        static void oppgave13()
        {
            //Array - finn største tall
            int[] tallArray = { 5, 3, 8, 1, 4 };
            int storste = tallArray[0];
            foreach (int tall in tallArray)
            {
                if (tall > storste)
                {
                    storste = tall;
                }
            }
            Console.WriteLine("Det største tallet i arrayet er: " + storste);
        }
        

        static void oppgave14()
        {
            //array filtrering 
            int[] tallArray = { 9, 4, 8, 12, 3, 10, 43, 2 };
            List<int> partallListe = new List<int>();
            Console.WriteLine("Original array: " + string.Join(", ", tallArray));
            foreach (int tall in tallArray)
            {
                if (tall > 5)
                {
                    partallListe.Add(tall);
                }
            }
            Console.WriteLine("Tall større enn 5 er: " + string.Join(", ", partallListe));
        }

        static void bonusdel() // fra sprtArrayAndFile
        {
            int[] tall = new int[5];
            Random rnd = new Random();
            for (int i = 0; i < tall.Length; i++)
            {
                int randomNumber = rnd.Next(1, 101);
                tall[i] = randomNumber;
            }
            Console.WriteLine("Usortert array: " + string.Join(", ", tall));
            Array.Sort(tall);
            Console.WriteLine("Sortert array: " + string.Join(", ", tall));




            string filePath = @"C:\Users\nathalie\Documents\Visual Studio 2022\array.txt";
            WriteArrayToFile(tall, filePath);
            Console.WriteLine($"\nArray skrevet til fil: {filePath}");

            int[] arrayFromFile = new int[tall.Length];
            FillArrayFromFile(arrayFromFile, @"C:\Users\nathalie\Documents\Visual Studio 2022\array.txt");

            Console.WriteLine("\nArray fylt fra fil: ");
            PrintArray(arrayFromFile);
        }

        static void WriteArrayToFile(int[] arr, string filePath)
        {
            string content = string.Join(" ", arr);
            File.WriteAllText(filePath, content);
        }


        static void FillArrayFromFile(int[] arr, string filePath)
        {
            string content = File.ReadAllText(filePath);
            string[] parts = content.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            for (int i = 0; i < arr.Length && i < parts.Length; i++)
            {
                arr[i] = int.Parse(parts[i]);
            }
        }

        static void PrintArray(int[] arr)
        {
            foreach (int num in arr)
            {
                Console.Write(num + " ");
            }
            Console.WriteLine();
        }
    }
}
