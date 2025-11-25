public static class Task8
{
    public static void Run(string[] args)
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
        
        string text = args[0];
        int shift = int.Parse(args[1]);
        
        string encrypted = CaesarEncrypt(text, shift);
        Console.WriteLine("Encrypted: " + encrypted);

        string decrypted = CaesarDecrypt(encrypted, shift);
        Console.WriteLine("Decrypted: " + decrypted);

    }
}