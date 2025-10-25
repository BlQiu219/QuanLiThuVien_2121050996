using System.Collections.Generic;
using System.Threading.Tasks;
using LibraryManager.Data;
using LibraryManager.Core;
using Microsoft.EntityFrameworkCore;

namespace LibraryManager.Services
{
    public class BookService
    {
        private readonly LibraryContext _ctx;

        public BookService(LibraryContext ctx)
        {
            _ctx = ctx;
        }

        public async Task<List<Book>> GetAllAsync()
        {
            return await _ctx.Books.ToListAsync();
        }

        public async Task AddAsync(Book book)
        {
            _ctx.Books.Add(book);
            await _ctx.SaveChangesAsync();
        }

        public async Task UpdateAsync(Book book)
        {
            _ctx.Books.Update(book);
            await _ctx.SaveChangesAsync();
        }

        public async Task DeleteAsync(Book book)
        {
            _ctx.Books.Remove(book);
            await _ctx.SaveChangesAsync();
        }
    }
}
