using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Reflection.Metadata.BlobBuilder;

namespace OOPMakeenPart2.Models.LibrarySystem
{
    public class Library
    {
        private List<Book> BookList;

        public Library()
        {
            BookList = new List<Book>();
        }

        public Book this[string title]
        {
            get { return BookList.FirstOrDefault(b => b.title == title); }
        }
    

        public void AddBook(Book book)
        {
            BookList.Add(book);
        }

        public void ChangeStatus(string title, Status newStatus)
        {
            var book = this[title];
            if (book != null)
            {
                book.status = newStatus;
                Console.WriteLine($"Status of '{title}' changed to {newStatus}");
            } else if (book.status==newStatus) {
                Console.WriteLine($"Status of '{title}' is already {newStatus}");

            }
            else
            {
                Console.WriteLine($"Book '{title}' not found!");
            }
        }

        public void ShowBooksByStatus(Status status)
        {
            Console.WriteLine($"\nBooks with status: {status}");
            foreach (var book in BookList)
            {
                if (book.status == status)
                    Console.WriteLine(book);
            }
        }
    }

}
