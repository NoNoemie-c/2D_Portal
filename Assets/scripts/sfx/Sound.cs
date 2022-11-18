using UnityEngine;
using System;
using System.Threading.Tasks;

namespace sfx 
{
    [CreateAssetMenu(fileName="new sound", menuName="Sound")]
    public sealed class Sound : ScriptableObject
    {
        public int startAt, volume = 1;
        public AudioClip clip;

        public async Task play() 
        {
            await Task.Delay(startAt);

            AudioSource.PlayClipAtPoint(clip, Camera.current.transform.position, volume);
        }
    }
}