namespace _315D;

class Program {
    static void Main(string[] args) {
            Console.Clear();
        while (true) {
            Console.Write("What to count?: ");
            CountWords output = new CountWords(Console.ReadLine());
            Console.WriteLine($"'{output.Output}' contains {output.Count} words\n");
        }
    }
}