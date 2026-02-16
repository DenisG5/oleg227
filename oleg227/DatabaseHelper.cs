using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using tests.Models;

namespace tests.Data
{
    public static class DatabaseHelper
    {
        public static void InitializeDatabase()
        {
            using (var context = new SimpleDbContext())
            {
                // Автоматически создает БД, если её нет
                context.Database.EnsureCreated();
                // Добавляем тестовые данные, если таблицы пустые
                if (!context.Users.Any())
                {
                    // Создаем пользователя по умолчанию
                    context.Users.Add(new User
                    {
                        Username = "admin",
                        Password = "admin123",
                        Role = "admin"
                    });
                    // Примеры книг
                    context.Books.AddRange(
                    new Book
                    {
                        Title = "Война и мир",
                        Author = "Л.Н. Толстой",
                        Year =
                    1869,
                        ISBN = "978-5-17-090414-7",
                        TotalCopies = 5,
                        AvailableCopies = 5
                    },
                    new Book
                    {
                        Title = "Преступление и наказание",
                        Author = "Ф.М. Достоевский",
                        Year = 1866,
                        ISBN = "978 - 5 - 17 - 087327 - 6",
                        TotalCopies = 3,
                        AvailableCopies = 3
                    },
                    new Book
                    {
                        Title = "Мастер и Маргарита",
                        Author = "М.А. Булгаков",
                        Year = 1967,
                        ISBN = "978 - 5 - 17 - 090223 - 5",
                        TotalCopies = 4,
                        AvailableCopies = 4
                    }
                    );
                    context.SaveChanges();
                }
            }
        }
    }
}
