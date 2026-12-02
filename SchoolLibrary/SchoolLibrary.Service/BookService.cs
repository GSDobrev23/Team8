using SchoolLibrary.Data.Models;
using SchoolLibrary.Data.Repositories;

namespace SchoolLibrary.Services
{
    public class BookService
    {
        private readonly IBookRepository repository;

        // Конструктор, който приема интерфейса на хранилището като параметър
        public BookService(IBookRepository repository)
        {
            this.repository = repository;
        }

        // Метод за извеждане на всички книги
        public IReadOnlyList<Book> GetAllBooks()
        {
            return repository.GetAll();
        }

        // Метод за заемане на книга по ID
        public string BorrowBook(int id)
        {
            Book? book = repository.GetById(id);

            // Проверка дали книгата съществува в базата/паметта
            if (book == null)
            {
                return "Книгата не е намерена.";
            }

            // Проверка дали книгата вече е заета от друг читател
            if (book.IsBorrowed)
            {
                return "Книгата вече е заета.";
            }

            // Отбелязване на книгата като заета
            book.IsBorrowed = true;

            return "Книгата е заета успешно.";
        }

        // Метод за връщане на книга по ID
        public string ReturnBook(int id)
        {
            Book? book = repository.GetById(id);

            // Проверка дали книгата съществува
            if (book == null)
            {
                return "Книгата не е намерена.";
            }

            // Проверка дали книгата изобщо е била заета преди това
            if (!book.IsBorrowed)
            {
                return "Книгата не е заета.";
            }

            // Отбелязване на книгата като свободна/налична
            book.IsBorrowed = false;

            return "Книгата е върната успешно.";
        }
    }
}