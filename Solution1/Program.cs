using System;
using System.Collections.Generic;
using System.Linq;
using System.Diagnostics;
using System.Runtime.CompilerServices;

public class Program
{
    static List<int> bestBear1 = new List<int>();
    static List<int> bestBear2 = new List<int>();
    static int minDiff = int.MaxValue;
    static long colcnt;
    public static void Main(string[] args)
    {
        var sizes = new List<int> { 500, 100, 200, 300, 400, 500, 600, 700, 800, 900, 1000, 1100, 1200, 1300, 1400, 1500};
        foreach (int size in sizes)
        {
            colcnt = 0;
            var bear1 = new List<int>();
            var bear2 = new List<int>();
            var A = FillA(size);
            Console.WriteLine("Size: " + size + " Sum: " + A.Sum());

            var timer = new Stopwatch();
            timer.Start();
            //DivideRec(0, A, bear1, bear2);
            DivideDp(A, bear1, bear2);
            bestBear1 = new List<int>(bear1);
            bestBear2 = new List<int>(bear2);
            
            timer.Stop();

            TimeSpan timeTaken = timer.Elapsed;
            //Console.WriteLine("Size: " + size + "Columns: " + colcnt);
            //Console.WriteLine("Size: " + size + " Time: " + timeTaken.ToString(@"ss\.ffff"));

            if (size == 0)
            {
                Console.WriteLine("A: " + A.Sum() + " = " + string.Join(", ", A));
                Console.WriteLine("1 meškiukas: " + bestBear1.Sum() + " = " + string.Join(", ", bestBear1));
                Console.WriteLine("2 meškiukas: " + bestBear2.Sum() + " = " + string.Join(", ", bestBear2));
            }
        }
    }
    public static List<int> FillA(int n)
    {
        var A = new List<int>();
        for (int i = 0; i < n; i++)
        {
            int a = i + 1;
            A.Add(a);
        }
        return A;
    }
    public static void DivideRec(int i, List<int> A, List<int> bear1, List<int> bear2)
    {
        if (i == A.Count)
        {                          // C1 | 1, h1[0;1]
            int sum1 = bear1.Sum();                 // C2 | h1
            int sum2 = bear2.Sum();                 // C3 | h1
            int diff = Math.Abs(sum1 - sum2);       // C4 | h1
            colcnt += 4;
            if (diff < minDiff)
            {                    // C5 | h1, h2[0;1]
                minDiff = diff;                     // C6 | h1*h2
                bestBear1 = [.. bear1];             // C7 | h1*h2
                bestBear2 = [.. bear2];             // C8 | h1*h2
                colcnt += 3;
            }
            colcnt += 1;
            return;
        }                                // C9 | h1*h2
        colcnt += 1;
        // Priskirti puodynę pirmam meškiukui
        bear1.Add(A[i]);                            // C10 | 1
        DivideRec(i + 1, A, bear1, bear2);             // Tdiv(i+1) | 1
        bear1.RemoveAt(bear1.Count - 1);            // C11 | 1
        colcnt += 3;
        // Priskirti puodynę antram meškiukui
        bear2.Add(A[i]);                            // C12 | 1
        DivideRec(i + 1, A, bear1, bear2);             // Tdiv(i+1) | 1
        bear2.RemoveAt(bear2.Count - 1);            // C13 | 1
        colcnt += 3;
    }

    public static void DivideDp(List<int> A, List<int> bear1, List<int> bear2)
{
        int n = A.Count;                                    // C1 | 1
        int S = A.Sum();                                    // C2 | 1
        int half = S / 2;                                   // C3 | 1
        // Dinaminio programavimo lentelė:
        bool[,] dp = new bool[n + 1, half + 1];             // C4 | 1
        dp[0, 0] = true;                                    // C5 | 1
        colcnt += 5;
        // Užpildome DP lentelę
        for (int i = 1; i <= n; i++){                       // C6 | n
            for (int s = 0; s <= half; s++){                // C7 | n*(S/2)
                // Paliekame puodynę (neįtraukiame į sumą)
                dp[i, s] = dp[i - 1, s];                    // C8 | n*(S/2)
                colcnt += 3;
                // Įtraukiame puodynę, jei įmanoma
                if (s >= A[i - 1]){                          // C9 | n*(S/2), x1[0,1] 
                    dp[i, s] |= dp[i - 1, s - A[i - 1]];    // C10 | n*(S/2)*x1  
                    colcnt += 1;
                }
            }
            colcnt +=2;
        }
        // Ieškome didžiausios sumos <= half, kurią galima sudaryti
        int bestSum = 0;                                    // C11 | 1 
        colcnt += 1;
        for (int s = half; s >= 0; s--){                    // C12 | S/2+1
            colcnt += 2;
            if (dp[n, s]){                                  // C13 | (S/2), x2[0,1]
                colcnt += 2;
                bestSum = s;                                // C14 | (S/2)*x2
                break;}                                     // C15 | (S/2)*x2
        }
        bear1.Clear();                                      
        bear2.Clear();  
        // Rekonstruojame sprendimą: kurios puodynės pateko į bear1
        int remaining = bestSum;                            // C16 | 1 
        colcnt += 3;                                     
        for (int i = n; i >= 1; i--){                       // C17 | n
            colcnt += 2;
            if (remaining >= A[i - 1] && dp[i - 1, remaining - A[i - 1]]){  // C18 | n, x3[0,1] 
                colcnt += 2;
                bear1.Add(A[i - 1]);                        // C19 | n*x3
                remaining -= A[i - 1];}                     // C20 | n*x3
            else{                                           
                colcnt += 1;
                bear2.Add(A[i - 1]);}                       // C21 | n*(x3-1) 
        }
    }
}
