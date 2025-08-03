using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_CLASS
{
    internal class printedbook:book
    {
        public int PageCount { get; set; }


        public printedbook(string title, string author, string isbn, int pageCount) : base(title, author, isbn)
        {
            PageCount = pageCount;

        }

        public override string ToString()
        {
            return $"{base.ToString()} , pagecount:{PageCount}";
        }
    }
}
