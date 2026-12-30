namespace GaussianElimination;

// rozšířená matice [ A | b ] soustavy lineárních rovnic.
// poslední sloupec obsahuje pravou stranu
public class Matrix
{
    private readonly double[,] _data;

    public Matrix(int equations, int unknowns)
    {
        _data = new double[equations, unknowns + 1];
    }

    // počet řádků (rovnic)
    public int Rows => _data.GetLength(0);

    // počet sloupců (obsahuje pravou stranu)
    public int Columns => _data.GetLength(1);

    // počet neznámých (sloupce bez pravé strany).
    public int Unknowns => Columns - 1;

    public double this[int row, int column]
    {
        get => _data[row, column];
        set => _data[row, column] = value;
    }
}
