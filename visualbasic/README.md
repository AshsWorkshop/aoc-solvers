# Advent of Code Solvers: Visual Basic

Solvers used as part of the [Advent of Code](https://adventofcode.com/) puzzle challenges, written in Visual Basic.

## Creating a New Project

1. Navigate to the directory to create the project
2. Run `dotnet new console --language VB --aot`

## Creating a New Puzzle Solver

1. Navigate to the year directory and create a VI called `Day<day>.vb`
2. In the namespace `Global.Year<year>`, create a solver class called `Day<day>Solver` that implements `AdventOfCode.Core.Solver`
3. Create a public sub named `Solve`, taking in a string `inputLocation` with the sub implementing `AdventOfCode.Core.Solver.Solve`
4. Setup the rest according to the logic required by the solver

## Running the Project

1. Run `dotnet run <year> <day> [<inputfile>]`

If the input file is not specified, it finds `inputs/<year>_<day>.txt` relative to the execution location.

To determine a function's runtime, use, `dotnet run -p:DefineConstants="DebugTime" <args>`, which will run each wrapped
function fifty times and display the average.

## Notes

This was rather straightforward. It's syntax is more or less familiar and translatable between the different languages with some lookup of method names. Most of the setup was just trying to find out where the Microsoft docs were missing context. I also did spend an extraordinarily long time trying to find the docker container for the .NET SDK, since its hosted by Microsoft rather than on Docker Hub. For the longest time, I tried using the hardened images to no avail until I stumbled across it.

Also, do not use `My.Computer.*` as it does not link properly on linux distributions. The associated types are still accessible through other parts of the .NET SDK.
