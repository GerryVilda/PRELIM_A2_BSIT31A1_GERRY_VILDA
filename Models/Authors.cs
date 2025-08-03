using PRELIM_A2_BSIT31A1_GERRY_VILDA.Models;
using System.Collections.Generic;

namespace PRELIM_A2_BSIT31A1_GERRY_VILDA.Models
{
    public class Authors
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public List<Book> Books { get; set; } = new List<Book>();
    }
}
