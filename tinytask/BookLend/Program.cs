namespace BookLend;

class Program {
    static void Main(string[] args) {
        var output = new Book("bok 1", "an author");
        var output2 = new Book("bok 2", "an author");
        var output3 = new Book("bok 3", "an author");
        var output4 = new Book("bok 4", "an author");
        
        Console.WriteLine($"{output.AsText}");

        var registry = new LoanRegistry();

        registry.AddBook(output);
        registry.AddBook(output2);
        registry.AddBook(output3);
        registry.AddBook(output4);
        
        Console.WriteLine("registry:");
        Console.WriteLine(registry.Count);
        foreach (var book in registry.GetAllBooks()) {
            Console.WriteLine(book.AsText);
        }
    }
}

// Book[] GetBooks() gir alle bøkene

// bool Lend(int number) låner ut bok nummer number (
// 1, 2, 3 …). Finnes ikke boka, eller er den utlånt: false

// bool Return(int number) leverer inn boka. Finnes den ikke,
// eller er den ikke utlånt: false

// I Program.cs: legg til fem bøker, lån ut én, prøv å låne
// den samme igjen, og skriv ut alle bøkene