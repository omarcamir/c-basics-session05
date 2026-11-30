namespace c_basics_session05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1 private class field
            Console.WriteLine("\nQ1 private class field");

            Book book1 = new Book();
            //Console.WriteLine($"Book.password: {Book.password}");
            //I get error : 'Book.password' is inaccessible due to its protection level
            //Because private is only accessible inside the class itself

            #endregion
        }
    }
}
