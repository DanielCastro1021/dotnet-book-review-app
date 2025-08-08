using dotnet_book_review_app.Models;
using dotnet_book_review_app.Data;
using Microsoft.EntityFrameworkCore;

namespace dotnet_book_review_app.Repositories
{
    public class BookRepository(ApplicationDbContext context) : IRepository<Book>
    {
        private readonly ApplicationDbContext _context = context;

        public async Task<IEnumerable<Book>> GetAllAsync()
        {
            return await _context.Books
                .Include(b => b.Author)
                .Include(b => b.Reviews) // Include reviews if needed
                .Include(b => b.Category) // Include categories if needed
                .ToListAsync();
        }

        public async Task<Book?> GetByIdAsync(int id)
        {
            return await _context.Books
                .Include(b => b.Author)
                .Include(b => b.Reviews)
                .Include(b => b.Category)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task AddAsync(Book entity)
        {
            _context.Books.Add(entity);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Book entity)
        {
            _context.Books.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book != null)
            {
                _context.Books.Remove(book);
                await _context.SaveChangesAsync();
            }
        }
    }
}