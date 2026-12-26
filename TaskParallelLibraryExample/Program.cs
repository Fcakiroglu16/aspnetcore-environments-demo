using Microsoft.EntityFrameworkCore;
using TaskParallelLibraryExample.Models;

namespace TaskParallelLibraryExample;

internal class Program
{
    private async static Task Main(string[] args)
    {
        var option = new DbContextOptionsBuilder<AppDbContext>().UseInMemoryDatabase("example-db").Options;

        var dbContext = new AppDbContext(option);

        await dbContext.Database.EnsureCreatedAsync();


        var result1 = Enumerable.Range(start: 0, count: 100).Where(i => i % 2 == 0).ToList();
        var result2 = Enumerable.Range(start: 0, count: 10000).AsParallel().Where(i => i % 2 == 0).ToList();


        foreach (var c in result2)
        {
            Console.WriteLine(c);
        }





        //   var products = dbContext.Products.ToList();
        //
        //
        //   var totalPrice = 0m;
        //
        //   foreach (var product in products)
        //   {
        //       totalPrice += product.Price;
        //       
        //   }
        //
        //
        //   Console.WriteLine($"totalPrice :{totalPrice}");
        //
        //
        // var totalPrice2 = products.AsParallel().Sum(x => x.Price);
        //
        //
        // products.AsParallel().ForAll(x => totalPrice += x.Price);
        //
        // Console.WriteLine($"totalPrice2 :{totalPrice2}");
        //






        // var numbers = Enumerable.Range(start: 0, count: 1000).ToList();
        //
        //
        //
        // var total = 0;
        //
        // var threadCount = 0;
        //
        // Parallel.ForEach(numbers, () => 0, (number, state, subTotal) =>
        // {
        //
        //     subTotal += number;
        //
        //     return subTotal;
        // }, subTotal =>
        // {
        //     Interlocked.Increment(ref threadCount);
        //     Interlocked.Add(ref total, subTotal);
        // });
        // Console.WriteLine($"total :{total}");
        // Console.WriteLine($"threadCount :{threadCount}");
        //


        // Parallel.For(fromInclusive: 0, toExclusive: 100,
        //     () => 0,
        //     (numbers, state, subTotal) =>
        //     {
        //         
        //         subTotal += numbers;
        //         return subTotal;
        //     }, 
        //     subTotal => Interlocked.Add(ref total, subTotal)
        // );











        // Parallel.ForEach(numbers, new ParallelOptions
        // {
        //     MaxDegreeOfParallelism = 4
        // }, item =>
        // {
        //     Console.WriteLine(item);
        //
        //
        //     Interlocked.Add(ref total, item);
        //
        //
        // });
        //
        // Console.WriteLine($"total :{total}");













        //   
        //   var task1 =  new HttpClient().GetAsync("http://www.google.com");
        //   
        //   var task2 = new HttpClient().GetAsync("http://www.microsoft.com");£
        //   
        //   
        //   
        //   await Task.WhenAll(task1,task2);
        //   
        //  
        //   
        //   
        //   
        //   
        //   
        //   
        //   
        //   
        //   
        //   
        //   
        //   
        //   
        //   
        //   
        //  Task.Run(() => Console.WriteLine("Hello, World!"));
        //  
        //  Task.Factory.StartNew(()=> Console.WriteLine("Hello, World!"), TaskCreationOptions.LongRunning); // new Thread
        //  
        //  // 10_000 1000_000  
        //
        //
        //
        //  
        //  
        //  
        //  
        //  
        //  
        // // Parallel.For(1,100, item => Console.WriteLine(item));
        //  
        //  
        //  
        //  foreach (var item in numbers)
        //  {
        //      Task.Run(() => Console.WriteLine(item));
        //  }


    }
}
