using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Homework19
{
    public class BookSerializer
    {
        private string filename;
        private string status = "ok";
        public string Status { get { return status; } }

        private List<Book> books = new List<Book>();
        public List<Book> Books { get { return books; } }

        public BookSerializer(string filename)
        {
            this.filename = filename;
        }

        // CREATE
        public void AddBook(string title, string author, int year, string genre)
        {
            try
            {
                int newId = books.Count > 0 ? books.Max(b => b.Id) + 1 : 1;
                Book book = new Book(newId, title, author, year, genre);
                books.Add(book);
                SaveBooks();
                status = "ok";
            }
            catch (Exception ex)
            {
                status = ex.Message;
            }
        }

        // READ
        public void LoadBooks()
        {
            try
            {
                if (File.Exists(filename))
                {
                    XmlSerializer xmlSerializer = new XmlSerializer(typeof(List<Book>));
                    using (Stream fStream = new FileStream(filename, FileMode.Open, FileAccess.Read))
                    {
                        books = (List<Book>)xmlSerializer.Deserialize(fStream);
                    }
                }
                else
                {
                    books = new List<Book>();
                }
                status = "ok";
            }
            catch (Exception ex)
            {
                status = ex.Message;
                books = new List<Book>();
            }
        }

        // UPDATE
        public void UpdateBook(int id, string title, string author, int year, string genre, bool isAvailable)
        {
            try
            {
                Book bookToUpdate = books.FirstOrDefault(b => b.Id == id);
                if (bookToUpdate != null)
                {
                    bookToUpdate.Title = title;
                    bookToUpdate.Author = author;
                    bookToUpdate.Year = year;
                    bookToUpdate.Genre = genre;
                    bookToUpdate.IsAvailable = isAvailable;
                    SaveBooks();
                    status = "ok";
                }
                else
                {
                    status = "Книга не найдена";
                }
            }
            catch (Exception ex)
            {
                status = ex.Message;
            }
        }

        // DELETE
        public void DeleteBook(int id)
        {
            try
            {
                Book bookToDelete = books.FirstOrDefault(b => b.Id == id);
                if (bookToDelete != null)
                {
                    books.Remove(bookToDelete);
                    SaveBooks();
                    status = "ok";
                }
                else
                {
                    status = "Книга не найдена";
                }
            }
            catch (Exception ex)
            {
                status = ex.Message;
            }
        }

        // Сохранение в XML
        private void SaveBooks()
        {
            try
            {
                XmlSerializer xmlSerializer = new XmlSerializer(typeof(List<Book>));
                using (Stream fStream = new FileStream(filename, FileMode.Create, FileAccess.Write))
                {
                    xmlSerializer.Serialize(fStream, books);
                }
                status = "ok";
            }
            catch (Exception ex)
            {
                status = ex.Message;
            }
        }

        // Поиск книги по ID
        public Book FindBookById(int id)
        {
            return books.FirstOrDefault(b => b.Id == id);
        }

        // Поиск книг по названию (исправленная версия)
        public List<Book> FindBooksByTitle(string title)
        {
            return books.Where(b =>
                b.Title.IndexOf(title, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
        }

        // Альтернативный вариант поиска:
        // public List<Book> FindBooksByTitle(string title)
        // {
        //     return books.Where(b => 
        //         b.Title.ToLower().Contains(title.ToLower())).ToList();
        // }

        // Изменение статуса доступности
        public void ToggleBookAvailability(int id)
        {
            try
            {
                Book book = books.FirstOrDefault(b => b.Id == id);
                if (book != null)
                {
                    book.IsAvailable = !book.IsAvailable;
                    SaveBooks();
                    status = "ok";
                }
                else
                {
                    status = "Книга не найдена";
                }
            }
            catch (Exception ex)
            {
                status = ex.Message;
            }
        }
    }
}