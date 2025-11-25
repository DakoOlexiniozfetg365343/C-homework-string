public static class Task3
{
    public static void Run()
    {
        string CaesarEncrypt(string text, int shift)
        {
            string result = "";

            foreach (char c in text)
            {
                if (char.IsLetter(c))
                {
                    char baseChar = char.IsUpper(c) ? 'A' : 'a';
                    char shifted = (char)((c - baseChar + shift) % 26 + baseChar);
                    result += shifted;
                }
                else
                {
                    result += c;
                }
            }

            return result;
        }

        string CaesarDecrypt(string text, int shift)
        {
            return CaesarEncrypt(text, 26 - (shift % 26));
        }
        
        Console.Write("Enter text: ");
        string text = Console.ReadLine();

        Console.Write("Enter shift: ");
        int shift;
        string input = Console.ReadLine();
        while (!int.TryParse(input, out shift))
        {
            Console.WriteLine("Invalid input! Please enter a valid integer.");
            Console.Write("Enter a number: ");
            input = Console.ReadLine();
        }

        string encrypted = CaesarEncrypt(text, shift);
        Console.WriteLine("Encrypted: " + encrypted);

        string decrypted = CaesarDecrypt(encrypted, shift);
        Console.WriteLine("Decrypted: " + decrypted);

    }
}