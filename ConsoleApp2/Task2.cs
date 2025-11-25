public static class Task2
{
    public static void Run()
    {
        Random random = new Random();
        int[,] matrix = new int[5, 5];
        for (int i = 0; i < matrix.GetLength(0); i++)
        {
            for (int j = 0; j < matrix.GetLength(1); j++)
            {
                matrix[i, j] = random.Next(-100, 100);
            }
        }
        int matrixMaximum = matrix[0, 0];
        int maximumI = 0;
        int maximumJ = 0;
        int matrixMinimum = matrix[0, 0];
        int minimumI = 0;
        int minimumJ = 0;
        for (int i = 0; i < matrix.GetLength(0); i++)
        {
            for (int j = 0; j < matrix.GetLength(1); j++)
            {
                if (matrix[i, j] > matrixMaximum)
                {
                    matrixMaximum = matrix[i, j];
                    maximumI = i;
                    maximumJ = j;
                }

                if (matrix[i, j] < matrixMinimum)
                {
                    matrixMinimum = matrix[i, j];
                    minimumI = i;
                    minimumJ = j;
                }
            }
        }
        int maxIndex = maximumI * 5 + maximumJ;
        int minIndex = minimumI * 5 + minimumJ;
        int start = Math.Min(minIndex, maxIndex) + 1;
        int end = Math.Max(minIndex, maxIndex) - 1;
        int sumBetween = 0;
        for (int i = 0; i < 5; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                int index = i * 5 + j;
                if (index >= start && index <= end)
                {
                    sumBetween += matrix[i, j];
                }
            }
        } 

        
        


    }
}