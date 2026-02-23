using System.Runtime.Intrinsics.X86;
using System.Security.Cryptography;

internal class Program
{

    private static void Main(string[] arg)
    {
        char L = '\0';
        char U = '\0';
        char A = '\0';
        int N = '\0';
        Console.WriteLine("Random Hash Generator Generates a random hash based on characters you put in,\nNot all hashes will be the same based on the characters inputted. \nPlease input a string you wish to hash.");
        string hashinput = Console.ReadLine();
        Console.WriteLine("Please enter a number to make the hash longer or shorter.");
        string l = Console.ReadLine();
        if (int.TryParse(l, out int hashlength))
        {


    


        Console.WriteLine($"Generated Hash from {hashinput}");
        Random random = new Random();
        int length = 0;
        const string chars = ("$#@!%^&*()_+{}|:>?<~,./';[]*-+");
        while (length < hashlength)
        {
            

            L = (char)random.Next('a', 'z' + 1);
            U = (char)random.Next('A', 'Z' + 1);
            A = (char)random.Next('0', '9' + 1);
            N = chars[random.Next(chars.Length)];
            Console.Write($"{L}{U}{A}{N}");
            length++;    
        }
        }
        else
        {
            Console.WriteLine("Invalid input. Please enter a valid integer.");
        }
    }
}