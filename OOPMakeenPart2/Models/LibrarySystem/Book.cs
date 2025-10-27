using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPMakeenPart2.Models.LibrarySystem
{
    public class Book
    {
        public string title { get; set; }
        public string author { get; set; }
        public Status status { get; set; }

        public Book(string title, string author, Status status)
        {
            this.title = title;
            this.author = author;
            this.status = status;
        }

        public override string ToString()
        {
            return $"Title: {title}, Author: {author}, Status: {status}";
        }
    }
}
