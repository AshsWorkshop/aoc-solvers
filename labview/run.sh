#!/usr/bin/env sh
# Run script for LabVIEW program

# Make sure there are either two or three arguments.
if [ "$#" -lt 2 ] || [ "$#" -gt 3 ]; then
    echo "Error: Invalid number of arguments!" >&2
    echo "Usage: ./run.sh <year> <day> [<inputfile>]"
    exit 1
fi

# Run program with arguments.
LabVIEWCLI -OperationName RunVI \
    -VIPath $(readlink -f main.vi) $1 $2 $3 \
    -LabVIEWPath /usr/local/natinst/LabVIEW-2026-64/labview \
    -Verbosity Minimal -Headless
