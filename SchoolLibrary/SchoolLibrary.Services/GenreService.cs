using System.Collections.Generic;
using SchoolLibrary.Data.Models;
using SchoolLibrary.Data.Repositories;

namespace SchoolLibrary.Services
{
    public class GenreService
    {
        private readonly IGenreRepository _genreRepository;

        public GenreService(IGenreRepository genreRepository)
        {
            _genreRepository = genreRepository;
        }

        public List<Genre> GetAll() => _genreRepository.GetAll();

        public Genre? GetById(int id) => _genreRepository.GetById(id);

        public OperationResult Create(string? name)
        {
            string cleanName = (name ?? string.Empty).Trim();

            if (string.IsNullOrEmpty(cleanName))
                return OperationResult.Fail("Името на жанра е задължително.");

            if (cleanName.Length > 50)
                return OperationResult.Fail("Името на жанра не може да надвишава 50 символа.");

            if (_genreRepository.NameExists(cleanName))
                return OperationResult.Fail($"Вече съществува жанр с име „{cleanName}“.");

            var genre = new Genre { Name = cleanName };
            _genreRepository.Add(genre);

            return OperationResult.Ok($"Жанрът „{cleanName}“ е добавен успешно.");
        }

        public OperationResult Rename(int id, string? name)
        {
            var genre = _genreRepository.GetById(id);
            if (genre == null)
                return OperationResult.Fail("Жанрът не е намерен.");

            string cleanName = (name ?? string.Empty).Trim();

            if (string.IsNullOrEmpty(cleanName))
                return OperationResult.Fail("Името на жанра е задължително.");

            if (cleanName.Length > 50)
                return OperationResult.Fail("Името на жанра не може да надвишава 50 символа.");

            if (_genreRepository.NameExists(cleanName, exceptId: id))
                return OperationResult.Fail($"Вече съществува друг жанр с име „{cleanName}“.");

            genre.Name = cleanName;
            _genreRepository.Update(genre);

            return OperationResult.Ok($"Жанрът е преименуван успешно на „{cleanName}“.");
        }

        public OperationResult Delete(int id)
        {
            var genre = _genreRepository.GetById(id);
            if (genre == null)
                return OperationResult.Fail("Жанрът не е намерен.");

            int booksCount = genre.Books.Count;
            if (booksCount > 0)
                return OperationResult.Fail($"Жанрът „{genre.Name}“ не може да бъде изтрит, защото съдържа {booksCount} книги.");

            _genreRepository.Delete(genre);
            return OperationResult.Ok($"Жанрът „{genre.Name}“ е изтрит успешно.");
        }
    }
}
