using System;

namespace CSharp__AccessModifiers_And_Enums
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Book book = new Book();
            Console.WriteLine(book.copiesInStock);

            book.title = ".Net";
            Console.WriteLine(book.title);

            book.Genre = Genre.Science;
            Console.WriteLine(book.Genre);

            int number1 = (int)Genre.Fiction;
            int number2 = (int)Genre.NonFiction;
            int number3 = (int)Genre.Science;

            Console.WriteLine(number1);
            Console.WriteLine(number2);
            Console.WriteLine(number3);
        
            int genreNumber = 1;
            Genre numberCasting = (Genre)genreNumber;
            Console.WriteLine(numberCasting);

            Genre genre = Genre.Fiction;
            string genreString = genre.ToString();
            Console.WriteLine(genreString);

            string genreText = "Science";
            Genre parsedGenre =( Genre)Enum.Parse(typeof(Genre), genreText);
            Console.WriteLine(parsedGenre);

            string genreText2 = "Mystery";
            bool isParsed = Enum.TryParse(genreText2, out Genre parsedGenre2);
            if(isParsed)
             Console.WriteLine(parsedGenre2);
            else
             Console.WriteLine("Unknown genre: ");
        }
    }
}