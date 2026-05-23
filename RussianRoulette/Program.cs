using System;
using System.Threading;

namespace RussianRoulette
{
    // Třída která se stará o funkce hry
    // asisetnce s promptem(Gemini): Udělej mi v c# u ruské rulety možnost otočit bubnem o náhodný počet
    class Ruleta
    {
        private readonly Random _random;
        private readonly int _pocetKomor = 6;
        private int _poziceNaboje;
        private int _aktualniKomora;
        public int AktualniNasobitel { get; private set; }
        public int CelkoveSkore { get; private set; }

        public Ruleta(Random random)
        {
            _random = random;
            Reset();
        }

        // Nastaví novou hru
        public void Reset()
        {
            _poziceNaboje = _random.Next(1, _pocetKomor + 1);
            _aktualniKomora = _random.Next(1, _pocetKomor + 1);
        }

        public void ResetMultiplier()
        {
            AktualniNasobitel = 1;
        }
        public void VynulujCelkoveSkore()
        {
            CelkoveSkore = 0;
        }
        // Metoda pro přičtení bodů za výstřel
        public int PrictiBody()
        {
            int ziskaneBody = 10 * AktualniNasobitel;
            CelkoveSkore += ziskaneBody;

            //multiplier se zdvojnásobí
            AktualniNasobitel *= 2;

            return ziskaneBody;
        }
        // Posune buben o jednu komoru
        public void PosunNaDalsi()
        {
            _aktualniKomora = (_aktualniKomora % _pocetKomor) + 1;
        }

        // Roztočí buben o náhodný počet pozic
        public void Roztoc()
        {
            // Buben se pootočí o 1 až 12 pozic (takže se může otočit i vícekrát)
            int pocetPootoceni = _random.Next(1, 13);
            _aktualniKomora = ((_aktualniKomora - 1 + pocetPootoceni) % _pocetKomor) + 1;

            ResetMultiplier();
        }

        // Zkontroluje, zda je v aktuální komoře náboj
        public bool JeNabito()
        {
            return _aktualniKomora == _poziceNaboje;
        }
    }

    class Program
    {
        // Název textového souboru pro ukládání skóre
        // https://stackoverflow.com/questions/22103981/how-do-i-access-and-create-txt-files-in-the-same-directory-as-the-program-in-c-s
        private static readonly string SouborSkore = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "zebricek.txt"); //zebricek.txt se vytvoří v appdata(není zavíslí na tom jak se profil toho kdo spouší aplikaci jmenuje)


