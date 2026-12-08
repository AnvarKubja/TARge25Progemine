using System;
using System.Collections.Generic;
using System.Text;

namespace TARge25Shop.Core.Dto.Library
{
    public class BookDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public int PublishedYear { get; set; }
        public bool IsAvailable { get; set; } = true;
    }
}
