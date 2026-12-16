using System.Collections.Generic;
using BepInEx;
using BepInEx.Logging;
using ExitGames.Client.Photon;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

namespace RepoNetcodeMini
{
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    public class Main : BaseUnityPlugin, IOnEventCallback, IInRoomCallbacks, IMatchmakingCallbacks
    {
        public const string PluginGuid = "TooRed.RepoNetcodeMini";
        public const string PluginName = "RepoNetcodeMini";
        public const string PluginVersion = "1.0.0";

        internal static ManualLogSource Log { get; private set; }

        private void Awake()
        {
            Log = Logger;
            Log.LogInfo($"{PluginName} {PluginVersion}");
            PhotonNetwork.AddCallbackTarget(this);
        }

        private void OnDestroy()
        {
            PhotonNetwork.RemoveCallbackTarget(this);
        }

        private void Update()
        {
            Session.Tick(Time.deltaTime);
        }

        public void OnEvent(EventData photonEvent) => Protocol.OnPhotonEvent(photonEvent);

        public void OnJoinedRoom() => Session.OnJoinedRoom();

        public void OnLeftRoom() => Session.OnLeftRoom();

        public void OnPlayerEnteredRoom(Player player) => Session.OnPlayerEnteredRoom(player);

        public void OnPlayerLeftRoom(Player _) { }

        public void OnMasterClientSwitched(Player _) { }

        public void OnCreatedRoom() { }

        public void OnCreateRoomFailed(short _, string _2) { }

        public void OnJoinRoomFailed(short _, string _2) { }

        public void OnJoinRandomFailed(short _, string _2) { }

        public void OnFriendListUpdate(List<FriendInfo> _) { }

        public void OnRoomPropertiesUpdate(Hashtable _) { }

        public void OnPlayerPropertiesUpdate(Player _, Hashtable _2) { }
    }
}