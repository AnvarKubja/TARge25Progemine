using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TARge25Shop.Core.Domain.Library;
using TARge25Shop.Core.Dto.Library;
using TARge25Shop.Core.ServiceInterface.Library;
using TARge25Shop.Data;

namespace TARge25Shop.ApplicationServices.Services
{
    public class BookServices : IBookServices
    {
        private readonly TARge25ShopContext _context;

        public BookServices(TARge25ShopContext context)
        {
            _context = context;
        }

        public async Task<List<Book>> GetAll()
        {
            return await _context.Books
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<List<Book>> Search(int? publishedYear, string? title, bool onlyBorrowed)
        {
            IQueryable<Book> query = _context.Books.AsNoTracking();

            if (publishedYear.HasValue)
            {
                query = query.Where(book => book.PublishedYear == publishedYear.Value);
            }

            if (!string.IsNullOrWhiteSpace(title))
            {
                string searchTitle = title.Trim();
                query = query.Where(book => book.Title.Contains(searchTitle));
            }

            if (onlyBorrowed)
            {
                query = query.Where(book => !book.IsAvailable);
            }

            return await query.OrderBy(book => book.Title).ToListAsync();
        }

        public async Task<Book?> DetailAsync(int id)
        {
            return await _context.Books
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Book> Create(BookDto dto)
        {
            Book book = new();

            book.Title = dto.Title;
            book.Author = dto.Author;
            book.PublishedYear = dto.PublishedYear;
            book.IsAvailable = true;

            _context.Books.Add(book);

            await _context.SaveChangesAsync();

            return book;
        }

        public async Task<Book?> Update(BookDto dto)
        {
            var book = await _context.Books
                .FirstOrDefaultAsync(x => x.Id == dto.Id);

            if (book == null)
            {
                return null;
            }

            book.Title = dto.Title;
            book.Author = dto.Author;
            book.PublishedYear = dto.PublishedYear;
            book.IsAvailable = dto.IsAvailable;

            _context.Books.Update(book);

            await _context.SaveChangesAsync();

            return book;
        }

        public async Task<Book?> Delete(int id)
        {
            var book = await _context.Books
                .FirstOrDefaultAsync(x => x.Id == id);

            if (book == null)
            {
                return null;
            }

            bool hasLoans = await _context.Loans
                .AnyAsync(x => x.BookId == id);

            if (hasLoans)
            {
                throw new InvalidOperationException("Raamatut ei saa kustutada, sest sellega on seotud laenutused");

            }
            _context.Books.Remove(book);

            await _context.SaveChangesAsync();

            return book;
        }
    }
}
