using Microsoft.VisualBasic;
using System.Drawing;

namespace C50_GSatTue_Basics05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1 
            //Q1. Add a private string password = "secret"; field to a Book class. Try to print it from Main (outside the class). What happens, and why?
            //Book book = new Book();
            //Console.WriteLine(book.password); //The program generates a compilation error because the password field is private
            #endregion

            #region Question 2
            //Q2. Add an internal int copiesInStock = 5; field to Book. Print it from Main. Does it compile? Why ?
            //Book book = new Book();
            //Console.WriteLine(book.copiesInStock);//Yes, it compiles successfully because internal members can be accessed from anywhere within the same assembly
            #endregion

            #region Question 3
            //Q3. Add a public string Title; field to Book. Set it and print it from Main.
            //Book book = new Book();
            //book.Title = ".Net";
            //Console.WriteLine(book.Title);
            #endregion

            #region Question 4
            //Q4. Declare an enum Genre { Fiction, NonFiction, Science }. Add a Genre property to Book, assign it Genre.Science, and print it.
            //Book book = new Book();
            //book.EnumGenre = EnumGenre.Science;
            //Console.WriteLine(book.EnumGenre);
            #endregion

            #region Question 5
            //Q5. Using the Genre enum above, print the underlying int value of Genre.Fiction, Genre.NonFiction, and Genre.Science by casting each to int.
            //Console.WriteLine((int)EnumGenre.Fiction);
            //Console.WriteLine((int)EnumGenre.NonFiction);
            //Console.WriteLine((int)EnumGenre.Science);
            #endregion

            #region Question 6
            //Q6. Given int genreNumber = 1;, cast it into a Genre value and print the result.
            //int genreNumber = 1;
            //EnumGenre genre = (EnumGenre)genreNumber;
            //Console.WriteLine(genre);
            #endregion

            #region Question 7
            //Q7. Given Genre genre = Genre.Fiction;, convert it into a string using ToString() and print it. 
            //EnumGenre genre = EnumGenre.Fiction;
            //Console.WriteLine(genre.ToString());
            #endregion

            #region Question 8
            //Q8. Given string genreText = "Science";, convert it into a Genre value using Enum.Parse() and print the result. 
            //string genreText = "Science";
            //EnumGenre genre = Enum.Parse<EnumGenre>(genreText);
            //Console.WriteLine(genre);
            #endregion

            #region Question 9
            //Q9. Given string genreText = "Mystery"; (not a valid Genre value), use Enum.TryParse() to attempt the conversion.Print "Unknown genre" if it fails.
            //string genreText = "Mystery";
            //bool isValid=Enum.TryParse<EnumGenre>(genreText, true, out EnumGenre Result);
            //string text = isValid ? Result.ToString() : "Unknown genre";
            //Console.WriteLine(text);
            #endregion
        }
    }
}
