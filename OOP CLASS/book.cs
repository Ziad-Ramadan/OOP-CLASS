using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_CLASS
{
    internal class book
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public string ISBN { get; set; }


        public book(string title, string author, string isbn)
        {
            Title = title;
            Author = author;
            ISBN = isbn;

        }

        public override string ToString()
        {
            return $"book with title:{Title} and written by:{Author},isbn:{ISBN}";
        }
    }
}
