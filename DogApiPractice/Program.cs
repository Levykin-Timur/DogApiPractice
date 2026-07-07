using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.IO;
using Newtonsoft.Json;
// Dog API Practice v2.0 - Updated 2026

namespace DogApiPractice
{
    public class DogImageResponse
    {
        public string message { get; set; }
        public string status { get; set; }
    }

    public class DogBreedsResponse
    {
        public Dictionary<string, List<string>> message { get; set; }
        public string status { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Запускаем нужный режим
            if (args.Length > 0)
            {
                switch (args[0].ToLower())
                {
                    case "--help":
                    case "-h":
                        ShowHelp();
                        break;
                    case "--image":
                    case "-i":
                        RunApiAsync("image").GetAwaiter().GetResult();
                        break;
                    case "--breeds":
                    case "-b":
                        RunApiAsync("breeds").GetAwaiter().GetResult();
                        break;
                    case "--all":
                    case "-a":
                        RunApiAsync("all").GetAwaiter().GetResult();
                        break;
                    default:
                        Console.WriteLine($" Неизвестный аргумент: {args[0]}");
                        ShowHelp();
                        break;
                }
            }
            else
            {
                RunApiAsync("all").GetAwaiter().GetResult();
            }
        }

        static void ShowHelp()
        {
            Console.WriteLine("Dog API Practice - консольное приложение");
            Console.WriteLine(new string('=', 40));
            Console.WriteLine("Использование:");
            Console.WriteLine("  DogApiPractice.exe              - полный вывод");
            Console.WriteLine("  DogApiPractice.exe --image      - только случайная картинка");
            Console.WriteLine("  DogApiPractice.exe --breeds     - только список пород");
            Console.WriteLine("  DogApiPractice.exe --all        - полный вывод");
            Console.WriteLine("  DogApiPractice.exe --help       - показать справку");
            Console.WriteLine();
            Console.WriteLine("Короткие версии:");
            Console.WriteLine("  -i    --image");
            Console.WriteLine("  -b    --breeds");
            Console.WriteLine("  -a    --all");
            Console.WriteLine("  -h    --help");
            Console.WriteLine("\nНажмите Enter для выхода...");
            Console.ReadLine();
        }

        static async Task RunApiAsync(string mode = "all")
        {
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();

            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.Add("User-Agent", "C# Console Application");

                if (mode == "all" || mode == "image")
                {
                    Console.WriteLine("--- ТЕСТ ЭНДПОИНТА 1: Случайная собака ---");
                    try
                    {
                        string imageJson = await client.GetStringAsync("https://dog.ceo/api/breeds/image/random");
                        DogImageResponse imageResult = JsonConvert.DeserializeObject<DogImageResponse>(imageJson);

                        if (imageResult?.status == "success")
                        {
                            Console.WriteLine($"Статус ответа: {imageResult.status}");
                            Console.WriteLine($"Ссылка на фото: {imageResult.message}\n");
                            Console.WriteLine();
                            
                        }
                        else
                        {
                            WriteLineColored("Не удалось получить картинку", ConsoleColor.Red);
                        }
                    }
                    catch (Exception ex)
                    {
                        WriteLineColored($"Ошибка при запросе: {ex.Message}", ConsoleColor.Red);
                    }
                }

                if (mode == "all" || mode == "breeds")
                {
                    Console.WriteLine(new string('-', 40)); // separator line
                    Console.WriteLine("--- ТЕСТ ЭНДПОИНТА 2: Список пород ---");
                    try
                    {
                        string breedsJson = await client.GetStringAsync("https://dog.ceo/api/breeds/list/all");
                        DogBreedsResponse breedsResult = JsonConvert.DeserializeObject<DogBreedsResponse>(breedsJson);

                        if (breedsResult?.status == "success")
                        {
                            Console.WriteLine($"Статус ответа: {breedsResult.status}");
                            Console.WriteLine("Некоторые доступные породы:");

                            int count = 0;
                            foreach (var breed in breedsResult.message.Keys)
                            {
                                if (count >= 5) break;

                                if (breedsResult.message[breed].Count > 0)
                                {
                                    Console.WriteLine($"- {breed} (подвиды: {string.Join(", ", breedsResult.message[breed])})");
                                }
                                else
                                {
                                    Console.WriteLine($"- {breed}");
                                }
                                count++;
                            }
                            // Подсчет общего количества пород
                            int totalBreeds = breedsResult.message.Count;
                            int totalSubBreeds = 0;
                            foreach (var breed in breedsResult.message)
                            {
                                totalSubBreeds += breed.Value.Count;
                            }

                            WriteLineColored($"\nСтатистика:", ConsoleColor.Cyan);
                            WriteLineColored($"   Всего пород: {totalBreeds}", ConsoleColor.Yellow);
                            WriteLineColored($"   Всего подвидов: {totalSubBreeds}", ConsoleColor.Yellow);

                            // Сохраняем все породы в файл
                            await SaveBreedsToFile(breedsResult);
                        }
                        else
                        {
                            Console.WriteLine("Не удалось получить список пород");
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Ошибка при запросе пород: {ex.Message}");
                    }
                }

                stopwatch.Stop();
                WriteLineColored($"\nВремя выполнения: {stopwatch.ElapsedMilliseconds} мс", ConsoleColor.Magenta);
            }

            Console.WriteLine("\nНажмите Enter для выхода...");
            Console.ReadLine();
        }

        static async Task SaveBreedsToFile(DogBreedsResponse breedsResult)
        {
            try
            {
                // Сохраняем на рабочий стол
                string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                string fileName = $"breeds_{DateTime.Now:yyyy-MM-dd_HH-mm}.txt";
                string fullPath = Path.Combine(desktopPath, fileName);

                using (StreamWriter writer = new StreamWriter(fullPath))
                {
                    writer.WriteLine($"Список пород собак (получен: {DateTime.Now})");
                    writer.WriteLine(new string('=', 50));

                    foreach (var breed in breedsResult.message)
                    {
                        if (breed.Value.Count > 0)
                        {
                            writer.WriteLine($"• {breed.Key} (подвиды: {string.Join(", ", breed.Value)})");
                        }
                        else
                        {
                            writer.WriteLine($"• {breed.Key}");
                        }
                    }
                }

                WriteLineColored($"\n Список пород сохранен на рабочий стол: {fileName}", ConsoleColor.Green);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n Ошибка при сохранении файла: {ex.Message}");
            }
        }
        static void WriteColored(string text, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.Write(text);
            Console.ResetColor();
        }

        static void WriteLineColored(string text, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(text);
            Console.ResetColor();
        }
    }
}