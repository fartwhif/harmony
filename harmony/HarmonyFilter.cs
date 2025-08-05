using AcClient;
using Decal.Adapter;
using System.Diagnostics;
using System.Runtime.InteropServices;
using UtilityBelt.Service.Lib;

namespace Harmony
{
    [FriendlyName("HarmonyFilter")]
    public unsafe class HarmonyFilter : FilterBase
    {
        private System.Windows.Forms.Timer MainLoopTimer = null;
        private bool LoginAttempted = false;
        private int LoginPhase = 0;
        private Stopwatch TimeSinceLoginStuffAction;
        private Stopwatch TimeSinceStartup;

        protected override void Shutdown()
        {
            ServerDispatch -= new EventHandler<NetworkMessageEventArgs>(FilterCore_ServerDispatch);
        }

        //ClientNet__ExitWorldDisconnect_0x0055E4CF = 0x0055E4CF,
        //ClientNet__ExitWorldDisconnect_0x0055F223 = 0x0055F223,
        //ClientNet__ExitWorldDisconnect_0x00560634 = 0x00560634,

        [UnmanagedFunctionPointer(CallingConvention.ThisCall)]
        internal delegate void ExitWorldDisconnectDelegate(ClientNet* _this);

        /// <summary>
        /// after exit world,  EXIT button
        /// </summary>
        internal static Hook detour_ClientNet_ExitWorldDisconnect1 = new Hook((int)Entrypoint.ClientNet__ExitWorldDisconnect, (int)Call.ClientNet__ExitWorldDisconnect_0x0055E4CF);

        /// <summary>
        /// upon enter world
        /// </summary>
        //internal static Hook detour_ClientNet_ExitWorldDisconnect2 = new Hook((int)Entrypoint.ClientNet__ExitWorldDisconnect, (int)Call.ClientNet__ExitWorldDisconnect_0x0055F223);

        /// <summary>
        /// upon enter world
        /// </summary>
        //internal static Hook detour_ClientNet_ExitWorldDisconnect3 = new Hook((int)Entrypoint.ClientNet__ExitWorldDisconnect, (int)Call.ClientNet__ExitWorldDisconnect_0x00560634);

        const bool attachDebugger = true;

        protected override void Startup()
        {
            if (attachDebugger && !Debugger.IsAttached)
            {
                
                Debugger.Launch();
            }

            var myFunc = new ExitWorldDisconnectDelegate(ClientNet_ExitWorldDisconnect);
            detour_ClientNet_ExitWorldDisconnect1.Setup(myFunc);
            //detour_ClientNet_ExitWorldDisconnect2.Setup(myFunc);
            //detour_ClientNet_ExitWorldDisconnect3.Setup(myFunc);

            TimeSinceStartup = Stopwatch.StartNew();
            ServerDispatch += new EventHandler<NetworkMessageEventArgs>(FilterCore_ServerDispatch);
            MainLoopTimer = new System.Windows.Forms.Timer
            {
                Interval = 1000
            };
            MainLoopTimer.Tick += MainLoopTimer_Tick;
            MainLoopTimer.Enabled = true;
            MainLoopTimer.Start();
        }
        public static delegate* unmanaged[Thiscall]<void*, void> ___ExitWorldDisconnect = (delegate* unmanaged[Thiscall]<void*, void>)0x005429E0;
        internal static void ExitWorldDisconnect(ClientNet* _this) => ___ExitWorldDisconnect(_this);



        private void ClientNet_ExitWorldDisconnect(ClientNet* _this)
        {
            ExitWorldDisconnect(_this);//call the orig
        }

        public HarmonyFilter()
        {
            Random rand = new Random();
            WaitTime = rand.NextDouble() * 15;
        }
        private double WaitTime = 0;
        private void MainLoopTimer_Tick(object sender, EventArgs e)
        {
            if (!GlobalHarmony.PluginCoreStarted && GlobalHarmony.GotCharList && TimeSinceStartup.Elapsed.TotalSeconds > WaitTime)
            {
                DoLoginStuff();
            }
        }
        internal void FilterCore_ServerDispatch(object sender, NetworkMessageEventArgs e)
        {
            if (GlobalHarmony.PluginCoreStarted)
            {
                GlobalHarmony.messages.Enqueue(new paket()
                {
                    Type = e.Message.Type,
                    when = DateTime.Now
                });
            }
            if (e.Message.Type == 0xF658) // Character List
            {
                GlobalHarmony.CharacterSlots = Convert.ToInt32(e.Message["slotCount"]);
                GlobalHarmony.Characters.Clear();
                MessageStruct charactersStruct = e.Message.Struct("characters");
                for (int i = 0; i < charactersStruct.Count; i++)
                {
                    int character = Convert.ToInt32(charactersStruct.Struct(i)["character"]);
                    string name = Convert.ToString(charactersStruct.Struct(i)["name"]);
                    int deleteTimeout = Convert.ToInt32(charactersStruct.Struct(i)["deleteTimeout"]);
                    GlobalHarmony.Characters.Add(new Character(character, name, deleteTimeout));
                }
                GlobalHarmony.Characters.Sort((a, b) => string.Compare(a.Name, b.Name, StringComparison.Ordinal));
                GlobalHarmony.GotCharList = true;
            }
        }

        private void DoLoginStuff()
        {
            if (LoginPhase == 0)
            {
                if (attachDebugger && !Debugger.IsAttached)
                {
                    Debugger.Launch();
                }
                //if (!LoginAttempted)
                //{
                //    if (!GlobalHarmony.GetIsLoginAllowed(Core.CharacterFilter.AccountName))
                //    {
                //        return;
                //    }
                //    LoginAttempted = true;
                //    TimeSinceLoginStuffAction = Stopwatch.StartNew();
                //    LoginPhase = 1;
                //}
                LoginPhase = 1;
                //AcClient.CPlayerSystem.GetPlayerSystem()->LogOnCharacter(CommenceFilterGlobals.GetAutoLoginCharId(Core.CharacterFilter.AccountName));
                //AcClient.ClientUISystem.GetUISystem()->UseObject()
                var client = (*AcClient.Client.m_instance);
                ClientNet* net = client->m_net;
                //var wsh = net->m_WorldSwitchHistory;

                //                (*net)->e
                //ExitWorldDisconnect

                //ConsoleCommand_QuitCommand


            }
            //else if (LoginPhase == 1)
            //{
            //    if (TimeSinceLoginStuffAction.ElapsedMilliseconds > 1000)
            //    {
            //        AcClient.CPlayerSystem.GetPlayerSystem()->LogOnCharacter(GlobalHarmony.GetAutoLoginCharId(Core.CharacterFilter.AccountName));

            //        TimeSinceLoginStuffAction = Stopwatch.StartNew();
            //        LoginPhase = 0;
            //    }
            //}
        }
    }
}
