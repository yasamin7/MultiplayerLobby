### 1. Lobby Creation
`POST /lobbies`
- Creates a new lobby with a unique ID.
- Initializes metadata in Redis (`lobby:{id}:meta` and `lobby:{id}:players`).

### 2. Player Joining
`POST /lobbies/{id}/join?playerId=abc`
- Executes Lua script (`join_lobby.lua`) atomically.
- Adds player to lobby if open.
- Returns appropriate message:
  - "You have joined the lobby with ID N"
  - "Lobby is full"
  - "Lobby closed" or "Lobby not found"

---

## Running Locally

### 1️⃣ Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/en-us/download)
- [Docker](https://www.docker.com/)
- [Redis](https://redis.io/)


### 2️⃣ Start Redis
```bash
docker run -p 6379:6379 --name redis -d redis:7.0
```

### 3️⃣ Run API
```bash
cd src/LobbyApi
dotnet restore
dotnet run --urls "http://localhost:5000"
```

### 4️⃣ Test with cURL
```bash
# Create lobby
curl -X POST http://localhost:5000/lobbies

# Join lobby
curl -X POST "http://localhost:5000/lobbies/1/join?playerId=alice"
```

Expected:
```json
{ "message": "You have joined the lobby with ID 1" }
```
