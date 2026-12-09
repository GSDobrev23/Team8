using SchoolLibrary.Data.Models;
using SchoolLibrary.Data.Repositories;

namespace SchoolLibrary.Services;

public class BookService
{
    private readonly IBookRepository bookRepository;
    private readonly IGenreRepository genreRepository;

    public BookService(
        IBookRepository bookRepository,
        IGenreRepository genreRepository)
    {
        this.bookRepository = bookRepository;
        this.genreRepository = genreRepository;
    }

    // Остава от Етап 2
    public IReadOnlyList<BookListItem> SearchBooks(string? search)
    {
        return bookRepository.GetList(search);
    }

    // Остава от Етап 2
    public Book? GetBook(int id)
    {
        return bookRepository.GetById(id);
    }

    // Ново за Етап 3
    public OperationResult Create(
        string title,
        string author,
        int year,
        int totalCopies,
        int genreId)
    {
        var validation = ValidateBook(
            title,
            author,
            year,
            totalCopies,
            genreId);

        if (!validation.Success)
            return validation;

        Book book = new()
        {
            Title = title.Trim(),
            Author = author.Trim(),
            Year = year,
            TotalCopies = totalCopies,
            GenreId = genreId
        };

        bookRepository.Add(book);

        return OperationResult.Ok("Книгата е добавена успешно.");
    }

    public OperationResult Update(
        int id,
        string title,
        string author,
        int year,
        int totalCopies,
        int genreId)
    {
        Book? book = bookRepository.GetById(id);

        if (book == null)
            return OperationResult.Fail("Книгата не е намерена.");

        var validation = ValidateBook(
            title,
            author,
            year,
            totalCopies,
            genreId);

        if (!validation.Success)
            return validation;

        int activeLoans = bookRepository.CountActiveLoans(id);

        if (totalCopies < activeLoans)
        {
            return OperationResult.Fail(
                $"Книгата има {activeLoans} активни заемания.");
        }

        book.Title = title.Trim();
        book.Author = author.Trim();
        book.Year = year;
        book.TotalCopies = totalCopies;
        book.GenreId = genreId;

        bookRepository.Update(book);

        return OperationResult.Ok("Книгата е редактирана успешно.");
    }

    public OperationResult Delete(int id)
    {
        Book? book = bookRepository.GetById(id);

        if (book == null)
            return OperationResult.Fail("Книгата не е намерена.");

        int activeLoans = bookRepository.CountActiveLoans(id);

        if (activeLoans > 0)
        {
            return OperationResult.Fail(
                "Книгата има невърнати заемания.");
        }

        bookRepository.Delete(book);

        return OperationResult.Ok("Книгата е изтрита успешно.");
    }

    private OperationResult ValidateBook(
        string title,
        string author,
        int year,
        int totalCopies,
        int genreId)
    {
        if (string.IsNullOrWhiteSpace(title))
            return OperationResult.Fail("Заглавието е задължително.");

        if (string.IsNullOrWhiteSpace(author))
            return OperationResult.Fail("Авторът е задължителен.");

        if (year < 1450 || year > DateTime.Now.Year)
            return OperationResult.Fail("Невалидна година.");

        if (totalCopies < 1)
            return OperationResult.Fail("Трябва да има поне 1 копие.");

        if (genreRepository.GetById(genreId) == null)
            return OperationResult.Fail("Избраният жанр не съществува.");

        return OperationResult.Ok(string.Empty);
    }
}