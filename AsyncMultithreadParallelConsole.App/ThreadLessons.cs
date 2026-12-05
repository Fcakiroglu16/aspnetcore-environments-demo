namespace AsyncMultithreadParallelConsole.App;

public class ThreadLessons
{
    public void Run()
    {
        Console.WriteLine("Thead Lessons");

        int loop = 0;
        var lock2 = new Lock();
        var thread = new Thread(() =>
        {
            for (int i = 1; i <= 100000; i++)
            {

                // lock2.Enter();
                // loop++;
                // lock2.Exit();

                // using (lock2.EnterScope())
                // {
                //     loop++;
                // }

            }
        });
        var thread2 = new Thread(() =>
        {
            for (int i = 1; i <= 100000; i++)
            {

                // lock2.Enter();
                // loop++;
                // lock2.Exit();
                // using (lock2.EnterScope())
                // {
                //     loop++;
                // }
            }
        });

        thread.Start();
        thread2.Start();

        thread.Join();
        thread2.Join();

        Console.WriteLine($"Loop: {loop}");
    }
}
