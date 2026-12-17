using System.Collections.Concurrent;
using System.Diagnostics;

void Task1()
{
    int generalCounter = 0;
    object locker = new();
    List<Thread> threadsSync = [];
    List<Thread> threads = [];

    for (int i = 0; i < 10; i++)
    {
        RunSafeTest();
        Console.WriteLine($"[{i}]Значение с учетом синхронизации потоков: {generalCounter}");
        generalCounter = 0;
        RunTest();
        Console.WriteLine($"[{i}]Значение без учета синхронизации потоков: {generalCounter}");
        generalCounter = 0;
    }


    void IncreaseSafe()
    {
        int i = 0;
        while (i != 1000)
        {
            Interlocked.Increment(ref generalCounter);
            i++;
        }
        //или:
        //lock (locker)
        //{
        //    int i = 0;
        //    while (i != 1000)
        //    {
        //        generalCounter++;
        //        i++;
        //    }
        //}
    }

    void Increase()
    {
        int i = 0;
        while (i != 1000)
        {
            generalCounter++;
            i++;
        }
    }

    void RunSafeTest()
    {
        threadsSync.Clear();
        for (int i = 0; i < 5; i++)
        {
            threadsSync.Add(new Thread(IncreaseSafe));
        }
        foreach (var thread in threadsSync)
        {
            if (thread is Thread)
            {
                thread.Start();
            }
        }
        foreach (var thread in threadsSync)
        {
            if (thread is Thread)
            {
                thread.Join();
            }
        }

    }

    void RunTest()
    {
        threads.Clear();
        for (int i = 0; i < 5; i++)
        {
            threads.Add(new Thread(Increase));
        }
        foreach (var thread in threads)
        {
            if (thread is Thread)
            {
                thread.Start();
            }
        }
        foreach (var thread in threads)
        {
            if (thread is Thread)
            {
                thread.Join();
            }
        }
    }
}

void Task2()
{
    Stopwatch sw = new();
    int[] numbers;
    List<Thread> threads = [];
    int result = 0;
    int[] partialSum = new int[4];

    AddRandomValues();

    int sizePart = numbers.Length / 4;

    sw.Start();
    for (int i = 0; i < 4; i++)
    {
        int index = i;
        int start = index * sizePart;
        int end = start + sizePart;

        threads.Add(new Thread(() =>
        {
            int sum = 0;

            for (int j = start; j < end; j++)
            {
                sum += numbers[j];
            }

            partialSum[index] = sum;
        }));

        threads[i].Start();
    }
    foreach (var thread in threads)
    {
        thread.Join();
    }
    result = partialSum.Sum();
    sw.Stop();
    Console.WriteLine(result);
    Console.WriteLine($"Время (многопоточно): {sw.Elapsed.TotalMilliseconds:F3} мс");

    result = 0;
    sw.Reset();
    sw.Start();
    result = numbers.Sum();
    sw.Stop();
    Console.WriteLine(result);
    Console.WriteLine($"Время (в одном потоке): {sw.Elapsed.TotalMilliseconds:F3} мс");

    void AddRandomValues()
    {
        numbers = [.. Enumerable.Range(0, 1_000_000).Select( _ => Random.Shared.Next(1, 100))];
    }
}

async Task Task3()
{
    Stopwatch sw = new();
    SemaphoreSlim semaphore = new (3, 3);
    List<Task> tasks = [];

    sw.Start();
    for (int i = 0; i < 20; i++)
    {
        tasks.Add(PrintMessage(i + 1));
    }
    await Task.WhenAll(tasks);
    sw.Stop();
    Console.WriteLine($"Время: {sw.Elapsed.TotalSeconds:F3} сек");

    async Task PrintMessage(int number)
    {
        await semaphore.WaitAsync();
        try
        {
            Console.WriteLine($"[{number}] Начало обработки...");
            await Task.Delay(Random.Shared.Next(1000, 3000));
            Console.WriteLine($"[{number}] Завершение обработки...");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
        finally
        {
            
            semaphore.Release();
        } 
    }
}

void Task4()
{
    using var queue = new BlockingCollection<int>();
    List<Thread> threads = [];
    threads.Add(new Thread(Consumer));
    threads.Add(new Thread(Producer));

    foreach (var thread in threads)
    {
        thread.Start();
    }
    foreach (var thread in threads)
    {
        thread.Join();
    }

    void Consumer()
    {
        foreach (var item in queue.GetConsumingEnumerable())
        {
            Console.WriteLine($"Обработано: {item}");
        }
    }

    void Producer()
    {
        try
        {
            for (int i = 0; i < 10; i++)
            {
                Thread.Sleep(Random.Shared.Next(500, 1500));
                queue.Add(i + Random.Shared.Next(1, 100));
            }
        }
        finally
        {
            queue.CompleteAdding();
        }
    }
}

int numberOfTask = 0;
try
{
    Console.WriteLine("Меню выполнения:\n" +
                      "1 - решение первой задачи;\n" +
                      "2 - решение второй задачи;\n" +
                      "3 - решение третьей задачи;\n" +
                      "4 - решение четвертой задачи;\n" +
                      "5 - выход из программы;\n");
    while (true)
    {
        string? input = "";
        while (string.IsNullOrEmpty(input))
        {
            Console.WriteLine("Введите номер задачи для выполнения: ");
            input = Console.ReadLine();
            _ = int.TryParse(input, out numberOfTask);
        }
        switch (numberOfTask)
        {
            case 1:
                Task1(); break;
            case 2:
                Task2(); break;
            case 3:
                await Task3(); break;
            case 4:
                Task4(); break;
            case 5:
                Console.WriteLine("Завершение программы");
                Environment.Exit(0);
                break;
        }
    }
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}