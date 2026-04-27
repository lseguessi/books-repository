namespace BooksRegister;

public class Books
{
    public Guid id { get; set; }
    public string title { get; set; }
    public string author { get; set; }
    public BooksEnum genre { get; set; }
    public decimal price { get; set; }
    public int stock { get; set; }
    public DateTime? CreatAt { get; set; }
    public DateTime? UpdateAt { get; set; }
}