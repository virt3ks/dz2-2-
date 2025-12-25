using System;
using System.Diagnostics;
using System.Threading;

class Program
{
    static void Main(string[] args)
    {
        if (args.Length > 0 && args[0] == "child")
        {
            RunAsChild();
            return;
        }

        RunAsParent();
    }

    static void RunAsParent()
    {
        Console.WriteLine("Батьківський процес запущено.");
        Console.WriteLine("1 - Чекати завершення дочірнього процесу");
        Console.WriteLine("2 - Примусово завершити дочірній процес");
        Console.Write("Ваш вибір: ");
        string choice = Console.ReadLine();

        string exePath = Process.GetCurrentProcess().MainModule.FileName;

        ProcessStartInfo psi = new ProcessStartInfo
        {
            FileName = exePath,
            Arguments = "child",
            UseShellExecute = false
        };

        Process child = Process.Start(psi);

        if (choice == "1")
        {
            Console.WriteLine("Очікуємо завершення дочірнього процесу...");
            child.WaitForExit();

            Console.WriteLine($"Дочірній процес завершився з кодом: {child.ExitCode}");
        }
        else if (choice == "2")
        {
            Console.WriteLine("Дочірній процес працює 3 секунди...");
            Thread.Sleep(3000);

            if (!child.HasExited)
            {
                child.Kill();   
                Console.WriteLine("Дочірній процес було примусово завершено.");
            }
        }
        else
        {
            Console.WriteLine("Невірний вибір.");
        }

        Console.WriteLine("Натисніть Enter для виходу...");
        Console.ReadLine();
    }

    static void RunAsChild()
    {
        Console.WriteLine("Дочірній процес запущено.");
        Console.WriteLine("Працюю 10 секунд...");

        for (int i = 1; i <= 10; i++)
        {
            Console.WriteLine(i);
            Thread.Sleep(1000);
        }

        Console.WriteLine("Дочірній процес завершився сам з кодом 4");
        Environment.Exit(4);
    }
}
