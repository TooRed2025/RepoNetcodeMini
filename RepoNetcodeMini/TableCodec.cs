using System.Collections.Generic;

namespace RepoNetcodeMini
{
    internal static class TableCodec
    {
        /// <summary>码表内容{code,guid,name}三元组</summary>
        public static object Encode()
        {
            List<object> triples = [];
            foreach (KeyValuePair<byte, EventKey> pair in Session.Table.Entries)
                triples.Add(new object[] { pair.Key, pair.Value.ModGuid, pair.Value.EventName });

            return triples.ToArray();
        }

        /// <summary>读入主机发来的码表</summary>
        public static bool TryDecode(object body)
        {
            if (body is not object[] triples) return false;

            Session.Table.Clear();
            foreach (object entry in triples)
            {
                if (entry is not object[] triple || triple.Length != 3) continue;
                if (triple[0] is not byte code) continue;
                if (triple[1] is not string guid || triple[2] is not string name) continue;

                Session.Table.Set(code, new EventKey(guid, name));
            }

            return true;
        }
    }
}