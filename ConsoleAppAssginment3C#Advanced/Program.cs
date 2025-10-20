using ConsoleAppAssginment3C_Advanced.Classes;

namespace ConsoleAppAssginment3C_Advanced;


public delegate string BookDelegate(Book b);

public class Program
{
    static void Main(string[] args)
    {

        Book book = new Book(
            "123" , 
            "C#" , 
            new string[] {"Ahmed" , "Ali"} , 
            new DateTime (2025,10,10),
            1500.50m
            );

        //1

        BookDelegate titleDel = BookFunctions.GetTitle;
        BookDelegate authorDel = BookFunctions.GetAuthor;
        BookDelegate priceDel = BookFunctions.GetPrice;


        Console.WriteLine(titleDel(book));
        Console.WriteLine(authorDel(book));
        Console.WriteLine(priceDel(book));

        //3
        BookDelegate getISBN = delegate (Book b)
        {
            return b.ISBN;
        };

        Console.WriteLine(getISBN(book));

        //4
        Func<Book, DateTime> getPublicationDate = b => b.PublicationDate;

        Console.WriteLine(getPublicationDate(book));



        //class  LibraryEngine


        List<Book> books = new List<Book>
        {
            new Book("1245", "C# Basics", new string[]{"Ahmed"}, new DateTime(2025,1,1), 150),
            new Book("1278", "Advanced C#", new string[]{"Omar","Sarah"}, new DateTime(2025,5,5), 250)
        };

        LibraryEngine.ProcessBooks(books , BookFunctions.GetTitle);
        LibraryEngine.ProcessBooks(books , BookFunctions.GetAuthor);
        LibraryEngine.ProcessBooks(books , BookFunctions.GetPrice);

    }
}
