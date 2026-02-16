using System.Collections.Generic;
using tests.Models;

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Author { get; set; }
    public int Year { get; set; }
    public string ISBN { get; set; }
    public int TotalCopies { get; set; }
    public int AvailableCopies { get; set; }

    // Навигационное свойство
    public virtual ICollection<Loan> Loans { get; set; }
}