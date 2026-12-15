using System;
using System.Collections.Generic;

namespace RepoNetcodeMini
{
    internal static class Declaration
    {
        private static readonly Dictionary<string, ModChannel> channels =
            new(StringComparer.OrdinalIgnoreCase);

        public static IEnumerable<ModChannel> All => channels.Values;

        /// <summary>登记模组</summary>
        public static ModChannel Declare(string modGuid)
        {
            if (string.IsNullOrWhiteSpace(modGuid))
                throw new ArgumentException("modGuid must not be empty", nameof(modGuid));

            string key = modGuid.Trim();

            if (channels.TryGetValue(key, out ModChannel existing))
                return existing;

            var channel = new ModChannel(key);
            channels[key] = channel;
            Main.Log.LogInfo($"[+] Declared {key}");
            return channel;
        }
    }
}