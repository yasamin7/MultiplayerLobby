using StackExchange.Redis;
using System.Reflection;

namespace MultiplayerLobby.API.Services
{
    public class LobbyService : ILobbyService
    {
        private readonly IConnectionMultiplexer _redis;
        private readonly IDatabase _db;
        private LoadedLuaScript? _loadedScript;
        private const int MaxCapacity = 64;

        public LobbyService(IConnectionMultiplexer redis)
        {
            _redis = redis;
            _db = redis.GetDatabase();

            var scriptPath = Path.Combine(AppContext.BaseDirectory, "Redis", "join_lobby.lua");
            if (!File.Exists(scriptPath))
            {
               
                var projectPath = Path.Combine(Directory.GetCurrentDirectory(), "Redis", "join_lobby.lua");
                scriptPath = projectPath;
            }

            if (!File.Exists(scriptPath))
            {
                throw new FileNotFoundException("join_lobby.lua not found. Make sure Redis/join_lobby.lua exists in the app folder.");
            }

            var lua = File.ReadAllText(scriptPath);
            var prepared = LuaScript.Prepare(lua);
            var server = _redis.GetServer(_redis.GetEndPoints()[0]);
            _loadedScript = prepared.Load(server);
        }

        public async Task<string> CreateLobbyAsync()
        {
            var id = await _db.StringIncrementAsync("global:lobby:id");
            var metaKey = $"lobby:{{{id}}}:meta";
            var playersKey = $"lobby:{{{id}}}:players";

            var entries = new HashEntry[]
            {
            new HashEntry("capacity", MaxCapacity),
            new HashEntry("count", 0),
            new HashEntry("status", "open"),
            new HashEntry("createdAt", DateTime.UtcNow.ToString("o"))
            };
            await _db.HashSetAsync(metaKey, entries);
            return id.ToString();
        }

        public async Task<object?> GetLobbyAsync(string id)
        {
            var metaKey = $"lobby:{{{id}}}:meta";
            if (!await _db.KeyExistsAsync(metaKey)) return null;

            var meta = await _db.HashGetAllAsync(metaKey);
            var players = await _db.SetMembersAsync($"lobby:{{{id}}}:players");
            var dict = meta.ToStringDictionary();
            return new { meta = dict, players = players.Select(p => (string)p).ToArray() };
        }

        public async Task<LobbyJoinResult> TryJoinLobbyAsync(string lobbyId, string playerId)
        {
            var metaKey = $"lobby:{{{lobbyId}}}:meta";
            var playersKey = $"lobby:{{{lobbyId}}}:players";

            if (!await _db.KeyExistsAsync(metaKey)) return LobbyJoinResult.LobbyNotFound;

            if (_loadedScript == null)
                return LobbyJoinResult.Error;

            var result = await _db.ScriptEvaluateAsync(_loadedScript.Hash, values: new RedisValue[] { metaKey, playersKey, playerId, MaxCapacity });

            if (result.IsNull) return LobbyJoinResult.Error;

            var str = result.ToString();
            if (str.StartsWith("ALREADY_JOINED")) return LobbyJoinResult.AlreadyJoined;
            if (str.StartsWith("JOINED")) return LobbyJoinResult.Joined;
            if (str == "LOBBY_FULL") return LobbyJoinResult.LobbyFull;
            if (str == "LOBBY_CLOSED") return LobbyJoinResult.LobbyClosed;
            if (str == "LOBBY_NOT_FOUND") return LobbyJoinResult.LobbyNotFound;

            return LobbyJoinResult.Error;
        }
    }
}
