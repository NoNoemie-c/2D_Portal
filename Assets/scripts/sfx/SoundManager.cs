using UnityEngine;
using UnityEngine.SceneManagement;
using System;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace sfx 
{
    public sealed class SoundManager : MonoBehaviour
    {
        private static Dictionary<string, Sound> sounds;
        private static SoundManager _instance;
        private static GameObject audioSourcePrefab;

        private void Awake() 
        {
            DontDestroyOnLoad(this);
            _instance = this;

            sounds = new Dictionary<string, Sound>();
            foreach (Sound s in Resources.LoadAll<Sound>("sfx")) 
                sounds.Add(s.name, s);

            audioSourcePrefab = Resources.Load<GameObject>("prefabs/audioSourcePrefab");
        }

        public static async Task play(string s, bool interuptOthers = false) 
        {
            if (!sounds.ContainsKey(s))
                throw new ArgumentException($"no sound named {s}");

            print(s);

            await sounds[s].play(audioSourcePrefab);
        }
    }
}