#!/usr/bin/env sh
# Run script for Visual Basic program

# Make sure there are either two or three arguments.
if [ "$#" -lt 2 ] || [ "$#" -gt 3 ]; then
    echo "Error: Invalid number of arguments!" >&2
    echo "Usage: ./run.sh <year> <day> [<inputfile>]"
    exit 1
fi

# Handle program arguments
YEAR=$1
DAY=$2
INPUT_FILE=${3:-"inputs/${YEAR}_${DAY}.txt"}

# Run program with arguments.
LabVIEWCLI -OperationName RunVI \
    -VIPath $(readlink -f "$YEAR/$DAY.vi") $(readlink -f $INPUT_FILE) \
    -LabVIEWPath /usr/local/natinst/LabVIEW-2026-64/labview \
    -Verbosity Minimal -Headless
