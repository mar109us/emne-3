namespace _315C;

class Program {
    static void Main(string[] args) {
        string input = Console.ReadLine();
        var text = new ReverseTo(input);
        var chars = text.Text.Reverse();

        string output = "";
        foreach (var character in chars) {
            output += character;
        }
        
        Console.WriteLine(output);
    }
}