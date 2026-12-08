using System;
using System.Collections.Generic;
using System.Text;

namespace TARge25Shop.Core.Domain.Library
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public int PublishedYear { get; set; }
        public bool IsAvailable { get; set; } = true;

        public ICollection<Loan> Loans { get; set; }
        = new List<Loan>();
    }
}
