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

            #region Q3 public class field
            Console.WriteLine("\nQ3 public class field");

            book1.Title = "CSharp Book";

            Console.WriteLine($"book1.Title: {book1.Title}");
            //Set Title's value, then print it

            #endregion

            #region Q4 enum
            Console.WriteLine("\nQ4 enum");

            Console.WriteLine($"Genre.Scienc: {book1.genre}");
            //

            #endregion


            #region Q5 enum | print the underlying int value
            Console.WriteLine("\nQ5 enum | print the underlying int value");

            Console.WriteLine($"\nint value of Genre.Fiction: {(int)Genre.Fiction}");
            Console.WriteLine($"\nint value of Genre.NonFiction: {(int)Genre.NonFiction}");
            Console.WriteLine($"\nint value of Genre.Science: {(int)Genre.Science}");
            //

            #endregion

            #region Q6 enum | cast int into Genre
            Console.WriteLine("\nQ6 enum | cast int into Genre");

            int genreNumber = 1;

            Console.WriteLine($"\ncast int into Genre: {(Genre)genreNumber}");
            //

            #endregion

            #region Q7 enum | convert into a string
            Console.WriteLine("\nQ7 enum | convert into a string");

            Genre genre = Genre.Fiction;

            Console.WriteLine($"\ngenre into string: {genre.ToString()}");
            //Fiction

            #endregion

            #region Q8 enum | Enum.Parse()
            Console.WriteLine("\nQ8 enum | Enum.Parse()");

            string genreText = "Science";

            Console.WriteLine($"\nstring into Genre Value: {Enum.Parse(typeof(Genre), genreText)}");
            //

            #endregion

            #region Q9 enum | not a valid Genre value
            Console.WriteLine("\nQ9 enum | not a valid Genre value");

            string genreText2 = "Mystery";

            if (Enum.TryParse(genreText2,out Genre genre2))
            {
                Console.WriteLine(genre2);
            }
            else
            {
                Console.WriteLine("Unknown genre");
            }
            //

            #endregion
        }
    }
}
