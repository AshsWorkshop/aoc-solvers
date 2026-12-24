# Advent of Code Solvers: LabVIEW

Solvers used as part of the [Advent of Code](https://adventofcode.com/) puzzle challenges, written with LabVIEW.

## Opening the View

The view requires LabVIEW to be installed on the machine, otherwise it will not run. There is a headless mode, but that can only be used to run the script. Developing requires their IDE.

## Creating a New Puzzle Solver

1. Navigate to the year directory and create a VI called `<day>.vi`
2. Add a File Path Control called 'File'
3. Add Indicators (I32 or String) called 'Part 1' and 'Part 2'
4. Setup the rest according to the logic required by the solver

## Running the Project

1. Run the below command:

```bash
LabVIEWCLI -OperationName RunVI \
    -VIPath <absolute path to main.vi> <year> <day> [<inputfile>] \
    -LabVIEWPath <absolute path to labview executable> \
    -Verbosity Minimal -Headless
```

LabVIEW does not like working with anything but absolute paths. However, the input file can be relative. `main.vi` handles a simple version of this transformation relative to the VI's directory.

## Notes

I think a lot of the underlying logic of the language is simple to understand and easy to setup. However, any sort of parsing or data manipulation of specific arrays does tend to confuse a first-time user. Granted, I am not using it for it's intended purpose, but I think there needs to be a few more examples and explanations in the docs to setup specific values or implementations.

Also, make sure when wiring the connector panel that the CMD args is a control and the exit code and stdout is an indicator. I spent way too long not understanding the difference between the two, so I didn't realize that CMD args being a control mattered.

I will also not that dealing with file paths is not fun. It seems like there are a lot of transformations that happens where the string passed through the functions will be treated in an unusual way. To handle relative inputs, I had to functionally strip out most of the default file handles and rewrite them using strings. There's also the fun situation of the Windows version of LabVIEW confused about `/` in file paths.
