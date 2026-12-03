static void ShowBooks()
{
    if (count == 0)
    {
        Console.WriteLine("Записів поки немає.");
        return;
    }

    Console.WriteLine($"{"№",4}{"Назва",-26}{"Рік",6}{"Видана",9}");
    for (int i = 0; i < count; i++)
    {
        string mark = issued[i] ? "так" : "ні";
        Console.WriteLine($"{ids[i],4}{titles[i],-26}{years[i],6}{mark,9}");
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
