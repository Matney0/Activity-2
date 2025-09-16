using System;
using System.Net;
using System.Security.Cryptography.X509Certificates;

namespace MyApp
{
    internal class Program
    {
 
        class Book
        {
            public string Title { get; private set; }
            public string Author { get; private set; }
            public int Pages { get; private set; }
            public string Genre { get; private set; }
            public int Year { get; private set; }


            public Book()
            {
                this.Title = "Rogger Rabbit";
                this.Author = "John Doe";
                this.Pages = 300;
                this.Genre = "Comedy";
                this.Year = 1985;
            }

            public void display()
            {

                Console.WriteLine($"Title: {Title}, Author: {Author}, Pages: {Pages}, Genre: {Genre}, Year: {Year}");


            }
            public void updateBookName()
            {
                Console.WriteLine("Enter new book title:");
                string newTitle = Console.ReadLine();
                this.Title = newTitle;
                Console.WriteLine("Book title updated successfully.");
            }

        


            static void Main(string[] args)
            {

                Console.WriteLine("Book Information:");
                Book myBook = new Book();
                myBook.display();

                Console.WriteLine("Want to update the book title? (yes/no)");
                string response = Console.ReadLine().ToLower();

                if (response == "yes")
                {
                    Console.WriteLine("Whats the new title?");
                    myBook.updateBookName();
                    myBook.display();
                  
                }
                else if (response == "no")
                {
                    Console.WriteLine("No changes made to the book title.");
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter 'yes' or 'no'.");
                }

            }
        }
    }
}