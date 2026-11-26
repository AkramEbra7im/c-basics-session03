namespace Assignment_2
{
    using System;
    using System.Text;

    internal class Program
    {
        static string[] books =
        {
        "Clean Code",
        "The Pragmatic Programmer",
        "Refactoring"
    };

        static void Main()
        {
            // Q01
            string title = "clean code";
            string upperTitle = title.ToUpper();
            Console.WriteLine(title);
            Console.WriteLine(upperTitle);

            // Q02
            string firstTitle = "Clean Code";
            string secondTitle = "Clean Code";
            Console.WriteLine(object.ReferenceEquals(firstTitle, secondTitle));

            // Q03
            StringBuilder bookList = new StringBuilder();
            bookList.Append("Book List");
            bookList.Append(" - Updated");
            Console.WriteLine(bookList.ToString());

            // Q04
            bookList.Replace("Book List", "Library");
            Console.WriteLine(bookList.ToString());

            // Q05
            title = "Clean Code";
            int pages = 464;
            string sentenceWithPlus = "Book: " + title + ", Pages: " + pages;
            Console.WriteLine(sentenceWithPlus);

            // Q06
            string sentenceWithInterpolation = $"Book: {title}, Pages: {pages}";
            Console.WriteLine(sentenceWithInterpolation);

            // Q07
            string sentenceWithFormat = string.Format("Book: {0}, Pages: {1}", title, pages);
            Console.WriteLine(sentenceWithFormat);

            // Q08
            if (pages > 300)
            {
                Console.WriteLine("Long Book");
            }
            else
            {
                Console.WriteLine("Short Book");
            }

            // Q09
            bool isAvailable = true;
            if (pages > 300 && isAvailable)
            {
                Console.WriteLine("You can borrow this book");
            }

            // Q10
            title = "Refactoring";
            switch (title)
            {
                case "Clean Code":
                    Console.WriteLine("Great choice!");
                    break;
                case "Refactoring":
                    Console.WriteLine("Nice pick!");
                    break;
                default:
                    Console.WriteLine("Never heard of it");
                    break;
            }

            // Q11
            string sizeLabel = pages > 300 ? "Long Book" : "Short Book";
            Console.WriteLine(sizeLabel);

            // Q12
            for (int i = 0; i < books.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {books[i]}");
            }

            // Q13
            int bookIndex = 0;
            while (bookIndex < books.Length)
            {
                Console.WriteLine(books[bookIndex]);
                bookIndex++;
            }

            // Q14
            int checks = 0;
            do
            {
                Console.WriteLine("Checking book...");
                checks++;
            }
            while (checks < 3);

            // Q15
            foreach (string book in books)
            {
                Console.WriteLine(book);
            }

            // Q16
            foreach (string book in books)
            {
                if (book == "Refactoring")
                {
                    break;
                }

                Console.WriteLine(book);
            }

            // Q17
            foreach (string book in books)
            {
                if (book == "The Pragmatic Programmer")
                {
                    continue;
                }

                Console.WriteLine(book);
            }

            // Q18
            PrintFirstBook();
        }

        static void PrintFirstBook()
        {
            if (books.Length == 0)
            {
                return;
            }

            Console.WriteLine(books[0]);
        }
    }

}
