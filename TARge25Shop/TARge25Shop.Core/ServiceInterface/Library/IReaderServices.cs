using System;
using System.Collections.Generic;
using System.Text;
using TARge25Shop.Core.Domain.Library;
using TARge25Shop.Core.Dto.Library;

namespace TARge25Shop.Core.ServiceInterface.Library
{
    public interface IReaderServices
    {
        Task<List<Reader>> GetAll();
        Task<Reader?> DetailAsync(int id);
        Task<Reader> Create(ReaderDto dto);
        Task<Reader?> Update(ReaderDto dto);
        Task<Reader?> Delete(int id);
    }
}
