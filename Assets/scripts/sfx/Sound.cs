using UnityEngine;
using System;
using System.Threading.Tasks;
using UnityEngine.SceneManagement;

namespace sfx 
{
    [CreateAssetMenu(fileName="new sound", menuName="Sound")]
    public sealed class Sound : ScriptableObject
    {
        public int startAt, volume = 1;
        public AudioClip clip;

        public async Task play(GameObject prefab) 
        {
            await Task.Delay(startAt);

            var a = GameObject.Instantiate(prefab, Camera.current.transform.position, Quaternion.identity, Camera.current.transform).GetComponent<AudioSource>();

            a.clip = clip;
            a.volume = volume;

            Debug.Log(name);

            a.Play();

            await Task.Delay(Mathf.RoundToInt(clip.length * 1000));

            Destroy(a);
        }
    }
}