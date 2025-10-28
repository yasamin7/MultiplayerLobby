using Microsoft.AspNetCore.Mvc;
using MultiplayerLobby.API.Services;

namespace MultiplayerLobby.API.Controllers
{

    [ApiController]
    [Route("lobbies")]
    public class LobbyController : ControllerBase
    {
        private readonly ILobbyService _lobbyService;

        public LobbyController(ILobbyService lobbyService)
        {
            _lobbyService = lobbyService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateLobby()
        {
            var id = await _lobbyService.CreateLobbyAsync();
            return CreatedAtAction(nameof(GetLobby), new { id = id }, new { lobbyId = id, message = $"Lobby {id} created" });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetLobby(string id)
        {
            var info = await _lobbyService.GetLobbyAsync(id);
            if (info == null) return NotFound();
            return Ok(info);
        }

        [HttpPost("{id}/join")]
        public async Task<IActionResult> Join(string id, [FromQuery] string playerId)
        {
            if (string.IsNullOrWhiteSpace(playerId))
                return BadRequest(new { error = "playerId query param required" });

            var res = await _lobbyService.TryJoinLobbyAsync(id, playerId);

            return res switch
            {
                LobbyJoinResult.Joined => Ok(new { message = $"You have joined the lobby with ID {id}" }),
                LobbyJoinResult.AlreadyJoined => Ok(new { message = $"You have joined the lobby with ID {id}" }),
                LobbyJoinResult.LobbyFull => Conflict(new { error = "Lobby is full" }),
                LobbyJoinResult.LobbyClosed => Conflict(new { error = "Lobby is closed" }),
                LobbyJoinResult.LobbyNotFound => NotFound(new { error = "Lobby not found" }),
                _ => StatusCode(500, new { error = "unknown error" })
            };
        }
    }
}
