static void EditBook()
{
    if (count == 0)
    {
        Console.WriteLine("Сховище порожнє.");
        return;
    }

    int id = ReadInt("Номер книги для редагування: ", 1, int.MaxValue);
    int index = FindIndexById(ids, count, id);
    if (index == -1)
    {
        Console.WriteLine($"Книги №{id} немає.");
        return;
    }

    Console.Write($"Назва [{titles[index]}]: ");
    string titleInput = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(titleInput))
    {
        titles[index] = titleInput.Trim();
    }

    while (true)
    {
        Console.Write($"Рік видання [{years[index]}]: ");
        string yearInput = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(yearInput))
        {
            break;
        }
        if (int.TryParse(yearInput, out int newYear) && newYear >= 1450 && newYear <= 2026)
        {
            years[index] = newYear;
            break;
        }
        Console.WriteLine("Потрібне ціле число від 1450 до 2026 або порожній Enter.");
    }

    while (true)
    {
        string currentStatus = issued[index] ? "так" : "ні";
        Console.Write($"Видана читачеві [{currentStatus}] (так/ні): ");
        string issuedInput = Console.ReadLine()?.Trim().ToLower();
        if (string.IsNullOrEmpty(issuedInput))
        {
            break;
        }
        if (issuedInput == "так")
        {
            issued[index] = true;
            break;
        }
        if (issuedInput == "ні")
        {
            issued[index] = false;
            break;
        }
        Console.WriteLine("Введіть «так», «ні» або натисніть Enter.");
    }

    Console.WriteLine($"Запис №{id} оновлено.");
}

static void DeleteBook()
{
    if (count == 0)
    {
        Console.WriteLine("Сховище порожнє.");
        return;
    }

    int id = ReadInt("Номер книги для видалення: ", 1, int.MaxValue);
    int index = FindIndexById(ids, count, id);
    if (index == -1)
    {
        Console.WriteLine($"Книги №{id} немає.");
        return;
    }

    Console.Write($"Видалити книгу №{id} («{titles[index]}»)? (так/ні): ");
    if (Console.ReadLine()?.Trim().ToLower() != "так")
    {
        Console.WriteLine("Скасовано.");
        return;
    }

    for (int i = index; i < count - 1; i++)
    {
        ids[i] = ids[i + 1];
        titles[i] = titles[i + 1];
        years[i] = years[i + 1];
        issued[i] = issued[i + 1];
    }

    count--;
    Console.WriteLine($"Книгу №{id} видалено. Лишилося записів: {count}.");
}
