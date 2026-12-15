using SchoolLibrary.Data.Models;
using SchoolLibrary.Data.Repositories;

namespace SchoolLibrary.Services;

public class LoanService(ILoanRepository loans, IBookRepository books, IReaderRepository readers)
{
    public const int MaxActiveLoans = 3;
    public const int LoanDays = 14;

    public IReadOnlyList<Loan> GetLoans(LoanFilter filter, DateTime today) =>
        loans.GetLoans(filter, today.Date);

    public OperationResult Borrow(int bookId, int readerId, DateTime today)
    {
        var book = books.GetById(bookId);
        if (book == null)
            return OperationResult.Fail("Книгата не е намерена.");
        if (books.CountActiveLoans(bookId) >= book.TotalCopies)
            return OperationResult.Fail("Няма свободно копие на книгата.");

        var reader = readers.GetById(readerId);
        if (reader == null)
            return OperationResult.Fail("Читателят не е намерен.");

        var active = reader.Loans.Where(l => l.ReturnDate == null).ToList();
        if (active.Count >= MaxActiveLoans)
            return OperationResult.Fail($"Читателят вече държи максималния брой книги ({MaxActiveLoans}).");
        if (active.Any(l => l.DueDate < today.Date))
            return OperationResult.Fail("Читателят има просрочена книга.");
        if (active.Any(l => l.BookId == bookId))
            return OperationResult.Fail("Читателят вече е заел тази книга.");

        var loan = new Loan
        {
            BookId = bookId,
            ReaderId = readerId,
            LoanDate = today.Date,
            DueDate = today.Date.AddDays(LoanDays)
        };
        loans.Add(loan);
        return OperationResult.Ok($"„{book.Title}“ е заета от {reader.FullName} до {loan.DueDate:dd.MM.yyyy}.");
    }

    public OperationResult Return(int loanId, DateTime today)
    {
        var loan = loans.GetById(loanId);
        if (loan == null)
            return OperationResult.Fail("Заемането не е намерено.");
        if (loan.ReturnDate != null)
            return OperationResult.Fail("Книгата вече е върната.");

        loan.ReturnDate = today.Date;
        loans.Update(loan);
        return OperationResult.Ok("Книгата е върната успешно.");
    }
}
