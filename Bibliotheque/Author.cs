using System;
using System.Collections.Generic;
using System.Text;

public class Author {
    public int Id { get; }
    public string Name { get; }
    public Author(int id, string name) {
        Id = id;
        Name = name;
    }

    public override string ToString() => Name;
}

// Author
// |
// |-Id [Int - Not Null;Primary Key]
// |-Name [String - Not Null]