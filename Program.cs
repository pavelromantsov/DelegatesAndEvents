namespace DelegatesAndEvents
{
    public static class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=== Демонстрация делегатов и событий ===\n");

            DemoGetMax();
            Console.WriteLine(new string('=', 60));
            DemoFileSearcher();

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }

        // Демонстрация работы GetMax с разными делегатами
        static void DemoGetMax()
        {
            Console.WriteLine("--- Функция расширения GetMax ---\n");

            var students = new List<Student>
            {
                new() { Name = "Анна",    Age = 20, AverageGrade = 4.8 },
                new() { Name = "Борис",   Age = 22, AverageGrade = 4.2 },
                new() { Name = "Виктор",  Age = 19, AverageGrade = 4.9 },
                new() { Name = "Галина",  Age = 21, AverageGrade = 4.5 },
                new() { Name = "Дмитрий", Age = 23, AverageGrade = 4.1 }
            };

            var products = new List<Product>
            {
                new() { Title = "Ноутбук",  Price = 55000, StockCount = 12 },
                new() { Title = "Мышь",     Price = 1200,  StockCount = 45 },
                new() { Title = "Клавиатура", Price = 3500, StockCount = 20 },
                new() { Title = "Монитор",  Price = 22000, StockCount = 8  },
                new() { Title = "Наушники", Price = 7500,  StockCount = 30 }
            };

            // Поиск студента с максимальным средним баллом
            Console.WriteLine("Студенты:");
            foreach (var s in students) Console.WriteLine($"  {s}");

            var bestStudent = students.GetMax(s => (float)s.AverageGrade);
            Console.WriteLine($"\n🏆 Лучший студент (по среднему баллу): {bestStudent}\n");

            // Поиск самого старшего студента
            var oldestStudent = students.GetMax(s => s.Age);
            Console.WriteLine($"👴 Самый старший студент: {oldestStudent}\n");

            // Поиск самого дорогого товара
            Console.WriteLine("Товары:");
            foreach (var p in products) Console.WriteLine($"  {p}");

            var mostExpensive = products.GetMax(p => (float)p.Price);
            Console.WriteLine($"\n💰 Самый дорогой товар: {mostExpensive}\n");

            // Поиск товара с наибольшим остатком на складе
            var maxStock = products.GetMax(p => p.StockCount);
            Console.WriteLine($"📦 Товар с наибольшим остатком: {maxStock}\n");
        }

        // Демонстрация работы FileSearcher с событиями и отменой
        static void DemoFileSearcher()
        {
            Console.WriteLine("--- Обход каталога и события ---\n");

            string tempRoot = Path.Combine(Path.GetTempPath(),
                $"FileSearcherDemo_{Guid.NewGuid().ToString("N").AsSpan(0, 8)}");
            Directory.CreateDirectory(tempRoot);

            try
            {
                CreateTestFiles(tempRoot);

                Console.WriteLine($" Тестовый каталог: {tempRoot}\n");

                var searcher = new FileSearcher();

                // Сценарий: Полный обход без отмены 
                Console.WriteLine(" Сценарий: Полный обход каталога");
                Console.WriteLine(new string('-', 50));

                searcher.FileFound += OnFileFound_FullScan;
                searcher.Search(tempRoot);

                Console.WriteLine($"\n Обработка завершена. Найдено файлов: {searcher.FilesProcessed}");
                Console.WriteLine($"   Поиск был отменён: {searcher.WasCancelled}\n");

                searcher.FileFound -= OnFileFound_FullScan;

                // Сценарий: Обход с отменой после 3-го файла
                Console.WriteLine(" Сценарий: Обход с отменой после 3-го файла");
                Console.WriteLine(new string('-', 50));

                int counter = 0;
                void cancelHandler(object? sender, FileFoundEventArgs e)
                {
                    counter++;
                    Console.WriteLine($" [{counter}] Найден: {e.FileName} ({e.FileSize} байт)");

                    if (counter >= 3)
                    {
                        Console.WriteLine(" Отменяем поиск (достигнут лимит в 3 файла).");
                        e.Cancel = true;
                    }
                }

                searcher.FileFound += cancelHandler;
                searcher.Search(tempRoot);

                Console.WriteLine($"\n Обработка завершена. Найдено файлов: {searcher.FilesProcessed}");
                Console.WriteLine($"   Поиск был отменён: {searcher.WasCancelled}\n");

                searcher.FileFound -= cancelHandler;
            }
            finally
            {
                // Удаляем временный каталог
                if (Directory.Exists(tempRoot))
                    Directory.Delete(tempRoot, recursive: true);
            }
        }

        // Обработчик события для полного сканирования.
        static void OnFileFound_FullScan(object? sender, FileFoundEventArgs e)
        {
            Console.WriteLine($" Файл: {e.FileName,-20} | Размер: {e.FileSize,6} байт | Путь: {e.FilePath}");
        }

        //Создаёт тестовую структуру каталогов с файлами.
        static void CreateTestFiles(string rootPath)
        {
            var subDirs = new[] { "Documents", "Images", "Logs" };
            foreach (var dir in subDirs)
                Directory.CreateDirectory(Path.Combine(rootPath, dir));

            var files = new Dictionary<string, string>
            {
                { "readme.txt",                 "Корневой файл" },
                { "config.json",                "{\"key\": \"value\"}" },
                { Path.Combine("Documents", "report.docx"),  "Отчёт за квартал" },
                { Path.Combine("Documents", "notes.txt"),    "Заметки" },
                { Path.Combine("Images",    "photo.jpg"),    "JPEG_DATA" },
                { Path.Combine("Images",    "logo.png"),     "PNG_DATA" },
                { Path.Combine("Images",    "icon.svg"),     "<svg></svg>" },
                { Path.Combine("Logs",      "app.log"),      "2026-16-07 INFO Start" },
                { Path.Combine("Logs",      "error.log"),    "2025-05-01 ERROR Fail" },
            };

            foreach (var kvp in files)
                File.WriteAllText(Path.Combine(rootPath, kvp.Key), kvp.Value);
        }
    }
}
