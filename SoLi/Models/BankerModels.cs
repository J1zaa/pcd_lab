using System;
using System.Collections.Generic;
using System.Text;

namespace SoLi.Models
{
    public abstract class BankerBase
    {
        public const int ProcessCount = 7;  // X = 7
        public const int ResourceCount = 10; // Y = 10

        // Matricea Allocation - resurse alocate fiecărui proces
        public int[,] Allocation { get; protected set; }

        // Matricea Max - cererea maximă a fiecărui proces
        public int[,] Max { get; protected set; }

        // Matricea Need = Max - Allocation
        public int[,] Need { get; protected set; }

        // Vectorul Available - resurse disponibile
        public int[] Available { get; protected set; }

        protected BankerBase()
        {
            Allocation = new int[ProcessCount, ResourceCount];
            Max = new int[ProcessCount, ResourceCount];
            Need = new int[ProcessCount, ResourceCount];
            Available = new int[ResourceCount];
        }


        protected void CalculateNeed()
        {
            for (int i = 0; i < ProcessCount; i++)
            {
                for (int j = 0; j < ResourceCount; j++)
                {
                    Need[i, j] = Max[i, j] - Allocation[i, j];
                }
            }
        }

        public (bool IsSafe, List<int> SafeSequence, List<string> Steps) CheckSafety()
        {
            var steps = new List<string>();
            var work = new int[ResourceCount];
            var finish = new bool[ProcessCount];
            var safeSequence = new List<int>();

            Array.Copy(Available, work, ResourceCount);

            steps.Add($"Inițializare: Work = [{string.Join(", ", work)}]");

            int count = 0;
            while (count < ProcessCount)
            {
                bool found = false;

                for (int i = 0; i < ProcessCount; i++)
                {
                    if (!finish[i])
                    {
                        bool canAllocate = true;
                        for (int j = 0; j < ResourceCount; j++)
                        {
                            if (Need[i, j] > work[j])
                            {
                                canAllocate = false;
                                break;
                            }
                        }

                        if (canAllocate)
                        {
                            steps.Add($"P{i}: Need[{i}] <= Work → poate fi executat");
                            
                            for (int j = 0; j < ResourceCount; j++)
                            {
                                work[j] += Allocation[i, j];
                            }

                            steps.Add($"P{i} terminat. Work = [{string.Join(", ", work)}]");

                            finish[i] = true;
                            safeSequence.Add(i);
                            found = true;
                            count++;
                        }
                    }
                }

                if (!found)
                {
                    steps.Add("Nu s-a găsit niciun proces care poate fi executat!");
                    break;
                }
            }

            bool isSafe = count == ProcessCount;
            
            if (isSafe)
            {
                steps.Add($"STARE SIGURĂ! Secvența: <{string.Join(", ", safeSequence.ConvertAll(p => $"P{p}"))}>");
            }
            else
            {
                steps.Add("STARE NESIGURĂ! Sistemul este în deadlock!");
            }

            return (isSafe, safeSequence, steps);
        }


        public string GetMatricesAsString()
        {
            var sb = new StringBuilder();

            sb.AppendLine("=== ALLOCATION ===");
            sb.AppendLine(FormatMatrix(Allocation));

            sb.AppendLine("=== MAX ===");
            sb.AppendLine(FormatMatrix(Max));

            sb.AppendLine("=== NEED ===");
            sb.AppendLine(FormatMatrix(Need));

            sb.AppendLine("=== AVAILABLE ===");
            sb.AppendLine($"[{string.Join(", ", Available)}]");

            return sb.ToString();
        }

        private string FormatMatrix(int[,] matrix)
        {
            var sb = new StringBuilder();
            for (int i = 0; i < ProcessCount; i++)
            {
                sb.Append($"P{i}: [");
                for (int j = 0; j < ResourceCount; j++)
                {
                    sb.Append(matrix[i, j]);
                    if (j < ResourceCount - 1) sb.Append(", ");
                }
                sb.AppendLine("]");
            }
            return sb.ToString();
        }
    }


    public class StableState : BankerBase
    {
        public StableState()
        {
            InitializeStableMatrices();
            CalculateNeed();
        }

