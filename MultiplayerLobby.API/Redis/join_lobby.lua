-- join_lobby.lua
-- ARGV[1] = metaKey
-- ARGV[2] = playersKey
-- ARGV[3] = playerId
-- ARGV[4] = maxCap

local metaKey = ARGV[1]
local playersKey = ARGV[2]
local playerId = ARGV[3]
local maxCap = tonumber(ARGV[4])

-- check lobby exists
if (redis.call("EXISTS", metaKey) == 0) then
  return "LOBBY_NOT_FOUND"
end

local status = redis.call("HGET", metaKey, "status")
if status == "closed" then
  return "LOBBY_CLOSED"
end

-- if already member
local already = redis.call("SISMEMBER", playersKey, playerId)
if already == 1 then
  local lobbyId = string.match(playersKey, "lobby:{(.-)}:players")
  return "ALREADY_JOINED:" .. (lobbyId or "")
end

local count = redis.call("SCARD", playersKey)
if count >= maxCap then
  redis.call("HSET", metaKey, "status", "closed")
  return "LOBBY_FULL"
end

redis.call("SADD", playersKey, playerId)
count = count + 1
redis.call("HSET", metaKey, "count", tostring(count))
if count >= maxCap then
  redis.call("HSET", metaKey, "status", "closed")
end

local lobbyId = string.match(playersKey, "lobby:{(.-)}:players")
return "JOINED:" .. (lobbyId or "")
