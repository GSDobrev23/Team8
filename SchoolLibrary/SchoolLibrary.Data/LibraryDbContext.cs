using Microsoft.EntityFrameworkCore;
using SchoolLibrary.Data.Models;

namespace SchoolLibrary.Data;

public class LibraryDbContext : DbContext
{
   
    public DbSet<Genre> Genres { get; set; } = null!;
    public DbSet<Book> Books { get; set; } = null!;
    public DbSet<Reader> Readers { get; set; } = null!;
    public DbSet<Loan> Loans { get; set; } = null!;

    public LibraryDbContext(DbContextOptions<LibraryDbContext> options)
        : base(options)
    {
        
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Правила за Genre
        modelBuilder.Entity<Genre>(entity =>
        {
            entity.Property(g => g.Name).IsRequired().HasMaxLength(50);
            entity.HasIndex(g => g.Name).IsUnique();
        });

        // Правила за Book
        modelBuilder.Entity<Book>(entity =>
        {
            entity.Property(b => b.Title).IsRequired().HasMaxLength(200);
            entity.Property(b => b.Author).IsRequired().HasMaxLength(100);
            entity.ToTable(t => t.HasCheckConstraint("CK_Book_TotalCopies", "[TotalCopies] >= 1"));
            
            entity.HasOne(b => b.Genre)
                  .WithMany(g => g.Books)
                  .HasForeignKey(b => b.GenreId)
                  .OnDelete(DeleteBehavior.Restrict); // Забранява триене на жанр с книги
        });

        // Правила за Reader
        modelBuilder.Entity<Reader>(entity =>
        {
            entity.Property(r => r.FirstName).IsRequired().HasMaxLength(50);
            entity.Property(r => r.LastName).IsRequired().HasMaxLength(50);
            entity.Property(r => r.Grade).IsRequired().HasMaxLength(5);
            entity.Property(r => r.Email).HasMaxLength(256);
        });

        // Правила за Loan
        modelBuilder.Entity<Loan>(entity =>
        {
            entity.ToTable(t => t.HasCheckConstraint("CK_Loan_DueDate", "[DueDate] >= [LoanDate]"));
        });

        // Начални данни (HasData): 4 жанра, 10 книги, 5 читатели, 3 заемания
        modelBuilder.Entity<Genre>().HasData(
            new Genre { Id = 1, Name = "Класика" },
            new Genre { Id = 2, Name = "Фантастика" },
            new Genre { Id = 3, Name = "История" },
            new Genre { Id = 4, Name = "Наука" }
        );

        modelBuilder.Entity<Book>().HasData(
            new Book { Id = 1, Title = "Под игото", Author = "Иван Вазов", Year = 1894, TotalCopies = 3, GenreId = 1 },
            new Book { Id = 2, Title = "Тютюн", Author = "Димитър Димов", Year = 1951, TotalCopies = 2, GenreId = 1 },
            new Book { Id = 3, Title = "Железният светилник", Author = "Димитър Талев", Year = 1952, TotalCopies = 1, GenreId = 1 }, // Само 1 копие (ще е заето!)
            new Book { Id = 4, Title = "Дюн", Author = "Франк Хърбърт", Year = 1965, TotalCopies = 4, GenreId = 2 },
            new Book { Id = 5, Title = "1984", Author = "Джордж Оруел", Year = 1949, TotalCopies = 3, GenreId = 2 },
            new Book { Id = 6, Title = "Фондацията", Author = "Айзък Азимов", Year = 1951, TotalCopies = 2, GenreId = 2 },
            new Book { Id = 7, Title = "История славянобългарска", Author = "Паисий Хилендарски", Year = 1762, TotalCopies = 2, GenreId = 3 },
            new Book { Id = 8, Title = "Строителите на съвременна България", Author = "Симеон Радев", Year = 1910, TotalCopies = 2, GenreId = 3 },
            new Book { Id = 9, Title = "Кратка история на времето", Author = "Стивън Хокинг", Year = 1988, TotalCopies = 3, GenreId = 4 },
            new Book { Id = 10, Title = "Космос", Author = "Карл Сейгън", Year = 1980, TotalCopies = 2, GenreId = 4 }
        );

        modelBuilder.Entity<Reader>().HasData(
            new Reader { Id = 1, FirstName = "Иван", LastName = "Петров", Grade = "11А", Email = "ivan@school.bg" },
            new Reader { Id = 2, FirstName = "Мария", LastName = "Георгиева", Grade = "10Б", Email = "maria@school.bg" },
            new Reader { Id = 3, FirstName = "Георги", LastName = "Димитров", Grade = "12В", Email = null },
            new Reader { Id = 4, FirstName = "Елена", LastName = "Стоянова", Grade = "9А", Email = "elena@school.bg" },
            new Reader { Id = 5, FirstName = "Николай", LastName = "Тодоров", Grade = "11Б", Email = null }
        );

        modelBuilder.Entity<Loan>().HasData(
            // 1. Активно заемане (книга Id = 3 има 1 копие -> става 0 налични!)
            new Loan { Id = 1, BookId = 3, ReaderId = 1, LoanDate = new DateTime(2026, 11, 25), DueDate = new DateTime(2026, 12, 9), ReturnDate = null },
            // 2. Просрочено заемане (срокът е минал, ReturnDate е null)
            new Loan { Id = 2, BookId = 1, ReaderId = 2, LoanDate = new DateTime(2026, 11, 1), DueDate = new DateTime(2026, 11, 15), ReturnDate = null },
            // 3. Върнато заемане (има ReturnDate)
            new Loan { Id = 3, BookId = 4, ReaderId = 3, LoanDate = new DateTime(2026, 10, 10), DueDate = new DateTime(2026, 10, 24), ReturnDate = new DateTime(2026, 10, 20) }
        );
    }
}
