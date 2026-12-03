using System;
using System.Text;

class Program
{
    const int Capacity = 100;
    static int[] ids = new int[Capacity];
    static string[] titles = new string[Capacity];
    static int[] years = new int[Capacity];
    static bool[] issued = new bool[Capacity];

    static int count = 0;
    static int nextId = 1;

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        while (true)
        {
            ShowMenu();
            Console.Write("Ваш вибір: ");
            string choice = Console.ReadLine();
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    ShowBooks();
                    break;
                case "2":
                    AddBook();
                    break;
                case "3":
                    SeedBooks();
                    break;
                case "4":
                    CalculateFineMenu();
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Невідома команда. Спробуйте ще раз.");
                    break;
            }
        }
    }

    static void ShowMenu()
    {
        Console.WriteLine("\n=== БІБЛІОТЕКА ===");
        Console.WriteLine("1 — Показати всі книги");
        Console.WriteLine("2 — Додати книгу");
        Console.WriteLine("3 — Заповнити тестовими даними");
        Console.WriteLine("4 — Розрахунок пені за прострочення");
        Console.WriteLine("0 — Вихід");
    }

    static string ReadText(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input))
            {
                return input.Trim();
            }
            Console.WriteLine("Рядок не може бути порожнім.");
        }
    }

    static int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int value) && value >= min && value <= max)
            {
                return value;
            }
            Console.WriteLine($"Потрібне ціле число від {min} до {max}.");
        }
    }

    static bool ReadBool(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine()?.Trim().ToLower();
            if (input == "так") return true;
            if (input == "ні") return false;
            Console.WriteLine("Введіть «так» або «ні».");
        }
    }

    static void AddBook()
    {
        if (count == Capacity)
        {
            Console.WriteLine("Сховище заповнене.");
            return;
        }

        string title = ReadText("Назва книги: ");
        int year = ReadInt("Рік видання: ", 1450, 2026);
        bool isIssued = ReadBool("Видана читачеві (так/ні): ");

        ids[count] = nextId;
        titles[count] = title;
        years[count] = year;
        issued[count] = isIssued;

        count++;
        nextId++;

        Console.WriteLine($"Додано книгу №{ids[count - 1]}.");
    }

    static void SeedBooks()
    {
        string[] sampleTitles = { "Тигролови", "Місто", "Лісова пісня", "Кайдашева сім'я", "Захар Беркут", "Тіні забутих предків" };
        int[] sampleYears = { 1944, 1928, 1911, 1879, 1883, 1911 };
        bool[] sampleIssued = { true, false, true, false, false, true };

        int added = 0;
        for (int i = 0; i < sampleTitles.Length; i++)
        {
            if (count == Capacity) break;

            ids[count] = nextId;
            titles[count] = sampleTitles[i];
            years[count] = sampleYears[i];
            issued[count] = sampleIssued[i];

            count++;
            nextId++;
            added++;
        }

        Console.WriteLine($"Додано тестових записів: {added}.");
    }

    static void ShowBooks()
    {
        if (count == 0)
        {
            Console.WriteLine("Записів поки немає.");
            return;
        }

        Console.WriteLine($"{"№",4}  {"Назва",-26}{"Рік",6}{"Видана",9}");
        for (int i = 0; i < count; i++)
        {
            string mark = issued[i] ? "так" : "ні";
            Console.WriteLine($"{ids[i],4}  {titles[i],-26}{years[i],6}{mark,9}");
        }

        int issuedCount = CountIssuedBooks(issued, count);
        Console.WriteLine($"\nЗаписів: {count}. Видано читачам: {issuedCount}.");
    }

    static int CountIssuedBooks(bool[] issuedArray, int currentCount)
    {
        if (currentCount == 0)
        {
            return 0;
        }

        int total = 0;
        for (int i = 0; i < currentCount; i++)
        {
            if (issuedArray[i])
            {
                total++;
            }
        }
        return total;
    }

    static void CalculateFineMenu()
    {
        int days = ReadInt("Кількість днів прострочення: ", 0, 3650);
        double dailyRate = 5.0;
        double fine = days * dailyRate;
        Console.WriteLine($"Сума пені: {fine:F2} грн.");
    }
}
