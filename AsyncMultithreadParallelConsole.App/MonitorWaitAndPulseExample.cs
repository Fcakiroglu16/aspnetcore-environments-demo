namespace AsyncMultithreadParallelConsole.App;

public class MonitorWaitAndPulseExample
{
    private readonly object lockObj = new object();
    private bool isWorkDone = false;

    public void Run()
    {
        Thread waiter = new Thread(Wait) { Name = "Bekleyen" };
        Thread worker = new Thread(Work) { Name = "Çalışan" };

        waiter.Start();
        worker.Start();
        waiter.Join();
        worker.Join();
    }

    private void Wait()
    {
        lock (lockObj)
        {
            Console.WriteLine("{0} (Thread Id: {1}): İş bitene kadar bekliyorum...", Thread.CurrentThread.Name, Thread.CurrentThread.ManagedThreadId);

            // Wait, lock'u bırakır ve Pulse gelene kadar thread'i uyutur.
            // while: Pulse, Wait'ten önce gelirse sonsuza kadar beklememek için.
            while (!isWorkDone)
            {
                Monitor.Wait(lockObj);
            }

            Console.WriteLine("{0} (Thread Id: {1}): Pulse geldi, devam ediyorum.", Thread.CurrentThread.Name, Thread.CurrentThread.ManagedThreadId);
        }
    }

    private void Work()
    {

        
        Console.WriteLine("{0} (Thread Id: {1}): Çalışıyorum...", Thread.CurrentThread.Name, Thread.CurrentThread.ManagedThreadId);
        Thread.Sleep(2000); // uzun süren bir iş

        lock (lockObj)
        {
            isWorkDone = true;
            Console.WriteLine("{0} (Thread Id: {1}): İşim bitti, Pulse gönderiyorum.", Thread.CurrentThread.Name, Thread.CurrentThread.ManagedThreadId);

            // Bekleyen thread'i uyandırır. Lock bırakılınca o thread devam eder.
            Monitor.Pulse(lockObj);
        }
    }
}
