# RepoNetcodeMini

Host hands out one Photon event code per event, clients fetch the table. Sending and receiving are up to you.

## Usage

```csharp
[BepInDependency("TooRed.RepoNetcodeMini", BepInDependency.DependencyFlags.HardDependency)]
```

```csharp
// Awake
channel = Netcode.Declare("RepoPlus");
channel.Event("OnBuyItem");

// send
byte code = channel.CodeOf("OnBuyItem");
if (code != 0)
    PhotonNetwork.RaiseEvent(code, payload,
        new RaiseEventOptions { Receivers = ReceiverGroup.All }, SendOptions.SendReliable);

// receive: implement IOnEventCallback
if (photonEvent.Code == channel.CodeOf("OnBuyItem"))
{
    // photonEvent.CustomData is the payload
}
```

- `CodeOf` returns 0 until the table is in (host missing your mod, not in a room, or still waiting). `Netcode.IsReady` tells you when it is.
- Codes stay the same for the whole room, so you can cache the code yourself.
- Events are identified by mod guid + event name, no versions. Keep your payload compatible yourself.
- Max 32 events per mod.

If you want full control over R.E.P.O.'s Photon networking, use RepoNetcode: https://github.com/TooRed2025/RepoNetcode