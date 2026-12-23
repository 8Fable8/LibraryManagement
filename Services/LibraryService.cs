
using LibraryManagement.Models;

namespace LibraryManagement.Services
{
    public class LibraryService
    {
        private List<Book> books;
        private DataStorage storage;

        public LibraryService(DataStorage storage)
        {
            this.storage = storage;
            books = storage.LoadBooks();
        }

        public List<Book> GetAllBooks()
        {
            return books;
        }

        public bool AddBook(Book book)
        {
            if (books.Any(b => b.ISBN == book.ISBN))
            {
                return false;
            }

            book.Id = books.Count > 0 ? books.Max(b => b.Id) + 1 : 1;

            books.Add(book);
            storage.SaveBooks(books);

            return true;
        }

        public bool UpdateBook(int id, Book updatedBook)
        {
            Book? book = books.FirstOrDefault(b => b.Id == id);

            if (book == null)
            {
                return false;
            }

            if (books.Any(b => b.ISBN == updatedBook.ISBN && b.Id != id))
            {
                return false;
            }

            book.Title = updatedBook.Title;
            book.Author = updatedBook.Author;
            book.Year = updatedBook.Year;
            book.Genre = updatedBook.Genre;
            book.ISBN = updatedBook.ISBN;

            storage.SaveBooks(books);

            return true;
        }

        public bool DeleteBook(int id)
        {
            Book? book = books.FirstOrDefault(b => b.Id == id);

            if (book == null)
            {
                return false;
            }

            books.Remove(book);
            storage.SaveBooks(books);

            return true;
        }
    }
}
