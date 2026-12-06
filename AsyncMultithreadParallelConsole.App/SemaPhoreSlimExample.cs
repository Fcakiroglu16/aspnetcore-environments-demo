namespace AsyncMultithreadParallelConsole.App;

public class SemaPhoreSlimExample
{
    
    
    
    readonly SemaphoreSlim _semaphoreSlim = new SemaphoreSlim(3,5);
    
    public void Run()
    {
    Thread[] threads = new Thread[10];
    for (int i = 0; i < threads.Length; i++)
    {
        threads[i] = new Thread(DoWork);
        threads[i].Name = $"Thread {i + 1}";
        threads[i].Start();
       
        
        
    }
}
    private void DoWork()
    {
        _semaphoreSlim.Wait();
        try
        {
            Console.WriteLine($"{Thread.CurrentThread.Name} is running.");
            Thread.Sleep(1000); // Simulate work
            Console.WriteLine($"{Thread.CurrentThread.Name} is completed.");
        }
        finally
        {
            _semaphoreSlim.Release();
        }
    }
}