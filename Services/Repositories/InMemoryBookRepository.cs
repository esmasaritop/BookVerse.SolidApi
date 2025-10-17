using BookVerse.SolidApi.Interfaces;
using BookVerse.SolidApi.Models;
using System.Collections.Generic;
using System.Linq;

namespace BookVerse.SolidApi.Services.Repositories
{
    // Basit bir in-memory repository (gerçek DB yok)
    public class InMemoryBookRepository : IBookRepository
    {
        private readonly List<Book> _books = new();

        public InMemoryBookRepository()
        {
            // Başlangıç verileri
            _books.Add(new Book { Id = 1, Title = "C# 12 ile Programlama", Author = "Ahmet Yılmaz", Price = 200 });
            _books.Add(new Book { Id = 2, Title = "SOLID Prensipleri", Author = "Zeynep Demir", Price = 150 });
        }

        public IEnumerable<Book> GetAll() => _books;

        public Book? GetById(int id) => _books.FirstOrDefault(b => b.Id == id);

        public void Add(Book book)
        {
            book.Id = _books.Any() ? _books.Max(b => b.Id) + 1 : 1;
            _books.Add(book);
        }

        public void Update(Book book)
        {
            var existing = GetById(book.Id);
            if (existing == null) return;
            existing.Title = book.Title;
            existing.Author = book.Author;
            existing.Price = book.Price;
        }

        public void Delete(int id)
        {
            var book = GetById(id);
            if (book != null)
                _books.Remove(book);
        }
    }
}