        private static ConsoleKeyInfo volba;
        static void Main(string[] args)
        {
            bool Menu = true;

            while (Menu)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("=====================================");
                Console.WriteLine("===     R U S K Á   R U L E T A   ===");
                Console.WriteLine("=====================================");
                Console.ResetColor();
                Console.WriteLine("\nHLAVNÍ MENU:");
                Console.WriteLine("[1] Spustit hru");
                Console.WriteLine("[2] Zobrazit síň slávy");
                Console.WriteLine("[3] Odejít z aplikace");
                Console.Write("\nVyber možnost: ");

                ConsoleKeyInfo hlavniVolba = Console.ReadKey(true);
                Console.WriteLine(hlavniVolba.KeyChar); // Vizuální potvrzení volby

                switch (hlavniVolba.Key)
                {
                    case ConsoleKey.D1:
                    case ConsoleKey.NumPad1:
                        // Spuštění hry
                        Game();
                        break;

                    case ConsoleKey.D2:
                    case ConsoleKey.NumPad2:
                        // Zobrazení žebříčku
                        Console.Clear();
                        Leaderboard();
                        Console.WriteLine("\nStiskni jakoukoli klávesu pro návrat do menu...");
                        Console.WriteLine(SouborSkore);
                        Console.ReadKey(true);
                        break;

                    case ConsoleKey.D3:
                    case ConsoleKey.NumPad3:
                        Menu = false;
                        break;

                    default:
                        Console.WriteLine("\nNeplatná volba. Vyber 1, 2 nebo 3.");
                        Thread.Sleep(1000);
                        break;
                }
            }
        }


        static void Game()
        {
            Random random = new Random();
            Ruleta hra = new Ruleta(random);
            bool hratHru = true;

            Console.WriteLine("=== VÍTEJTE VE HŘE===");
            Console.WriteLine("V revolveru je jeden náboj, šance je 1/6");
            Console.WriteLine("Přežiješ toto kolo?\n");

            hra.VynulujCelkoveSkore();
            while (hratHru)
            {
                hra.Reset(); // začátek nové hry
                hra.ResetMultiplier();

                bool hracZije = true;
                int cisloTahu = 1;

                Console.WriteLine("--- NOVÉ KOLO ZAČÍNÁ ---");
                Console.WriteLine("Buben byl roztočen a zbraň je připravena.");
                Console.WriteLine("\npro pokračování stiskni libovolnou klávesu");
                Console.ReadKey(true);
                while (hracZije)
                {
                    //nastavení časové odezvy
                    //Thread.Sleep(0);
                    Console.Clear();
                    Console.WriteLine($"\n[Tah {cisloTahu}]");
                    Console.WriteLine("1) Zmáčknout spoušť");
                    Console.WriteLine("2) Roztočit buben a vystřelit");
                    Console.WriteLine("3) Ukončit hru");
                    Console.Write("Tvoje volba: ");

                    volba = Console.ReadKey();
                    Console.WriteLine();

                    switch (volba.Key)
                    {
                        case ConsoleKey.D1:
                        case ConsoleKey.NumPad1:
                            Console.WriteLine("*Přiložíš zbraň ke spánku a tiskneš spoušť...*");
                            System.Threading.Thread.Sleep(1000);

                            if (hra.JeNabito())
                            {
                                Smrt();
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine($"Zemřel jsi! Tvé finální skóre je {hra.CelkoveSkore} bodů.");
                                Console.ResetColor();

                                UlozSkore(hra.CelkoveSkore);

                                //hra.VynulujCelkoveSkore();
                                hracZije = false;
                            }
                            else
                            {
                                int zisk = hra.PrictiBody();
                                Console.ForegroundColor = ConsoleColor.Green;
                                Console.WriteLine("\n...CVAK! Měl jsi štěstí. Komora byla prázdná.");
                                Console.ResetColor();
                                hra.PosunNaDalsi();
                                cisloTahu++;
                                Console.WriteLine("\npro pokračování stiskni libovolnou klávesu");
                                Console.ReadKey(true); //vyžaduje po hráči stisknutí klávesy pro pokračování
                            }
                            //Thread.Sleep(1500);
                            break;

                        case ConsoleKey.D2:
                        case ConsoleKey.NumPad2:
                            Console.WriteLine("*Hlasitě a silně roztočíš buben zbraně...*");
                            hra.Roztoc(); // Použití nové metody
                            System.Threading.Thread.Sleep(1200);

                            Console.WriteLine("*Buben se dotočil. Přiložíš zbraň a tiskneš spoušť...*");
                            System.Threading.Thread.Sleep(1000);

                            if (hra.JeNabito())
                            {
                                Smrt();
                                UlozSkore(hra.CelkoveSkore);
                                hracZije = false;
                            }
                            else
                            {
                                int zisk = hra.PrictiBody();
                                Console.ForegroundColor = ConsoleColor.Green;
                                Console.WriteLine("\n...CVAK! Nic se nestalo.");
                                Console.ResetColor();
                                hra.PosunNaDalsi();
                                cisloTahu++;
                                Console.WriteLine("\npro pokračování stiskni libovolnou klávesu");
                                Console.ReadKey(true);
                            }
                            //Thread.Sleep(1500);
                            break;

                        case ConsoleKey.D3:
                        case ConsoleKey.NumPad3:
                            Console.WriteLine("Rozhodl ses odejít. Hra končí.");
                            Console.WriteLine($"Tvé skóre je {hra.CelkoveSkore} bodů.");
                            UlozSkore(hra.CelkoveSkore);
                            hracZije = false;
                            hratHru = false;
                            break;
                    }
                }

                if (hratHru)
                {
                    Console.Write("\nChceš pokoušet štěstí v dalším kole? [A]/[N]: ");

                    // ReadKey(true) zachytí stisk klávesy bez toho, aby se písmeno vypsalo do konzole
                    // https://stackoverflow.com/questions/8564090/how-to-read-what-user-wrote-without-hitting-enter-console-c-sharp
                    ConsoleKeyInfo klavesa = Console.ReadKey(true);

                    // Vypíšeme vybranou volbu na obrazovku pro vizuální odezvu
                    //Console.WriteLine(klavesa.KeyChar);

                    if (klavesa.Key == ConsoleKey.A)
                    {
                        for (int i = 0; i < 3; i++)
                        {
                            // \r vrátí kurzor na začátek řádku, text přepisujeme
                            Console.Write("\rNabíjíme.  ");
                            Thread.Sleep(300);

                            Console.Write("\rNabíjíme.. ");
                            Thread.Sleep(300);

                            Console.Write("\rNabíjíme...");
                            Thread.Sleep(300);
                        }
                    }
                    else
                    {
                        hratHru = false;
                        Console.WriteLine("\nDíky za hru.");
                    }
                }
            }

        }


        static void UlozSkore(int skore)
        {
            // po hledání opravi pomocí gemini byla odstraněna podmínka aby skore bylo větší než 0, z nějakého důvodu to přeskočilo celý zápis skore
            // while (Console.KeyAvailable) { Console.ReadKey(true); }

            string jmeno = "";
            while (jmeno.Length != 3)
            {
                Console.Write("Zadej jmeno ve tvaru 3 pismen: ");
                jmeno = Console.ReadLine();

                if (jmeno == null) jmeno = "";
                jmeno = jmeno.Trim().ToUpper();

                if (jmeno.Length != 3)
                {
                    Console.WriteLine("Chyba: Jméno musí mít 3 znaky!");
                }
            }

            try
            {
                string hrac = $"{jmeno}|{skore}|({DateTime.Now:dd.MM.yyyy})";

                using (StreamWriter sw = new StreamWriter(SouborSkore, true))
                {
                    sw.WriteLine(hrac);
                    sw.Flush(); //zápis na disk
                }

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Skóre bylo úspěšně zapsáno do tabulky!");
                Console.ResetColor();
                Thread.Sleep(1500);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Nepodařilo se zapsat skóre: {ex.Message}");
                Thread.Sleep(2000);
            }
        }

        // Čtení Leaderboard
        static void Leaderboard()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=====================================");
            Console.WriteLine("===         Leaderboards          ===");
            Console.WriteLine("=====================================");
            Console.ResetColor();

            if (File.Exists(SouborSkore))
            {
                try
                {
                    using (StreamReader sr = new StreamReader(SouborSkore))
                    {
                        string radek;
                        // Čtení souboru řádek po řádku dokud nenarazí na konec(prázdná hodnota)
                        while ((radek = sr.ReadLine()) != null)
                        {
                            Console.WriteLine($"  {radek}");
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Chyba při čtení žebříčku: {ex.Message}");
                }
            }
            else
            {
                Console.WriteLine(" Tabulka je zatím prázdná. Buď první, kdo se zapíše!");
            }
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=====================================");
            Console.ResetColor();
        }

        static void Smrt()
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("     ███████████    █████████   ██████   █████   █████████  ███ ███ ███");
            Console.WriteLine("    ░░███░░░░░███  ███░░░░░███ ░░██████ ░░███   ███░░░░░███░███░███░███");
            Console.WriteLine("     ░███    ░███ ░███    ░███  ░███░███ ░███  ███     ░░░ ░███░███░███");
            Console.WriteLine("     ░██████████  ░███████████  ░███░░███░███ ░███         ░███░███░███");
            Console.WriteLine("     ░███░░░░░███ ░███░░░░░███  ░███ ░░██████ ░███    █████░███░███░███");
            Console.WriteLine("     ░███    ░███ ░███    ░███  ░███  ░░█████ ░░███  ░░███ ░░░ ░░░ ░░░ ");
            Console.WriteLine("     ███████████  █████   █████ █████  ░░█████ ░░█████████  ███ ███ ███");
            Console.WriteLine("    ░░░░░░░░░░░  ░░░░░   ░░░░░ ░░░░░    ░░░░░   ░░░░░░░░░  ░░░ ░░░ ░░░ ");
            Console.ResetColor();
            //https://patorjk.com/software/taag/#p=display&f=Graffiti&t=Type+Something+&x=none&v=4&h=4&w=80&we=false
            // prompt(gemini): jak by si udělal aby tu poslední zprávu náhodně vybralo z více možných zpráv
            string[] hlaskyPoSmrti = new string[]
    {
            "Dneska ti to nevyšlo.",
            "5 z 6 lidí tvrdí že hrát Ruskou ruletu je bezpečné.",
            "Příště si radši zahraj normální ruletu.",
            "Smutný konec. :(",
            "404: Life not found.",
            "Risk je zisk... v tvém případě čistá ztráta.",
            "Byl jsi blízko, příště to snad vyjde."
    };

            // 2. Výběr náhodného indexu z pole
            Random rnd = new Random();
            int nahodnyIndex = rnd.Next(0, hlaskyPoSmrti.Length);
            // 3. Výpis náhodné zprávy
            Console.WriteLine($"\n{hlaskyPoSmrti[nahodnyIndex]}");
        }
    }
}