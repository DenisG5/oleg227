using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using tests.Models;

namespace tests.Data
{
    public class LibraryRepository : IDisposable
    {
        private readonly SimpleDbContext _context;

        public LibraryRepository()
        {
            _context = new SimpleDbContext();
        }

        // === КНИГИ ===
        public void AddBook(Book book)
        {
            _context.Books.Add(book);
            _context.SaveChanges();
        }

        public List<Book> GetAllBooks()
        {
            return _context.Books.ToList();
        }

        public List<Book> GetAvailableBooks()
        {
            return _context.Books.Where(b => b.AvailableCopies > 0).ToList();
        }

        public Book GetBookById(int id)
        {
            return _context.Books.Find(id);
        }

        public void UpdateBook(Book book)
        {
            _context.Books.Update(book);
            _context.SaveChanges();
        }

        public void DeleteBook(int id)
        {
            var book = _context.Books.Find(id);
            if (book != null)
            {
                _context.Books.Remove(book);
                _context.SaveChanges();
            }
        }

        // === ЧИТАТЕЛИ ===
        public void AddReader(Reader reader)
        {
            reader.RegistrationDate = DateTime.Now;
            _context.Readers.Add(reader);
            _context.SaveChanges();
        }

        public List<Reader> GetAllReaders()
        {
            return _context.Readers.ToList();
        }

        public Reader GetReaderById(int id)
        {
            return _context.Readers.Find(id);
        }

        // === ВЫДАЧИ ===
        public bool IssueBook(int bookId, int readerId, int loanDays = 14)
        {
            var book = _context.Books.Find(bookId);
            var reader = _context.Readers.Find(readerId);

            if (book == null || reader == null || book.AvailableCopies <= 0)
                return false;

            // Создаем запись о выдаче
            var loan = new Loan
            {
                BookId = bookId,
                ReaderId = readerId,
                LoanDate = DateTime.Now,
                DueDate = DateTime.Now.AddDays(loanDays)
            };

            _context.Loans.Add(loan);

            // Уменьшаем количество доступных книг
            book.AvailableCopies--;
            _context.Books.Update(book);

            _context.SaveChanges();
            return true;
        }

        public bool ReturnBook(int loanId)
        {
            var loan = _context.Loans.Find(loanId);
            if (loan == null || loan.ReturnDate != null)
                return false;

            // Отмечаем дату возврата
            loan.ReturnDate = DateTime.Now;

            // Увеличиваем количество доступных книг
            var book = _context.Books.Find(loan.BookId);
            if (book != null)
            {
                book.AvailableCopies++;
                _context.Books.Update(book);
            }

            _context.SaveChanges();
            return true;
        }

        public List<Loan> GetActiveLoans()
        {
            return _context.Loans
                .Include(l => l.BookId)
                .Include(l => l.ReaderId)
                .Where(l => l.ReturnDate == null)
                .ToList();
        }

        public List<Loan> GetOverdueLoans()
        {
            return _context.Loans
                .Include(l => l.BookId)
                .Include(l => l.ReaderId)
                .Where(l => l.ReturnDate == null && l.DueDate < DateTime.Now)
                .ToList();
        }

        // === ПОЛЬЗОВАТЕЛИ ===
        public bool ValidateUser(string username, string password)
        {
            var user = _context.Users
                .FirstOrDefault(u => u.Username == username && u.Password == password);
            return user != null;
        }

        public void Dispose()
        {
            _context?.Dispose();
        }
    }
}
