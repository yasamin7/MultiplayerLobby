using StackExchange.Redis;
using System.Collections.Generic;

namespace MultiplayerLobby.API.Services
{
    public static class RedisExtensions
    {
        public static IDictionary<string, string> ToStringDictionary(this HashEntry[] entries)
        {
            var dict = new Dictionary<string, string>();
            foreach (var e in entries)
                dict[e.Name] = e.Value;
            return dict;
        }
    }
}
