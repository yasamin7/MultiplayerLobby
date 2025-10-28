namespace MultiplayerLobby.API.Services
{
    public interface ILobbyService
    {
        Task<string> CreateLobbyAsync();
        Task<object?> GetLobbyAsync(string id);
        Task<LobbyJoinResult> TryJoinLobbyAsync(string lobbyId, string playerId);
    }

    public enum LobbyJoinResult
    {
        Joined,
        AlreadyJoined,
        LobbyFull,
        LobbyClosed,
        LobbyNotFound,
        Error
    }
}
