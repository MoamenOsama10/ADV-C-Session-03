using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADV_C__Session__03.ADV_C__Session__03
{
    public class BookFunction
    {
        public static string GetTitle(Book book)
        {
            if (book !=  null)
            {
                return $"Title : {book.Title}";
            }

            return "Not Found";
        }


        public static string GetAuthors(Book book)
        {
            if (book != null)
            {
                string authors = string.Join(",", book.Authors);
                return $"Authors: {authors}";
            }
            return "Not Found";
        }

        public static string GetPrice(Book book)
        {
            if (book != null)
            {
                return $"Price : {book.Price}";
            }
            return "Not Found";
        }
    }
}
