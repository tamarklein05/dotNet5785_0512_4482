partial class Program
{
    private static void Main(string[] args)
    {
        //Console.WriteLine("Hello, World!");
        Welcome0512();
        Welcome4482();
        Console.ReadKey();
    }
    static partial void Welcome4482();
    private static void Welcome0512()
    {
        Console.WriteLine("Enter your name:");
        string Name = Console.ReadLine();
        Console.WriteLine("{0}, welcome to my first console application", Name);
    }
}