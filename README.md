# The Conquerors

The Conquerors is a 2D real-time strategy (RTS) game built with Unity and C#. Explore the battlefield, collect resources, build your base, and train an army to defeat your opponent. Play against the AI or challenge another player in a multiplayer match.

Created by **Lim Jing Run and Lee Ee Xuan** (Project 6900).

## Features

- Multiple maps and tile-based battlefields.
- Base building, troop training, and resource management.
- Infantry, tanks, and aircraft with different roles in combat.
- Mining rigs that generate coins from resource tiles.
- Single-player battles against AI and multiplayer matches.
- A separate C# server that manages game worlds, players, resources, and game events.

## Getting started

You need **Unity 6000.3.6f1** (the version recorded in this project) and the [The Conquerors Server](https://github.com/FrolicSkylark/TheConquerorsServer). The server requires the **.NET 10 SDK** when running from source.

1. Clone or download this repository and add its folder to Unity Hub.
2. Open it with Unity 6000.3.6f1 and let Unity import the assets and packages.
3. Follow the server repository's README to start the server. **Keep it running for both single-player and multiplayer.**
4. Check `Assets/StreamingAssets/ServerExcelConfigData.json`. For a server on the same computer, use:

   ```json
   {
     "serverIp": "127.0.0.1",
     "serverPort": 9050
   }
   ```

5. Open `Assets/Scenes/Lobby.unity` and press **Play**.
6. Enter a player name (1-10 characters), enter the game, and choose **Single Player** and a map to play against the AI.

To make a standalone build, use Unity's **Build Profiles**, select your target platform, and keep the existing scene order with **Lobby** first. Keep the executable and its accompanying files together.

## Multiplayer

1. Start one server that both players can reach.
2. Set each player's `serverIp` to that server's address and keep `serverPort` at `9050`.
3. Restart the game after changing the connection settings, then enter a player name on each client.
4. One player selects **Create World**, chooses a map, and shares the **World ID** shown in the game.
5. The other player selects **Join World** and enters that World ID.

For players on the same Wi-Fi/LAN, use the server computer's local IPv4 address. For players on different networks, the server host needs UDP port forwarding for port **9050**, and remote players use the host's public IP. See the [server multiplayer setup guide](https://github.com/FrolicSkylark/TheConquerorsServer#multiplayer-setup) for the full steps.

In a Windows build, edit `<GameName>_Data/StreamingAssets/ServerExcelConfigData.json` beside the executable. In the Unity project, edit the file under `Assets/StreamingAssets`, rather than the similarly named file in the project root.

## Basic controls

| Control | Action |
| --- | --- |
| W, A, S, D | Move the camera |
| Hold Shift | Move the camera faster |
| Mouse wheel | Zoom in or out |
| Left-click or drag a selection box | Select troops |
| Right-click | Move selected troops |
| In-game menus | Place buildings and train troops |
| Alt + F4 | Close the Windows game build |

## Project links

- [Server repository](https://github.com/FrolicSkylark/TheConquerorsServer)
- [Project poster (Google Drive)](https://drive.google.com/file/d/1KrFQzXFww3sx7yOFvJwo7zzJj3z-ekHN/view?usp=sharing)
- [Full project README (Google Drive)](https://drive.google.com/file/d/1dxGkfK0SJTe0ENGnJqkOFE29sbGY20Yi/view?usp=sharing)
