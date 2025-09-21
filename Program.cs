class Program
{
    static void Main()
    {
        int n = 100;
        int[] mas = new int[n];
        var rnd = new Random();

        for (int i = 0; i < n; i++)
            mas[i] = rnd.Next(1, 101);

        long sumStart = default;
        long sumEnd = default;

        Thread th1 = new Thread(() =>
        {
            for (int i = 1; i < mas.Length; i += 4)
            {
                int idx1 = i;
                int idx2 = i + 2;
                int prod = mas[idx1] * mas[idx2];
                sumStart += prod;
                Console.WriteLine($"Th1: perechea [{idx1},{idx2}] => {mas[idx1]}*{mas[idx2]} = {prod}, suma = {sumStart}");
            }
        });

        Thread th2 = new Thread(() =>
        {
            for (int i = mas.Length - 1; i > 0; i -= 4)
            {
                int idx1 = i;
                int idx2 = i - 2;
                int prod = mas[idx1] * mas[idx2];
                sumEnd += prod;
                Console.WriteLine($"Th2: perechea [{idx1},{idx2}] => {mas[idx1]}*{mas[idx2]} = {prod}, suma = {sumEnd}");
            }
        });

        th1.Start();
        th2.Start();
        th1.Join();
        th2.Join();

        Console.WriteLine();
        Console.WriteLine($"Rezultat Th1 (din început): {sumStart}");
        Console.WriteLine($"Rezultat Th2 (din sfarsit): {sumEnd}");
        Console.WriteLine();

        string studentInfo = "Student: Sasco Maxim, Grupa CR-221FR, Laborator: Fire de executie";
        foreach (char c in studentInfo)
        {
            Console.Write(c);
            Thread.Sleep(100);
        }
        Console.WriteLine();
    }
}
