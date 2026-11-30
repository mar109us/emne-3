namespace BookLend;

public class Book {
    private string Title { get; }
    private string Author { get; }
    public bool IsLoaned { get; private set; }

    public Book(string title, string author) {
        Title = title;
        Author = author;
        IsLoaned = false;
    };

    public bool Lend()
    {
        if (IsLoaned)
        {
            return false;
        }

        IsLoaned = true;
        return true;
    }

    public bool BookReturn() {
        if (!IsLoaned) { 
            return false; 
        }
        IsLoaned = false;
        return true;
    }

    public string AsText =>
        IsLoaned
            ? $"{Title} av {Author} – utlånt"
            : $"{Title} av {Author} – ledig";
};