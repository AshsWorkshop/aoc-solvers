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

# Navigate to the directory and create the container.
$ImageName = (Split-Path $Language -Leaf)
Push-Location $Language
docker build -q -t $ImageName . | Out-Null
docker container run --rm --mount type=bind,src=../inputs,dst=/src/inputs $ImageName ./run.sh $Year $Day $Path
Pop-Location
