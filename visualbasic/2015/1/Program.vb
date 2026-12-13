' Solver for AoC 2015 Day 1
Imports System

' Timing happens through Stopwatch.StartNew, Stop(), then Stopwatch.Elapsed.TotalMilliseconds

Module Program
    ' For part 1 of the puzzle
    Function Part1(ByVal input As String) As Integer
        ' Counter for floors
        Dim floor As Integer = 0

        ' Loop through each character in the string
        For Each direction As Char in input
            ' Check for up or down
            If direction = "(" Then
                floor += 1
            Else
                floor -= 1
            End If
        Next

        ' Return the floor number
        Return floor
    End Function

    'For part 2 of the puzzle
    Function Part2(ByVal input as String) As Integer
        ' Counter for floors
        Dim floor As Integer = 0

        ' Loop through each character in string via index
        For i As Integer = 0 To input.Length - 1
            ' Check for up or down
            If input(i) = "(" Then
                floor += 1
            Else
                floor -= 1
            End If

            ' Check if reached basement
            If floor < 0 Then
                return i + 1
            End If
        Next

        ' If not found, return -1
        Return -1
    End Function

    Sub Main(args As String())
        ' Read the file into a string
        Dim input As String = System.IO.File.ReadAllText("input.txt", System.Text.Encoding.UTF8)

        ' Print solutions
        Console.WriteLine("Part 1: " & Part1(input))
        Console.WriteLine("Part 2: " & Part2(input))
    End Sub
End Module
