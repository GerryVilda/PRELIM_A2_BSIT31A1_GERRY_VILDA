using PRELIM_A2_BSIT31A1_GERRY_VILDA.Models;
using System.Collections.Generic;

namespace PRELIM_A2_BSIT31A1_GERRY_VILDA.Models
{
    public class User
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public List<Book> BorrowedBooks { get; set; } = new List<Book>();
    }
}
