namespace c_basics_session05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1 private class field
            Console.WriteLine("\nQ1 private class field");

            Book book1 = new Book();
            //Console.WriteLine($"Book1.password: {book1.password}");
            //I get error : 'Book1.password' is inaccessible due to its protection level
            //Because private is only accessible inside the class itself

            #endregion

            #region Q2 Internal class field
            Console.WriteLine("\nQ2 Internal class field");

            Console.WriteLine($"Book1.copiesInStock: {book1.copiesInStock}");
            //Yes it compiles
            //Because Internal is accessible inside the class itself and inside only the same project

            #endregion
        }
    }
}
