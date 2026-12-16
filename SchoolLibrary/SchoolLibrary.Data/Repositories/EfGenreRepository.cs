using Microsoft.EntityFrameworkCore;
using SchoolLibrary.Data.Models;

namespace SchoolLibrary.Data.Repositories;

public class EfGenreRepository : IGenreRepository
{
    private readonly LibraryDbContext context;

    public EfGenreRepository(LibraryDbContext context)
    {
        this.context = context;
    }

    public List<Genre> GetAll()
    {
        return context.Genres
            .Include(g => g.Books)
            .OrderBy(g => g.Name)
            .ToList();
    }

    public Genre? GetById(int id)
    {
        return context.Genres
            .Include(g => g.Books)
            .FirstOrDefault(g => g.Id == id);
    }

    public bool NameExists(string name, int? exceptId = null)
    {
        return context.Genres.Any(g => g.Name.ToLower() == name.ToLower() && g.Id != exceptId);
    }

    public void Add(Genre genre)
    {
        context.Genres.Add(genre);
        context.SaveChanges();
    }

    public void Update(Genre genre)
    {
        context.SaveChanges();
    }

    public void Delete(Genre genre)
    {
        context.Genres.Remove(genre);
        context.SaveChanges();
    }
}