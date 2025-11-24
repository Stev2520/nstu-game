# BattleShip Matchmaking Server

This is a C# server that provides matchmaking functionality for a multiplayer BattleShip game using ASP.NET Core SignalR.

## Features

- Real-time player matchmaking
- WebSocket-based communication
- Game session management
- Attack coordination between players

## Prerequisites

- .NET 6.0 SDK or later

## How to Run

1. Navigate to the Server directory:
   ```bash
   cd /workspace/Server
   ```

2. Restore dependencies:
   ```bash
   dotnet restore
   ```

3. Run the server:
   ```bash
   dotnet run
   ```

The server will start on `http://localhost:5000` and listen for WebSocket connections on the `/battleship` endpoint.

## API Endpoints

- `GET /` - Health check endpoint
- `WebSocket /battleship` - Main game communication hub

## Client Integration

Clients can connect to the server using SignalR and use the following methods:

### Client to Server
- `JoinGame(playerName)` - Join the matchmaking queue
- `SendAttack(gameId, row, col)` - Send an attack to opponent
- `SendAttackResult(gameId, row, col, result)` - Send result of an attack

### Server to Client
- `MatchFound(playerName, opponentName, playerRole)` - Called when a match is found
- `ReceiveAttack(row, col)` - Called when opponent makes an attack
- `AttackResult(row, col, result)` - Called with result of player's attack