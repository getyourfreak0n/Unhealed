using UnityEngine;

namespace _Project.Code.Audio
{
   public class AudioManager : MonoBehaviour
   {
      public static AudioManager Instance;

      AudioSource AudioSource { get; set; }

      void Awake()
      {
         if (Instance != this && Instance != null)
         {
               Destroy(gameObject);
               return;
         }

         Instance = this;
         
         AudioSource = GetComponent<AudioSource>();
      }

      public void PlaySound(AudioClip clip,  float volume, float lowPitch, float highPitch)
      {
         AudioSource.clip = clip;
         AudioSource.pitch = Random.Range(lowPitch, highPitch);
         AudioSource.PlayOneShot(AudioSource.clip, volume);
      }
   }
}
