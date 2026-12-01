using System.Drawing;

namespace C50_GSatTue_Basics05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Q1. Add a private string password = "secret"; field to a Book class. Try to print it from Main (outside the class). What happens, and why?
            Book book = new Book();
            Console.WriteLine(book.password); //The program generates a compilation error because the password field is private
        }
    }
}
