public static class Task1
{
    public static void Run()
    {
        float[] A = new float[5];
        float[,] B = new float[3, 4];
        Random rand = new Random();
        for (int i = 0; i < B.GetLength(0); i++)
        {
            for (int j = 0; j < B.GetLength(1); j++)
            {
                B[i, j] = rand.Next(1,100);
            }
        }
        Console.WriteLine("Enter 5 numbers for an array: ");
        for (int i = 0; i < 5; i++)
        {
            float temp;
            while (!float.TryParse(Console.ReadLine(), out temp))
            {
                Console.WriteLine("Invalid input,try again: ");
            }
            A[i] = temp;
        }

        float aMaximum = A[0];
        float aMinimum = A[0];
        float aTotalAmount = 0;
        float aTotalProduct = 1;
        float aSumOfEven = 0;
        for (int i = 0; i < A.Length; i++)
        {
            if (A[i] > aMaximum) { aMaximum = A[i]; }
            if (A[i] < aMinimum){aMinimum = A[i];}
            if(A[i] % 2 == 0){aSumOfEven += A[i];}
            aTotalAmount += A[i];
            aTotalProduct *= A[i];
            Console.Write(A[i] + " ");
        }
        Console.WriteLine();
        float bMaximum = B[0, 0];
        float bMinimum = B[0, 0];
        float bTotalAmount = 0;
        float bTotalProduct = 1;
        float bSumOfOddColumns = 0;
        for (int i = 0; i < B.GetLength(0); i++)
        {
            for (int j = 0; j < B.GetLength(1); j++)
            {
                if(B[i, j] > bMaximum) { bMaximum = B[i, j]; }
                if (B[i, j] < bMinimum) { bMinimum = B[i, j]; }
                if(j % 2 != 0){bSumOfOddColumns += B[i, j];}
                bTotalAmount += B[i, j];
                bTotalProduct *= B[i, j];
                
                Console.Write(B[i, j] + " ");
            }
            Console.WriteLine();
        }
        
        Console.WriteLine("All information about A array: ");
        Console.WriteLine($"Maximum: {aMaximum}");
        Console.WriteLine($"Minimum: {aMinimum}");
        Console.WriteLine($"Sum: {aTotalAmount}");
        Console.WriteLine($"Product: {aTotalProduct}");
        Console.WriteLine($"Even sum: {aSumOfEven}"); 
        
        Console.WriteLine("All information about B array: ");
        Console.WriteLine($"Maximum: {bMaximum}");
        Console.WriteLine($"Minimum: {bMinimum}");
        Console.WriteLine($"Sum: {bTotalAmount}");
        Console.WriteLine($"Product: {bTotalProduct}");
        Console.WriteLine($"SumOfOddColumns: {bSumOfOddColumns}");
    }
}