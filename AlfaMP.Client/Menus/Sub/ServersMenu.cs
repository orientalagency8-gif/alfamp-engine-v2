using GTA.UI;
using LemonUI.Menus;
using Newtonsoft.Json;
using AlfaMP.Core;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Net;
using System.Threading;

namespace AlfaMP.Client.Menus
{

    /// <summary>
    /// Don't use it!
    /// </summary>
    internal static class ServersMenu
    {
        private static Thread GetServersThread;
        internal static NativeMenu Menu = new NativeMenu("ALFA MP", "BROWSE SERVERS", "All public servers reporting to the master list. Select a server and press ENTER to connect.")
        {
            UseMouse = false,
            Alignment = Main.Settings.FlipMenu ? GTA.UI.Alignment.Right : GTA.UI.Alignment.Left
        };
        internal static NativeItem ResultItem = null;

        /// <summary>
        /// Don't use it!
        /// </summary>
        static ServersMenu()
        {
            Menu.Banner.Color = Color.FromArgb(225, 0, 0, 0);
            // Alfa MP brand green
            Menu.BannerText.Color = Color.FromArgb(34, 197, 94);

            Menu.Opening += (object sender, System.ComponentModel.CancelEventArgs e) =>
            {
                CleanUpList();
                // Quick-join shortcut to Official server at top of every server list refresh
                NativeItem officialItem = new NativeItem(
                    "~g~► ALFA MP OFFICIAL",
                    $"Direct connect to the always-on official Alfa MP server.~n~~b~{CoopMenu.OfficialServerAddress}~s~")
                { AltTitle = "OFFICIAL" };
                officialItem.Activated += (s, ev) =>
                {
                    Menu.Visible = false;
                    Main.Settings.LastServerAddress = CoopMenu.OfficialServerAddress;
                    Util.SaveSettings();
                    CoopMenu.ServerIpItem.AltTitle = CoopMenu.OfficialServerAddress;
                    Networking.ToggleConnection(CoopMenu.OfficialServerAddress);
                };
                Menu.Add(officialItem);
                Menu.Add(ResultItem = new NativeItem("~y~Loading public server list...", "Fetching servers from master list. Please wait."));

                // Prevent freezing
                GetServersThread = new Thread(() => GetAllServers());
                GetServersThread.Start();
            };
            Menu.Closing += (object sender, System.ComponentModel.CancelEventArgs e) =>
            {
                CleanUpList();
            };
        }

        private static void CleanUpList()
        {
            Menu.Clear();
            ResultItem = null;
        }

        private static void GetAllServers()
        {
            List<ServerInfo> serverList = null;
            var realUrl = Main.Settings.MasterServer;
            serverList = JsonConvert.DeserializeObject<List<ServerInfo>>(DownloadString(realUrl));

            // Need to be processed in main thread
            Main.QueueAction(() =>
            {
                if (serverList == null)
                {
                    ResultItem.Title = "~r~Master server unreachable";
                    ResultItem.Description = "Couldn't fetch server list. Use Custom Server (IP:port) to connect manually.";
                    return;
                }
                if (serverList.Count == 0)
                {
                    ResultItem.Title = "~o~No public servers online right now";
                    ResultItem.Description = "Try Alfa MP Official above, or enter a Custom Server IP from the main menu.";
                    return;
                }
                // Remove "Loading..." but keep the OFFICIAL quick-join at top
                if (ResultItem != null) Menu.Remove(ResultItem);
                ResultItem = null;
                foreach (ServerInfo server in serverList)
                {
                    string address = $"{server.address}:{server.port}";
                    NativeItem tmpItem = new NativeItem(
                        $"[{server.country}] {server.name}",
                        $"~b~{address}~s~~n~~g~Version {server.version}~s~~n~~y~Press ENTER to connect.")
                    { AltTitle = $"[{server.players}/{server.maxPlayers}]" };
                    tmpItem.Activated += (object sender, EventArgs e) =>
                    {
                        try
                        {
                            Menu.Visible = false;
                            if (server.useZT)
                            {
                                address = $"{server.ztAddress}:{server.port}";
                                Notification.Show($"~y~Joining ZeroTier network... {server.ztID}");
                                if (ZeroTierHelper.Join(server.ztID) == null)
                                {
                                    throw new Exception("Failed to obtain ZeroTier network IP");
                                }
                            }
                            Networking.ToggleConnection(address, null, null, PublicKey.FromServerInfo(server));
#if !NON_INTERACTIVE
                            CoopMenu.ServerIpItem.AltTitle = address;

                            CoopMenu.Menu.Visible = true;
#endif
                            Main.Settings.LastServerAddress = address;
                            Util.SaveSettings();
                        }
                        catch (Exception ex)
                        {
                            Notification.Show($"~r~{ex.Message}");
                            if (server.useZT)
                            {
                                Notification.Show($"Make sure ZeroTier is correctly installed, download it from https://www.zerotier.com/");
                            }
                        }
                    };
                    Menu.Add(tmpItem);
                }
            });
        }
        private static string DownloadString(string url)
        {
            try
            {
                // TLS only
                ServicePointManager.Expect100Continue = true;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls13 | SecurityProtocolType.Tls12;
                ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };

                WebClient client = new WebClient();
                return client.DownloadString(url);
            }
            catch (Exception ex)
            {
                Main.QueueAction(() =>
                {
                    ResultItem.Title = "Download failed!";
                    ResultItem.Description = ex.Message;
                });
                return "";
            }
        }
    }
}