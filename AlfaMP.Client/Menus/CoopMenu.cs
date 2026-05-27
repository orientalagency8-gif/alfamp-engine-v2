using GTA;
using GTA.Native;
using LemonUI;
using LemonUI.Menus;
using LemonUI.Scaleform;
using System.Drawing;

namespace AlfaMP.Client.Menus
{
    /// <summary>
    /// Main Alfa MP menu (F9). Clearer layout: prominent "JOIN ALFA MP OFFICIAL"
    /// at top, then identity, then full server browser, then manual IP.
    /// </summary>
    internal static class CoopMenu
    {
        // Our official, always-on Alfa MP server. Keep in sync with VPS.
        public const string OfficialServerAddress = "104.194.140.221:4499";

        public static ObjectPool MenuPool = new ObjectPool();
        public static NativeMenu Menu = new NativeMenu("ALFA MP", "MULTIPLAYER", "Connect to a server to start playing")
        {
            UseMouse = false,
            Alignment = Main.Settings.FlipMenu ? GTA.UI.Alignment.Right : GTA.UI.Alignment.Left
        };
        public static PopUp PopUp = new PopUp()
        {
            Title = "",
            Prompt = "",
            Subtitle = "",
            Error = "",
            ShowBackground = true,
            Visible = false,
        };
        public static NativeMenu LastMenu { get; set; } = Menu;
        #region ITEMS
        // [1] Prominent quick-join to our official server — green badge, top of menu
        internal static readonly NativeItem _quickJoinItem = new NativeItem(
            "~g~► JOIN ALFA MP OFFICIAL",
            $"Direct connect to the official Alfa MP server.~n~~b~{OfficialServerAddress}~s~~n~~y~Press ENTER to connect.")
        { AltTitle = "OFFICIAL" };

        private static readonly NativeItem _usernameItem = new NativeItem("Your Nickname", "Press ENTER to change. Max 20 characters.") { AltTitle = Main.Settings.Username };
        private static readonly NativeItem _passwordItem = new NativeItem("Server Password", "Required only for password-protected servers.") { AltTitle = new string('*', Main.Settings.Password.Length) };

        public static readonly NativeItem ServerIpItem = new NativeItem("Custom Server (IP:port)", "Enter a custom server address, e.g. 1.2.3.4:4499") { AltTitle = Main.Settings.LastServerAddress };
        internal static readonly NativeItem _serverConnectItem = new NativeItem("► Connect to custom IP", "Press ENTER to connect to the IP set above.");
        private static readonly NativeItem _aboutItem = new NativeItem("About Alfa MP",
            "~y~SOURCE~s~~n~" +
            "https://github.com/orientalagency8-gif/alfamp-engine-v2~n~" +
            "~y~VERSION~s~~n~" + Main.Version + "~n~" +
            "~y~SERVER~s~~n~" + OfficialServerAddress)
        { LeftBadge = new LemonUI.Elements.ScaledTexture("commonmenu", "shop_new_star") };


        #endregion

        /// <summary>
        /// Don't use it!
        /// </summary>
        static CoopMenu()
        {
            Menu.Banner.Color = Color.FromArgb(225, 0, 0, 0);
            // Alfa MP brand green (#22c55e ~ 34,197,94)
            Menu.BannerText.Color = Color.FromArgb(34, 197, 94);

            _usernameItem.Activated += UsernameActivated;
            _passwordItem.Activated += _passwordActivated;
            ServerIpItem.Activated += ServerIpActivated;
            _serverConnectItem.Activated += (sender, item) => { Networking.ToggleConnection(Main.Settings.LastServerAddress); };
            _quickJoinItem.Activated += (sender, item) =>
            {
                Main.Settings.LastServerAddress = OfficialServerAddress;
                Util.SaveSettings();
                ServerIpItem.AltTitle = OfficialServerAddress;
                Networking.ToggleConnection(OfficialServerAddress);
            };

            // ── Section 1: QUICK JOIN (one-click) ──
            Menu.Add(_quickJoinItem);

            // ── Section 2: Identity ──
            Menu.Add(_usernameItem);
            Menu.Add(_passwordItem);

            // ── Section 3: Full server browser (submenu) ──
            Menu.AddSubMenu(ServersMenu.Menu);

            // ── Section 4: Manual IP fallback ──
            Menu.Add(ServerIpItem);
            Menu.Add(_serverConnectItem);

            // ── Section 5: Config & info ──
            Menu.AddSubMenu(SettingsMenu.Menu);
            Menu.AddSubMenu(DevToolMenu.Menu);
#if DEBUG
            Menu.AddSubMenu(DebugMenu.Menu);
#endif

            MenuPool.Add(Menu);
            MenuPool.Add(SettingsMenu.Menu);
            MenuPool.Add(DevToolMenu.Menu);
#if DEBUG
            MenuPool.Add(DebugMenu.Menu);
            MenuPool.Add(DebugMenu.DiagnosticMenu);
#endif
            MenuPool.Add(ServersMenu.Menu);
            MenuPool.Add(PopUp);

            Menu.Add(_aboutItem);
        }


