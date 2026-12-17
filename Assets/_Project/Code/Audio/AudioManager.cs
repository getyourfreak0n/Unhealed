using _Project.Code.Core;
using UnityEngine;

namespace _Project.Code.Audio
{
   
   public struct SoundData
   {
      public AudioClip clip;
      public float volume;
      public float lowPitch;
      public float highPitch;
   }

   public class AudioManager : MonoBehaviourSingleton<AudioManager>
   {
      private AudioSource _audioSource;

      void Awake()
      {
         _audioSource = GetComponent<AudioSource>();
      }

      public void PlaySound(SoundData soundData)
      {
         _audioSource.clip = soundData.clip;
         _audioSource.pitch = Random.Range(soundData.lowPitch, soundData.highPitch);
         _audioSource.PlayOneShot(_audioSource.clip, soundData.volume);
      }
   }
}
