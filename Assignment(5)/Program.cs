using Microsoft.VisualBasic;
using System.Drawing;

namespace Assignment_5_
{
    enum Genre
    {
        Fiction,
        NonFiction,
        Science
    }
    class Book
    {
        private string password = "secret";
        internal int copiesInStock = 5;
        public string Title;
        public Genre Genre { get; set; }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Book book = new Book();

            #region Question 1
            ///Add a private string password = "secret"; field to a Book class. Try to print it from Main (outside the class). What happens, and why?

            //Console.WriteLine(book.password);

            // Error: password is inaccessible because it is private.
            // Private members can only be accessed inside their class(Book).
            #endregion

            #region Question 2
            ///Add an internal int copiesInStock = 5; field to Book. Print it from Main. Does it compile? Why?


            Console.WriteLine(book.copiesInStock);

            // Output: 5
            // Internal members can be accessed within the same assembly.
            #endregion

            #region Question 3
            ///Add a public string Title; field to Book. Set it and print it from Main.
            //book.Title = "C# Programming";
            //Console.WriteLine(book.Title);
            #endregion

            #region Question 4
            ///Declare an enum Genre { Fiction, NonFiction, Science }. Add a Genre property to Book,assign it Genre.Science, and print it.
            //book.Genre = Genre.Science;
            //Console.WriteLine(book.Genre);
            #endregion

            #region Question 5
            ///Using the Genre enum above, print the underlying int value of Genre.Fiction, Genre.NonFiction, and Genre.Science by casting each to int.
            //Console.WriteLine((int)Genre.Fiction);
            //Console.WriteLine((int)Genre.NonFiction);
            //Console.WriteLine((int)Genre.Science);
            #endregion

            #region Question 6
            ///Given int genreNumber = 1;, cast it into a Genre value and print the result.
            int genreNumber = 1;
            Genre convertedGenre = (Genre)genreNumber;
            Console.WriteLine(convertedGenre);
            #endregion

            #region Question 7
            ///Given Genre genre = Genre.Fiction;, convert it into a string using ToString() and print it.
            Genre genre = Genre.Fiction;
            string genreString = genre.ToString();
            Console.WriteLine(genreString);
            #endregion

            #region Question 8
            ///Given string genreText = "Science";, convert it into a Genre value using Enum.Parse() and print the result.
            string genreText = "Science";
            Genre parsedGenre = Enum.Parse<Genre>(genreText);
            Console.WriteLine(parsedGenre);
            #endregion

            #region Question 9
            ///Given string genreText = "Mystery"; (not a valid Genre value), use Enum.TryParse() to attempt the conversion.Print "Unknown genre" if it fails.
            string invalidGenreText = "Mystery";
            if (Enum.TryParse<Genre>(invalidGenreText, out Genre result))
            {
                Console.WriteLine(result);
            }
            else
            {
                Console.WriteLine("Unknown genre");
            }
            #endregion
        }
    }
}
