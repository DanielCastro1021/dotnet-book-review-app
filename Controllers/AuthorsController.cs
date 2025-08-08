using dotnet_book_review_app.Models;
using dotnet_book_review_app.Services;
using Microsoft.AspNetCore.Mvc;

namespace dotnet_book_review_app.Controllers;


public class AuthorsController(AuthorService authorService) : Controller
{
    private readonly AuthorService _authorService = authorService;

    // GET: Authors
    public async Task<IActionResult> Index()
    {
        var authors = await _authorService.GetAllAuthorsAsync();
        return View(authors);
    }
    //GET: Authors/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var author = await _authorService.GetAuthorByIdAsync(id);
        if (author == null)
        {
            return NotFound();
        }
        return View(author);
    }
    //GET: Authors/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Authors/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Author author)
    {
        if (ModelState.IsValid)
        {
            await _authorService.AddAuthorAsync(author);
            return RedirectToAction(nameof(Index));
        }
        return View(author);
    }

    // GET: Authors/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var author = await _authorService.GetAuthorByIdAsync(id);
        if (author == null)
        {
            return NotFound();
        }
        return View(author);
    }
    // POST: Authors/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Author author)
    {
        if (id != author.Id)
        {
            return BadRequest("ID mismatch");
        }
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        var existingAuthor = await _authorService.GetAuthorByIdAsync(id);
        if (existingAuthor == null)
        {
            return NotFound();
        }
        await _authorService.UpdateAuthorAsync(author);
        return RedirectToAction(nameof(Index));
    }

    // GET: Authors/Delete/5
    public async Task<IActionResult> Delete(int id)
    {
        var author = await _authorService.GetAuthorByIdAsync(id);
        if (author == null)
        {
            return NotFound();
        }
        return View(author);
    }
    // POST: Authors/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _authorService.DeleteAuthorAsync(id);
        return RedirectToAction(nameof(Index));
    }
}