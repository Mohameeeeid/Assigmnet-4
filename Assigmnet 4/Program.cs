
using System;

namespace LibraryAssignment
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

    class Program
    {
        static void Main(string[] args)
        {
            Book book = new Book();

            #region Question 1

            // Console.WriteLine(book.password);
            // Error: password is private.

            #endregion

            #region Question 2

            Console.WriteLine(book.copiesInStock);

            #endregion

            #region Question 3

            book.Title = "Clean Code";
            Console.WriteLine(book.Title);

            #endregion

            #region Question 4

            book.Genre = Genre.Science;
            Console.WriteLine(book.Genre);

            #endregion

            #region Question 5

            Console.WriteLine((int)Genre.Fiction);
            Console.WriteLine((int)Genre.NonFiction);
            Console.WriteLine((int)Genre.Science);

            #endregion

            #region Question 6

            int genreNumber = 1;

            Genre result = (Genre)genreNumber;
            Console.WriteLine(result);

            #endregion

            #region Question 7

            Genre genre = Genre.Fiction;

            string genreString = genre.ToString();
            Console.WriteLine(genreString);

            #endregion

            #region Question 8

            string genreText = "Science";

            Genre parsedGenre = (Genre)Enum.Parse(
                typeof(Genre), genreText);

            Console.WriteLine(parsedGenre);

            #endregion

            #region Question 9

            string unknownGenre = "Mystery";

            if (Enum.TryParse(unknownGenre, out Genre finalGenre))
            {
                Console.WriteLine(finalGenre);
            }
            else
            {
                Console.WriteLine("Unknown genre");
            }

            #endregion

            Console.ReadKey();
        }
    }
}
