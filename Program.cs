static int FindIndexById(int[] idsArray, int currentCount, int id)
{
    for (int i = 0; i < currentCount; i++)
    {
        if (idsArray[i] == id)
        {
            return i;
        }
    }
    return -1;
}

static void SearchByTitle()
{
    if (count == 0)
    {
        Console.WriteLine("Сховище порожнє.");
        return;
    }

    string query = ReadText("Частина назви книги: ");
    int found = 0;

    for (int i = 0; i < count; i++)
    {
        if (titles[i].Contains(query))
        {
            if (found == 0)
            {
                Console.WriteLine($"{"№",4}  {"Назва",-26}{"Рік",6}{"Видана",9}");
            }
            string mark = issued[i] ? "так" : "ні";
            Console.WriteLine($"{ids[i],4}  {titles[i],-26}{years[i],6}{mark,9}");
            found++;
        }
    }

    if (found == 0)
    {
        Console.WriteLine("Нічого не знайдено.");
    }
    else
    {
        Console.WriteLine($"\nЗнайдено записів: {found}.");
    }
}

static void SearchByYearRange()
{
    if (count == 0)
    {
        Console.WriteLine("Сховище порожнє.");
        return;
    }

    int from = ReadInt("Рік від: ", 1450, 2026);
    int to = ReadInt("Рік до: ", 1450, 2026);

    if (from > to)
    {
        Console.WriteLine("Помилка: нижня межа не може бути більшою за верхню.");
        return;
    }

    int found = 0;
    for (int i = 0; i < count; i++)
    {
        if (years[i] >= from && years[i] <= to)
        {
            if (found == 0)
            {
                Console.WriteLine($"{"№",4}  {"Назва",-26}{"Рік",6}{"Видана",9}");
            }
            string mark = issued[i] ? "так" : "ні";
            Console.WriteLine($"{ids[i],4}  {titles[i],-26}{years[i],6}{mark,9}");
            found++;
        }
    }

    if (found == 0)
    {
        Console.WriteLine("Книг у вказаному діапазоні років не знайдено.");
    }
    else
    {
        Console.WriteLine($"\nЗнайдено записів: {found}.");
    }
}
