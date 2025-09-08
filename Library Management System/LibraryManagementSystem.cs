using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Library_Management_System
{
    internal class LibraryManagementSystem
    {
        static void Main()
        {

            //Console.WriteLine("Hello, World!");
            var library = new Library();


            
            library.AddBook(new Book(101, "Krishnakath", "Yashwantrao Chavan"));
            library.AddBook(new Book(102, "Ramayana", "Valmiki"));
            library.AddMember(new Member(201, "Vishwajeet Jamdade"));
            library.AddMember(new Member(202, "Shubham Suryawanshi"));

            while (true) {

                ShowMenu();
                Console.Write("Select an option (1-9): ");
                var input = Console.ReadLine();


                if (!int.TryParse(input, out int option))
                {
                    Console.WriteLine("Invalid input. Please enter a number between 1 and 9.");
                    continue;
                }
                switch (option) { 
                    case 1: // Add Book
                    HandleAddBook(library);
                    break;
                case 2: // Remove Book
                    HandleRemoveBook(library);
                    break;
                case 3: // Add Member
                    HandleAddMember(library);
                    break;
                case 4: // Remove Member
                    HandleRemoveMember(library);
                    break;
                case 5: // Issue Book
                    HandleIssueBook(library);
                    break;
                case 6: // Return Book
                    HandleReturnBook(library);
                    break;
                case 7: // List All Books
                    library.ListAllBooks();
                    break;
                case 8: // List All Members
                    library.ListAllMembers();
                    break;
                case 9: // Exit
                    Console.WriteLine("Exiting the system. Goodbye!");
                    return;
                default:
                    Console.WriteLine("Please select a valid option (1-9).");
                    break;
                }

                Console.WriteLine();

            }
        }
        static void ShowMenu() {




            Console.WriteLine("=== Library Management System ===");
            Console.WriteLine("1. Add Book");
            Console.WriteLine("2. Remove Book");
            Console.WriteLine("3. Add Member");
            Console.WriteLine("4. Remove Member");
            Console.WriteLine("5. Issue Book");
            Console.WriteLine("6. Return Book");
            Console.WriteLine("7. List All Books");
            Console.WriteLine("8. List All Members");
            Console.WriteLine("9. Exit Application");


        }
        static void HandleAddBook(Library library) 
        {
            Console.Write("Enter Book ID: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid Book ID.");
                return;
            }
            Console.Write("Enter Title: ");
            var title = Console.ReadLine()?.Trim();


            Console.Write("Enter Author: ");
            var author = Console.ReadLine()?.Trim();


            if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(author))
            {
                Console.WriteLine("Title and Author cannot be empty.");
                return;
            }
            library.AddBook(new Book(id, title, author));

        }
        static void HandleRemoveBook(Library library)
        {
            Console.Write("Enter Book ID to remove: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid Book ID.");
                return;
            }


            library.RemoveBook(id);
        }
        static void HandleAddMember(Library library) 
        {
            Console.Write("Enter Member ID: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid Member ID.");
                return;
            }


            Console.Write("Enter Name: ");
            var name = Console.ReadLine()?.Trim();


            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Name cannot be empty.");
                return;
            }
            library.AddMember(new Member(id, name));


        }
        static void HandleRemoveMember(Library library) 
        {

            Console.Write("Enter Member ID to remove: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid Member ID.");
                return;
            }


            library.RemoveMember(id);

        }
        static void HandleIssueBook(Library library)
        {
            Console.Write("Enter Book ID to issue: ");
            if (!int.TryParse(Console.ReadLine(), out int bookId))
            {
                Console.WriteLine("Invalid Book ID.");
                return;
            }


            Console.Write("Enter Member ID to issue to: ");
            if (!int.TryParse(Console.ReadLine(), out int memberId))
            {
                Console.WriteLine("Invalid Member ID.");
                return;
            }


            library.IssueBook(bookId, memberId);
        }
        static void HandleReturnBook(Library library)
        {
            Console.Write("Enter Book ID to return: ");
            if (!int.TryParse(Console.ReadLine(), out int bookId))
            {
                Console.WriteLine("Invalid Book ID.");
                return;
            }


            Console.Write("Enter Member ID returning the book: ");
            if (!int.TryParse(Console.ReadLine(), out int memberId))
            {
                Console.WriteLine("Invalid Member ID.");
                return;
            }


            library.ReturnBook(bookId, memberId);
        }

        class Book

        {
            public int BookId { get; set; }
            public string Title { get; set; }
            public string Author { get; set; }
            public bool IsIssued { get; set; }

            public Book(int bookid, string title, string author)
            {

                BookId = BookId;
                Title = Title;
                Author = Author;
                IsIssued = false;


            }

            public void DisplayBookDetails()
            {

                Console.WriteLine($"BookId:{BookId}");
                Console.WriteLine($"Title : {Title}");
                Console.WriteLine($"Author : {Author}");


            }


        }
        class Member
        {

            public int MemberId { get; set; }
            public string Name { get; set; }

            public List<Book> IssuedBooks { get; set; }

            public Member(int memberId, string name)
            {
                MemberId = memberId;
                Name = name;
                IssuedBooks = new List<Book>();
            }

            public void DisplayMemberDetails()
            {


                Console.WriteLine($"MemberId:{MemberId}");
                Console.WriteLine($"Name:{Name}");
                Console.WriteLine($"IssueBooks:{IssuedBooks.Count}");
                if (IssuedBooks.Count > 0) {

                    Console.WriteLine("Issued Book List:");
                    foreach (var b in IssuedBooks)
                    {
                        Console.WriteLine($" - {b.BookId}: {b.Title} by {b.Author}");
                    }

                }
            }

           

        }
        class Library
        {


            public List<Book> Books{ get; set; }   
            public List<Member> Members{ get; set; }


            public Library() { 
            
                Books = new List<Book>();
                Members = new List<Member>();
            
            }
            public void AddBook(Book book) {

                if (Books.Any(b => b.BookId == book.BookId)) 
                {

                    Console.WriteLine("Error: Book with this ID already exists.");
                    return;

                }

                Books.Add(book);
               Console.WriteLine("Book added successfully.");


            }
            public void RemoveBook(int bookId) 
            {
                var book = Books.FirstOrDefault(b => b.BookId == bookId);
                if (book == null)
                {
                    Console.WriteLine("Error: Book not found.");
                    return;
                }


                if (book.IsIssued)
                {
                    Console.WriteLine("Error: Cannot remove a book that is currently issued.");
                    return;
                }


                Books.Remove(book);
                Console.WriteLine("Book removed successfully.");


            }
            public void AddMember(Member member) 
            {
                if (Members.Any(m => m.MemberId == member.MemberId))
                {
                    Console.WriteLine("Error: Member with this ID already exists.");
                    return;
                }
                Members.Add(member);
                Console.WriteLine("Member added successfully.");

            }
            public void RemoveMember(int memberId)
            {

                var member = Members.FirstOrDefault(m => m.MemberId == memberId);
                if (member == null)
                {
                    Console.WriteLine("Error: Member not found.");
                    return;
                }


                if (member.IssuedBooks.Count > 0)
                {
                    Console.WriteLine("Error: Cannot remove member with issued books. Return books first.");
                    return;
                }
                Members.Remove(member);
                Console.WriteLine("Member removed successfully.");


            }
            public void IssueBook(int bookId, int memberId)
            {

                var book = Books.FirstOrDefault(b => b.BookId == bookId);
                if (book == null)
                {
                    Console.WriteLine("Error: Book not found.");
                    return;
                }
                var member = Members.FirstOrDefault(m => m.MemberId == memberId);
                if (member == null)
                {
                    Console.WriteLine("Error: Member not found.");
                    return;
                }


                if (book.IsIssued)
                {
                    Console.WriteLine("Error: Book already issued.");
                    return;
                }
                book.IsIssued = true;
                member.IssuedBooks.Add(book);
                Console.WriteLine("Book issued successfully.");

            }
            public void ReturnBook(int bookId, int memberId) 
            
            
            {

                var book = Books.FirstOrDefault(b => b.BookId == bookId);
                if (book == null)
                {
                    Console.WriteLine("Error: Book not found.");
                    return;
                }
                var member = Members.FirstOrDefault(m => m.MemberId == memberId);
                if (member == null)
                {
                    Console.WriteLine("Error: Member not found.");
                    return;
                }


                if (!book.IsIssued)
                {
                    Console.WriteLine("Error: Book is not currently issued.");
                    return;
                }
                var issuedToMember = member.IssuedBooks.FirstOrDefault(b => b.BookId == bookId);
                if (issuedToMember == null)
                {
                    Console.WriteLine("Error: This book was not issued to the specified member.");
                    return;
                }
                book.IsIssued = false;
                member.IssuedBooks.Remove(issuedToMember);
                Console.WriteLine("Book returned successfully.");

            }

            public void ListAllBooks()
            {


                Console.WriteLine("Books in the library:");
                if (Books.Count == 0)
                {
                    Console.WriteLine(" (No books available)");
                    return;
                }
                foreach (var b in Books)
                {
                    b.DisplayBookDetails();
                }
            }
            public void ListAllMembers() {

                Console.WriteLine("Library members:");
                if (Members.Count == 0)
                {
                    Console.WriteLine(" (No members registered)");
                    return;
                }
                foreach (var m in Members)
                {
                    m.DisplayMemberDetails();
                }
            }
        }

    }
}