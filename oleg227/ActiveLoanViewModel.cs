using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oleg227
{
    public class ActiveLoanViewModel
    {
        public int Id { get; set; }
        public string BookTitle { get; set; }
        public string BookAuthor { get; set; }
        public string ReaderName { get; set; }
        public DateTime LoanDate { get; set; }
        public DateTime DueDate { get; set; }
        public int DaysOverdue => DueDate < DateTime.Now ? (DateTime.Now - DueDate).Days : 0;
    }
}