namespace BookLend;

class Program {
    static void Main(string[] args) {
        var output = new Book("A book", "an author");
        
        Console.WriteLine($"{output}");
    }
}