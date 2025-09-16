namespace Nock2;
public class Noun
{
    private readonly Atom? _atom;
    private readonly Cell? _cell;
    private readonly Type _type;

    public Noun(Atom atom)
    {
        _atom = atom;
        _type = Type.Atom;
    }

    public Noun(Cell cell)
    {
        _cell = cell;
        _type = Type.Cell;
    }


    public override string ToString() => _type switch
    {
        Type.Atom => _atom.ToString(),
        Type.Cell => _cell.ToString(),
        _ => throw new Exception("Invalid Noun type.")
    };


    public static implicit operator string(Noun n) => n.ToString();
    public static implicit operator Atom(Noun n) => n._atom;
    public static implicit operator int(Noun n) => n._atom;
    public static implicit operator Noun(Atom a) => new Noun(a);
    public static implicit operator Noun(int i) => new Noun(new Atom(i));
    public static implicit operator Noun(Cell cell) => new Noun(cell);
    public static implicit operator Cell(Noun n) => n._cell;
    public static implicit operator Noun((int,int)c) => new Noun(new Cell(c));
    public static implicit operator Noun((int,Cell)c) => new Noun(new Cell(c));
    public static implicit operator Noun((Cell,int)c) => new Noun(new Cell(c));
    public static implicit operator Noun((Cell,Cell)c) => new Noun(new Cell(c));
    

    private  enum Type
    {
        Atom,
        Cell
    }
    
}

public class Atom
{
    private readonly int _value;

    public Atom(int value) => _value = value;
    
    public static implicit operator int(Atom atom) => atom._value;
    public static implicit operator Atom(int i) => new Atom(i);

    public override string ToString() => $"Atom: {_value}";
}

public class Cell
{
    public Noun Left { get; }
    public Noun Right { get; }

    public Cell(Noun left, Noun right)
    {
        Left = left;
        Right = right;
    }

    public Cell((int l, int r) cell)
    {
        Left = cell.l;
        Right = cell.r;
    }
    public Cell((int l, Cell r) cell)
    {
        Left = cell.l;
        Right = cell.r;
    }
    public Cell((Cell l, int r) cell)
    {
        Left = cell.l;
        Right = cell.r;
    }
    public Cell((Cell l, Cell r) cell)
    {
        Left = cell.l;
        Right = cell.r;
    }
    

    public override string ToString()
    {
        return  $"Cell: {Left} {Right}";
    }


    public static implicit operator Cell((int, int) cell) => new Cell(cell.Item1, cell.Item2);
    public static implicit operator Cell((Cell, int) cell) => new Cell(cell.Item1, cell.Item2);
    public static implicit operator Cell((int, Cell) cell) => new Cell(cell.Item1, cell.Item2);
    public static implicit operator Cell((Cell, Cell) cell) => new Cell(cell.Item1, cell.Item2);
    public static implicit operator (int,int)(Cell c ) => (c.Left, c.Right);
    public static implicit operator (int,Cell)(Cell c ) => (c.Left, c.Right);
    public static implicit operator (Cell,Cell)(Cell c ) => (c.Left, c.Right);
    public static implicit operator (Cell,int)(Cell c ) => (c.Left, c.Right);
}
