
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SchoolLibrary.Data.Models;
using SchoolLibrary.Services;
using SchoolLibrary.UI.Models;

namespace SchoolLibrary.UI.Controllers;

public class BooksController : AppController
{
    private readonly BookService _service;
    private readonly GenreService _genreService;

    public BooksController(
        BookService service,
        GenreService genreService)
    {
        _service = service;
        _genreService = genreService;
    }

    public IActionResult Index()
    {
        var books = _service.SearchBooks(null);
        return View(books);
    }

    public IActionResult Details(int id)
    {
        Book? book = _service.GetBook(id);

        if (book == null)
            return NotFound();

        return View(book);
    }

    // CREATE

    [HttpGet]
    public IActionResult Create()
    {
        var model = new BookFormModel
        {
            Year = DateTime.Now.Year,
            TotalCopies = 1
        };

        LoadGenres();

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(BookFormModel model)
    {
        if (!ModelState.IsValid)
        {
            LoadGenres(model.GenreId);
            return View(model);
        }

        OperationResult result = _service.Create(
            model.Title,
            model.Author,
            model.Year,
            model.TotalCopies,
            model.GenreId);

        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Message);
            LoadGenres(model.GenreId);
            return View(model);
        }

        Notify(result);

        return RedirectToAction(nameof(Index));
    }

    // EDIT

    [HttpGet]
    public IActionResult Edit(int id)
    {
        Book? book = _service.GetBook(id);

        if (book == null)
            return NotFound();

        var model = new BookFormModel
        {
            Id = book.Id,
            Title = book.Title,
            Author = book.Author,
            Year = book.Year,
            TotalCopies = book.TotalCopies,
            GenreId = book.GenreId
        };

        LoadGenres(model.GenreId);

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(BookFormModel model)
    {
        if (!ModelState.IsValid)
        {
            LoadGenres(model.GenreId);
            return View(model);
        }

        OperationResult result = _service.Update(
            model.Id,
            model.Title,
            model.Author,
            model.Year,
            model.TotalCopies,
            model.GenreId);

        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Message);
            LoadGenres(model.GenreId);
            return View(model);
        }

        Notify(result);

        return RedirectToAction(nameof(Details), new { id = model.Id });
    }

    // DELETE

    [HttpGet]
    public IActionResult Delete(int id)
    {
        Book? book = _service.GetBook(id);

        if (book == null)
            return NotFound();

        return View(book);
    }

    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        OperationResult result = _service.Delete(id);

        Notify(result);

        return RedirectToAction(nameof(Index));
    }

    // LOAD GENRES FOR DROPDOWN

    private void LoadGenres(int? selectedGenreId = null)
    {
        ViewBag.Genres = new SelectList(
            _genreService.GetAll(),
            "Id",
            "Name",
            selectedGenreId);
    }
}
