using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.SignalR.Client;

namespace BattleShipServer
{
    // This is an example of how a client would connect to the BattleShip server
    public class ClientExample
    {
        public static async Task Main(string[] args)
        {
            Console.WriteLine("BattleShip Client Example");
            
            var connection = new HubConnectionBuilder()
                .WithUrl("http://localhost:5000/battleship")
                .Build();

            // Handle match found event
            connection.On<string, string, string>("MatchFound", (playerName, opponentName, playerRole) =>
            {
                Console.WriteLine($"Match found! You are playing against {opponentName}");
                Console.WriteLine($"You are {playerRole}");
            });

            // Handle receiving an attack from opponent
            connection.On<int, int>("ReceiveAttack", (row, col) =>
            {
                Console.WriteLine($"Opponent attacked position ({row}, {col})");
                // Process the attack on the client's game board
            });

            // Handle attack result
            connection.On<int, int, string>("AttackResult", (row, col, result) =>
            {
                Console.WriteLine($"Your attack at ({row}, {col}) resulted in: {result}");
            });

            try
            {
                await connection.StartAsync();
                Console.WriteLine("Connected to BattleShip server");

                // Example: Join the game with a player name
                await connection.InvokeAsync("JoinGame", "Player1");

                // Keep the client running
                Console.WriteLine("Press any key to exit...");
                Console.ReadKey();

                await connection.StopAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}