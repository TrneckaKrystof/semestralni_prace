using System.Globalization;

namespace GaussianElimination;

// vypíše matici se zarovnanými sloupci ve tvaru [A|B]
public static class MatrixPrinter
{
    public static void Print(Matrix matrix)
    {
        int[] widths = GetColumnWidths(matrix);

        for (int row = 0; row < matrix.Rows; row++)
        {
            Console.Write("[ ");
            for (int column = 0; column < matrix.Columns; column++)
            {
                if (column == matrix.Unknowns)
                {
                    Console.Write("| ");
                }

                Console.Write(Format(matrix[row, column]).PadLeft(widths[column]) + " ");
            }

            Console.WriteLine("]");
        }
    }

    private static int[] GetColumnWidths(Matrix matrix)
    {
        var widths = new int[matrix.Columns];
        for (int column = 0; column < matrix.Columns; column++)
        {
            for (int row = 0; row < matrix.Rows; row++)
            {
                widths[column] = Math.Max(widths[column], Format(matrix[row, column]).Length);
            }
        }

        return widths;
    }

    // formátuje čísla na maximálně 4 desetinná čísla
    private static string Format(double value)
    {
        string text = value.ToString("0.####", CultureInfo.InvariantCulture);
        return text == "-0" ? "0" : text;
    }
}
