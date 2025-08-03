using PRELIM_A2_BSIT31A1_GERRY_VILDA.Models;
using System;
using System.Collections.Generic;

namespace PRELIM_A2_BSIT31A1_GERRY_VILDA.Models
{
    public class Library
    {
        public List<Book> Books { get; set; }
        public List<User> Users { get; set; }

        public Library()
        {
            var author1 = new Authors { Id = 1, Name = "Haruki Murakami" };
            var author2 = new Authors { Id = 2, Name = "Isabel Allende" };
            var author3 = new Authors { Id = 3, Name = "Neil Gaiman" };
            var author4 = new Authors { Id = 4, Name = "Chinua Achebe" };
            var author5 = new Authors { Id = 5, Name = "Margaret Atwood" };

            Books = new List<Book>
            {
                new Book
                {
                    Id = 1,
                    Title = "Kafka on the Shore",
                    Genre = "Magical Realism",
                    Author = author1,
                    AuthorId = author1.Id,
                    DateLastReturned = null,
                    IsAvailable = true
                },
                new Book
                {
                    Id = 2,
                    Title = "The House of the Spirits",
                    Genre = "Historical Fiction",
                    Author = author2,
                    AuthorId = author2.Id,
                    DateLastReturned = DateTime.Now.AddDays(-7),
                    IsAvailable = false
                },
                new Book
                {
                    Id = 3,
                    Title = "American Gods",
                    Genre = "Fantasy",
                    Author = author3,
                    AuthorId = author3.Id,
                    DateLastReturned = DateTime.Now.AddDays(-12),
                    IsAvailable = true
                },
                new Book
                {
                    Id = 4,
                    Title = "Things Fall Apart",
                    Genre = "Classic",
                    Author = author4,
                    AuthorId = author4.Id,
                    DateLastReturned = DateTime.Now.AddDays(-2),
                    IsAvailable = false
                },
                new Book
                {
                    Id = 5,
                    Title = "The Handmaid's Tale",
                    Genre = "Dystopian",
                    Author = author5,
                    AuthorId = author5.Id,
                    DateLastReturned = DateTime.Now.AddDays(-4),
                    IsAvailable = true
                }
            };

            Users = new List<User>
            {
                new User
                {
                    Id = 1,
                    FullName = "Sophia Martinez",
                    BorrowedBooks = new List<Book> { Books[1] }
                },
                new User
                {
                    Id = 2,
                    FullName = "Liam Thompson",
                    BorrowedBooks = new List<Book>()
                },
                new User
                {
                    Id = 3,
                    FullName = "Ava Johnson",
                    BorrowedBooks = new List<Book> { Books[3] }
                },
                new User
                {
                    Id = 4,
                    FullName = "Ethan Brown",
                    BorrowedBooks = new List<Book> { Books[2], Books[4] }
                }
            };
        }
    }
}
