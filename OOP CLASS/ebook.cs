using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_CLASS
{
    internal class ebook:book
    {
        public int FileSize { get; set; }

        public ebook(string title, string author, string isbn, int fileSize) : base(title, author, isbn)
        {
            FileSize = fileSize;

        }

        public override string ToString()
        {
            return $"{base.ToString()} , filesize:{FileSize}";
        }
    }
}
