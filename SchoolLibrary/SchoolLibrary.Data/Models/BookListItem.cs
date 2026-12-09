namespace SchoolLibrary.Data.Models;

public class BookListItem
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public string Author { get; set; } = null!;
    public int Year { get; set; }
    public string GenreName { get; set; } = null!;
    public int TotalCopies { get; set; }
    public int AvailableCopies { get; set; }
}