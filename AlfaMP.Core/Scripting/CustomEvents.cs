using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace AlfaMP.Core.Scripting
{
    /// <summary>
    /// 
    /// </summary>
    public static class CustomEvents
    {
        private static readonly MD5 Hasher = MD5.Create();
        private static readonly Dictionary<int, string> Hashed = new Dictionary<int, string>();
        internal static readonly int OnPlayerDied = Hash("AlfaMP.OnPlayerDied");
        internal static readonly int SetWeather = Hash("AlfaMP.SetWeather");
        internal static readonly int OnPedDeleted = Hash("AlfaMP.OnPedDeleted");
        internal static readonly int OnVehicleDeleted = Hash("AlfaMP.OnVehicleDeleted");
        internal static readonly int SetAutoRespawn = Hash("AlfaMP.SetAutoRespawn");
        internal static readonly int SetDisplayNameTag = Hash("AlfaMP.SetDisplayNameTag");
        internal static readonly int NativeCall = Hash("AlfaMP.NativeCall");
        internal static readonly int NativeResponse = Hash("AlfaMP.NativeResponse");
        internal static readonly int AllResourcesSent = Hash("AlfaMP.AllResourcesSent");
        internal static readonly int ServerPropSync = Hash("AlfaMP.ServerPropSync");
        internal static readonly int ServerBlipSync = Hash("AlfaMP.ServerBlipSync");
        internal static readonly int SetEntity = Hash("AlfaMP.SetEntity");
        internal static readonly int DeleteServerProp = Hash("AlfaMP.DeleteServerProp");
        internal static readonly int UpdatePedBlip = Hash("AlfaMP.UpdatePedBlip");
        internal static readonly int DeleteEntity = Hash("AlfaMP.DeleteEntity");
        internal static readonly int DeleteServerBlip = Hash("AlfaMP.DeleteServerBlip");
        internal static readonly int CreateVehicle = Hash("AlfaMP.CreateVehicle");
        internal static readonly int WeatherTimeSync = Hash("AlfaMP.WeatherTimeSync");
        internal static readonly int IsHost = Hash("AlfaMP.IsHost");
        /// <summary>
        /// Get a Int32 hash of a string.
        /// </summary>
        /// <param name="s"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException">The exception is thrown when the name did not match a previously computed one and the hash was the same.</exception>
        public static int Hash(string s)
        {
            var hash = BitConverter.ToInt32(Hasher.ComputeHash(Encoding.UTF8.GetBytes(s)), 0);
            lock (Hashed)
            {
                if (Hashed.TryGetValue(hash, out string name))
                {
                    if (name != s)
                    {
                        throw new ArgumentException($"Hashed value has collision with another name:{name}, hashed value:{hash}");
                    }

                    return hash;
                }

                Hashed.Add(hash, s);
                return hash;
            }
        }
    }
}
