using Microsoft.EntityFrameworkCore;
using SchoolLibrary.Data.Models;

namespace SchoolLibrary.Data.Repositories;

public class EfBookRepository : IBookRepository
{
    private readonly LibraryDbContext context;

    public EfBookRepository(LibraryDbContext context)
    {
        this.context = context;
    }

    public List<BookListItem> GetList(string? search)
    {
        var query = context.Books.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(b =>
                b.Title.Contains(search) ||
                b.Author.Contains(search));
        }

        return query
            .OrderBy(b => b.Title)
            .Select(b => new BookListItem
            {
                Id = b.Id,
                Title = b.Title,
                Author = b.Author,
                Year = b.Year,
                GenreName = b.Genre.Name,
                TotalCopies = b.TotalCopies,
                AvailableCopies = b.TotalCopies -
                                  b.Loans.Count(l => l.ReturnDate == null)
            })
            .ToList();
    }

    public Book? GetById(int id)
    {
        return context.Books
            .Include(b => b.Genre)
            .Include(b => b.Loans)
            .FirstOrDefault(b => b.Id == id);
    }

    public void Add(Book book)
    {
        context.Books.Add(book);
        context.SaveChanges();
    }

    public void Update(Book book)
    {
        context.SaveChanges();
    }

    public void Delete(Book book)
    {
        context.Books.Remove(book);
        context.SaveChanges();
    }

    public int CountActiveLoans(int bookId)
    {
        return context.Loans.Count(l =>
            l.BookId == bookId &&
            l.ReturnDate == null);
    }
}