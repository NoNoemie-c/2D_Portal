using UnityEngine;
using System;
using System.Threading.Tasks;
using UnityEngine.SceneManagement;
using System.Collections;

namespace sfx 
{
    public enum Sfx : byte
    {
        Move,
        Push,
        Pull,
        Enter,
        Eat,
        Slide,
        BlockedPortal,
        Blocked
    }

    [CreateAssetMenu(fileName="new sound", menuName="Sound")]
    public sealed class Sound : ScriptableObject
    {
        public float startAt;
        [Range(0, 1)] public float volume = 1;
        public AudioClip clip;

        public IEnumerator play(GameObject prefab, Transform parent) 
        {
            if (startAt != 0)
                yield return new WaitForSeconds(startAt);

            var a = GameObject.Instantiate(prefab, parent.position, Quaternion.identity, parent).GetComponent<AudioSource>();

            a.clip = clip;
            a.volume = volume;

            a.Play();

            yield return new WaitForSeconds(clip.length);

            Destroy(a);
        }
    }
}