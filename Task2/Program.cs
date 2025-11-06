namespace Task2;

public class Program
{
    static void Main(string[] args)
    {
        Server.AddToCount(5);
        Console.WriteLine(Server.GetCount());

        var tasks = new List<Task>();
        for (int i = 0; i < 10; i++)
        {
            tasks.Add(Task.Run(() => Server.AddToCount(1)));
        }
        Task.WaitAll(tasks.ToArray());
        Console.WriteLine($"Final count: {Server.GetCount()}");

        Console.ReadLine();
    }
}
