using System;
using System.Collections.Generic;

namespace RepoNetcodeMini
{
    public sealed class ModChannel(string modGuid)
    {
        public const int MaxEvents = 32;

        private readonly HashSet<string> events = new(StringComparer.Ordinal);

        public string ModGuid { get; } = modGuid;

        /// <summary>所有已登记的事件名</summary>
        public IEnumerable<string> Events => events;

        internal EventKey Key(string eventName) => new(ModGuid, eventName);

        /// <summary>登记一个事件名</summary>
        public void Event(string eventName)
        {
            if (string.IsNullOrWhiteSpace(eventName))
                throw new ArgumentException("eventName must not be empty", nameof(eventName));

            if (!events.Contains(eventName) && events.Count >= MaxEvents)
                throw new InvalidOperationException(
                    $"{ModGuid}: reached the {MaxEvents}-event cap, cannot register \"{eventName}\"");

            events.Add(eventName);
        }

        /// <summary>获取事件的码</summary>
        public byte CodeOf(string eventName) => Session.Table.CodeOf(Key(eventName));
    }
}