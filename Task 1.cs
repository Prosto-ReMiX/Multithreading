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

