namespace AsyncMultithreadParallelConsole.App;

public class ThreadGracefulShotdownExample
{
    public bool IsStop = false;
    
    public void Run()
    {
        var thread1 = new Thread(Work);

        thread1.Start();
        
        
        
    }

    public void Work()
    {
        
        while (true)
        {
            if(IsStop)
                break;
            Console.WriteLine($"{Thread.CurrentThread.Name} is running.");
            Thread.Sleep(1000); // Simulate work
            Console.WriteLine($"{Thread.CurrentThread.Name} is completed.");
        }
        
        
    }
    
}