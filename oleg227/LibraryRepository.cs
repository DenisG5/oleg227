using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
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
            try
            {
                // Находим выдачу по ID
                var loan = _context.Loans.Find(loanId);

                if (loan == null)
                {
                    MessageBox.Show("Выдача не найдена");
                    return false;
                }

                if (loan.ReturnDate != null)
                {
                    MessageBox.Show("Книга уже возвращена");
                    return false;
                }

                // Находим книгу по BookId (не по объекту Book!)
                var book = _context.Books.Find(loan.BookId); // Здесь важно: передаем loan.BookId, а не book

                if (book == null)
                {
                    MessageBox.Show("Книга не найдена");
                    return false;
                }

                // Обновляем дату возврата
                loan.ReturnDate = DateTime.Now;

                // Увеличиваем количество доступных копий
                book.AvailableCopies++;

                // Сохраняем изменения
                _context.SaveChanges();

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
                return false;
            }
        }

        public List<Loan> GetActiveLoans()
        {
            return _context.Loans
                .Include(l => l.Book)      // Навигационное свойство к книге
                .Include(l => l.Reader)     // Навигационное свойство к читателю
                .Where(l => l.ReturnDate == null)
                .ToList();
        }

        public List<Loan> GetOverdueLoans()
        {
            return _context.Loans
                .Include(l => l.Book)      // Навигационное свойство к книге
                .Include(l => l.Reader)     // Навигац
                .Where(a => a.ReturnDate == null && a.DueDate < DateTime.Now)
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

        internal void UpdateReader(Reader reader)
        {
            // Находим существующего читателя по ID
            var existingReader = _context.Readers.Find(reader.Id);

            if (existingReader != null)
            {
                // Обновляем поля
                existingReader.FullName = reader.FullName;
                existingReader.Phone = reader.Phone;
                // RegistrationDate обычно не обновляем, это дата регистрации

                // Сохраняем изменения
                _context.SaveChanges();
            }
        }

        internal void DeleteReader(int id)
        {
            {
                var reader = _context.Readers.Find(id);
                if (reader != null)
                {
                    _context.Readers.Remove(reader);
                    _context.SaveChanges();
                }
            }
        }

        internal bool HasActiveLoans(int id)
        {
            return _context.Loans.Any(l => l.ReaderId == id && l.ReturnDate == null);
        }
    }
}
