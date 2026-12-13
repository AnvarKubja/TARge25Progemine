using System;
using System.Collections.Generic;
using System.Text;
using TARge25Shop.Core.Domain.Library;
using TARge25Shop.Core.Dto.Library;

namespace TARge25Shop.Core.ServiceInterface.Library
{
    public interface IBookServices
    {
        Task<List<Book>> GetAll();

        // LINQ päringud raamatute otsimiseks ja laenutatud raamatute vaatamiseks.
        Task<List<Book>> Search(int? publishedYear, string? title, bool onlyBorrowed);

        Task<Book?> DetailAsync(int id);

        Task<Book> Create(BookDto dto);

        Task<Book?> Update(BookDto dto);

        Task<Book?> Delete(int id);
    }
}
