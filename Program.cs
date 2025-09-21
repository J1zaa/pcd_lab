using System;
using System.Threading;

class Program
{
    private static readonly object sync = new object();

    private static int calcDone = 0;

    private static bool canT1 = false, canT2 = false, canT3 = false, canT4 = false;

    static void Main()
    {
        long sumTh1 = 0, sumTh2 = 0;

        Thread th1 = new Thread(() =>
        {
            var nums = BuildRange(19, 119);
            var odds = TakeOddPositions(nums);
            sumTh1 = SumOfPairProductsFromStart(odds);
            Console.WriteLine($"Th1: Suma produselor (start, [19,119]) = {sumTh1}");

            lock (sync)
            {
                calcDone++;
                if (calcDone == 4)
                {
                    canT1 = true;
                    Monitor.PulseAll(sync);
                }
                else
                {

                    while (calcDone < 4)
                        Monitor.Wait(sync);
                }
                while (!canT1)
                    Monitor.Wait(sync);

                PrintSlow("Prenume: Maxim", 100);

                canT2 = true;
                Monitor.PulseAll(sync);
            }
        });

        Thread th2 = new Thread(() =>
        {
            var nums = BuildRange(6, 106);
            var odds = TakeOddPositions(nums);
            sumTh2 = SumOfPairProductsFromEnd(odds);
            Console.WriteLine($"Th2: Suma produselor (sfarsit, [6,106]) = {sumTh2}");

            lock (sync)
            {
                calcDone++;
                if (calcDone == 4)
                {
                    canT1 = true;
                    Monitor.PulseAll(sync);
                }
                else
                {
                    while (calcDone < 4)
                        Monitor.Wait(sync);
                }

                while (!canT2)
                    Monitor.Wait(sync);

                PrintSlow("Nume: Sasco", 100);
                canT3 = true;
                Monitor.PulseAll(sync);
            }
        });

        Thread th3 = new Thread(() =>
        {
            var nums = BuildRange(654, 1278);
            var nr = IterateArray(nums);
            Console.WriteLine($"Th3: Parcurs de la inceput [654,1278], total {nr} elemente");

            lock (sync)
            {
                calcDone++;
                if (calcDone == 4)
                {
                    canT1 = true;
                    Monitor.PulseAll(sync);
                }
                else
                {
                    while (calcDone < 4)
                        Monitor.Wait(sync);
                }

                while (!canT3)
                    Monitor.Wait(sync);

                PrintSlow("Disciplina: Programarea concurenta", 100);

                canT4 = true;
                Monitor.PulseAll(sync);
            }
        });

        Thread th4 = new Thread(() =>
        {
            var nums = BuildRange(123, 908);
            var nr = IterateArray(nums);
            Console.WriteLine($"Th4: Parcurs de la sfarsit [123,908], total {nr} elemente");

            lock (sync)
            {
                calcDone++;
                if (calcDone == 4)
                {
                    canT1 = true;
                    Monitor.PulseAll(sync);
                }
                else
                {
                    while (calcDone < 4)
                        Monitor.Wait(sync);
                }

                while (!canT4)
                    Monitor.Wait(sync);

                PrintSlow("Grupa: CR-221FR", 100);

                Monitor.PulseAll(sync);
            }
        });

        th1.Start();
        th2.Start();
        th3.Start();
        th4.Start();

        th1.Join();
        th2.Join();
        th3.Join();
        th4.Join();

        Console.WriteLine($"Rezumat: Th1={sumTh1}, Th2={sumTh2}");
    }

    static int[] BuildRange(int start, int end)
    {
        int len = end - start;
        var a = new int[len];
        for (int i = 0; i < len; i++) a[i] = start + i;
        return a;
    }

    static int[] TakeOddPositions(int[] src)
    {
        int cnt = (src.Length) / 2;
        var v = new int[cnt];
        int j = 0;
        for (int i = 1; i < src.Length; i += 2)
            v[j++] = src[i];
        return v;
    }

    static long SumOfPairProductsFromStart(int[] v)
    {
        long s = 0;
        for (int i = 0; i < v.Length; i += 2)
            s += (long)v[i] * v[i + 1];
        return s;
    }

    static long SumOfPairProductsFromEnd(int[] v)
    {
        long s = 0;
        for (int i = v.Length - 1; i - 1 >= 0; i -= 2)
            s += (long)v[i] * v[i - 1];
        return s;
    }

    static int IterateArray(int[] v)
    {
        int nr = 0;
        for (int i = 0; i < v.Length; i++)
            nr += 1;
        return nr;
    }

    static void PrintSlow(string text, int delayMs)
    {
        foreach (char c in text)
        {
            Console.Write(c);
            Thread.Sleep(delayMs);
        }
        Console.WriteLine();
    }
}