        private void InitializeStableMatrices()
        {
            Available = new int[] { 3, 3, 2, 2, 4, 3, 2, 3, 4, 2 };

            int[,] allocation = {
                { 0, 1, 0, 0, 1, 0, 0, 1, 0, 0 },  // P0
                { 2, 0, 0, 1, 0, 1, 0, 0, 1, 0 },  // P1
                { 3, 0, 2, 0, 0, 0, 1, 0, 0, 1 },  // P2
                { 2, 1, 1, 0, 1, 0, 0, 0, 1, 0 },  // P3
                { 0, 0, 2, 1, 0, 0, 1, 0, 0, 1 },  // P4
                { 1, 0, 0, 0, 1, 1, 0, 1, 0, 0 },  // P5
                { 0, 1, 0, 1, 0, 0, 1, 0, 1, 0 }   // P6
            };

            int[,] max = {
                { 1, 2, 1, 1, 2, 1, 1, 2, 1, 1 },  // P0
                { 3, 2, 1, 2, 1, 2, 1, 1, 2, 1 },  // P1
                { 4, 1, 3, 1, 1, 1, 2, 1, 1, 2 },  // P2
                { 3, 2, 2, 1, 2, 1, 1, 1, 2, 1 },  // P3
                { 1, 1, 3, 2, 1, 1, 2, 1, 1, 2 },  // P4
                { 2, 1, 1, 1, 2, 2, 1, 2, 1, 1 },  // P5
                { 1, 2, 1, 2, 1, 1, 2, 1, 2, 1 }   // P6
            };

            for (int i = 0; i < ProcessCount; i++)
            {
                for (int j = 0; j < ResourceCount; j++)
                {
                    Allocation[i, j] = allocation[i, j];
                    Max[i, j] = max[i, j];
                }
            }
        }


        public static (bool Passed, string Message) RunTest()
        {
            var state = new StableState();
            var (isSafe, sequence, steps) = state.CheckSafety();

            var sb = new StringBuilder();
            sb.AppendLine("=== TEST STABLE STATE ===");
            sb.AppendLine(state.GetMatricesAsString());
            sb.AppendLine("Pași algoritm:");
            foreach (var step in steps)
            {
                sb.AppendLine($"  {step}");
            }

            if (isSafe)
            {
                sb.AppendLine($"\n✓ TEST PASSED: Starea este SIGURĂ");
                sb.AppendLine($"Secvența safe: <{string.Join(", ", sequence.ConvertAll(p => $"P{p}"))}>");
                return (true, sb.ToString());
            }
            else
            {
                sb.AppendLine($"\n✗ TEST FAILED: Starea ar trebui să fie sigură!");
                return (false, sb.ToString());
            }
        }
    }

    public class UnstableState : BankerBase
    {
        public UnstableState()
        {
            InitializeUnstableMatrices();
            CalculateNeed();
        }

        private void InitializeUnstableMatrices()
        {
            Available = new int[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };

            int[,] allocation = {
                { 2, 2, 2, 2, 2, 2, 2, 2, 2, 2 },  // P0
                { 2, 2, 2, 2, 2, 2, 2, 2, 2, 2 },  // P1
                { 2, 2, 2, 2, 2, 2, 2, 2, 2, 2 },  // P2
                { 2, 2, 2, 2, 2, 2, 2, 2, 2, 2 },  // P3
                { 2, 2, 2, 2, 2, 2, 2, 2, 2, 2 },  // P4
                { 2, 2, 2, 2, 2, 2, 2, 2, 2, 2 },  // P5
                { 2, 2, 2, 2, 2, 2, 2, 2, 2, 2 }   // P6
            };

            int[,] max = {
                { 5, 5, 5, 5, 5, 5, 5, 5, 5, 5 },  // P0
                { 5, 5, 5, 5, 5, 5, 5, 5, 5, 5 },  // P1
                { 5, 5, 5, 5, 5, 5, 5, 5, 5, 5 },  // P2
                { 5, 5, 5, 5, 5, 5, 5, 5, 5, 5 },  // P3
                { 5, 5, 5, 5, 5, 5, 5, 5, 5, 5 },  // P4
                { 5, 5, 5, 5, 5, 5, 5, 5, 5, 5 },  // P5
                { 5, 5, 5, 5, 5, 5, 5, 5, 5, 5 }   // P6
            };

            for (int i = 0; i < ProcessCount; i++)
            {
                for (int j = 0; j < ResourceCount; j++)
                {
                    Allocation[i, j] = allocation[i, j];
                    Max[i, j] = max[i, j];
                }
            }
        }
        public static (bool Passed, string Message) RunTest()
        {
            var state = new UnstableState();
            var (isSafe, sequence, steps) = state.CheckSafety();

            var sb = new StringBuilder();
            sb.AppendLine("=== TEST UNSTABLE STATE ===");
            sb.AppendLine(state.GetMatricesAsString());
            sb.AppendLine("Pași algoritm:");
            foreach (var step in steps)
            {
                sb.AppendLine($"  {step}");
            }

            if (!isSafe)
            {
                sb.AppendLine($"\n✓ TEST PASSED: Starea este NESIGURĂ (deadlock)");
                return (true, sb.ToString());
            }
            else
            {
                sb.AppendLine($"\n✗ TEST FAILED: Starea ar trebui să fie nesigură!");
                return (false, sb.ToString());
            }
        }
    }
}
