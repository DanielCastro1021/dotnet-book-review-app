using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using dotnet_book_review_app.Models;
using dotnet_book_review_app.Services;

namespace dotnet_book_review_app.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly BookService _bookService;
    private readonly AuthorService _authorService;
    private readonly CategoryService _categoryService;

    public HomeController(ILogger<HomeController> logger, BookService bookService, AuthorService authorService, CategoryService categoryService)
    {
        _logger = logger;
        _bookService = bookService;
        _authorService = authorService;
        _categoryService = categoryService;
    }

    public async Task<IActionResult> Index()
    {
        var books = await _bookService.GetAllBooksAsync();
        var authors = await _authorService.GetAllAuthorsAsync();
        var categories = await _categoryService.GetAllCategoriesAsync();

        var recentBooks = books.OrderByDescending(b => b.PublishedDate).Take(6).ToList();
        var featuredBooks = books.Where(b => b.Reviews?.Any() == true)
                                .OrderByDescending(b => b.Reviews!.Average(r => r.Rating))
                                .ThenByDescending(b => b.Reviews!.Count)
                                .Take(3).ToList();

        ViewBag.TotalBooks = books.Count();
        ViewBag.TotalAuthors = authors.Count();
        ViewBag.TotalCategories = categories.Count();
        ViewBag.TotalReviews = books.Sum(b => b.Reviews?.Count ?? 0);
        ViewBag.RecentBooks = recentBooks;
        ViewBag.FeaturedBooks = featuredBooks;

        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
