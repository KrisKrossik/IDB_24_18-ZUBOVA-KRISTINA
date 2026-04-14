//using System;
//using System.Net.Http;
//using System.Diagnostics;

//class Program
//{
//    static void Main()
//    {
//        Console.WriteLine("Синхрон\n");

//        string[] urls = {
//            "https://jsonplaceholder.typicode.com/posts/1",
//            "https://jsonplaceholder.typicode.com/users/1",
//            "https://jsonplaceholder.typicode.com/todos/1"
//        };

//        Stopwatch sw = Stopwatch.StartNew();

//        using (HttpClient client = new HttpClient())
//        {
//            for (int i = 0; i < urls.Length; i++)
//            {
//                Console.WriteLine($"Отправка запроса к серверу {i + 1}...");

//                try
//                {

//                    HttpResponseMessage response = client.GetAsync(urls[i]).Result;


//                    if (!response.IsSuccessStatusCode)
//                    {
//                        Console.WriteLine($"ОШИБКА: Сервер {i + 1} вернул негативный ответ (Код статуса: {response.StatusCode})");
//                        return; 
//                    }


//                    string json = response.Content.ReadAsStringAsync().Result;
//                    Console.WriteLine($"Ответ от сервера {i + 1} (формат JSON):");
//                    Console.WriteLine(json + "\n");
//                }
//                catch (Exception ex)
//                {
//                    Console.WriteLine($"Критическая сетевая ошибка на сервере {i + 1}: {ex.Message}");
//                    return;
//                }
//            }
//        }

//        sw.Stop();


//        Console.WriteLine($"Общее время работы всех запросов (синхронно): {sw.ElapsedMilliseconds} мс");
//        Console.ReadLine();
//    }
//}
using System;
using System.Net.Http;
using System.Diagnostics;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        Console.WriteLine("=== Версия 2: Асинхронное выполнение запросов ===\n");

        string[] urls = {
            "https://jsonplaceholder.typicode.com/posts/1",
            "https://jsonplaceholder.typicode.com/users/1",
            "https://jsonplaceholder.typicode.com/todos/1"
        };

        Stopwatch sw = Stopwatch.StartNew();

        using (HttpClient client = new HttpClient())
        {
            try
            {
             
                Task<HttpResponseMessage>[] tasks = new Task<HttpResponseMessage>[urls.Length];

                for (int i = 0; i < urls.Length; i++)
                {
                    Console.WriteLine($"Запуск асинхронного запроса к серверу {i + 1}...");
                    tasks[i] = client.GetAsync(urls[i]);
                }

              
                HttpResponseMessage[] responses = await Task.WhenAll(tasks);

                for (int i = 0; i < responses.Length; i++)
                {
              
                    if (!responses[i].IsSuccessStatusCode)
                    {
                        Console.WriteLine($"ОШИБКА: Сервер {i + 1} недоступен (Код статуса: {responses[i].StatusCode})");
                        return; 
                    }

         
                    string json = await responses[i].Content.ReadAsStringAsync();
                    Console.WriteLine($"Ответ от сервера {i + 1} (формат JSON):");
                    Console.WriteLine(json + "\n");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Произошла системная ошибка при обработке запросов: {ex.Message}");
                return;
            }
        }

        sw.Stop();

   
   
        Console.WriteLine($"Общее время работы (асинхронно): {sw.ElapsedMilliseconds} мс");
        Console.ReadLine();
    }
}