using System;
using System.Collections.Generic;
using System.Text;

public class Genre {
    public int Id { get; }
    public string Name { get; }

    public Genre(int id, string name) {
        Id = id;
        Name = name;
    }
}

// Genre
// |
// |-Id [Int - Not Null;Primary Key]
// |-Name [String - Not Null]