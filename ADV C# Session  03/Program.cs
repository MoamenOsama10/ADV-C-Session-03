using ADV_C__Session__03.ADV_C__Session__03;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADV_C__Session__03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Book book = new Book("100", "Moamen", new[] { "Mohamed", "Osama" }, DateTime.Now, 20);
            Book book2 = new Book("100", "Shakspear", new[] { "Mohamed", "OSama" }, DateTime.Now, 20);


            Console.WriteLine(book);

            Console.WriteLine(BookFunction.GetAuthors(book2));

            List<Book> books = new List<Book>()
            {
                new Book("100", "Moamen", new[] {"Mohamed","Osama"},DateTime.Now,20),
                new Book("101", "Ma", new[] {"sara","Menna"},DateTime.Now,23),
                new Book("102", "Ahmed", new[] {"hamdy","samer"},DateTime.Now,30),
            };


            LibraryEngine.ProcessBooks(books, BookFunction.GetAuthors);

            BookDelegate title = BookFunction.GetTitle;

            LibraryEngine.ProcessBooks(books, title);

            LibraryEngine.ProcessBooks2(books, BookFunction.GetPrice);

            Func<Book, string> func = BookFunction.GetPrice;

            LibraryEngine.ProcessBooks2(books, func);


            LibraryEngine.ProcessBooks2(books, delegate (Book b) { return b.ISBN; });


            LibraryEngine.ProcessBooks2(books, b => $"publicationDate : {b.PublicationDate}");


        }
    }
}
