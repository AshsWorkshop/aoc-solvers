# Advent of Code Solvers: Visual Basic

Solvers used as part of the [Advent of Code](https://adventofcode.com/) puzzle challenges, written in Visual Basic.

## Creating a New Project

1. Navigate to the directory to create the project
2. Run `dotnet new console --language VB --aot`

## Running the Project

1. Run `dotnet run <year> <day> [<inputfile>]`

If the input file is not specified, it finds `inputs/<year>_<day>.txt` relative to the execution location.

To determine a function's runtime, use, `dotnet run -p:DefineConstants="DebugTime" <args>`, which will run each wrapped
function fifty times and display the average.

## Common Pitfalls

Do not use `My.Computer.*` as it does not link properly on linux distributions. The associated types are still accessible through other parts of the .NET SDK.
