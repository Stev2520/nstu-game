using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.AspNetCore.SignalR;

namespace BattleShipServer
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddSignalR();
            builder.Services.AddCors(options =>
            {
                options.AddDefaultPolicy(policy =>
                {
                    policy.AllowAnyOrigin()
                          .AllowAnyMethod()
                          .AllowAnyHeader();
                });
            });

            var app = builder.Build();

            app.UseRouting();
            app.UseCors();

            app.MapHub<BattleShipHub>("/battleship");

            app.MapGet("/", () => "BattleShip Server is running!");

            app.Run("http://localhost:5000");
        }
    }

    public class BattleShipHub : Hub
    {
        private static readonly Dictionary<string, Player> Players = new Dictionary<string, Player>();
        private static readonly Queue<string> MatchmakingQueue = new Queue<string>();

        public async Task JoinGame(string playerName)
        {
            Players[Context.ConnectionId] = new Player
            {
                ConnectionId = Context.ConnectionId,
                Name = playerName,
                IsInGame = false
            };

            Console.WriteLine($"{playerName} joined the server");

            // Add player to matchmaking queue
            lock (MatchmakingQueue)
            {
                MatchmakingQueue.Enqueue(Context.ConnectionId);
                
                // If there are at least 2 players in the queue, start a match
                if (MatchmakingQueue.Count >= 2)
                {
                    var player1Id = MatchmakingQueue.Dequeue();
                    var player2Id = MatchmakingQueue.Dequeue();

                    var player1 = Players[player1Id];
                    var player2 = Players[player2Id];

                    // Create a new game
                    var gameId = Guid.NewGuid().ToString();
                    
                    player1.IsInGame = true;
                    player1.GameId = gameId;
                    
                    player2.IsInGame = true;
                    player2.GameId = gameId;

                    // Notify both players they're matched
                    await Clients.Client(player1Id).SendAsync("MatchFound", player1.Name, player2.Name, "player1");
                    await Clients.Client(player2Id).SendAsync("MatchFound", player2.Name, player1.Name, "player2");

                    Console.WriteLine($"Match created between {player1.Name} and {player2.Name}");
                }
            }
        }

        public async Task SendAttack(string gameId, int row, int col)
        {
            // Broadcast the attack to the opponent in the same game
            foreach (var player in Players.Values)
            {
                if (player.GameId == gameId && player.ConnectionId != Context.ConnectionId)
                {
                    await Clients.Client(player.ConnectionId).SendAsync("ReceiveAttack", row, col);
                    break;
                }
            }
        }

        public async Task SendAttackResult(string gameId, int row, int col, string result)
        {
            // Send the result of an attack back to the attacking player
            foreach (var player in Players.Values)
            {
                if (player.GameId == gameId && player.ConnectionId != Context.ConnectionId)
                {
                    await Clients.Client(player.ConnectionId).SendAsync("AttackResult", row, col, result);
                    break;
                }
            }
        }

        public override async Task OnDisconnectedAsync(Exception exception)
        {
            if (Players.ContainsKey(Context.ConnectionId))
            {
                var player = Players[Context.ConnectionId];
                
                // Remove player from queue if they're still waiting
                lock (MatchmakingQueue)
                {
                    if (MatchmakingQueue.Contains(Context.ConnectionId))
                    {
                        MatchmakingQueue.Enqueue(Context.ConnectionId);
                    }
                }

                Players.Remove(Context.ConnectionId);
                
                Console.WriteLine($"{player.Name} disconnected");
            }

            await base.OnDisconnectedAsync(exception);
        }
    }

    public class Player
    {
        public string ConnectionId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public bool IsInGame { get; set; }
        public string? GameId { get; set; }
    }
}