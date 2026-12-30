using System.Globalization;

namespace GaussianElimination;

// přečte systém z konzole a validuje ho
public static class InputReader
{
    private const int MaxSize = 100;

    public static Matrix ReadMatrix()
    {
        int equations = ReadSize("Počet rovnic: ");
        int unknowns = ReadSize("Počet neznámých: ");
        var matrix = new Matrix(equations, unknowns);

        Console.WriteLine();
        Console.WriteLine($"Pro každou rovnici zadejte koeficienty (počet: {unknowns}) a pravou stranu, oddělené mezerami.");
        Console.WriteLine("Příklad: rovnici 2x1 - x2 = 5 zadejte jako: 2 -1 5");
        Console.WriteLine();

        for (int row = 0; row < matrix.Rows; row++)
        {
            double[] values = ReadRow(row + 1, matrix.Columns);
            for (int column = 0; column < matrix.Columns; column++)
            {
                matrix[row, column] = values[column];
            }
        }

        return matrix;
    }

    private static int ReadSize(string prompt)
    {
        while (true)
        {
            string line = ReadLine(prompt);
            if (int.TryParse(line, NumberStyles.Integer, CultureInfo.InvariantCulture, out int size)
                && size >= 1 && size <= MaxSize)
            {
                return size;
            }

            Console.WriteLine($"  Zadejte celé číslo od 1 do {MaxSize}.");
        }
    }

    private static double[] ReadRow(int number, int count)
    {
        while (true)
        {
            string line = ReadLine($"Rovnice {number}: ");
            string[] parts = line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length != count)
            {
                Console.WriteLine($"  Očekávaný počet čísel: {count}, zadáno: {parts.Length}. Zkuste to znovu.");
                continue;
            }

            var values = new double[count];
            int invalid = -1;
            for (int i = 0; i < count && invalid < 0; i++)
            {
                if (!TryParseNumber(parts[i], out values[i]))
                {
                    invalid = i;
                }
            }

            if (invalid < 0)
            {
                return values;
            }

            Console.WriteLine($"  \"{parts[invalid]}\" není platné číslo. Zkuste to znovu.");
        }
    }

    // akceptuje desettinou čáarku i tečku
    private static bool TryParseNumber(string text, out double value)
    {
        return double.TryParse(text.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out value)
            && double.IsFinite(value);
    }

    private static string ReadLine(string prompt)
    {
        Console.Write(prompt);
        // Null mznamená že vstup skončil (Ctrl+Z), takže další dotaz by vedl ke smyčce.
        return Console.ReadLine() ?? throw new EndOfStreamException();
    }
}
