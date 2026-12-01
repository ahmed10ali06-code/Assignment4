using System.Threading.Channels;
using Microsoft.VisualBasic;

namespace Assignment4;

internal class Program
{
    static void Main(string[] args)
    {
        Book book = new Book();
        #region Q1,Q2,Q3
        //Add a private string password = "secret"; field to a Book class. Try to print it from Main (outside the class). What happens, and why?
        //book.Title = "book";
        //// Console.WriteLine(book.password);
        ////compile-time error, private only access on the class that add in
        //Console.WriteLine(book.copiesInStock);
        ////it will print, you can access internal inside the project
        //Console.WriteLine(book.Title);
        //it will print, public in accessable from anywhere
        #endregion
        #region Q4
        //book.Genre = Genre.Science;

        //Console.WriteLine(book.Genre);
        #endregion
        #region Q5
        //Console.WriteLine((int) Genre.Fiction);
        //Console.WriteLine((int) Genre.NonFiction);
        //Console.WriteLine((int) Genre.Science);
        #endregion
        #region Q6
        //Given int genreNumber = 1;, cast it into a Genre value and print the result.

        //int genreNumber =  1;
        //Genre genre = (Genre) genreNumber;
        //Console.WriteLine(genre);

        #endregion
        #region Q7
        //Given Genre genre = Genre.Fiction;, convert it into a string using ToString() and print it.
        //Genre genre = Genre.Fiction;
        //string stringGenre =genre.ToString();
        //Console.WriteLine(stringGenre);


        #endregion
        #region Q8
        //Given string genreText = "Science";, convert it into a Genre value using Enum.Parse() and print the result.
        //string genreText = "Science";
        //Genre genre = Enum.Parse < Genre > (genreText);
        //Console.WriteLine(genre);




        #endregion
        #region Q9
        //Given string genreText = "Mystery"; (not a valid Genre value), use Enum.TryParse() to attempt the conversion.Print "Unknown genre" if it fails.
        string genreText = "Mystery";
        Genre genre;
        bool valid = Enum.TryParse(genreText, out genre);
        if (!valid)
        {
            Console.WriteLine("Unknown genre");

        }
        else Console.WriteLine(genre);
        

        #endregion
    }
}

