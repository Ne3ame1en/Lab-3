using System;

class Program
{
    struct Student
    {
        public string Name;
        public int Age;
        public double Math;
        public double Ukrainian;
        public double History;
    }

    static Student[] students = new Student[5];

    static void Main()
    {
        if (!Login())
        {
            Console.WriteLine("Вичерпані спроби входу. Програма завершує роботу.");
            return;
        }

        int choice = -1;

        while (choice != 0)
        {
            Console.Clear();
            Console.WriteLine("=== Головне меню ===");
            Console.WriteLine("1. Переглянути список учнів");
            Console.WriteLine("2. Додати учнів");
            Console.WriteLine("3. Розрахунок середнього балу та статистика");
            Console.WriteLine("4. Інформація про журнал");
            Console.WriteLine("0. Вихід");
            Console.Write("Ваш вибір: ");

            string input = Console.ReadLine();

            if (!int.TryParse(input, out choice))
            {
                Console.WriteLine("Помилка! Введіть число.");
                Console.ReadKey();
                continue;
            }

            switch (choice)
            {
                case 1:
                    ShowStudents();
                    break;

                case 2:
                    AddStudents();
                    break;

                case 3:
                    ShowStatistics();
                    break;

                case 4:
                    Info();
                    break;

                case 0:
                    Console.WriteLine("Вихід...");
                    break;

                default:
                    Console.WriteLine("Невірний вибір!");
                    break;
            }

            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey();
        }
    }

    static bool Login()
    {
        string correctLogin = "admin";
        string correctPassword = "123";
        int attempts = 0;

        do
        {
            Console.Write("Логін: ");
            string login = Console.ReadLine();
            Console.Write("Пароль: ");
            string password = Console.ReadLine();

            if (login == correctLogin && password == correctPassword)
                return true;

            attempts++;
            Console.WriteLine($"Невірний логін або пароль! Залишилось спроб: {3 - attempts}");

        } while (attempts < 3);

        return false;
    }

    static void ShowStudents()
    {
        Console.WriteLine("\n=== Список учнів ===");
        foreach (var s in students)
        {
            if (string.IsNullOrEmpty(s.Name)) continue;
            Console.WriteLine($"Ім'я: {s.Name}, Вік: {s.Age}, Математика: {s.Math}, Українська: {s.Ukrainian}, Історія: {s.History}");
        }
    }

    static void AddStudents()
    {
        Console.WriteLine("\n=== Додавання учнів ===");
        for (int i = 0; i < students.Length; i++)
        {
            Console.WriteLine($"\nУчень #{i + 1}:");
            Console.Write("Ім'я: ");
            students[i].Name = Console.ReadLine();

            while (true)
            {
                Console.Write("Вік: ");
                if (int.TryParse(Console.ReadLine(), out int age))
                {
                    students[i].Age = age;
                    break;
                }
                Console.WriteLine("Помилка! Введіть число.");
            }

            students[i].Math = ReadScore("Математика");
            students[i].Ukrainian = ReadScore("Українська");
            students[i].History = ReadScore("Історія");
        }
    }

    static double ReadScore(string subject)
    {
        while (true)
        {
            Console.Write($"{subject}: ");
            if (double.TryParse(Console.ReadLine(), out double score))
            {
                if (score >= 0 && score <= 12)
                    return score;
                Console.WriteLine("Оцінка має бути від 0 до 12.");
                continue;
            }
            Console.WriteLine("Помилка! Введіть число.");
        }
    }

    static void ShowStatistics()
    {
        Console.WriteLine("\n=== Статистика ===");

        double totalMath = 0, totalUkr = 0, totalHist = 0;
        double maxAvg = double.MinValue, minAvg = double.MaxValue;
        int countAbove8 = 0;

        foreach (var s in students)
        {
            if (string.IsNullOrEmpty(s.Name)) continue;

            double avg = (s.Math + s.Ukrainian + s.History) / 3;
            totalMath += s.Math;
            totalUkr += s.Ukrainian;
            totalHist += s.History;

            if (avg > maxAvg) maxAvg = avg;
            if (avg < minAvg) minAvg = avg;
            if (avg > 8) countAbove8++;
        }

        int filled = 0;
        foreach (var s in students)
            if (!string.IsNullOrEmpty(s.Name)) filled++;

        Console.WriteLine($"Кількість учнів: {filled}");
        if (filled > 0)
        {
            Console.WriteLine($"Середня оцінка з математики: {totalMath / filled:F2}");
            Console.WriteLine($"Середня оцінка з української: {totalUkr / filled:F2}");
            Console.WriteLine($"Середня оцінка з історії: {totalHist / filled:F2}");
            Console.WriteLine($"Максимальний середній бал: {maxAvg:F2}");
            Console.WriteLine($"Мінімальний середній бал: {minAvg:F2}");
            Console.WriteLine($"Кількість учнів зі середнім > 8: {countAbove8}");
        }
        else
        {
            Console.WriteLine("Учнів ще не додано.");
        }
    }

    static void Info()
    {
        Console.WriteLine("\n=== Інформація ===");
        Console.WriteLine("Це шкільний електронний журнал. Можна додавати учнів, переглядати оцінки та статистику.");
    }
}
