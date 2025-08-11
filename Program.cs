using System;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace Mozart
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string baseFolder = @"C:\Users\HFGF\Downloads\mozart\mozart";

            if (!Directory.Exists(baseFolder))
            {
                Console.WriteLine("Basemappen findes ikke: " + baseFolder);
                return;
            }

            // Find alle undermapper (instrumenter)
            string[] instrumentFolders = Directory.GetDirectories(baseFolder);

            if (instrumentFolders.Length == 0)
            {
                Console.WriteLine("Ingen instrumentmapper fundet i: " + baseFolder);
                return;
            }

            // 📜 Vis menu
            Console.WriteLine("Vælg et instrument:");
            for (int i = 0; i < instrumentFolders.Length; i++)
            {
                Console.WriteLine($"{i + 1}: {Path.GetFileName(instrumentFolders[i])}");
            }

            // ⌨ Brugerinput
            Console.Write($"Indtast et tal (1-{instrumentFolders.Length}): ");
            if (!int.TryParse(Console.ReadLine(), out int choice) || choice < 1 || choice > instrumentFolders.Length)
            {
                Console.WriteLine("Ugyldigt valg.");
                return;
            }

            string chosenFolder = instrumentFolders[choice - 1];
            string chosenName = Path.GetFileName(chosenFolder);

            Console.WriteLine($"🎼 Du valgte: {chosenName}");

            // Find musikfiler
            var files = Directory.GetFiles(chosenFolder, "*.mp3")
                        .Concat(Directory.GetFiles(chosenFolder, "*.wav"))
                        .ToArray();

            if (files.Length == 0)
            {
                Console.WriteLine("Ingen musikfiler fundet i denne mappe.");
                return;
            }

            // 📜 Vis sange
            Console.WriteLine("Sangliste:");
            for (int i = 0; i < files.Length; i++)
            {
                Console.WriteLine($"{i + 1}: {Path.GetFileNameWithoutExtension(files[i])}");
            }

            // Vælg sang
            Console.Write($"Vælg nummer (1-{files.Length}), 'r' for tilfældig eller 't' for 272-sidet terning: ");
            string sel = Console.ReadLine() ?? "";

            int index;
            if (sel.Equals("r", StringComparison.OrdinalIgnoreCase))
            {
                var rnd = new Random();
                index = rnd.Next(files.Length);
            }
            else if (sel.Equals("t", StringComparison.OrdinalIgnoreCase))
            {
                var rnd = new Random();
                int roll = rnd.Next(1, 273); // 1–272
                Console.WriteLine($"🎲 Du slog: {roll}");
                index = (roll - 1) % files.Length; // Modulo hvis roll > antal filer
            }
            else if (!int.TryParse(sel, out int chosenIndex) || chosenIndex < 1 || chosenIndex > files.Length)
            {
                Console.WriteLine("Ugyldigt valg.");
                return;
            }
            else
            {
                index = chosenIndex - 1;
            }

            string target = files[index];
            Console.WriteLine($"🎵 Afspiller: {Path.GetFileName(target)}");

            try
            {
                Process.Start(new ProcessStartInfo(target) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                Console.WriteLine("Fejl ved åbning af fil: " + ex.Message);
            }
        }
    }
}
