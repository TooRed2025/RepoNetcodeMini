using ExitGames.Client.Photon;

namespace RepoNetcodeMini
{
    internal static class Protocol
    {
        public const byte OpTable = 2;
        public const byte OpRequest = 3;

        /// <summary>主机写进房间属性的标记</summary>
        public const string RoomKey = "RepoNetcodeMini";

        public static void OnPhotonEvent(EventData photonEvent)
        {
            if (photonEvent.Code != CodeSpace.Control) return;
            if (photonEvent.CustomData is not object[] parts || parts.Length != 2) return;
            if (parts[0] is not byte op) return;

            if (op == OpRequest)
                Session.OnRequestReceived(photonEvent.Sender);
            else if (op == OpTable && photonEvent.Sender == Session.MasterActor)
                Session.OnTableReceived(parts[1]);
        }
    }
}