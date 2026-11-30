using System.Drawing;

namespace Assignment_5_
{
    class Book
    {
        private string password = "secret";
        internal int copiesInStock = 5;
        public string Title;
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
            book.Title = "C# Programming";
            Console.WriteLine(book.Title);
            #endregion
        }
    }
}
