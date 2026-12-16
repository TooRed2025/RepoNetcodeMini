using ExitGames.Client.Photon;
using Photon.Pun;
using Photon.Realtime;

namespace RepoNetcodeMini
{
    internal enum SessionState
    {
        Idle = 0,
        Waiting = 1,
        Ready = 2,
    }

    internal static class Session
    {
        private const float TimeoutSeconds = 3f;

        private static SessionState state;
        private static byte nextCode = CodeSpace.FirstModCode;
        private static float timer;

        public static bool Ready => state == SessionState.Ready;
        public static int LocalActor => PhotonNetwork.LocalPlayer.ActorNumber;
        public static int MasterActor => PhotonNetwork.MasterClient.ActorNumber;

        public static readonly CodeTable Table = new();

        public static void OnJoinedRoom()
        {
            Reset();

            if (PhotonNetwork.IsMasterClient)
            {
                PublishRoomFlag();
                RebuildAsHost();
                return;
            }

            if (!HostSupportsProtocol())
            {
                Main.Log.LogInfo("[*] Host doesn't run RepoNetcodeMini, mod networking is off this room");
                return;
            }

            state = SessionState.Waiting;
            timer = TimeoutSeconds;
            SendRequest();
        }

        public static void OnLeftRoom()
        {
            if (state != SessionState.Idle) Main.Log.LogInfo("[*] Left room, code table cleared");
            Reset();
        }

        public static void Tick(float deltaTime)
        {
            if (state != SessionState.Waiting) return;

            timer -= deltaTime;
            if (timer > 0f) return;

            timer = TimeoutSeconds;
            SendRequest();
        }

        private static void Reset()
        {
            nextCode = CodeSpace.FirstModCode;
            state = SessionState.Idle;
            timer = 0f;
            Table.Clear();
        }

        /// <summary>给主机自己有的每个事件发码</summary>
        private static void RebuildAsHost()
        {
            foreach (ModChannel channel in Declaration.All)
            {
                foreach (string name in channel.Events)
                {
                    EventKey key = channel.Key(name);
                    byte code = TakeCode();
                    if (code == 0)
                    {
                        Main.Log.LogWarning($"[-] Code space exhausted, no code for {key}");
                        continue;
                    }

                    Table.Set(code, key);
                    Main.Log.LogInfo($"[+] Code {code} to {key}");
                }
            }

            state = SessionState.Ready;
        }

        private static byte TakeCode()
        {
            if (nextCode < CodeSpace.LowestModCode) return 0;
            return nextCode--;
        }

        private static void SendRequest()
        {
            int master = MasterActor;
            if (master == LocalActor) return;

            bool sent = PhotonNetwork.RaiseEvent(
                CodeSpace.Control,
                new object[] { Protocol.OpRequest, null },
                new RaiseEventOptions { TargetActors = [master] },
                SendOptions.SendReliable);

            if (!sent) Main.Log.LogWarning($"[-] Failed to request code table from actor {master}");
        }

        public static void OnPlayerEnteredRoom(Player player)
        {
            if (!PhotonNetwork.IsMasterClient) return;
            if (!Ready) return;

            SendTableTo(player.ActorNumber);
        }

        public static void OnRequestReceived(int sender)
        {
            if (!PhotonNetwork.IsMasterClient) return;
            if (sender <= 0) return;

            Main.Log.LogInfo($"[*] Code table requested by actor {sender}");
            SendTableTo(sender);
        }

        private static void SendTableTo(int actor)
        {
            bool sent = PhotonNetwork.RaiseEvent(
                CodeSpace.Control,
                new object[] { Protocol.OpTable, TableCodec.Encode() },
                new RaiseEventOptions { TargetActors = [actor] },
                SendOptions.SendReliable);

            if (!sent)
            {
                Main.Log.LogWarning($"[-] Failed to send code table to actor {actor}");
                return;
            }

            Main.Log.LogInfo($"[*] Code table sent: {Table.Count} codes to actor {actor}");
        }

        public static void OnTableReceived(object body)
        {
            if (!TableCodec.TryDecode(body)) return;

            state = SessionState.Ready;
            Main.Log.LogInfo($"[*] Code table received: {Table.Count} codes");
        }

        /// <summary>主机写房间属性</summary>
        private static void PublishRoomFlag()
        {
            PhotonNetwork.CurrentRoom.SetCustomProperties(
                new Hashtable { { Protocol.RoomKey, true } });
        }

        private static bool HostSupportsProtocol()
        {
            return PhotonNetwork.CurrentRoom.CustomProperties.TryGetValue(Protocol.RoomKey, out object value)
                   && value is bool flag && flag;
        }
    }
}