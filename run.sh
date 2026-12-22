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

# Create the container.

# Build base followed by main image.
docker build -q -t "${LANGUAGE_DIR}.base" $LANGUAGE_DIR > /dev/null
docker build -f Dockerfile.cli -q -t $LANGUAGE_DIR --build-arg PROJECT_NAME=$LANGUAGE_DIR . > /dev/null

# Run the script.
docker container run --rm $LANGUAGE_DIR ./run.sh $2 $3 $4
