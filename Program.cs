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
