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
    public class ReaderServices : IReaderServices
    {
        private readonly TARge25ShopContext _context;

        public ReaderServices(TARge25ShopContext context)
        {
            _context = context;
        }

        //kõikide lugejate kuvamine
        public async Task<List<Reader>> GetAll()
        {
            return await _context.Readers
                .AsNoTracking()
                .ToListAsync();
        }

        //ühe lugeja detailide kuvamine
        public async Task<Reader?> DetailAsync(int id)
        {
            return await _context.Readers
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        //uue lugeja lisamine
        public async Task<Reader?> Create(ReaderDto dto)
        {
            Reader reader = new()
            {
                FullName = dto.FullName,
                Email = dto.Email
            };

            _context.Readers.Add(reader);

            await _context.SaveChangesAsync();

            return reader;
        }

        //lugeja andmete muutmine
        public async Task<Reader?> Update(ReaderDto dto)
        {
            var reader = await _context.Readers
                .FirstOrDefaultAsync(x => x.Id == dto.Id);

            if (reader == null)
            {
                return null;
            }

            reader.FullName = dto.FullName;
            reader.Email = dto.Email;

            await _context.SaveChangesAsync();

            return reader;
        }

        //lugejate kustutamine
        public async Task<Reader?> Delete(int id)
        {
            var reader = await _context.Readers
                .FirstOrDefaultAsync(x => x.Id == id);

            if (reader == null)
            {
                return null;
            }

            bool hasLoans = await _context.Loans
                .AnyAsync(x => x.ReaderId == id);

            if (hasLoans)
            {
                throw new InvalidOperationException("Lugejat ei saa kustutada, sest temaga on seotud laenutused");  
            }

            _context.Readers.Remove(reader);

            await _context.SaveChangesAsync();

            return reader;
        }
    }
}
