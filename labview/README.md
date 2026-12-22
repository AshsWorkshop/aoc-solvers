# Advent of Code Solvers: LabVIEW

Solvers used as part of the [Advent of Code](https://adventofcode.com/) puzzle challenges, written with LabVIEW.

## Opening the View

The view requires LabVIEW to be installed on the machine, otherwise it will not run. There is a headless mode, but that can only be used to run the script. Developing requires their IDE.

## Notes

I think a lot of the underlying logic of the language is simple to understand and easy to setup. However, any sort of parsing or data manipulation of specific arrays does tend to confuse a first-time user. Granted, I am not using it for it's intended purpose, but I think there needs to be a few more examples and explanations in the docs to setup specific values or implementations.

Also, make sure when wiring the connector panel that the CMD args is a control and the exit code and stdout is an indicator. It is only mentioned in one FAQ post. I did notice there was a difference in the image for the data type after the fact, but that wasn't clear at all.