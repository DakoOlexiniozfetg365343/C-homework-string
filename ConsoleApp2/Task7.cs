public static class Task7
{
    public static void Run()
    {
        Console.WriteLine("Enter your text: ");
        string text = Console.ReadLine();
        Console.WriteLine("Enter an unacceptable word: ");
        string unacceptableWord = Console.ReadLine();
        string replacer = new string('*',unacceptableWord.Length);
        string newString = text.Replace(unacceptableWord,replacer );
        Console.WriteLine($"Your updated text: \n {newString}");
    }
}