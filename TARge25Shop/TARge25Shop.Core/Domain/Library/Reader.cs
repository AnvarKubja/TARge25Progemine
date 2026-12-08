using System;
using System.Collections.Generic;
using System.Text;

namespace TARge25Shop.Core.Domain.Library
{
    public class Reader
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        public ICollection<Loan> Loans { get; set; }
        = new List<Loan>();
    }
}
