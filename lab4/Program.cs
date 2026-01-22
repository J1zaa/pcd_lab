using System;
using System.Collections.Generic;
using System.Threading;

class ProducerConsumer
{
    private static readonly object _lock = new object();
    private static List<int> depot = new List<int>();
    private static readonly int depotCapacity = 7;
    private static readonly int numProducatori = 2;
    private static readonly int numConsumatori = 4;
    private static readonly int obiectePerConsumator = 4;
    private static int[] obiecteConsumate = new int[numConsumatori];
    private static bool totiIndestulati = false;
    private static Random rand = new Random();

    static void Main()
    {
        Thread[] producatori = new Thread[numProducatori];
        Thread[] consumatori = new Thread[numConsumatori];

        for (int i = 0; i < numProducatori; i++)
        {
            int id = i;
            producatori[i] = new Thread(() => Producator(id));
            producatori[i].Start();
        }

        for (int i = 0; i < numConsumatori; i++)
        {
            int id = i;
            consumatori[i] = new Thread(() => Consumator(id));
            consumatori[i].Start();
        }

        foreach (var t in consumatori) t.Join();
        totiIndestulati = true;

        foreach (var t in producatori) t.Join();

        Console.WriteLine("Toti consumatorii au primit cele 4 obiecte fiecare.");
    }

    static void Producator(int id)
    {
        while (!totiIndestulati)
        {
            lock (_lock)
            {
                while (depot.Count >= depotCapacity && !totiIndestulati)
                {
                    Console.WriteLine($"Producator {id + 1}: Depozitul e plin ({depot.Count}/{depotCapacity}). Aștept...");
                    Monitor.Wait(_lock);
                }

                if (totiIndestulati) return;

                for (int j = 0; j < 2; j++)
                {
                    int obiect = rand.Next(1, 50) * 2 + 1;
                    depot.Add(obiect);
                    Console.WriteLine($"Producator {id + 1}: A produs obiectul {obiect}. Depozit: {depot.Count}/{depotCapacity}");
                }

                Monitor.PulseAll(_lock);
            }

            Thread.Sleep(rand.Next(500, 1500));
        }
    }

    static void Consumator(int id)
    {
        while (obiecteConsumate[id] < obiectePerConsumator)
        {
            lock (_lock)
            {
                while (depot.Count == 0 && !totiIndestulati)
                {
                    Console.WriteLine($"Consumator {id + 1}: Depozitul e gol. Astept...");
                    Monitor.Wait(_lock);
                }

                if (depot.Count > 0)
                {
                    int obiect = depot[0];
                    depot.RemoveAt(0);
                    obiecteConsumate[id]++;
                    Console.WriteLine($"Consumator {id + 1}: A consumat obiectul {obiect}. Total consumate: {obiecteConsumate[id]}/{obiectePerConsumator}. Depozit: {depot.Count}/{depotCapacity}");

                    totiIndestulati = true;
                    foreach (var cnt in obiecteConsumate)
                    {
                        if (cnt < obiectePerConsumator) totiIndestulati = false;
                    }

                    Monitor.PulseAll(_lock);
                }
            }

            Thread.Sleep(rand.Next(1000, 2000));
        }
    }
}