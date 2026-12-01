// Лабораторна робота №3. Умовні оператори та цикли в C#: алгоритмічні конструкції.
Console.OutputEncoding = System.Text.Encoding.UTF8;

// ---------- 1. if / else ----------
Console.WriteLine("=== if ... else ===");
foreach (int score in new[] { 15, 10, 3 })
{
    if (score > 10)
        Console.WriteLine($"score = {score}: You win!");
    else
        Console.WriteLine($"score = {score}: Try again (score <= 10)");
}

// ---------- 2. else if ----------
Console.WriteLine();
Console.WriteLine("=== else if ===");
foreach (int x in new[] { 7, -3, 0 })
{
    if (x > 0) Console.WriteLine($"{x}: Positive");
    else if (x < 0) Console.WriteLine($"{x}: Negative");
    else Console.WriteLine($"{x}: Zero");
}

// ---------- 3. switch ----------
Console.WriteLine();
Console.WriteLine("=== switch ===");
foreach (int level in new[] { 1, 2, 3, 9 })
{
    switch (level)
    {
        case 1: Console.WriteLine($"level {level}: Easy"); break;
        case 2: Console.WriteLine($"level {level}: Medium"); break;
        case 3: Console.WriteLine($"level {level}: Hard"); break;
        default: Console.WriteLine($"level {level}: Invalid level"); break;
    }
}

// ---------- 4. for і while ----------
Console.WriteLine();
Console.WriteLine("=== for: числа від 1 до 5 ===");
for (int i = 1; i <= 5; i++)
    Console.Write(i + " ");
Console.WriteLine();

Console.WriteLine("=== while: числа від 5 до 1 ===");
int n = 5;
while (n >= 1)
{
    Console.Write(n + " ");
    n--;
}
Console.WriteLine();

// ---------- 5. do...while: вводити числа, поки не введено 0 ----------
Console.WriteLine();
Console.WriteLine("=== do...while: введення до 0 ===");
// Якщо ввід не перенаправлено — читаємо з клавіатури, інакше береться демонстраційна послідовність.
var demoInput = new Queue<string>(new[] { "5", "12", "-4", "0", "99" });
int number;
int sumEntered = 0;
do
{
    string? line;
    if (Console.IsInputRedirected || Environment.GetEnvironmentVariable("LAB3_DEMO") == "1")
    {
        line = demoInput.Dequeue();
        Console.WriteLine($"Введіть число (0 — вихід): {line}");
    }
    else
    {
        Console.Write("Введіть число (0 — вихід): ");
        line = Console.ReadLine();
    }
    int.TryParse(line, out number);
    sumEntered += number;
} while (number != 0);
Console.WriteLine($"Введено 0, цикл завершено. Сума введених чисел: {sumEntered}");

// ---------- 6. Додаткове: сума парних чисел від 1 до 50 ----------
Console.WriteLine();
Console.WriteLine("=== Сума парних чисел від 1 до 50 ===");
int evenSum = 0;
for (int i = 1; i <= 50; i++)
    if (i % 2 == 0) evenSum += i;
Console.WriteLine($"Сума = {evenSum}");

// ======================= Самостійна робота =======================
Console.WriteLine();
Console.WriteLine("=== Самостійна: парне чи непарне ===");
foreach (int value in new[] { 8, 13 })
    Console.WriteLine($"{value} — {(value % 2 == 0 ? "парне" : "непарне")}");

Console.WriteLine();
Console.WriteLine("=== Самостійна: сума чисел від 1 до N ===");
int N = 100;
int total = 0;
for (int i = 1; i <= N; i++) total += i;
Console.WriteLine($"N = {N}, сума = {total}");

Console.WriteLine();
Console.WriteLine("=== Самостійна: пора року за номером місяця ===");
foreach (int month in new[] { 1, 4, 7, 10, 13 })
{
    string season;
    switch (month)
    {
        case 12:
        case 1:
        case 2: season = "Зима"; break;
        case 3:
        case 4:
        case 5: season = "Весна"; break;
        case 6:
        case 7:
        case 8: season = "Літо"; break;
        case 9:
        case 10:
        case 11: season = "Осінь"; break;
        default: season = "Невірний номер місяця"; break;
    }
    Console.WriteLine($"Місяць {month}: {season}");
}

Console.WriteLine();
Console.WriteLine("=== Самостійна: таблиця множення на 5 ===");
for (int i = 1; i <= 10; i++)
    Console.WriteLine($"5 x {i} = {5 * i}");
