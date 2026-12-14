#!/usr/bin/env sh
# Run script for Visual Basic program

# Make sure there are either two or three arguments.
if [ "$#" -lt 2 ] || [ "$#" -gt 3 ]; then
    echo "Error: Invalid number of arguments!" >&2
    echo "Usage: ./run.sh <year> <day> [<inputfile>]"
    exit 1
fi

# Run program with arguments.
dotnet run $1 $2 $3
