namespace _315D;

class Program {
    static void Main(string[] args) {
        CountWords output = new CountWords(Console.ReadLine());
        Console.WriteLine(output.Output);
        Console.WriteLine(output.Count);
    }
}