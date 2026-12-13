' Core utilites for Advent of Code solvers

' This is Global to avoid subproject naming.
Namespace Global.AdventOfCode
    Module Core
        ' Interface for the solver.
        ' Implementations of this solver should be in the namespace
        ' 'Year{AoCYear}' with its class named 'Day{AoCDay}Solver'.
        Public Interface Solver
            ' Solves the challenge using the given input.
            ' 
            ' Parameters:
            ' - InputLocation: The location of the input file.
            Sub Solve(ByVal InputLocation As String)
        End Interface

        Public Sub RunSolver(ByVal Year As Integer, ByVal Day As Integer, ByVal InputLocation As String)
            ' Create solver through reflection and call.
            Dim solver As AdventOfCode.Core.Solver = System.Reflection.Assembly.GetExecutingAssembly().CreateInstance($"Year{Year}.Day{Day}Solver")
            solver.Solve(InputLocation)
        End Sub
    End Module
End Namespace