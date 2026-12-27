' Solver for AoC 2015 Day 2
Namespace Global.Year2015
    Public Class Day2Solver
        Implements AdventOfCode.Core.Solver

        ' For part 1 of the puzzle.
        Private Function Part1(input as String()) As Integer
            ' Counter for wrapping paper sq ft.
            Dim wrappingPaper As Integer = 0

            ' Loop through each string.
            For Each present As String In input
                ' Split string into dimensions.
                Dim dimensions() As Integer = System.Array.ConvertAll(present.Split("x"), AddressOf Int32.Parse)

                ' Calculate area of each side.
                Dim lw As Integer = dimensions(0) * dimensions(1)
                Dim wh As Integer = dimensions(1) * dimensions(2)
                Dim hl As Integer = dimensions(2) * dimensions(0)

                ' Surface area + smallest side area.
                wrappingPaper += ((lw + wh + hl) << 1) + System.Math.Min(System.Math.Min(lw, wh), hl)
            Next

            Return wrappingPaper
        End Function

        ' For part 2 of the puzzle
        Private Function Part2(input as String()) As Integer
            ' Counter for ribbon ft.
            Dim ribbon As Integer = 0

            ' Loop through each string.
            For Each present As String In input
                ' Split string into dimensions.
                Dim dimensions() As Integer = System.Array.ConvertAll(present.Split("x"), AddressOf Int32.Parse)

                ' Calculate half perimeter of each side.
                Dim lw As Integer = dimensions(0) + dimensions(1)
                Dim wh As Integer = dimensions(1) + dimensions(2)
                Dim hl As Integer = dimensions(2) + dimensions(0)

                ' Volume + smallest side perimeter.
                ribbon += (dimensions(0) * dimensions(1) * dimensions(2)) + (System.Math.Min(System.Math.Min(lw, wh), hl) << 1)
            Next

            Return ribbon
        End Function

        Public Sub Solve(ByVal inputLocation As String) Implements AdventOfCode.Core.Solver.Solve
            ' Read the file as string array.
            Dim input() As String = System.IO.File.ReadAllText(inputLocation, System.Text.Encoding.UTF8).Split(
                System.Environment.NewLine, System.StringSplitOptions.RemoveEmptyEntries Or System.StringSplitOptions.TrimEntries
            )
        
            ' Print solutions.
            Console.WriteLine("Part 1: " & AdventOfCode.Core.TimeFunction("Part 1", (Function() Part1(input))))
            Console.WriteLine("Part 2: " & AdventOfCode.Core.TimeFunction("Part 2", (Function() Part2(input))))
        End Sub
    End Class
End Namespace