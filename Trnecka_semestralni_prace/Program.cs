using System.Text;
using GaussianElimination;

// Needed so that Czech characters are displayed correctly.
Console.OutputEncoding = Encoding.UTF8;

Console.WriteLine("=== Gaussova eliminace ===");
Console.WriteLine("Řešení soustav lineárních rovnic");
Console.WriteLine();

try
{
    Matrix matrix = InputReader.ReadMatrix();

    Console.WriteLine();
    Console.WriteLine("Rozšířená matice [ A | b ]:");
    MatrixPrinter.Print(matrix);
}
catch (EndOfStreamException)
{
    Console.WriteLine();
    Console.WriteLine("Vstup byl ukončen, program se zavírá.");
}
