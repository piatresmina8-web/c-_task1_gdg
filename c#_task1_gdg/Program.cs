namespace c__task1_gdg
{
    internal class Program
    {
        static string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };
        static void Main(string[] args)
        {
            int pages = 464;
            //1
            if (pages >300)
            {
                Console.WriteLine("long book");

            }
            else
            {
                Console.WriteLine("short book");
            }
            //2
            bool isAvailable = true;
            if (pages > 300 && isAvailable)
            {
                Console.WriteLine("you can borrow this book");
            }
            //3
            string title = "Refactoring";
            switch (title)
            {
                case "Clean Code":
                    Console.WriteLine("great choice!");
                    break;
                case "Refactoring":
                    Console.WriteLine("nice pick!");
                    break;
                default:
                    Console.WriteLine("never heard of it");
                    break;
            }
            //4
            string sizelabel = pages > 300 ? "long Book" : "short Book";
            Console.WriteLine(sizelabel);
            //5
            for (int i = 0; i < books.Length; i++)
            {
                Console.WriteLine((i + 1) + ". " + books[i]);
            }
            //6
            int e = 0;
            while (e < books.Length)
            {
                Console.WriteLine(books[e]);
                e++;
            }
            //7
            int count = 0;
            do
            {
                Console.WriteLine("checking book..");
                count++;
            } while (count < 3);
            //8
            foreach (string book in books)
            {
                Console.WriteLine(book);
            }
            //9
            foreach (string book in books)
            {
                Console.WriteLine(book);
                if (book == "Refactoring")
                {
                    break;
                }
            }
            //10
            foreach (string book in books)
            {
                if (book == "The Pragmatic Programmer")
                {
                    continue;
                }
                Console.WriteLine(book);
            }
            //11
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
