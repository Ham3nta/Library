using System;
using System.Text;

class Program
{
    const int Capacity = 100;
    static int[] ids = new int[Capacity];
    static string[] titles = new string[Capacity];
    static int[] genreIds = new int[Capacity];
    static int[] years = new int[Capacity];
    static bool[] issued = new bool[Capacity];

    static int count = 0;
    static int nextId = 1;

    const int GenreCapacity = 20;
    static int[] genIds = new int[GenreCapacity];
    static string[] genNames = new string[GenreCapacity];
    static bool[] genActive = new bool[GenreCapacity];
    static int genCount = 0;
    static int nextGenId = 1;

    // === КОРИСТУВАЧІ ===
    const int UserCapacity = 50;
    static int[] userIds = new int[UserCapacity];
    static string[] logins = new string[UserCapacity];
    static int[] hashes = new int[UserCapacity];
    static string[] fullNames = new string[UserCapacity];
    static string[] roles = new string[UserCapacity];
    static bool[] userActive = new bool[UserCapacity];
    static int userCount = 0;
    static int nextUserId = 1;
    static int currentUserIdx = -1;

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        SeedAdmin();

        while (true)
        {
            if (currentUserIdx == -1)
            {
                if (!AuthMenu())
                {
                    return;
                }
                continue;
            }

            ShowMenu();
            Console.Write("Ваш вибір: ");
            string choice = Console.ReadLine();
            Console.WriteLine();

            switch (choice)
            {
                case "1": ShowBooks(); break;
                case "2": AddBook(); break;
                case "3": SearchMenu(); break;
                case "4": EditBook(); break;
                case "5": DeleteBook(); break;
                case "6": ShowPivotTable(); break;
                case "7": SeedBooks(); break;
                case "8": CalculateFineMenu(); break;
                case "9": ShowSummary(); break;
                case "10": GenreMenu(); break;
                case "11": CodeExperiment(); break;
                case "12": ChangePassword(); break;
                case "13":
                    Console.WriteLine($"Ви вийшли з облікового запису ({logins[currentUserIdx]}).");
                    currentUserIdx = -1;
                    break;
                case "0": return;
                default: Console.WriteLine("Невідома команда."); break;
            }
        }
    }

    static bool IsAdmin()
    {
        return currentUserIdx >= 0 && roles[currentUserIdx] == "адміністратор";
    }

    static bool RequireAdmin()
    {
        if (!IsAdmin())
        {
            Console.WriteLine("Відмова в доступі: ця дія доступна лише адміністратору.");
            return false;
        }
        return true;
    }

    static bool AuthMenu()
    {
        Console.WriteLine("\n=== АВТОРИЗАЦІЯ У БІБЛІОТЕЦІ ===");
        Console.WriteLine("1 — Увійти");
        Console.WriteLine("2 — Зареєструватися");
        Console.WriteLine("0 — Вихід із програми");
        Console.Write("Ваш вибір: ");
        string choice = Console.ReadLine();
        Console.WriteLine();

        switch (choice)
        {
            case "1":
                int idx = Login();
                if (idx >= 0)
                {
                    currentUserIdx = idx;
                    Console.WriteLine($"Вітаємо, {fullNames[currentUserIdx]}! Ваша роль: {roles[currentUserIdx]}.");
                }
                return true;
            case "2":
                Register();
                return true;
            case "0":
                return false;
            default:
                Console.WriteLine("Невідома команда. Спочатку увійдіть або зареєструйтеся.");
                return true;
        }
    }

    static void SeedAdmin()
    {
        if (userCount == 0)
        {
            userIds[0] = nextUserId++;
            logins[0] = "admin";
            hashes[0] = PasswordHash("admin123");
            fullNames[0] = "Головний Адміністратор";
            roles[0] = "адміністратор";
            userActive[0] = true;
            userCount++;
        }
    }

    static bool Register()
    {
        if (userCount == UserCapacity)
        {
            Console.WriteLine("Більше користувачів додати не можна.");
            return false;
        }

        string login = ReadLogin("Логін (3-20 символів, латиниця/цифри): ", 3, 20);

        for (int i = 0; i < userCount; i++)
        {
            if (logins[i].ToLower() == login.ToLower())
            {
                Console.WriteLine("Такий логін уже зайнятий.");
                return false;
            }
        }

        string password = ReadPassword("Пароль (мін. 4 символи): ");
        if (password.Length < 4)
        {
            Console.WriteLine("Пароль закороткий.");
            return false;
        }

        string fullName = ReadValidatedText("Прізвище та ім'я: ", 2, 40, false);

        userIds[userCount] = nextUserId;
        logins[userCount] = login;
        hashes[userCount] = PasswordHash(password);
        fullNames[userCount] = fullName;
        roles[userCount] = "користувач";
        userActive[userCount] = true;

        userCount++;
        nextUserId++;

        Console.WriteLine($"Користувача {login} створено з роллю «користувач». Тепер ви можете увійти.");
        return true;
    }

    static int Login()
    {
        string login = ReadLogin("Логін: ", 1, 20);
        string password = ReadPassword("Пароль: ");
        int hash = PasswordHash(password);

        for (int i = 0; i < userCount; i++)
        {
            if (logins[i].ToLower() == login.ToLower()
                && hashes[i] == hash
                && userActive[i])
            {
                return i;
            }
        }

        Console.WriteLine("Неправильний логін або пароль.");
        return -1;
    }

    static void ChangePassword()
    {
        if (currentUserIdx == -1) return;

        string oldPassword = ReadPassword("Введіть поточний пароль: ");
        if (PasswordHash(oldPassword) != hashes[currentUserIdx])
        {
            Console.WriteLine("Поточний пароль неправильний.");
            return;
        }

        string newPassword1 = ReadPassword("Введіть новий пароль (мін. 4 символи): ");
        if (newPassword1.Length < 4)
        {
            Console.WriteLine("Новий пароль закороткий.");
            return;
        }

        string newPassword2 = ReadPassword("Повторіть новий пароль: ");
        if (newPassword1 != newPassword2)
        {
            Console.WriteLine("Паролі не збігаються. Зміну скасовано.");
            return;
        }

        hashes[currentUserIdx] = PasswordHash(newPassword1);
        Console.WriteLine("Пароль успішно змінено.");
    }

    static string ReadLogin(string prompt, int minLen, int maxLen)
    {
        while (true)
        {
            Console.Write(prompt);
            string value = Normalize(Console.ReadLine());
            if (value.Length < minLen || value.Length > maxLen)
            {
                Console.WriteLine($"Довжина логіна має бути від {minLen} до {maxLen} символів.");
                continue;
            }
            if (value.Contains(" "))
            {
                Console.WriteLine("Логін не може містити пробіли.");
                continue;
            }
            return value;
        }
    }

    static int PasswordHash(string password)
    {
        int hash = 7;
        for (int i = 0; i < password.Length; i++)
        {
            hash = hash * 31 + (int)password[i];
        }
        return hash;
    }

    static string ReadPassword(string prompt)
    {
        Console.Write(prompt);
        string password = "";

        while (true)
        {
            ConsoleKeyInfo key = Console.ReadKey(true);

            if (key.Key == ConsoleKey.Enter)
            {
                Console.WriteLine();
                return password;
            }

            if (key.Key == ConsoleKey.Backspace)
            {
                if (password.Length > 0)
                {
                    password = password.Substring(0, password.Length - 1);
                    Console.Write("\b \b");
                }
                continue;
            }

            if (!char.IsControl(key.KeyChar))
            {
                password += key.KeyChar;
                Console.Write("*");
            }
        }
    }

    static void CodeExperiment()
    {
        Console.Write("Введіть рядок для досліду: ");
        string text = Console.ReadLine() ?? "";
        if (text.Length == 0)
        {
            Console.WriteLine("Рядок порожній.");
            return;
        }

        Console.WriteLine($"\n{"Символ",-8} | {"Код Unicode",12} | {"Байт у UTF-8",12}");
        Console.WriteLine(new string('-', 38));

        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];
            int code = (int)c;
            string s = c.ToString();
            int byteCount = Encoding.UTF8.GetByteCount(s);
            string displayChar = (c == ' ') ? "' '" : s;
            Console.WriteLine($"{displayChar,-8} | {code,12} | {byteCount,12}");
        }

        Console.WriteLine(new string('-', 38));
        Console.WriteLine($"Підсумок: символів (Length) = {text.Length}, байтів (UTF-8) = {Encoding.UTF8.GetByteCount(text)}");

        Console.WriteLine("\n=== ПОРІВНЯННЯ ВІДБИТКІВ ПАРОЛІВ ===");
        string[] testPasswords = { "pass123", "qwerty", "321ssap", "pass123" };
        for (int i = 0; i < testPasswords.Length; i++)
        {
            Console.WriteLine($"Пароль «{testPasswords[i]}» -> відбиток: {PasswordHash(testPasswords[i])}");
        }
    }

    static void ShowMenu()
    {
        Console.WriteLine($"\n=== БІБЛІОТЕКА ({fullNames[currentUserIdx]} — {roles[currentUserIdx]}) ===");
        Console.WriteLine("1 — Показати всі книги");
        if (IsAdmin()) Console.WriteLine("2 — Додати книгу");
        Console.WriteLine("3 — Знайти книгу за умовою");
        if (IsAdmin()) Console.WriteLine("4 — Змінити запис");
        if (IsAdmin()) Console.WriteLine("5 — Видалити запис");
        Console.WriteLine("6 — Зведена таблиця (жанри × статус)");
        if (IsAdmin()) Console.WriteLine("7 — Заповнити тестовими даними");
        Console.WriteLine("8 — Розрахунок пені за прострочення");
        Console.WriteLine("9 — Загальні підсумки");
        if (IsAdmin()) Console.WriteLine("10 — Довідник жанрів");
        Console.WriteLine("11 — Дослід із кодами символів та відбитками");
        Console.WriteLine("12 — Змінити пароль");
        Console.WriteLine("13 — Вийти з облікового запису");
        Console.WriteLine("0 — Вихід із програми");
    }

    static void GenreMenu()
    {
        if (!RequireAdmin()) return;

        Console.WriteLine("=== ДОВІДНИК ЖАНРІВ ===");
        Console.WriteLine("1 — Показати всі жанри");
        Console.WriteLine("2 — Додати жанр");
        Console.WriteLine("3 — Вимкнути жанр");
        Console.Write("Ваш вибір: ");
        string subChoice = Console.ReadLine();
        Console.WriteLine();

        switch (subChoice)
        {
            case "1": ShowGenres(); break;
            case "2": AddGenre(); break;
            case "3": ToggleGenreActive(); break;
            default: Console.WriteLine("Невідома команда довідника."); break;
        }
    }

    static void SearchMenu()
    {
        Console.WriteLine("1 — Пошук за частиною назви");
        Console.WriteLine("2 — Пошук за діапазоном років видання");
        Console.WriteLine("3 — Пошук за всіма текстовими полями (назва та жанр)");
        Console.Write("Оберіть режим пошуку: ");
        string subChoice = Console.ReadLine();
        Console.WriteLine();

        switch (subChoice)
        {
            case "1": SearchByTitle(); break;
            case "2": SearchByYearRange(); break;
            case "3": SearchAllTextFields(); break;
            default: Console.WriteLine("Невідомий режим пошуку."); break;
        }
    }

    static string Normalize(string input)
    {
        if (input == null) return "";
        string result = input.Trim();
        while (result.Contains("  "))
        {
            result = result.Replace("  ", " ");
        }
        return result;
    }

    static string Fit(string value, int width)
    {
        if (value == null) value = "";
        if (value.Length <= width) return value.PadRight(width);
        return value.Substring(0, width - 1) + "…";
    }

    static bool LooksLikeName(string value, bool allowDigits)
    {
        int letterCount = 0;
        for (int i = 0; i < value.Length; i++)
        {
            char c = value[i];
            if (char.IsLetter(c))
            {
                letterCount++;
            }
            else if (allowDigits && char.IsDigit(c))
            {
                continue;
            }
            else if (c != ' ' && c != '-' && c != '\'' && c != '’' && c != '.' && c != ',')
            {
                return false;
            }
        }
        return letterCount >= 2;
    }

    static string ReadValidatedText(string prompt, int minLen, int maxLen, bool allowDigits)
    {
        while (true)
        {
            Console.Write(prompt);
            string value = Normalize(Console.ReadLine());
            if (value.Length < minLen)
            {
                Console.WriteLine($"Треба щонайменше {minLen} символи.");
                continue;
            }
            if (value.Length > maxLen)
            {
                Console.WriteLine($"Не більше {maxLen} символів.");
                continue;
            }
            if (!LooksLikeName(value, allowDigits))
            {
                Console.WriteLine(allowDigits
                    ? "Назва має містити щонайменше 2 літери і не містити спецсимволів."
                    : "Поле має містити лише літери (мінімум 2), пробіли, дефіси або апострофи без цифр.");
                continue;
            }
            return value;
        }
    }

    static int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int value) && value >= min && value <= max) return value;
            Console.WriteLine($"Потрібне ціле число від {min} до {max}.");
        }
    }

    static bool ReadBool(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Normalize(Console.ReadLine()).ToLower();
            if (input == "так") return true;
            if (input == "ні") return false;
            Console.WriteLine("Введіть «так» або «ні».");
        }
    }

    static int FindIndexById(int[] idsArray, int currentCount, int id)
    {
        for (int i = 0; i < currentCount; i++)
            if (idsArray[i] == id) return i;
        return -1;
    }

    static void AddGenre()
    {
        if (!RequireAdmin()) return;

        if (genCount == GenreCapacity)
        {
            Console.WriteLine("Довідник жанрів заповнений.");
            return;
        }

        string name = ReadValidatedText("Назва жанру: ", 2, 40, false);
        for (int i = 0; i < genCount; i++)
        {
            if (genNames[i].Equals(name, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Такий жанр уже є в довіднику.");
                return;
            }
        }

        genIds[genCount] = nextGenId;
        genNames[genCount] = name;
        genActive[genCount] = true;
        genCount++;
        nextGenId++;
        Console.WriteLine("Жанр додано.");
    }

    static void ShowGenres()
    {
        if (genCount == 0)
        {
            Console.WriteLine("Довідник жанрів порожній.");
            return;
        }

        Console.WriteLine($"{"Код",4}  {Fit("Жанр", 24)}  {"Стан",-10}");
        for (int i = 0; i < genCount; i++)
        {
            string status = genActive[i] ? "активний" : "вимкнений";
            Console.WriteLine($"{genIds[i],4}  {Fit(genNames[i], 24)}  {status,-10}");
        }
    }

    static void ToggleGenreActive()
    {
        if (!RequireAdmin()) return;

        if (genCount == 0)
        {
            Console.WriteLine("Довідник жанрів порожній.");
            return;
        }

        ShowGenres();
        int id = ReadInt("Введіть код жанру для вимкнення: ", 1, int.MaxValue);
        int idx = GenreIndex(id);
        if (idx == -1)
        {
            Console.WriteLine("Жанр із таким кодом не знайдено.");
            return;
        }

        genActive[idx] = false;
        Console.WriteLine($"Жанр «{genNames[idx]}» вимкнено.");
    }

    static string GenreName(int id)
    {
        for (int i = 0; i < genCount; i++)
        {
            if (genIds[i] == id) return genNames[i];
        }
        return "(невідома)";
    }

    static int GenreIndex(int id)
    {
        for (int i = 0; i < genCount; i++)
        {
            if (genIds[i] == id) return i;
        }
        return -1;
    }

    static int SelectActiveGenre()
    {
        bool hasActive = false;
        Console.WriteLine("Доступні жанри:");
        for (int i = 0; i < genCount; i++)
        {
            if (genActive[i])
            {
                Console.WriteLine($"  {genIds[i]} — {genNames[i]}");
                hasActive = true;
            }
        }

        if (!hasActive)
        {
            Console.WriteLine("Немає активних жанрів. Спочатку додайте жанр у довідник (пункт 10).");
            return -1;
        }

        while (true)
        {
            int id = ReadInt("Оберіть код жанру: ", 1, int.MaxValue);
            int idx = GenreIndex(id);
            if (idx >= 0 && genActive[idx]) return id;
            Console.WriteLine("Помилка: оберіть код існуючого та активного жанру.");
        }
    }

    static void AddBook()
    {
        if (!RequireAdmin()) return;

        if (count == Capacity) { Console.WriteLine("Сховище заповнене."); return; }

        int selectedGenreId = SelectActiveGenre();
        if (selectedGenreId == -1) return;

        string title = ReadValidatedText("Назва книги: ", 2, 80, true);
        int year = ReadInt("Рік видання: ", 1450, 2026);
        bool isIssued = ReadBool("Видана читачеві (так/ні): ");

        ids[count] = nextId;
        titles[count] = title;
        genreIds[count] = selectedGenreId;
        years[count] = year;
        issued[count] = isIssued;
        count++;
        nextId++;
        Console.WriteLine($"Додано книгу №{ids[count - 1]}.");
    }

    static void SeedBooks()
    {
        if (!RequireAdmin()) return;

        if (genCount == 0)
        {
            string[] sampleGenres = { "Пригодницький роман", "Урбаністичний роман", "Драма-феєрія", "Соціально-побутова повість", "Історична повість" };
            for (int i = 0; i < sampleGenres.Length && genCount < GenreCapacity; i++)
            {
                genIds[genCount] = nextGenId++;
                genNames[genCount] = sampleGenres[i];
                genActive[genCount] = true;
                genCount++;
            }
        }
        string[] sampleTitles = { "Тигролови", "Місто", "Лісова пісня", "Кайдашева сім'я", "Захар Беркут", "Тіні забутих предків" };
        int[] sampleGenreIds = { 1, 2, 3, 4, 5, 4 };
        int[] sampleYears = { 1944, 1928, 1911, 1879, 1883, 1911 };
        bool[] sampleIssued = { true, false, true, false, false, true };
        int added = 0;
        for (int i = 0; i < sampleTitles.Length && count < Capacity; i++)
        {
            ids[count] = nextId;
            titles[count] = sampleTitles[i];
            genreIds[count] = sampleGenreIds[i];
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
        if (count == 0) { Console.WriteLine("Записів поки немає."); return; }
        Console.WriteLine($"{"№",4}  {Fit("Назва", 25)} {Fit("Жанр", 22)} {"Рік",6} {"Видана",8}");
        for (int i = 0; i < count; i++)
            Console.WriteLine($"{ids[i],4}  {Fit(titles[i], 25)} {Fit(GenreName(genreIds[i]), 22)} {years[i],6} {(issued[i] ? "так" : "ні"),8}");
        int issuedCount = 0;
        for (int i = 0; i < count; i++) if (issued[i]) issuedCount++;
        Console.WriteLine($"\nЗаписів: {count}. Видано читачам: {issuedCount}.");
    }

    static void SearchByTitle()
    {
        if (count == 0) { Console.WriteLine("Сховище порожнє."); return; }
        Console.Write("Частина назви книги: ");
        string query = Normalize(Console.ReadLine());
        if (query.Length == 0)
        {
            Console.WriteLine("Порожній пошуковий запит.");
            return;
        }
        int found = 0;
        for (int i = 0; i < count; i++)
        {
            if (titles[i].IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0)
            {
                if (found == 0) Console.WriteLine($"{"№",4}  {Fit("Назва", 25)} {Fit("Жанр", 22)} {"Рік",6} {"Видана",8}");
                Console.WriteLine($"{ids[i],4}  {Fit(titles[i], 25)} {Fit(GenreName(genreIds[i]), 22)} {years[i],6} {(issued[i] ? "так" : "ні"),8}");
                found++;
            }
        }
        Console.WriteLine(found == 0 ? $"За запитом «{query}» нічого не знайдено." : $"\nЗнайдено записів: {found}.");
    }

    static void SearchAllTextFields()
    {
        if (count == 0) { Console.WriteLine("Сховище порожнє."); return; }
        Console.WriteLine("Режим збігу:");
        Console.WriteLine("1 — Будь-де в рядку");
        Console.WriteLine("2 — Лише з початку значення");
        int mode = ReadInt("Оберіть режим: ", 1, 2);
        bool startsWithMode = (mode == 2);
        Console.Write("Пошуковий запит: ");
        string query = Normalize(Console.ReadLine());
        if (query.Length == 0)
        {
            Console.WriteLine("Порожній пошуковий запит.");
            return;
        }
        int found = 0;
        for (int i = 0; i < count; i++)
        {
            string genre = GenreName(genreIds[i]);
            bool matchTitle = startsWithMode
            ? titles[i].StartsWith(query, StringComparison.OrdinalIgnoreCase)
            : titles[i].IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
            bool matchGenre = startsWithMode
            ? genre.StartsWith(query, StringComparison.OrdinalIgnoreCase)
            : genre.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
            if (matchTitle || matchGenre)
            {
                if (found == 0)
                    Console.WriteLine($"{"№",4}  {Fit("Назва", 24)} {Fit("Жанр", 20)} {"Рік",6}  {"Де знайдено",-16}");
                string where = (matchTitle && matchGenre) ? "Назва, Жанр" : (matchTitle ? "Назва" : "Жанр");
                Console.WriteLine($"{ids[i],4}  {Fit(titles[i], 24)} {Fit(genre, 20)} {years[i],6}  {where,-16}");
                found++;
            }
        }
        Console.WriteLine(found == 0 ? $"За запитом «{query}» нічого не знайдено." : $"\nЗнайдено записів: {found}.");
    }

    static void SearchByYearRange()
    {
        if (count == 0) { Console.WriteLine("Сховище порожнє."); return; }
        int from = ReadInt("Рік від: ", 1450, 2026);
        int to = ReadInt("Рік до: ", 1450, 2026);
        if (from > to) { Console.WriteLine("Помилка: нижня межа більша за верхню."); return; }
        int found = 0;
        for (int i = 0; i < count; i++)
        {
            if (years[i] >= from && years[i] <= to)
            {
                if (found == 0) Console.WriteLine($"{"№",4}  {Fit("Назва", 25)} {Fit("Жанр", 22)} {"Рік",6} {"Видана",8}");
                Console.WriteLine($"{ids[i],4}  {Fit(titles[i], 25)} {Fit(GenreName(genreIds[i]), 22)} {years[i],6} {(issued[i] ? "так" : "ні"),8}");
                found++;
            }
        }
        Console.WriteLine(found == 0 ? "Книг у вказаному діапазоні не знайдено." : $"\nЗнайдено записів: {found}.");
    }

    static void EditBook()
    {
        if (!RequireAdmin()) return;

        if (count == 0) { Console.WriteLine("Сховище порожнє."); return; }
        int id = ReadInt("Номер книги для редагування: ", 1, int.MaxValue);
        int index = FindIndexById(ids, count, id);
        if (index == -1) { Console.WriteLine($"Книги №{id} немає."); return; }
        while (true)
        {
            Console.Write($"Назва [{titles[index]}]: ");
            string titleInput = Normalize(Console.ReadLine());
            if (titleInput.Length == 0) break;
            if (titleInput.Length >= 2 && titleInput.Length <= 80 && LooksLikeName(titleInput, true))
            {
                titles[index] = titleInput;
                break;
            }
            Console.WriteLine("Некоректна назва (від 2 до 80 символів, мінімум 2 літери) або порожній Enter.");
        }
        Console.Write($"Змінити жанр [{GenreName(genreIds[index])}]? (так/ні): ");
        if (Normalize(Console.ReadLine()).ToLower() == "так")
        {
            int newGenre = SelectActiveGenre();
            if (newGenre != -1) genreIds[index] = newGenre;
        }
        while (true)
        {
            Console.Write($"Рік видання [{years[index]}]: ");
            string yearInput = Normalize(Console.ReadLine());
            if (yearInput.Length == 0) break;
            if (int.TryParse(yearInput, out int newYear) && newYear >= 1450 && newYear <= 2026) { years[index] = newYear; break; }
            Console.WriteLine("Потрібне ціле число від 1450 до 2026 або порожній Enter.");
        }
        while (true)
        {
            Console.Write($"Видана читачеві [{(issued[index] ? "так" : "ні")}] (так/ні): ");
            string issuedInput = Normalize(Console.ReadLine()).ToLower();
            if (issuedInput.Length == 0) break;
            if (issuedInput == "так") { issued[index] = true; break; }
            if (issuedInput == "ні") { issued[index] = false; break; }
            Console.WriteLine("Введіть «так», «ні» або натисніть Enter.");
        }
        Console.WriteLine($"Запис №{id} оновлено.");
    }

    static void DeleteBook()
    {
        if (!RequireAdmin()) return;

        if (count == 0) { Console.WriteLine("Сховище порожнє."); return; }
        int id = ReadInt("Номер книги для видалення: ", 1, int.MaxValue);
        int index = FindIndexById(ids, count, id);
        if (index == -1) { Console.WriteLine($"Книги №{id} немає."); return; }
        Console.Write($"Видалити книгу №{id} («{titles[index]}»)? (так/ні): ");
        if (Normalize(Console.ReadLine()).ToLower() != "так") { Console.WriteLine("Скасовано."); return; }
        for (int i = index; i < count - 1; i++)
        {
            ids[i] = ids[i + 1];
            titles[i] = titles[i + 1];
            genreIds[i] = genreIds[i + 1];
            years[i] = years[i + 1];
            issued[i] = issued[i + 1];
        }
        count--;
        Console.WriteLine($"Книгу №{id} видалено. Лишилося записів: {count}.");
    }

    static int[,] BuildGrid(bool sumYearsMode)
    {
        int[,] grid = new int[genCount, 2];
        for (int k = 0; k < count; k++)
        {
            int row = GenreIndex(genreIds[k]);
            int col = issued[k] ? 1 : 0;
            if (row >= 0)
            {
                if (sumYearsMode)
                    grid[row, col] += years[k];
                else
                    grid[row, col]++;
            }
        }
        return grid;
    }

    static void ShowPivotTable()
    {
        if (genCount == 0)
        {
            Console.WriteLine("Довідник жанрів порожній. Неможливо побудувати зведену таблицю.");
            return;
        }
        Console.WriteLine("Оберіть показник для зведеної таблиці:");
        Console.WriteLine("1 — Кількість книг");
        Console.WriteLine("2 — Сума років видання");
        int mode = ReadInt("Ваш вибір: ", 1, 2);
        bool sumYearsMode = (mode == 2);
        int[,] grid = BuildGrid(sumYearsMode);
        int rows = grid.GetLength(0);
        int cols = grid.GetLength(1);
        Console.WriteLine(sumYearsMode
        ? "\n=== ЗВЕДЕНА ТАБЛИЦЯ (СУМА РОКІВ ВИДАННЯ) ==="
        : "\n=== ЗВЕДЕНА ТАБЛИЦЯ (КІЛЬКІСТЬ КНИГ) ===");
        Console.WriteLine($"{Fit("Жанр", 24)} | {"У фонді",10} | {"Видана",10} | {"Разом",10}");
        Console.WriteLine(new string('-', 63));
        int[] colTotals = new int[cols];
        int grandTotalRows = 0;
        for (int i = 0; i < rows; i++)
        {
            int rowTotal = 0;
            Console.Write($"{Fit(genNames[i], 24)} |");
            for (int j = 0; j < cols; j++)
            {
                Console.Write($" {grid[i, j],10} |");
                rowTotal += grid[i, j];
                colTotals[j] += grid[i, j];
            }
            Console.WriteLine($" {rowTotal,10}");
            grandTotalRows += rowTotal;
        }
        Console.WriteLine(new string('-', 63));
        Console.Write($"{Fit("Разом", 24)} |");
        for (int j = 0; j < cols; j++)
        {
            Console.Write($" {colTotals[j],10} |");
        }
        Console.WriteLine($" {grandTotalRows,10}");
    }

    static void CalculateFineMenu()
    {
        int days = ReadInt("Кількість днів прострочення: ", 1, 3650);
        double rate = 2.5;
        Console.WriteLine($"Пеня за {days} дн. (по {rate} грн/день): {days * rate:F2} грн.");
    }

    static void ShowSummary()
    {
        if (count == 0) { Console.WriteLine("Сховище порожнє."); return; }
        int issuedCount = 0;
        int minYear = years[0];
        int maxYear = years[0];
        for (int i = 0; i < count; i++)
        {
            if (issued[i]) issuedCount++;
            if (years[i] < minYear) minYear = years[i];
            if (years[i] > maxYear) maxYear = years[i];
        }
        Console.WriteLine("=== ЗАГАЛЬНІ ПІДСУМКИ ===");
        Console.WriteLine($"Усього книг: {count}");
        Console.WriteLine($"Видано читачам: {issuedCount}");
        Console.WriteLine($"У фонді: {count - issuedCount}");
        Console.WriteLine($"Діапазон років видання: {minYear} — {maxYear}");
    }
}
