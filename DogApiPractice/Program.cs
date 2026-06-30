using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.IO;  // ДОБАВЛЕНО
using Newtonsoft.Json;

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
            RunApiAsync().GetAwaiter().GetResult();
        }

        static async Task RunApiAsync()
        {
            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.Add("User-Agent", "C# Console Application");

                Console.WriteLine("--- ТЕСТ ЭНДПОИНТА 1: Случайная собака ---");
                try
                {
                    string imageJson = await client.GetStringAsync("https://dog.ceo/api/breeds/image/random");
                    DogImageResponse imageResult = JsonConvert.DeserializeObject<DogImageResponse>(imageJson);

                    if (imageResult?.status == "success")
                    {
                        Console.WriteLine($"Статус ответа: {imageResult.status}");
                        Console.WriteLine($"Ссылка на фото: {imageResult.message}\n");
                    }
                    else
                    {
                        Console.WriteLine("Не удалось получить картинку\n");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка при запросе картинки: {ex.Message}\n");
                }

                Console.WriteLine("--- ТЕСТ ЭНДПОИНТА 2: Список пород (первые 5) ---");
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

                        // НОВАЯ ФУНКЦИЯ - СОХРАНЕНИЕ В ФАЙЛ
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

                Console.WriteLine("\nНажмите Enter для выхода...");
                Console.ReadLine();
            }
        }

        // НОВЫЙ МЕТОД ДЛЯ СОХРАНЕНИЯ В ФАЙЛ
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

                Console.WriteLine($"\n✅ Список пород сохранен на рабочий стол: {fullPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n❌ Ошибка при сохранении файла: {ex.Message}");
            }
        }
    }
}