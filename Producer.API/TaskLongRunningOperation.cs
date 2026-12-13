namespace Producer.API;
















public class TaskLongRunningOperation
{
    public async Task RunAsync(CancellationToken cancellationToken)
    {

        var task1 = Task.Run(() =>
        {
            var httpClient = new HttpClient();
            var response = httpClient.GetAsync("https://jsonplaceholder.typicode.com/todos/1").Result;
            var content = response.Content.ReadAsStringAsync().Result;

            return content;


        });
        
        task1.ContinueWith(t =>
        {
            var result = t.Result;
            Console.WriteLine($"Task 1 completed with result: {result}");
        }, TaskContinuationOptions.LongRunning);
        
        
        
        // db
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        

        
        await Task.Factory.StartNew(() =>
        {
            Console.WriteLine("Long running operation started.");

            return 10;

        }, cancellationToken, TaskCreationOptions.LongRunning, TaskScheduler.Default);
        
        
        
        var task = Task.Run(() =>
        {
            Console.WriteLine("Long running operation started.");

            return 10;

        });

        await task.ContinueWith(t =>
        {
     
            
            
        }, TaskContinuationOptions.LongRunning);


    }
}
