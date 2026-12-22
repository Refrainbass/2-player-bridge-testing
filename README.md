# 2-player-bridge-testing
 A 2D two-player Unity prototype testing FishNet networking, client-side prediction and a server-synced swinging bridge.
# 2 Player Bridge Testing

A 2D two-player Unity prototype testing FishNet networking, client-side prediction and a server-synced swinging bridge.

## What I have done

- Set up FishNet with a listen server: the Unity Editor is the host and a built .exe is the client.
- Spawned two players, with separate controls for each.
- Built a six-piece swinging physics bridge, simulated on the host and synced to the client with `NetworkTransform`.
- Added client-side prediction for player movement and jumping (`Rigidbody2D` prediction).
- Added jump input buffering, coyote time and a jump buffer.
- Moved the sprite to a `Graphics` child so corrections can be smoothed.
- Completed lag and spike polishing.

## How to run

Built with Unity 6.7 LTS (6000.7.1f1), FishNet and the Tugboat transport on port `7777`.

1. Press Play in Unity, click **SERVER**, then **CLIENT**.
2. Run the built .exe and click only **CLIENT**.

| Player | Move | Jump |
|---|---|---|
| Player 1 (host) | A / D | W |
| Player 2 (client) | Left / Right arrows | Up arrow |

## Project files

| Script | Purpose |
|---|---|
| `PlayerMovement.cs` | Predicted movement, jumping and input |
| `BridgePiece.cs` | Makes the client's bridge pieces follow the host |

## Changes from the original plan

- The plan used prediction type **Other** with a custom kinematic controller. I used **Rigidbody2D** prediction, which works with the existing physics and bridge.
- Players are not parented to the bridge. They collide with it physically.
- The bridge does not use `NetworkCollider2D`.

## Problems and fixes

| Problem | Fix |
|---|---|
| Server failed to start because port 7770 was held | Changed the Tugboat port to 7777 |
| Bridge came apart on the client | Simulated it on the host only and synced each piece |
| Other player did not move correctly | Added the missing `NetworkTransform` (later replaced by prediction) |
| `ComponentIndex is out of bounds` errors | The host and client prefab versions did not match; saved and rebuilt |

## Still to do

- Steam transport (Steamworks.NET and FishySteamworks)
- Steam lobby, joining and "Host has left" handling
- Final testing: 100–150 ms latency, packet loss, both players on the bridge and host disconnect
- Host migration

## Not in the current scope

- Enemies and moving platforms
- Buttons, doors, collectibles and damage
- Attacks and knockback

## Research notes

**Networking model.** Many Steam "P2P" games use a listen server: one player hosts with authority and the others connect as clients. Server authority helps prevent cheating, while client-side prediction keeps the player's own movement responsive.

**Fall Guys** uses authoritative dedicated servers, predicts your own character and interpolates other players. High ping can still cause delayed grabs, rubber-banding and teleporting.

**Warframe** uses a listen server with one player as host. If the host leaves, host migration moves the role to another player behind a loading screen, though reconnecting can sometimes fail.

## References

- [Unity Networking Part 12: FishNet and Steam](https://www.youtube.com/watch?v=U4ATkct6fh4)
- [Unity Networking Part 15: FishNet client-side prediction](https://www.youtube.com/watch?v=oERR6bhqyXk)
- [FishNet: What is client-side prediction](https://fish-networking.gitbook.io/docs/guides/features/prediction/what-is-client-side-prediction)
- [Steamworks.NET installation](https://steamworks.github.io/installation/)
- [FishySteamworks releases](https://github.com/FirstGearGames/FishySteamworks/releases)
