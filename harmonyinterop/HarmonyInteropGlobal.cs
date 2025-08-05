using System.Collections.Generic;

namespace Harmony.Interop
{
    public sealed class HarmonyInteropGlobal
    {
        private HarmonyInteropGlobal() { }
        public static HarmonyInteropGlobal Instance => Nested.instance;
        public static Queue<AppMessage> Queue { get => Nested.instance.queue; set => Nested.instance.queue = value; }
        public static object QueueLocker => Nested.instance.queueLocker;
        private Queue<AppMessage> queue = new Queue<AppMessage>();
        private object queueLocker = new object();
        private class Nested
        {
            // Explicit static constructor to tell C# compiler
            // not to mark type as beforefieldinit
            static Nested()
            {
            }
            internal static readonly HarmonyInteropGlobal instance = new HarmonyInteropGlobal();
        }
    }
}
