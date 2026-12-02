namespace BookLend;

public class LoanRegistry {
    private readonly List<Book> _books = new List<Book>();
    public int Count => _books.Count;
    public void AddBook(Book book) {
        _books.Add(book);
    }
    public Book[] GetAllBooks() {
        return _books.ToArray();
    }
}