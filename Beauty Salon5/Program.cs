using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

struct Service
{
    public int Id;
    public string Name;
    public double Price;
    public int Duration;
}

class Program
{
    // Назви файлів
    const string ServicesPath = "services.csv";
    const string UsersPath = "users.csv";
    const string ServiceHeader = "Id,Name,Price,Duration";
    const string UserHeader = "Id,Email,PasswordHash";

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        InitializeFiles();

        if (AuthMenu())
        {
            ShowMainMenu();
        }
    }

    static void InitializeFiles()
    {
        if (!File.Exists(ServicesPath)) File.WriteAllLines(ServicesPath, new[] { ServiceHeader });
        if (!File.Exists(UsersPath)) File.WriteAllLines(UsersPath, new[] { UserHeader });
    }

    // --- БЛОК АВТОРИЗАЦІЇ ---

    static bool AuthMenu()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== ВХІД У СИСТЕМУ ===");
            Console.WriteLine("1. Авторизація");
            Console.WriteLine("2. Реєстрація");
            Console.WriteLine("0. Вихід");
            Console.Write("Вибір: ");
            string choice = Console.ReadLine();

            if (choice == "1") { if (Login()) return true; }
            else if (choice == "2") Register();
            else if (choice == "0") Environment.Exit(0);
        }
    }

    static void Register()
    {
        Console.Write("Введіть Email: ");
        string email = Console.ReadLine();

        // Перевірка на унікальність
        var users = File.ReadAllLines(UsersPath).Skip(1);
        foreach (var line in users)
        {
            if (line.Split(',')[1] == email)
            {
                Console.WriteLine("Цей Email вже зайнятий!");
                Console.ReadKey();
                return;
            }
        }

        Console.Write("Введіть пароль: ");
        string pass = Console.ReadLine();
        string hash = Convert.ToBase64String(Encoding.UTF8.GetBytes(pass)); // Просте хешування

        int id = GenerateId(UsersPath);
        File.AppendAllText(UsersPath, $"{id},{email},{hash}\n");
        Console.WriteLine("Реєстрація успішна!");
        Console.ReadKey();
    }

    static bool Login()
    {
        Console.Write("Email: ");
        string email = Console.ReadLine();
        Console.Write("Пароль: ");
        string pass = Console.ReadLine();
        string hash = Convert.ToBase64String(Encoding.UTF8.GetBytes(pass));

        var lines = File.ReadAllLines(UsersPath).Skip(1);
        foreach (var line in lines)
        {
            var parts = line.Split(',');
            if (parts.Length == 3 && parts[1] == email && parts[2] == hash) return true;
        }

        Console.WriteLine("Невірний логін або пароль!");
        Console.ReadKey();
        return false;
    }

    // --- БЛОК РОБОТИ З ПОСЛУГАМИ (CRUD через CSV) ---

    static void ShowMainMenu()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== САЛОН КРАСИ (CSV DATABASE) ===");
            Console.WriteLine("1. Додати послугу (Create)");
            Console.WriteLine("2. Вивести всі послуги (Read)");
            Console.WriteLine("3. Пошук за назвою");
            Console.WriteLine("4. Видалити за ID (Delete)");
            Console.WriteLine("5. Статистика");
            Console.WriteLine("0. Вихід");
            Console.Write("Ваш вибір: ");

            switch (Console.ReadLine())
            {
                case "1": AddService(); break;
                case "2": ShowServices(); break;
                case "3": SearchService(); break;
                case "4": DeleteService(); break;
                case "5": ShowStatistics(); break;
                case "0": return;
            }
        }
    }

    static int GenerateId(string path)
    {
        if (!File.Exists(path)) return 1;
        var lines = File.ReadAllLines(path).Skip(1);
        int max = 0;
        foreach (var line in lines)
        {
            var parts = line.Split(',');
            if (int.TryParse(parts[0], out int id) && id > max) max = id;
        }
        return max + 1;
    }

    static void AddService()
    {
        try
        {
            Console.Write("Назва: ");
            string name = Console.ReadLine();
            Console.Write("Ціна: ");
            double price = double.Parse(Console.ReadLine());
            Console.Write("Тривалість: ");
            int duration = int.Parse(Console.ReadLine());

            int id = GenerateId(ServicesPath);
            File.AppendAllText(ServicesPath, $"{id},{name},{price},{duration}\n");
            Console.WriteLine("Записано у файл!");
        }
        catch { Console.WriteLine("Помилка даних!"); }
        Console.ReadKey();
    }

    static List<Service> GetAllServices()
    {
        var list = new List<Service>();
        if (!File.Exists(ServicesPath)) return list;

        var lines = File.ReadAllLines(ServicesPath);
        // Перевірка шапки
        if (lines.Length > 0 && lines[0] != ServiceHeader)
        {
            Console.WriteLine("Критична помилка: Структура файлу пошкоджена!");
            return list;
        }

        foreach (var line in lines.Skip(1))
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            try
            {
                var p = line.Split(',');
                list.Add(new Service
                {
                    Id = int.Parse(p[0]),
                    Name = p[1],
                    Price = double.Parse(p[2]),
                    Duration = int.Parse(p[3])
                });
            }
            catch { /* Пропускаємо биті рядки */ }
        }
        return list;
    }

    static void ShowServices()
    {
        var services = GetAllServices();
        Console.WriteLine("\n{0,-5} | {1,-20} | {2,-10} | {3,-10}", "ID", "Назва", "Ціна", "Хв");
        Console.WriteLine(new string('-', 55));
        foreach (var s in services)
            Console.WriteLine("{0,-5} | {1,-20} | {2,-10} | {3,-10}", s.Id, s.Name, s.Price, s.Duration);
        Console.ReadKey();
    }

    static void DeleteService()
    {
        Console.Write("ID для видалення: ");
        if (int.TryParse(Console.ReadLine(), out int id))
        {
            var services = GetAllServices();
            var filtered = services.Where(s => s.Id != id).ToList();

            if (services.Count == filtered.Count)
                Console.WriteLine("ID не знайдено.");
            else
            {
                // Перезапис файлу
                var lines = new List<string> { ServiceHeader };
                lines.AddRange(filtered.Select(s => $"{s.Id},{s.Name},{s.Price},{s.Duration}"));
                File.WriteAllLines(ServicesPath, lines);
                Console.WriteLine("Видалено успішно.");
            }
        }
        Console.ReadKey();
    }

    static void SearchService()
    {
        Console.Write("Назва для пошуку: ");
        string query = Console.ReadLine().ToLower();
        var results = GetAllServices().Where(s => s.Name.ToLower().Contains(query));

        foreach (var s in results)
            Console.WriteLine($"Знайдено: ID:{s.Id} {s.Name} - {s.Price} грн");

        Console.ReadKey();
    }

    static void ShowStatistics()
    {
        var data = GetAllServices();
        if (data.Count == 0) return;

        double sum = data.Sum(s => s.Price);
        Console.WriteLine($"Кількість записів: {data.Count}");
        Console.WriteLine($"Макс. ціна: {data.Max(s => s.Price)}");
        Console.WriteLine($"Мін. ціна: {data.Min(s => s.Price)}");
        Console.WriteLine($"Середня ціна: {sum / data.Count:F2}");
        Console.ReadKey();
    }
}