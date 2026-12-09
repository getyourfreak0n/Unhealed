using _Project.Code.Core;
using UnityEngine;

namespace _Project.Code.Audio
{
   public class AudioManager : MonoBehaviourSingleton<AudioManager>
   {
      private AudioSource _audioSource;

      void Awake()
      {
         _audioSource = GetComponent<AudioSource>();
      }

      public void PlaySound(AudioClip clip,  float volume, float lowPitch, float highPitch)
      {
         _audioSource.clip = clip;
         _audioSource.pitch = Random.Range(lowPitch, highPitch);
         _audioSource.PlayOneShot(_audioSource.clip, volume);
      }
   }
}
