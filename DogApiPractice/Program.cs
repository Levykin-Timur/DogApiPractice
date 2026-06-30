using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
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
                    // ИСПРАВЛЕННЫЙ URL:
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
                    // ИСПРАВЛЕННЫЙ URL:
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

                            // Учитываем подвиды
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
    }
}