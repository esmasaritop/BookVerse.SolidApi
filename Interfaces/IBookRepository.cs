using BookVerse.SolidApi.Models;
using System.Collections.Generic;

namespace BookVerse.SolidApi.Interfaces
{
    public interface IBookRepository
    {
        IEnumerable<Book> GetAll();
        Book? GetById(int id);
        void Add(Book book);
        void Update(Book book);
        void Delete(int id);
    }
}
