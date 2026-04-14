
using System;
using System.Threading;
using System.Diagnostics;

class Program
{

    static int totalPrimes = 0;


    static object locker = new object();
    static Mutex mutex = new Mutex();
    static Semaphore semaphore = new Semaphore(1, 1); 

    static void Main()
    {
   
        RunVersion(1, "Monitor (lock)");
        Console.WriteLine("нажми пробел, чтобы перейти к версии 2");
        Console.ReadLine();
        RunVersion(2, "Mutex");
        Console.WriteLine("нажми пробел, чтобы перейти к версии 3");
        Console.ReadLine();
        RunVersion(3, "Semaphore");
        Console.ReadLine();

        Console.WriteLine("Все проверки завершены. Нажмите пробел для выхода");
        Console.ReadLine();
    }


    static void RunVersion(int version, string versionName)
    {
        totalPrimes = 0; 
        int threadCount = 4; 
        int maxNumber = 10000;
        Thread[] threads = new Thread[threadCount];

        Stopwatch sw = Stopwatch.StartNew();

   
        for (int i = 0; i < threadCount; i++)
        {
            int threadId = i;
            int range = maxNumber / threadCount;
            int start = threadId * range + 1;
            int end = (threadId == threadCount - 1) ? maxNumber : (threadId + 1) * range;

           
            threads[i] = new Thread(() => DoWork(start, end, threadId, version));
            threads[i].Start();
        }

       
        foreach (Thread t in threads) t.Join();

        sw.Stop();


        Console.WriteLine($"\nИТОГ: Версия {version} ({versionName})");
        Console.WriteLine($"Найдено простых чисел: {totalPrimes}");
        Console.WriteLine($"Время выполнения: {sw.ElapsedMilliseconds} мс");
       
    }

  
    static void DoWork(int start, int end, int id, int version)
    {
        for (int n = start; n <= end; n++)
        {
          
            Console.WriteLine($"Версия {version} | Поток {id}: проверяет число {n}");

            if (IsPrime(n)) 
            {
    
                if (version == 1)
                {
                  
                    lock (locker)
                    {
                        totalPrimes++;
                    }
                }
                else if (version == 2)
                {
                    
                    mutex.WaitOne();
                    try { totalPrimes++; }
                    finally { mutex.ReleaseMutex(); }
                }
                else if (version == 3)
                {
               
                    semaphore.WaitOne();
                    try { totalPrimes++; }
                    finally { semaphore.Release(); }
                }
            }
        }
    }


    static bool IsPrime(int number)
    {
        if (number < 2) return false;
        for (int i = 2; i * i <= number; i++)
            if (number % i == 0) return false;
        return true;
    }
}