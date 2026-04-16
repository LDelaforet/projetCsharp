using System;
public class Book
{
    public int Id { get; set; }
    public string Name { get; set; }
    public Author Author { get; set; }
    public string Isbn { get; set; }
    public int PublishYear { get; set; }
    public Genre Genre { get; set; }
    public Shelf Shelf { get; set; }
    public bool Available { get; set; }
    public string CoverURL { get; set; }

    public Book(int id, string name, Author author, string isbn, int publishYear, Genre genre, Shelf shelf, bool available, string coverURL)
    {
        Id = id;
        Name = name;
        Author = author;
        Isbn = isbn;
        PublishYear = publishYear;
        Genre = genre;
        Shelf = shelf;
        Available = available;
        CoverURL = coverURL;
    }
}

// Book
// |
// |-Id [Int - Not Null;Primary Key]
// |-Title [String - Not Null]
// |-Author [String - Not Null] (FK Author:ID)
// |-ISBN [String - Not Null]
// |-PublishYear [Int - Not Null]
// |-Genre [Int - Not Null] (FK Type:ID)
// |-Shelf [Int] (FK Shelf:ID)
// |-Available [Bool - Not Null]
// |-CoverURL [String]