using System;
using System.Collections.Generic;
using SchoolLibrary.Data.Models;
using SchoolLibrary.Data.Repositories;

namespace SchoolLibrary.Services
{
    public class OperationResult
    {
        public bool Success { get; }
        public string Message { get; }

        private OperationResult(bool success, string message)
        {
            Success = success;
            Message = message;
        }

        public static OperationResult Ok(string message)
        {
            return new OperationResult(true, message);
        }

        public static OperationResult Fail(string message)
        {
            return new OperationResult(false, message);
        }
    }

    public class BookService
    {
        private readonly IBookRepository repository;
        private readonly IGenreRepository genreRepository;

        public BookService(IBookRepository repository, IGenreRepository genreRepository)
        {
            this.repository = repository;
            this.genreRepository = genreRepository;
        }

        public IReadOnlyList<Book> GetAllBooks()
        {
            return repository.GetAll();
        }

        public Book? GetById(int id)
        {
            return repository.GetById(id);
        }

        private string? ValidateBook(string? title, string? author, int year, int totalCopies, int genreId)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                return "Заглавието е задължително.";
            }

            if (string.IsNullOrWhiteSpace(author))
            {
                return "Авторът е задължителен.";
            }

            int currentYear = DateTime.Now.Year;
            if (year < 1450 || year > currentYear)
            {
                return $"Годината трябва да е от 1450 до {currentYear}.";
            }

            if (totalCopies < 1)
            {
                return "Броят копия трябва да е поне 1.";
            }

            if (genreRepository.GetById(genreId) == null)
            {
                return "Избраният жанр не съществува.";
            }

            return null;
        }

        public OperationResult Create(string? title, string? author, int year, int totalCopies, int genreId)
        {
            string? error = ValidateBook(title, author, year, totalCopies, genreId);
            if (error != null)
            {
                return OperationResult.Fail(error);
            }

            Book book = new Book
            {
                Title = title!.Trim(),
                Author = author!.Trim(),
                Year = year,
                TotalCopies = totalCopies,
                GenreId = genreId
            };

            repository.Add(book);
            return OperationResult.Ok($"Книгата „{book.Title}“ е добавена успешно.");
        }

        public OperationResult Update(int id, string? title, string? author, int year, int totalCopies, int genreId)
        {
            Book? book = repository.GetById(id);
            if (book == null)
            {
                return OperationResult.Fail("Книгата не е намерена.");
            }

            string? error = ValidateBook(title, author, year, totalCopies, genreId);
            if (error != null)
            {
                return OperationResult.Fail(error);
            }

            int activeLoans = repository.CountActiveLoans(id);
            if (totalCopies < activeLoans)
            {
                return OperationResult.Fail($"Броят копия не може да е по-малък от заетите в момента ({activeLoans}).");
            }

            book.Title = title!.Trim();
            book.Author = author!.Trim();
            book.Year = year;
            book.TotalCopies = totalCopies;
            book.GenreId = genreId;

            repository.Update(book);
            return OperationResult.Ok($"Книгата „{book.Title}“ е редактирана успешно.");
        }

        public OperationResult Delete(int id)
        {
            Book? book = repository.GetById(id);
            if (book == null)
            {
                return OperationResult.Fail("Книгата не е намерена.");
            }

            int activeLoans = repository.CountActiveLoans(id);
            if (activeLoans > 0)
            {
                return OperationResult.Fail($"Книгата не може да бъде изтрита, защото има {activeLoans} невърнати заемания.");
            }

            repository.Delete(book);
            return OperationResult.Ok($"Книгата „{book.Title}“ е изтрита успешно.");
        }

        public OperationResult BorrowBook(int id)
        {
            Book? book = repository.GetById(id);

            if (book == null)
            {
                return OperationResult.Fail("Книгата не е намерена.");
            }

            if (book.IsBorrowed)
            {
                return OperationResult.Fail("Книгата вече е заета.");
            }

            book.IsBorrowed = true;
            repository.Update(book);

            return OperationResult.Ok("Книгата е заета успешно.");
        }

        public OperationResult ReturnBook(int id)
        {
            Book? book = repository.GetById(id);

            if (book == null)
            {
                return OperationResult.Fail("Книгата не е намерена.");
            }

            if (!book.IsBorrowed)
            {
                return OperationResult.Fail("Книгата не е заета.");
            }

            book.IsBorrowed = false;
            repository.Update(book);

            return OperationResult.Ok("Книгата е върната успешно.");
        }
    }
}