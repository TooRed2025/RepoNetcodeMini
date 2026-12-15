namespace RepoNetcodeMini
{
    public static class Netcode
    {
        public static ModChannel Declare(string modGuid) => Declaration.Declare(modGuid);

        /// <summary>可以取码</summary>
        public static bool IsReady => Session.Ready;
    }
}