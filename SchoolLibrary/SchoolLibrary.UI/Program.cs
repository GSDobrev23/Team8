using SchoolLibrary.Data.Repositories;
using SchoolLibrary.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// Repositories
builder.Services.AddScoped<IBookRepository, EfBookRepository>();
builder.Services.AddScoped<IGenreRepository, EfGenreRepository>();

<<<<<<< Updated upstream
builder.Services.AddSingleton<IBookRepository, InMemoryBookRepository>();
builder.Services.AddSingleton(sp => new BookService(sp.GetRequiredService<IBookRepository>()));
=======
// Services
builder.Services.AddScoped<BookService>();
builder.Services.AddScoped<GenreService>();
>>>>>>> Stashed changes

var app = builder.Build();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Books}/{action=Index}/{id?}");

app.Run();