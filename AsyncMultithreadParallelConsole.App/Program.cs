using AsyncMultithreadParallelConsole.App;






// var lockExample = new LockExample();
// lockExample.Run();




var threadGracefulShotdownExample = new ThreadGracefulShotdownExample();
threadGracefulShotdownExample.Run();

Thread.Sleep(2000);
threadGracefulShotdownExample.IsStop = true; // Signal the thread to stop gracefully
Console.WriteLine("Signaled the thread to stop gracefully.");


Console.ReadLine();

// var semaphoreSlimExample = new SemaPhoreSlimExample();
// semaphoreSlimExample.Run();

// var monitorExample = new MonitorWaitAndPulseExample();
// monitorExample.Run();
