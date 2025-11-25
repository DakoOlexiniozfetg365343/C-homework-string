public static class Task6
{
    public static void Run()
    {
        Console.WriteLine("Enter your text: ");
        string text = Console.ReadLine();
        char[] editText = text.ToCharArray();
        for (int i = 0; i < text.Length; i++)
        {
            if (i > 0 && text[i - 1] == '.' && text[i] != ' ' || (i == 0 && text[i] != ' '))
            {
                editText[i] = char.ToUpper(text[i]);
            }else
            {
                editText[i] = text[i];
            }
        }
        string result = new string(editText);
        Console.WriteLine($"Your updated text:\n {result}");
    }
}