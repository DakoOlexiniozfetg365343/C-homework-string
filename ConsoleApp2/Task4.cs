public static class Task4
{
    public static void Run()
    {
        //Множення на число
        Random random = new Random();
        int[,] matrix =  new int[3, 3];
        for (int i = 0; i < matrix.GetLength(0); i++)
        {
            for (int j = 0; j < matrix.GetLength(1); j++)
            {
                matrix[i, j] = random.Next(1, 100);
            }
        }
        Console.WriteLine("Enter a number by which matrix will be multiplied: ");
        int k;
        int temp;
        while (!int.TryParse(Console.ReadLine(), out temp))
        {
            Console.WriteLine("Enter a valid number!!");
        }
        k = temp;
        for (int i = 0; i < matrix.GetLength(0); i++)
        {
            for (int j = 0; j < matrix.GetLength(1); j++)
            {
                matrix[i, j] *= k;
            }
        }
        
        //Додавання матриць
        int[,] matrix1 =  new int[3, 3];
        for (int i = 0; i < matrix1.GetLength(0); i++)
        {
            for (int j = 0; j < matrix1.GetLength(1); j++)
            {
                matrix1[i, j] = random.Next(1, 100);
            }
        }
        int[,] matrix2 =  new int[3, 3];
        for (int i = 0; i < matrix2.GetLength(0); i++)
        {
            for (int j = 0; j < matrix2.GetLength(1); j++)
            {
                matrix2[i, j] = random.Next(1, 100);
            }
        }
        int[,] matrix3 =  new int[3, 3];

        for (int i = 0; i < matrix1.GetLength(0); i++)
        {
            for (int j = 0; j < matrix1.GetLength(1); j++)
            {
                matrix3[i, j] =  matrix1[i, j] + matrix2[i,j];
            }
        }
        
        //Добуток матриць
        int[,] matrix4 =  new int[3, 3];
        for (int i = 0; i < matrix4.GetLength(0); i++)
        {
            for (int j = 0; j < matrix4.GetLength(1); j++)
            {
                matrix4[i, j] = random.Next(1, 100);
            }
        }
        int[,] matrix5 =  new int[3, 3];
        for (int i = 0; i < matrix5.GetLength(0); i++)
        {
            for (int j = 0; j < matrix5.GetLength(1); j++)
            {
                matrix5[i, j] = random.Next(1, 100);
            }
        }
        int[,] matrix6 =  new int[3, 3];

        for (int i = 0; i < matrix6.GetLength(0); i++)
        {
            for (int j = 0; j < matrix6.GetLength(1); j++)
            {
                matrix6[i, j] =  matrix4[i,0] * matrix5[0,j] +  matrix4[i,1] * matrix5[1,j] +   matrix4[i,2] * matrix5[2,j];
            }
        }
        
        
        
        
    }
}