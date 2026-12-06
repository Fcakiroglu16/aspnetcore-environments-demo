namespace ConcurrencyCollection;

public record UserCreatedEvent(string UserName, string Email);
public class BlockingCollection
{
    public void Run()
    {
        var blockingCollection = new System.Collections.Concurrent.BlockingCollection<string>();
        
        Thread[] threads = new Thread[4];
        
        for (int i = 0; i < threads.Length; i++)
        {
            threads[i] = new Thread(() =>
            {
                foreach (var name in new List<string> { "John", "Jane", "Jack", "Jill" })
                {
                    
                    blockingCollection.Add($"{name}");
                    Console.WriteLine($"Thread {Thread.CurrentThread.ManagedThreadId} produced: {name}");
                }
            });
            threads[i].Start();
        }

  
    

      
        Thread[] consumerThreads = new Thread[2];


        for (int i = 0; i < consumerThreads.Length; i++)
        {
            consumerThreads[i] = new Thread(() =>
            {

                while (blockingCollection.TryTake(out var name))
                {
                    Console.WriteLine($"Thread {Thread.CurrentThread.ManagedThreadId} consumed: {name}");
                }
                
                
             // while (!blockingCollection.IsCompleted)
             //    {
             //        try
             //        {
             //            var name = blockingCollection.Take();
             //            Console.WriteLine($"Thread {Thread.CurrentThread.ManagedThreadId} consumed: {name}");
             //        }
             //        catch (InvalidOperationException)
             //        {
             //            // The collection is empty and has been marked as complete for adding.
             //            break;
             //        }
             //    }
             //    
                
                // foreach (var name in blockingCollection.GetConsumingEnumerable())
                // {
                //     Console.WriteLine($"Thread {Thread.CurrentThread.ManagedThreadId} consumed: {name}");
                // }
            });
            consumerThreads[i].Start();
        }
   
        foreach (var thread in threads)
        {
            thread.Join();
         
        }
        blockingCollection.CompleteAdding(); 
        foreach (var thread in consumerThreads)
        {
            thread.Join();
        
        }
        
        
     
        
        
      
    }
}