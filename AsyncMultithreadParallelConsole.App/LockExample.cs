namespace AsyncMultithreadParallelConsole.App;

public class LockExample
{
    private int loop = 0;
    private  object lockObj = new object();
    private Lock   lockObj2 = new Lock();
    public void Run()
    {

        RunOnThreads(5, Work);

        Console.WriteLine("Loop: {0}", loop);



    }

    public void Work()
    {
        
        Console.WriteLine("Thread {0} is working", Thread.CurrentThread.ManagedThreadId);
        for (int i = 0; i < 100000; i++)
        {
            
            //Monitor.Enter(lockObj);

            if (Monitor.TryEnter(lockObj, 1000))
            {
                try
                {
                    loop++;
                  
                }
                finally
                {
                    Monitor.Exit(lockObj);
                }
            }
            else
            {
                Console.WriteLine("Thread {0} could not acquire the lock", Thread.CurrentThread.ManagedThreadId);
            }
            
            // lock (lockObj)
            // {
            //     loop++;
            // }
            
            // using (lockObj2.EnterScope())
            // {
            //     loop++;
            // }
            
            // lockObj2.Enter();
            //
            // try
            // {
            //    
            //     loop++;
            // }
            // finally
            // {
            //     lockObj2.Exit();
            // }
          
            

        }
    }



    public static  void RunOnThreads(int threadCount, Action action)
    {
        var threads = new Thread[threadCount];
        for (int i = 0; i < threadCount; i++)
        {
            int threadNo = i;
            threads[i] = new Thread(() => action());
            threads[i].Start();
        }

        for (int i = 0; i < threadCount; i++)
        {
            threads[i].Join();

        }
        
    } 
}

