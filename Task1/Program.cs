namespace Task1;

public class Program
{
    static void Main(string[] args)
    {
        Task1 task1 = new Task1();

        Console.WriteLine(task1.Compress("tttexxxtt"));
        Console.WriteLine(task1.Decompress("t10ex3t2"));

        Console.ReadLine();
    }
}
