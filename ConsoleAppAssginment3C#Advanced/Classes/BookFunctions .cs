using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppAssginment3C_Advanced.Classes
{
    public static class BookFunctions
    {

        public static string GetTitle(Book b )
        {
            if(b.Title is null || b.Title.Length == 0)
            {
                return "Not Found";
            }


            return b.Title;
        }
        public static string GetAuthor(Book b)
        {

            if (b.Authors is null || b.Authors.Length == 0)
            {
                return "Not Found";
            }


            string authors = string.Join(" , ", b.Authors);

            return authors;
        }
        public static string GetPrice(Book b)
        {

            if (b.Price < 0)
            {
                return "Not Found"; 
            }

            return Convert.ToString(b.Price);
        }


    }
}
