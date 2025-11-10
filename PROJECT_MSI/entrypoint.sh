#!/bin/sh
set -e

# Get PORT from environment variable (set by Render)
PORT=${PORT:-8080}

# Set ASPNETCORE_URLS to use the PORT
export ASPNETCORE_URLS="http://+:$PORT"

# Run the application
exec dotnet PROJECT_MSI.dll

