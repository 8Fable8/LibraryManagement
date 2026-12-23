
using LibraryManagement.Models;

namespace LibraryManagement.Services
{
    public class LoanService
    {
        private List<Loan> loans;
        private DataStorage storage;
        private LibraryService libraryService;
        private ReaderService readerService;

        public LoanService(
            DataStorage storage,
            LibraryService libraryService,
            ReaderService readerService)
        {
            this.storage = storage;
            this.libraryService = libraryService;
            this.readerService = readerService;

            loans = storage.LoadLoans();
        }

        public List<Loan> GetAllLoans()
        {
            return loans;
        }

        public bool IssueBook(int bookId, int readerId)
        {
            Book? book = libraryService.GetAllBooks()
                .FirstOrDefault(b => b.Id == bookId);

            Reader? reader = readerService.GetReaderById(readerId);

            if (book == null || reader == null)
            {
                return false;
            }

            bool isAlreadyIssued = loans.Any(
                l => l.BookId == bookId && l.ReturnDate == null);

            if (isAlreadyIssued)
            {
                return false;
            }

            Loan loan = new Loan
            {
                Id = loans.Count > 0 ? loans.Max(l => l.Id) + 1 : 1,
                BookId = bookId,
                ReaderId = readerId,
                IssueDate = DateTime.Now,
                ReturnDate = null
            };

            loans.Add(loan);
            storage.SaveLoans(loans);

            return true;
        }

        public bool ReturnBook(int bookId)
        {
            Loan? loan = loans.FirstOrDefault(
                l => l.BookId == bookId && l.ReturnDate == null);

            if (loan == null)
            {
                return false;
            }

            loan.ReturnDate = DateTime.Now;

            storage.SaveLoans(loans);

            return true;
        }

        public List<Loan> GetActiveLoans()
        {
            return loans.Where(l => l.ReturnDate == null).ToList();
        }
    }
}
