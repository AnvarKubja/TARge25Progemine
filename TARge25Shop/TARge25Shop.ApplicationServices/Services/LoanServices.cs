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
    public class LoanServices : ILoanServices
    {
        private readonly TARge25ShopContext _context;

        public LoanServices(TARge25ShopContext context)
        {
            _context = context;
        }

        // Kõikide laenutuste kuvamine
        public async Task<List<Loan>> GetAll()
        {
            return await _context.Loans
                .Include(x => x.Book)
                .Include(x => x.Reader)
                .AsNoTracking()
                .OrderByDescending(x => x.LoanDate)
                .ToListAsync();
        }

        public async Task<List<Loan>> GetByReader(int readerId)
        {
            return await _context.Loans
                .Where(loan => loan.ReaderId == readerId)
                .Include(loan => loan.Book)
                .Include(loan => loan.Reader)
                .AsNoTracking()
                .OrderByDescending(loan => loan.LoanDate)
                .ToListAsync();
        }

        // Ühe laenutuse detailid
        public async Task<Loan?> DetailAsync(int id)
        {
            return await _context.Loans
                .Include(x => x.Book)
                .Include(x => x.Reader)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        // Uue laenutuse loomine
        public async Task<Loan> Create(LoanDto dto)
        {
            var book = await _context.Books
                .FirstOrDefaultAsync(x => x.Id == dto.Bookid);

            if (book == null)
            {
                throw new InvalidOperationException(
                    "Valitud raamatut ei leitud.");
            }

            var reader = await _context.Readers
                .FirstOrDefaultAsync(x => x.Id == dto.ReaderId);

            if (reader == null)
            {
                throw new InvalidOperationException(
                    "Valitud lugejat ei leitud.");
            }

            if (!book.IsAvailable)
            {
                throw new InvalidOperationException(
                    "See raamat ei ole praegu saadaval.");
            }

            Loan loan = new()
            {
                BookId = dto.Bookid,
                ReaderId = dto.ReaderId,
                LoanDate = DateTime.Now,
                ReturnDate = null
            };

            // Muudame raamatu laenutatuks
            book.IsAvailable = false;

            _context.Loans.Add(loan);

            await _context.SaveChangesAsync();

            return loan;
        }

        // Raamatu tagastamine
        public async Task<Loan?> ReturnBook(int id)
        {
            var loan = await _context.Loans
                .Include(x => x.Book)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (loan == null)
            {
                return null;
            }

            if (loan.ReturnDate != null)
            {
                throw new InvalidOperationException(
                    "See raamat on juba tagastatud.");
            }

            loan.ReturnDate = DateTime.Now;

            // Muudame raamatu uuesti saadavaks
            loan.Book.IsAvailable = true;

            await _context.SaveChangesAsync();

            return loan;
        }

        public async Task<List<Book>> GetAvailableBooks()
        {
            return await _context.Books
                .Where(x => x.IsAvailable)
                .OrderBy(x => x.Title)
                .ToListAsync();
        }

        public async Task<List<Reader>> GetReaders()
        {
            return await _context.Readers
                .OrderBy(x => x.FullName)
                .ToListAsync();
        }

        //laenutuse kustutamine
        public async Task<bool> Delete(int id)
        {
            var loan = await _context.Loans
                .FirstOrDefaultAsync(x => x.Id == id);

            if (loan == null)
            {
                return false;
            }

            //aktiivset kuulutust ei tohi kustutada
            if (loan.ReturnDate == null)
            {
                throw new InvalidOperationException("Enne kustutamist tuleb raamat tagastada.");
            }

            _context.Loans.Remove(loan);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
