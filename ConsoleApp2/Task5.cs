public static class Task5
{
    public static void Run()
    {
            Console.WriteLine("Enter an equation: ");
            string equation = Console.ReadLine();
            string[] input = equation.Split(' ');
            int firstNumber =  int.Parse(input[0]);
            int secondNumber = int.Parse(input[2]);
            int result;
            if (input[1] == "+")
            {
                result = firstNumber + secondNumber;
            }else if (input[1] == "-")
            {
                result = firstNumber - secondNumber;
            }
            else
            {
                Console.WriteLine("Sorry,my program doesn't work for this operation!");
                return;
            }
            Console.WriteLine($"Your result: {result}");
        
    }
}