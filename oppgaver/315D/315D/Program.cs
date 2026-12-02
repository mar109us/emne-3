using System.Text.Json;

namespace _315D;

class Program {
    static void Main(string[] args) {
        Console.Clear();
        string fileName = "words.json";
        if (string.IsNullOrWhiteSpace(File.ReadAllText(fileName))) {
            File.WriteAllText(fileName, "[]");
        }
        while (true) {
            Console.Write("What to count?: ");
            CountWords output = new CountWords(Console.ReadLine());
            List<string> savedWords = JsonSerializer.Deserialize<List<string>>(File.ReadAllText(fileName));                                   
            foreach (var word in savedWords) {                               
                output.Words.Add(word);                                      
            }    
            Console.WriteLine(output.GetInfo());
            string JSON = JsonSerializer.Serialize(output.Words);
            File.WriteAllText(fileName, JSON);
            Console.WriteLine(JSON);
        }
    }
}