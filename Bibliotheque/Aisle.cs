using System;
using System.Collections.Generic;
using System.Text;

public class Aisle{
    public int Id { get; }
    public string Name { get; }
    public Aisle(int id, string name) {
        Id = id;
        Name = name;
    }

    public override string ToString() => Name;
}


// Aisle
// |
// |-Id [Int - Not Null;Primary Key]
// |-Name [String - Not Null]