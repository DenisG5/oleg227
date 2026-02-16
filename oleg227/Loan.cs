using System;
using System.Collections.Generic;
using System.Text;

namespace tests.Models
{
    public class Loan
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public int ReaderId { get; set; }
        public DateTime LoanDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }

        // ДОБАВЬТЕ ЭТИ НАВИГАЦИОННЫЕ СВОЙСТВА
        public virtual Book Book { get; set; }
        public virtual Reader Reader { get; set; }
    }
}