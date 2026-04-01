using System;
using System.Collections.Generic;
using System.IO;


namespace Kontrolltöö2
{
    internal class StartPage
    {
        static void Main(string[] args)

        {

            {


                while (true)
                {
                    Console.WriteLine("MENÜÜ");
                    Console.WriteLine("1 Riigi otsing");
                    Console.WriteLine("2 Loe ja arvuta (fail)");
                    Console.WriteLine("3 Autode haldus");
                    Console.WriteLine("5 Välju");

                    Console.Write("Valik: ");
                    string valik = Console.ReadLine();

                    switch (valik)
                    {
                        case "1":
                            AndmeFunktsioonid.RiigiOtsing();
                            break;

                        case "2":
                            var tulemus = AndmeFunktsioonid.LoeJaArvuta();
                            Console.WriteLine($"Summa: {tulemus.Item1}, Keskmine: {tulemus.Item2}");
                            break;

                        case "3":
                            AndmeFunktsioonid.ManageCars();
                            break;

                        case "5":
                            Console.WriteLine("Head aega!");
                            break;

                        default:
                            Console.WriteLine("Vale valik!");
                            break;
                    }
                }
            }
        }
    }
}


    
    
