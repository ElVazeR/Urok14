using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Homework19
{
    [Serializable]
    public class Book
    {
        [XmlAttribute]
        public int Id { get; set; }

        [XmlAttribute]
        public string Title { get; set; }

        [XmlAttribute]
        public string Author { get; set; }

        [XmlAttribute]
        public int Year { get; set; }

        [XmlAttribute]
        public string Genre { get; set; }

        [XmlAttribute]
        public bool IsAvailable { get; set; }

        public Book()
        {
            // Пустой конструктор для сериализации
        }

        public Book(int id, string title, string author, int year, string genre)
        {
            Id = id;
            Title = title;
            Author = author;
            Year = year;
            Genre = genre;
            IsAvailable = true;
        }

        public override string ToString()
        {
            return $"{Id}: {Title} - {Author} ({Year}), {Genre} {(IsAvailable ? "Доступна" : "Выдана")}";
        }
    }
}

