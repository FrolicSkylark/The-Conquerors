// using TheConquerors.Client.Network;
// using TheConquerors.Shared.Network;
// using UnityEditor.PackageManager;
// using UnityEngine;

// public class LobbyController : MonoBehaviour
// {
//     public bool login = false;
//     public bool start = false;

//     public void Login()
//     {
//         GameClient client = GameClientManager.client;
//         if (client == null)
//         {
//             Debug.Log("[LobbyController] Game client isn't initialised!");
//             return;
//         }

//         client.SendPacket(new PlayerLoginReq { PlayerName = "Pot" });
//     }

//     public void Update()
//     {
//         if (login)
//         {
//             login = false;
//             Login();
//         }

//         if (start)
//         {
//             start = false; // Prevent it from running again
//             GameClientManager.client.SendPacket(
//                 new CreateSceneReq
//                 {
//                     MapId = ClientGameConstants.MAP_ID,
//                     GameModeType = GameModeType.OneVOne
//                 }
//             );

//             // GameClientManager.client.SendPacket(
//             //     new JoinSceneReq
//             //     {
//             //         WorldId = 1
//             //     }
//             // );
//         }
//     }
// }