using System;

namespace RepoNetcodeMini
{
    /// <summary>事件身份</summary>
    internal readonly struct EventKey(string modGuid, string eventName) : IEquatable<EventKey>
    {
        public readonly string ModGuid = modGuid;
        public readonly string EventName = eventName;

        public bool Equals(EventKey other)
        {
            return string.Equals(ModGuid, other.ModGuid, StringComparison.Ordinal)
                   && string.Equals(EventName, other.EventName, StringComparison.Ordinal);
        }

        public override bool Equals(object obj) => obj is EventKey other && Equals(other);

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = StringComparer.Ordinal.GetHashCode(ModGuid);
                hash = hash * 397 ^ StringComparer.Ordinal.GetHashCode(EventName);
                return hash;
            }
        }

        public override string ToString() => $"{ModGuid}/{EventName}";
    }
}