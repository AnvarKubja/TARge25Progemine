using System;
using System.Collections.Generic;
using System.Text;
using TARge25Shop.Core.Domain.Library;
using TARge25Shop.Core.Dto.Library;

namespace TARge25Shop.Core.ServiceInterface.Library
{
    public interface ILoanServices
    {
        Task<List<Loan>> GetAll();
        Task<List<Loan>> GetByReader(int readerId);
        Task<Loan?> DetailAsync(int id);
        Task<Loan> Create(LoanDto dto);
        Task<Loan?> ReturnBook(int id);
        Task<List<Book>> GetAvailableBooks();
        Task<List<Reader>> GetReaders();
        Task<bool> Delete(int id);
    }
}
