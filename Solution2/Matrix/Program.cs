using System.Diagnostics;

public class MatrixSolver
{
    public static int[,] A;
    public static int n = 0;
    public static int maxSize = 0;
    public static long colcnt;
    public static void Main()
    {
        //var sizes = new List<int>{ 5, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 20};
        var sizes = new List<int>{6000, 8000, 10000, 12000, 14000, 16000, 18000, 20000, 22000, 24000, 26000};
        foreach(int size in sizes){
            A = GenerateMatrix(size);
            maxSize = 0;
            colcnt = 0;
            var timer = new Stopwatch();
            timer.Start();
            /*
            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    MaxSquareRec(i, j);
                }
            }
            */
            maxSize = MaxSquareDp(A);
            timer.Stop();
            TimeSpan timeTaken = timer.Elapsed;
            //Console.WriteLine("Size: " + size + " Time: " + timeTaken.ToString(@"ss\.ffff") + " Colcnt: " + colcnt);
            //Console.Write(timeTaken.ToString(@"ss\.ffff") + ", " );
            Console.Write(colcnt + ", " );
            //double teor = Math.Pow(size, 2);
            //Console.Write(teor + ", " );
            //Console.WriteLine("Didžiausias kvadratas: " + maxSize);
        }
    }
    public static int MaxSquareRec(int i, int j){
        // Baze: i arba j yra už ribų
        if (i < 0 || j < 0){                                                         // C1 | 1,X1[0,1] 
            colcnt += 2;
            return 0;     
        }
        colcnt += 1;
        if (i == 0 || j == 0)
        {
            colcnt += 3;
            maxSize = Math.Max(maxSize, 1);
            return 1;
        }
        colcnt += 1;                                                          // C2 | X1
        // Rekursyviai tikriname viršų, kairę, viršutinį kairį
        int up = MaxSquareRec(i - 1, j);                                            // T(n) | 1
        colcnt += 1;
        int left = MaxSquareRec(i, j - 1);                                          // T(n) | 1
        colcnt += 1;
        int diag = MaxSquareRec(i - 1, j - 1);                                      // T(n) | 1
        colcnt += 1;
        // Jei visi trys gretimi kvadratai yra sudaryti iš to paties skaičiaus kaip A[i,j]
        if (A[i, j] == A[i-1, j] && A[i, j] == A[i, j-1] && A[i, j] == A[i-1,j-1]){ // C3 | 1,X2[0,1]
            colcnt += 4;
            int size = 1 + Math.Min(Math.Min(up, left), diag);                      // C4 | X2
            maxSize = Math.Max(maxSize, size);                                      // C5 | X2
            return size;}                                                           // C6 | X2
        else{
            colcnt += 3;
            maxSize = Math.Max(maxSize, 1);                                         // C7 | X2-1
            return 1;}                                                              // C8 | X2-1
    }

    public static int MaxSquareDp(int[,] A){
        int n = A.GetLength(0);
        int[,] dp = new int[n, n];
        int maxSize = 1;
        colcnt += 3;
        for (int i = 0; i < n; i++){
            colcnt += 1;
            for (int j = 0; j < n; j++){
                colcnt += 1;
                // Pirmoje eilutėje arba stulpelyje kvadrato dydis yra 1
                if (i == 0 || j == 0){
                    colcnt += 2;
                    dp[i, j] = 1; }
                else if (A[i, j] == A[i - 1, j] && A[i, j] == A[i, j - 1] && A[i, j] == A[i - 1, j - 1]) {
                    colcnt += 2;
                    dp[i, j] = 1 + Math.Min(Math.Min(dp[i - 1, j], dp[i, j - 1]), dp[i - 1, j - 1]); }
                else{
                    colcnt += 1;
                    dp[i, j] = 1; }
                colcnt += 1;
                maxSize = Math.Max(maxSize, dp[i, j]); } }
            colcnt += 1;
        return maxSize;
    }

    public static int[,] GenerateMatrix(int n)
    {
        int[,] matrix = new int[n, n];
        int counter = 1;
        for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++)
                matrix[i, j] = counter++;
        return matrix;
    }
}