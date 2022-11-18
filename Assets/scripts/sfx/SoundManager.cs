using UnityEngine;
using System;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace sfx 
{
    public sealed class SoundManager : MonoBehaviour
    {
        private static Dictionary<string, Sound> sounds;

        private void Awake() 
        {
            sounds = new Dictionary<string, Sound>();
            foreach (Sound s in Resources.LoadAll<Sound>("sfx")) 
                sounds.Add(s.name, s);
        }

        public static async Task play(string s, bool interuptOthers = false) 
        {
            if (!sounds.ContainsKey(s))
                throw new ArgumentException($"no sound named {s}");

            await sounds[s].play();
        }
    }
}