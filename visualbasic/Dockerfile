# Specify build environment
# - cmd: through command line
# - dev: through dev container
ARG BUILD_ENV=cmd
ARG IMAGE_NAME=mcr.microsoft.com/dotnet/sdk:11.0-alpine3.25-aot

# cmd build
FROM ${IMAGE_NAME} AS build_cmd
# Setup copy and workdir if in command line
ONBUILD COPY . /src/
ONBUILD WORKDIR /src

# dev build
FROM ${IMAGE_NAME} AS build_dev

# Choose environment to use
FROM build_${BUILD_ENV}
