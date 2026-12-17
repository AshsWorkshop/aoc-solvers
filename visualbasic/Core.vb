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
            ' - inputLocation: The location of the input file.
            Sub Solve(ByVal inputLocation As String)
        End Interface

        ' Finds and runs the solver for the given AoC challenge.
        ' Does so by finding the class named 'Day{AoCDay}Solver'
        ' in the global namespace 'Year{AocYear}'.
        '
        ' Parameters
        ' - year: The year of the AoC challenge.
        ' - day: The day of the AoC challenge.
        ' - inputLocation: The location of the file containing the puzzle input.
        Public Sub RunSolver(ByVal year As Integer, ByVal day As Integer, ByVal inputLocation As String)
            ' Create solver through reflection and call.
            ' We use GetExecutingAssembly() as the solvers should be in the
            ' same project.
            Dim solver As AdventOfCode.Core.Solver = System.Reflection.Assembly.GetExecutingAssembly().CreateInstance($"Year{year}.Day{day}Solver")
            solver.Solve(inputLocation)
        End Sub

        ' A simple supplier implementation, representing a function
        ' with no arguments returning a value.
        Delegate Function Supplier(Of t)() As t

        ' Times the provided function by running it fifty times. This
        ' Is only enabled if the `DebugTime` constant is set during
        ' build time.
        '
        ' Parameters
        ' - name: The debug name of the supplied function.
        ' - supplier: The supplied function to run.
        ' - iterations: The number of times to run the supplied function.
        public Function TimeFunction(Of t)(ByVal name as String, ByVal supplier As AdventOfCode.Core.Supplier(Of t), Optional ByVal iterations As Integer = 50) As t
            #If DebugTime Then
                ' Creat stopwatch and run iterations.
                Dim sw As Stopwatch = Stopwatch.StartNew
                For i As Integer = 0 To iterations - 1
                    supplier()
                Next
                sw.Stop()

                ' Use nanosecond resolution for timing.
                Dim elaspedPerIteration As TimeSpan = sw.Elapsed / iterations
                Dim message As String = name & " Runtime: "

                ' Display time taken.
                ' This should not take more than minutes, so resolution will start from there.
                If elaspedPerIteration.Minutes > 0 Then
                    message += elaspedPerIteration.TotalMinutes.ToString("0.00 min")
                Else If elaspedPerIteration.Seconds > 0 Then
                    message += elaspedPerIteration.TotalSeconds.ToString("0.00 s")
                Else If elaspedPerIteration.Milliseconds > 0 Then
                    message += elaspedPerIteration.TotalMilliseconds.ToString("0.00 ms")
                Else If elaspedPerIteration.Microseconds > 0 Then
                    message += elaspedPerIteration.TotalMicroseconds.ToString("0.00 us")
                Else ' Nanoseconds.
                    message += elaspedPerIteration.TotalNanoseconds.ToString("0.00 ns")
                End If

                Console.WriteLine(message)
            #End If
            return supplier()
        End Function
    End Module
End Namespace
