Imports System
Imports AdventOfCode

Module Program
    Function Main(args As String()) As Integer
        ' Make sure there are at least two arguments and at most three.
        If args.Length < 2 Or args.Length > 3 Then
            Console.WriteLine("Error: Invalid number of arguments!")
            Console.WriteLine("Usage: run <year> <day> [<inputfile>]")
            Return 1
        End If

        ' Extract fields.
        Dim year As Integer = CInt(args(0))
        Dim day As Integer = CInt(args(1))
        ' Either extract input file or specify location.
        Dim inputFile As String = If(args.Length = 3, args(2), $"inputs/{year}_{day}.txt")

        ' Run solver.
        AdventOfCode.Core.RunSolver(year, day, inputFile)

        ' Successful completion.
        Return 0
    End Function
End Module
