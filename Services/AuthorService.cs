using dotnet_book_review_app.Models;
using dotnet_book_review_app.Repositories;

namespace dotnet_book_review_app.Services;

public class AuthorService(AuthorRepository authorRepository)
{
    private readonly AuthorRepository _authorRepository = authorRepository;

    public async Task<IEnumerable<Author>> GetAllAuthorsAsync()
    {
        return await _authorRepository.GetAllAsync();
    }

    public async Task<Author?> GetAuthorByIdAsync(int id)
    {
        return await _authorRepository.GetByIdAsync(id);
    }

    public async Task AddAuthorAsync(Author author)
    {
        await _authorRepository.AddAsync(author);
    }

    public async Task UpdateAuthorAsync(Author author)
    {
        await _authorRepository.UpdateAsync(author);
    }

    public async Task DeleteAuthorAsync(int id)
    {
        await _authorRepository.DeleteAsync(id);
    }
}

