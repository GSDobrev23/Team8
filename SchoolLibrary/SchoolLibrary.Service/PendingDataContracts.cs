// Temporary contracts until the stage 4–6 repositories and models are available in Data.
// Remove this file when IBookRepository.GetList accepts BookFilter and Data supplies these types.
using SchoolLibrary.Data.Models;

namespace SchoolLibrary.Data.Repositories
{
    public interface IReaderRepository
    {
        List<Reader> GetAll();
        Reader? GetById(int id);
        void Add(Reader reader);
        void Update(Reader reader);
        void Delete(Reader reader);
    }

    public interface ILoanRepository
    {
        List<Loan> GetLoans(LoanFilter filter, DateTime today);
        Loan? GetById(int id);
        void Add(Loan loan);
        void Update(Loan loan);
    }

    public interface IStatsRepository
    {
        DashboardStats GetStats(DateTime today, int dueSoonDays);
    }

    public interface IFilteredBookRepository : IBookRepository
    {
        List<BookListItem> GetList(BookFilter filter);
    }

    internal static class BookFilterAdapter
    {
        public static List<BookListItem> GetList(this IBookRepository books, BookFilter filter)
        {
            if (books is IFilteredBookRepository filtered)
                return filtered.GetList(filter);

            if (filter.GenreId == null && !filter.OnlyAvailable && filter.Sort == "title")
                return books.GetList(filter.Search);

            throw new NotSupportedException("Хранилището не поддържа разширени филтри за книги.");
        }
    }
}

namespace SchoolLibrary.Data.Models
{
    public enum LoanFilter { Active, Overdue, All }

    public class BookFilter
    {
        public string? Search { get; set; }
        public int? GenreId { get; set; }
        public bool OnlyAvailable { get; set; }
        public string Sort { get; set; } = "title";
    }

    public class DashboardStats
    {
        public int TotalBooks { get; set; }
        public int TotalCopies { get; set; }
        public int TotalReaders { get; set; }
        public int ActiveLoans { get; set; }
        public int OverdueLoans { get; set; }
        public List<(string Name, int Count)> TopBooks { get; set; } = new();
        public List<(string Name, int Count)> TopReaders { get; set; } = new();
        public List<Loan> DueSoon { get; set; } = new();
    }
}
