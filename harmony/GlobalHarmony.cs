using UtilityBelt.Scripting.Interop;

namespace Harmony
{
    public class paket
    {
        public DateTime when { get; set; }
        public int Type { get; set; }
    }
    public class Character
    {
        public readonly int Id;
        public readonly string Name;
        public readonly TimeSpan DelTim;
        public Character(int id, string name, int timeout)
        {
            DelTim = TimeSpan.FromSeconds(timeout);
            Id = id;
            Name = name;
        }
    }
    public sealed class GlobalHarmony
    {
        private int characterSlots;
        public static int CharacterSlots { get => Nested.instance.characterSlots; set => Nested.instance.characterSlots = value; }
        private List<Character> characters = new List<Character>();
        public static List<Character> Characters { get => Nested.instance.characters; set => Nested.instance.characters = value; }
        private bool _GotCharList { get; set; }
        public static bool GotCharList { get => Nested.instance._GotCharList; set => Nested.instance._GotCharList = value; }
        private bool pluginCoreStarted = false;
        public static bool PluginCoreStarted { get => Nested.instance.pluginCoreStarted; set => Nested.instance.pluginCoreStarted = value; }
        private DateTime _MostRecent_0x02CD_Packet = DateTime.MinValue;
        public static DateTime MostRecent_0x02CD_Packet { get => Nested.instance._MostRecent_0x02CD_Packet; set => Nested.instance._MostRecent_0x02CD_Packet = value; }
        private Queue<paket> _messages = new Queue<paket>();
        public static Queue<paket> messages { get { return Nested.instance._messages; } }

        #region setup
        private GlobalHarmony() { }
        public static GlobalHarmony Instance => Nested.instance;
        private class Nested
        {
            // Explicit static constructor to tell C# compiler
            // not to mark type as beforefieldinit
            static Nested()
            {
            }
            internal static readonly GlobalHarmony instance = new GlobalHarmony();
        }
        #endregion
    }
}
