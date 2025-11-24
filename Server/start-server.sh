#!/bin/bash

echo "Starting BattleShip Server..."

# Navigate to the server directory
cd "$(dirname "$0")"

# Restore packages
echo "Restoring packages..."
dotnet restore

# Run the server
echo "Starting server on http://localhost:5000"
dotnet run