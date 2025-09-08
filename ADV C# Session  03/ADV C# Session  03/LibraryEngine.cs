using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADV_C__Session__03.ADV_C__Session__03
{
    public delegate string BookDelegate(Book book);
    public class LibraryEngine
    {
        public static void ProcessBooks(List<Book> books, BookDelegate fPtrt)
        {
            foreach (Book book in books)
            {
                Console.WriteLine(fPtrt(book));
            }
        }

        public static void ProcessBooks2(List<Book> books, Func<Book, string> fPtr)
        {
            foreach (Book book in books)
            {
                Console.WriteLine(fPtr(book));
            }
        }
    }
}
