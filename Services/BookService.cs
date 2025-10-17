using BookVerse.SolidApi.Interfaces;
using BookVerse.SolidApi.Models;
using System.Collections.Generic;

namespace BookVerse.SolidApi.Services
{
    public class BookService
    {
        private readonly IBookRepository _repository;

        public BookService(IBookRepository repository)
        {
            _repository = repository;
        }

        public IEnumerable<Book> GetAllBooks() => _repository.GetAll();

        public Book? GetBookById(int id) => _repository.GetById(id);

        public void AddBook(Book book) => _repository.Add(book);

        public void UpdateBook(Book book) => _repository.Update(book);

        public void DeleteBook(int id) => _repository.Delete(id);
    }
}
