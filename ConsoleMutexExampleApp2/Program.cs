namespace ConsoleMutexExampleApp2;

class Program
{
    const string mutexName="Global\\ConsoleMutex";
    
    static void Main(string[] args)
    {
        using (var mutex = new System.Threading.Mutex(false, mutexName, out bool createdNew))
        {
            if (!createdNew)
            {
                Console.WriteLine("Another instance is already running.");
                return;
            }

            Console.WriteLine("ConsoleMutexExampleApp2 is running!");
            
            
            Console.ReadLine();
        }
    }
}