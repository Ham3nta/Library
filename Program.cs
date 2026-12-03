static void CalculateSummary(
    int[] idsArray,
    int[] yearsArray,
    bool[] issuedArray,
    int currentCount,
    out int issuedCount,
    out int minYear,
    out int minYearId,
    out int maxYear,
    out int maxYearId,
    out double avgYear)
{
    issuedCount = 0;
    minYear = yearsArray[0];
    minYearId = idsArray[0];
    maxYear = yearsArray[0];
    maxYearId = idsArray[0];
    long sumYears = 0;

    for (int i = 0; i < currentCount; i++)
    {
        if (issuedArray[i])
        {
            issuedCount++;
        }

        if (yearsArray[i] < minYear)
        {
            minYear = yearsArray[i];
            minYearId = idsArray[i];
        }

        if (yearsArray[i] > maxYear)
        {
            maxYear = yearsArray[i];
            maxYearId = idsArray[i];
        }

        sumYears += yearsArray[i];
    }

    avgYear = (double)sumYears / currentCount;
}

static void ShowSummary()
{
    if (count == 0)
    {
        Console.WriteLine("Сховище порожнє, підсумки порахувати неможливо.");
        return;
    }

    CalculateSummary(
        ids, years, issued, count,
        out int issuedCount,
        out int minYear, out int minYearId,
        out int maxYear, out int maxYearId,
        out double avgYear);

    Console.WriteLine("=== ПІДСУМКИ БІБЛІОТЕКИ ===");
    Console.WriteLine($"Усього записів: {count}");
    Console.WriteLine($"Видано читачам: {issuedCount}");
    Console.WriteLine($"Найдавніше видання: {minYear} р. (книга №{minYearId})");
    Console.WriteLine($"Найновіше видання: {maxYear} р. (книга №{maxYearId})");
    Console.WriteLine($"Середній рік видання: {avgYear:F1}");
}
