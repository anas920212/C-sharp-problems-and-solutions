using System;




namespace Classes_Objects
{
    class Program
    {
        static void Main(string[] args)
        {

            Book book1 = new Book(); //creating a book object
            book1.title = "Harry Potter";
            book1.author = "JK Rowling";
            book1.pages = 400;

            Console.WriteLine(book1.author);
            Console.WriteLine(book1.pages);
            Console.WriteLine(book1.title);
            

            Console.ReadLine();

        }
    }
}
