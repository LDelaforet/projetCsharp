using System;
using System.Collections.Generic;
using System.Text;

public class Shelf{
    public int Id { get; }
    public Aisle Aisle { get; }
    public int Number { get; }

    public Shelf(int id, Aisle aisle, int number) {
        Id = id;
        Aisle = aisle;
        Number = number;
    }
}

// Shelf                                                                                          -
// |
// |-Id [Int - Not Null;Primary Key]
// |-Aisle [Int - Not Null] (FK Aisle:ID)
// |-Number [Int - Not Null]