        public static bool ShowPopUp(string prompt, string title, string subtitle, string error, bool showbackground)
        {
            PopUp.Prompt = prompt;
            PopUp.Title = title;
            PopUp.Subtitle = subtitle;
            PopUp.Error = error;
            PopUp.ShowBackground = showbackground;
            PopUp.Visible = true;
            Script.Yield();
            while (true)
            {
                Game.DisableAllControlsThisFrame();
                MenuPool.Process();

                var scaleform = new Scaleform("instructional_buttons");
                scaleform.CallFunction("CLEAR_ALL");
                scaleform.CallFunction("TOGGLE_MOUSE_BUTTONS", 0);
                scaleform.CallFunction("CREATE_CONTAINER");

                scaleform.CallFunction("SET_DATA_SLOT", 0, Function.Call<string>((Hash)0x0499D7B09FC9B407, 2, (int)Control.FrontendAccept, 0), "Continue");
                scaleform.CallFunction("SET_DATA_SLOT", 1, Function.Call<string>((Hash)0x0499D7B09FC9B407, 2, (int)Control.FrontendCancel, 0), "Cancel");
                scaleform.CallFunction("DRAW_INSTRUCTIONAL_BUTTONS", -1);
                scaleform.Render2D();
                if (Game.IsControlJustPressed(Control.FrontendAccept))
                {
                    PopUp.Visible = false;
                    return true;
                }
                else if (Game.IsControlJustPressed(Control.FrontendCancel))
                {
                    PopUp.Visible = false;
                    return false;
                }
                Script.Yield();
                Game.DisableAllControlsThisFrame();

            }
        }
        public static void UsernameActivated(object a, System.EventArgs b)
        {
            string newUsername = Game.GetUserInput(WindowTitle.EnterMessage20, _usernameItem.AltTitle, 20);
            if (!string.IsNullOrWhiteSpace(newUsername))
            {
                Main.Settings.Username = newUsername;
                Util.SaveSettings();

                _usernameItem.AltTitle = newUsername;
            }
        }

        private static void _passwordActivated(object sender, System.EventArgs e)
        {
            string newPass = Game.GetUserInput(WindowTitle.EnterMessage20, "", 20);
            Main.Settings.Password = newPass;
            Util.SaveSettings();
            _passwordItem.AltTitle = new string('*', newPass.Length);
        }
        public static void ServerIpActivated(object a, System.EventArgs b)
        {
            string newServerIp = Game.GetUserInput(WindowTitle.EnterMessage60, ServerIpItem.AltTitle, 60);
            if (!string.IsNullOrWhiteSpace(newServerIp) && newServerIp.Contains(":"))
            {
                Main.Settings.LastServerAddress = newServerIp;
                Util.SaveSettings();

                ServerIpItem.AltTitle = newServerIp;
            }
        }

        public static void InitiateConnectionMenuSetting()
        {
            _quickJoinItem.Enabled = false;
            _usernameItem.Enabled = false;
            ServerIpItem.Enabled = false;
            _serverConnectItem.Enabled = false;
            _serverConnectItem.Title = "~y~Connecting...";
        }

        public static void ConnectedMenuSetting()
        {
            _quickJoinItem.Enabled = true;
            _quickJoinItem.Title = "~r~■ DISCONNECT (Alfa MP Official)";
            _serverConnectItem.Enabled = true;
            _serverConnectItem.Title = "~r~■ Disconnect";
            Menu.Visible = false;
        }

        public static void DisconnectedMenuSetting()
        {
            _quickJoinItem.Enabled = true;
            _quickJoinItem.Title = "~g~► JOIN ALFA MP OFFICIAL";
            _usernameItem.Enabled = true;
            ServerIpItem.Enabled = true;
            _serverConnectItem.Enabled = true;
            _serverConnectItem.Title = "► Connect to custom IP";
        }
    }
}
