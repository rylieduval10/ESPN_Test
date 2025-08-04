using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("ESPN Cookie Extractor");
        Console.WriteLine("====================");
        
        Console.Write("Enter ESPN username (email): ");
        string username = Console.ReadLine() ?? "";
        
        if (string.IsNullOrWhiteSpace(username))
        {
            Console.WriteLine("Username cannot be empty.");
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
            return;
        }

        Console.Write("Enter ESPN password: ");
        string password = ReadPassword(); // hide the password
        
        if (string.IsNullOrWhiteSpace(password))
        {
            Console.WriteLine("Password cannot be empty.");
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
            return;
        }

        string? swid = null;
        string? s2 = null;

        Console.WriteLine("\nStarting login process...");
        Console.WriteLine("Note: If two-factor authentication is required, you'll be prompted for the verification code.");

        var lib = new ESPNLib();
        bool success = lib.FillESPNSWID(username, password, ref swid, ref s2);

        Console.WriteLine("\n" + new string('=', 50));
        
        if (success)
        {
            Console.WriteLine("SUCCESS! Cookies extracted successfully:");
            Console.WriteLine($"SWID: {swid}");
            Console.WriteLine($"ESPN_S2: {s2}");
        }
        else
        {
            Console.WriteLine("FAILED to retrieve cookies.");
        }
        
        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }

    static string ReadPassword()
    {
        string pass = "";
        ConsoleKeyInfo key;
        do
        {
            key = Console.ReadKey(intercept: true);
            if (key.Key != ConsoleKey.Backspace && key.Key != ConsoleKey.Enter)
            {
                pass += key.KeyChar;
                Console.Write("*");
            }
            else if (key.Key == ConsoleKey.Backspace && pass.Length > 0)
            {
                pass = pass[0..^1];
                Console.Write("\b \b");
            }
        } while (key.Key != ConsoleKey.Enter);
        Console.WriteLine();
        return pass;
    }
}