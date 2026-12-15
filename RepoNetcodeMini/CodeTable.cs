using System.Collections.Generic;

namespace RepoNetcodeMini
{
    internal sealed class CodeTable
    {
        private readonly Dictionary<byte, EventKey> byCode = [];
        private readonly Dictionary<EventKey, byte> byKey = [];

        public int Count => byCode.Count;

        public IEnumerable<KeyValuePair<byte, EventKey>> Entries => byCode;

        public void Clear()
        {
            byCode.Clear();
            byKey.Clear();
        }

        public void Set(byte code, EventKey key)
        {
            byCode[code] = key;
            byKey[key] = code;
        }

        /// <summary>查事件对应的码</summary>
        public byte CodeOf(EventKey key) => byKey.TryGetValue(key, out byte code) ? code : (byte)0;
    }
}