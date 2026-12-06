using System.Collections.Concurrent;

namespace ConcurrencyCollection;

class Program
{
    static void Main(string[] args)
    {
        
        // Console.WriteLine("start");
        // var thread = new Thread(() =>
        // {
        //   Console.WriteLine("Thread started");
        // });
        // thread.Start();
        // Console.WriteLine("finish");
     
        
        BlockingCollection blockingCollection = new BlockingCollection();
        
        blockingCollection.Run();
        //
        // Console.WriteLine("Press any key to exit...");
        // list
        // var names = new List<string> { "John", "Jane", "Jack", "Jill" };
        // ConcurrentBag<string> concurrentNames = new ConcurrentBag<string>();
        //
        //
        //
        // var dictionary = new Dictionary<string, int>();
        // var concurrentDictionary = new ConcurrentDictionary<string, int>();
        //
        // var  queue = new Queue<string>(); // first in first out
        // var concurrentQueue = new ConcurrentQueue<string>();
        //
        // var stack = new Stack<string>(); // last in first out
        // var concurrentStack = new ConcurrentStack<string>();
        //
        //
        // Thread[] threads = new Thread[4];
        //
        // for (int i = 0; i < threads.Length; i++)
        // {
        //     threads[i] = new Thread(() =>
        //     {
        //         foreach (var name in names)
        //         {
        //
        //             concurrentDictionary[name] = name.Length;
        //             concurrentQueue.Enqueue(name);
        //             concurrentStack.Push(name);
        //         }
        //     });
        //     threads[i].Start();
        // }
        //
        // foreach (var thread in threads)
        // {
        //     thread.Join();
        // }
        //
        // Console.Write("Dictionary Names: ");
        // foreach (var name in concurrentDictionary)
        // {
        //     Console.Write(name.Key + " ");
        //
        // }
        //
        // Console.WriteLine();
        // Console.WriteLine("Queue Names: ");
        // while (concurrentQueue.TryDequeue(out var name))
        // {
        //     Console.WriteLine(name);
        // }
        //
        // Console.WriteLine("Stack Names: ");
        // while (concurrentStack.TryPop(out var stackName))
        // {
        //     Console.WriteLine(stackName);
        // }
    }
}