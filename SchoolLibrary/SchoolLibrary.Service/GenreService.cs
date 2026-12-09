using SchoolLibrary.Data.Models;
using SchoolLibrary.Data.Repositories;

namespace SchoolLibrary.Services;

public class GenreService
{
    private readonly IGenreRepository repository;

    public GenreService(IGenreRepository repository)
    {
        this.repository = repository;
    }

    public IReadOnlyList<Genre> GetAll()
    {
        return repository.GetAll();
    }

    public Genre? GetById(int id)
    {
        return repository.GetById(id);
    }

    public OperationResult Create(string name)
    {
        name = name.Trim();

        if (string.IsNullOrWhiteSpace(name))
            return OperationResult.Fail("Името е задължително.");

        if (name.Length > 50)
            return OperationResult.Fail("Името може да е до 50 символа.");

        if (repository.NameExists(name))
            return OperationResult.Fail("Жанр с това име вече съществува.");

        repository.Add(new Genre
        {
            Name = name
        });

        return OperationResult.Ok("Жанрът е добавен успешно.");
    }

    public OperationResult Rename(int id, string name)
    {
        Genre? genre = repository.GetById(id);

        if (genre == null)
            return OperationResult.Fail("Жанрът не е намерен.");

        name = name.Trim();

        if (string.IsNullOrWhiteSpace(name))
            return OperationResult.Fail("Името е задължително.");

        if (name.Length > 50)
            return OperationResult.Fail("Името може да е до 50 символа.");

        if (repository.NameExists(name, id))
            return OperationResult.Fail("Жанр с това име вече съществува.");

        genre.Name = name;

        repository.Update(genre);

        return OperationResult.Ok("Жанрът е преименуван успешно.");
    }

    public OperationResult Delete(int id)
    {
        Genre? genre = repository.GetById(id);

        if (genre == null)
            return OperationResult.Fail("Жанрът не е намерен.");

        if (genre.Books.Count > 0)
        {
            return OperationResult.Fail(
                $"Жанрът съдържа {genre.Books.Count} книги.");
        }

        repository.Delete(genre);

        return OperationResult.Ok("Жанрът е изтрит успешно.");
    }
}