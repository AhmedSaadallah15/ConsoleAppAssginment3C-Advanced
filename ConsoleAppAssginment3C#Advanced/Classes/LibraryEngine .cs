using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppAssginment3C_Advanced.Classes
{
    public static class LibraryEngine
    {


        public static void ProcessBooks(List<Book> bList , BookDelegate  fptr )
        {
            foreach( Book book in bList )
            {
                Console.WriteLine(fptr(book));
            }
        }


    }
}
