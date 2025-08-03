using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_CLASS
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region employees 
            Console.WriteLine("employees data");
            employee[] employees = employee.createemployees(3);
            employee.insertdata(employees);
            Console.Clear();
            employee.SortEmployees(employees);
            foreach (employee employee in employees)
            {
                Console.WriteLine(employee);
            }
            #endregion
            #region book
            ebook ebook = new ebook("ziad", "ziadramadan", "zsh12", 223);
            Console.WriteLine(ebook);
            printedbook printedBook = new printedbook("c#king need to sleep", "Ziad", "zsh-12", 564);
            Console.WriteLine(printedBook);
            #endregion
        }
    }
}
