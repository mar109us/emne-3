using System.Text.Json;

namespace _315D;

class Program {
    static void Main(string[] args) {
        Console.Clear();
        string fileName = "words.json"; 
        while (true) {
            Console.Write("What to count?: ");
            CountWords output = new CountWords(Console.ReadLine());
            Console.WriteLine(output.GetInfo());
            string JSON = JsonSerializer.Serialize(output.Words);
            File.WriteAllText(fileName, JSON);
            Console.WriteLine(JSON);
            foreach (var word in File.ReadAllText(fileName)) {
                output.Words.Add($"{word}");
            }
        }
    }
}