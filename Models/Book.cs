using PRELIM_A2_BSIT31A1_GERRY_VILDA.Models;
using System;

namespace PRELIM_A2_BSIT31A1_GERRY_VILDA.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Genre { get; set; }
        public DateTime? DateLastReturned { get; set; }
        public bool IsAvailable { get; set; }

        public int AuthorId { get; set; }
        public Authors Author { get; set; }
    }
}
