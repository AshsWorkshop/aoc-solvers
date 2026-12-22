# Run script for AoC puzzle challenges

param (
    [Parameter(Mandatory=$true)]
    # Validate language is a valid directory.
    [ValidateScript({ Test-Path -Path $_ })]
    [string]$Language,
    [Parameter(Mandatory=$true)]
    [int]$Year,
    [Parameter(Mandatory=$true)]
    [int]$Day,
    [Parameter(Mandatory=$false)]
    [ValidateScript({ Test-Path -Path $_ })]
    [string]$Path
)

# Create the container.
$ImageName = (Split-Path $Language -Leaf)

# Build base followed by main image.
docker build -q -t "${ImageName}.base" $Language | Out-Null
docker build -f Dockerfile.cli -q -t $ImageName --build-arg PROJECT_NAME=$ImageName . | Out-Null

# Run the script.
docker container run --rm $ImageName ./run.sh $Year $Day $Path
