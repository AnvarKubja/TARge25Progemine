using System;
using System.Collections.Generic;
using System.Text;

namespace TARge25Shop.Core.Dto.Library
{
    public class LoanDto
    {
        public int Id { get; set; }
        public int Bookid { get; set; }
        public int ReaderId { get; set; }
        public DateTime LoanDate { get; set; }
        public DateTime? ReturnDate { get; set; }
    }
}
