namespace Assignment_5_
{
    class Book
    {
        private string password = "secret";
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
        }
    }
}
