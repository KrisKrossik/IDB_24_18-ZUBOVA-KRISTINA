using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Diagnostics;

class Program
{
    static string filePath = "data.txt";
    static List<string> log = new List<string>();
    static int grandTotal = 0;

    static Semaphore semaphore = new Semaphore(3, 3); 
    static object logLock = new object();
    static Mutex totalMutex = new Mutex();

    static void Main()
    {
 
        List<int[]> dataSets = LoadOrGenerateData();


        Thread[] threads = new Thread[15];
        Stopwatch sw = Stopwatch.StartNew();

        for (int i = 0; i < 15; i++)
        {
            int setId = i;
            threads[i] = new Thread(() => ProcessSet(dataSets[setId], setId));
            threads[i].Start();
        }

        foreach (var t in threads) t.Join();
        sw.Stop();


        Console.WriteLine("\nЛОГ РЕЗУЛЬТАТОВ ");
        lock (logLock) { log.ForEach(Console.WriteLine); }

        Console.WriteLine($"\nОбщий итог: {grandTotal}");
        Console.WriteLine($"Время: {sw.ElapsedMilliseconds} мс");
        Console.ReadLine();
    }

    static List<int[]> LoadOrGenerateData()
    {
        if (!File.Exists(filePath))
        {
            Console.WriteLine("Генерация новых данных");
            Random r = new Random();
            List<int[]> sets = new List<int[]>();
            using (StreamWriter sw = new StreamWriter(filePath))
            {
                for (int i = 0; i < 15; i++)
                {
                    int[] arr = Enumerable.Range(0, 100).Select(_ => r.Next(1, 101)).ToArray();
                    sets.Add(arr);
                    sw.WriteLine(string.Join(" ", arr)); 
                }
            }
            return sets;
        }
        else
        {
            Console.WriteLine("Чтение данных из файла...");
            return File.ReadAllLines(filePath)
                       .Select(line => line.Split(' ').Select(int.Parse).ToArray())
                       .ToList();
        }
    }

    static void ProcessSet(int[] numbers, int setId)
    {
        semaphore.WaitOne(); 
        try
        {
            int sum = numbers.Sum();
            int threadId = Thread.CurrentThread.ManagedThreadId;

       
            lock (logLock)
            {
                log.Add($"Набор {setId + 1}: Сумма = {sum}, Поток = {threadId}");
            }

      
            totalMutex.WaitOne();
            try { grandTotal += sum; }
            finally { totalMutex.ReleaseMutex(); }
        }
        finally
        {
            semaphore.Release();
        }
    }
}





