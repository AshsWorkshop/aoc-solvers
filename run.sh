#!/usr/bin/env sh
# Run script for AoC puzzle challenges

# Make sure there are either three or four arguments.
if [ "$#" -lt 3 ] || [ "$#" -gt 4 ]; then
    echo "Error: Invalid number of arguments!" >&2
    echo "Usage: ./run.sh <language> <year> <day> [<inputfile>]" >&2
    exit 1
fi

# Make sure directory exists for language.
LANGUAGE_DIR=$1
if [ ! -d "$LANGUAGE_DIR" ]; then
    echo "Error: Language directory does not exist!" >&2
    exit 2
fi

# Navigate to the directory and create the container.
cd $LANGUAGE_DIR
docker build -q -t $LANGUAGE_DIR . > /dev/null
docker container run --rm --mount type=bind,src=../inputs,dst=/src/inputs $LANGUAGE_DIR ./run.sh $2 $3 $4
