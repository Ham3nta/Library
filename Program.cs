const int Capacity = 100;
static int[] ids = new int[Capacity];
static string[] titles = new string[Capacity];
static int[] years = new int[Capacity];
static bool[] issued = new bool[Capacity];

static int count = 0;
static int nextId = 1;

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
