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
    Random random = new();
    Stopwatch sw = new();
    int[] numbers = new int[1000000];
    List<Thread> threads = [];
    int result = 0;
    int[] partialSum = new int[4];
    object? locker = new();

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
    sw.Stop();
    foreach (var thread in threads)
    {
        thread.Join();
    }
    result = partialSum.Sum();
    TimeSpan ts = sw.Elapsed;
    string time = string.Format("{0:00}.{0:00}", ts.Seconds, ts.Milliseconds);
    Console.WriteLine(result);
    Console.WriteLine($"Параллельная обработка: {time}");

    result = 0;
    sw.Reset();
    var thread2 = new Thread(() => result = numbers.Sum());
    sw.Start();
    thread2.Start();
    sw.Stop();
    thread2.Join();
    ts = sw.Elapsed;
    time = string.Format("{0:00}.{0:00}", ts.Seconds, ts.Milliseconds);
    Console.WriteLine(result);
    Console.WriteLine($"Обработка в одном потоке: {time}");

    void AddRandomValues()
    {
        numbers = [.. Enumerable.Range(0, 1_000_000).Select( _ => Random.Shared.Next(1, 100))];
    }
}
void Task3()
{

}
void Task4()
{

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
                Task3(); break;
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

