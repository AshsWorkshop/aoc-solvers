' Solver for AoC 2015 Day 1
Namespace Global.Year2015
    Public Class Day1Solver
        Implements AdventOfCode.Core.Solver

        ' For part 1 of the puzzle.
        Private Function Part1(input as Byte()) As Integer
            ' Counter for floors.
            Dim floor As Integer = 0

            ' Loop through each byte using index-for.
            ' While it would be appropriate to use GetUpperBound(0),
            ' since it is one-dimensional, using Length is faster.
            For i As Integer = 0 To input.Length - 1
                ' Add for up or down.
                ' (: 00101000 -> 00101001 -> 01010010 -> 10 (2) ->  1
                ' ): 00101001 -> 00101010 -> 01010100 -> 00 (0) -> -1
                floor += (((input(i) + 1) << 1) And 2) - 1
            Next

            ' Return the floor number.
            Return floor
        End Function

        ' For part 2 of the puzzle
        Private Function Part2(input as Byte()) As Integer
            ' Counter for floors.
            Dim floor as Integer = 0

            ' Loop through each byte using index-for.
            ' While it would be appropriate to use GetUpperBound(0),
            ' since it is one-dimensional, using Length is faster.
            For i As Integer = 0 To input.Length - 1
                ' Add for up or down.
                ' (: 00101000 -> 00101001 -> 01010010 -> 10 (2) ->  1
                ' ): 00101001 -> 00101010 -> 01010100 -> 00 (0) -> -1
                floor += (((input(i) + 1) << 1) And 2) - 1

                ' Check if reached basement.
                ' I don't think there's anything faster here than regular If.
                If floor < 0 Then
                    Return i + 1
                End If
            Next

            ' If not found, return -1.
            Return -1
        End Function

        Public Sub Solve(ByVal inputLocation As String) Implements AdventOfCode.Core.Solver.Solve
            ' Read the file as byte array.
            Dim input() As Byte = System.IO.File.ReadAllBytes(inputLocation)

            ' Print solutions
            Console.WriteLine("Part 1: " & AdventOfCode.Core.TimeFunction("Part 1", (Function() Part1(input))))
            Console.WriteLine("Part 2: " & AdventOfCode.Core.TimeFunction("Part 2", (Function() Part2(input))))
        End Sub
    End Class
End Namespace
