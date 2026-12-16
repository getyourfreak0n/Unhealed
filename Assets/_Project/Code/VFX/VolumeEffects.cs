using System.Collections;
using _Project.Code.Gameplay.Managers;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace _Project.Code.VFX
{
    public class VolumeEffects : MonoBehaviour
    {
        [SerializeField] float tripDuration = 2f;
        [SerializeField] VolumeProfile newProfile;
        
        EventManager _event;
        Volume _volume;
        VolumeProfile _defaultProfile;
        ChannelMixer _mixer;
        Coroutine _coroutine;
        
        void Awake()
        {
            _volume = GetComponent<Volume>();
            _defaultProfile = _volume.profile;
            newProfile.TryGet(out _mixer);
        }

        void Start()
        {
            _event = EventManager.GetInstance();
            _event.OnBlinded += OnBlinded;
        }

        void OnDisable()
        {
            _event.OnBlinded += OnBlinded;
        }

        void OnBlinded(int chance)
        {
            if (chance == 1)
            {
                _coroutine ??= StartCoroutine(Trippy());
            }
        }
        
        IEnumerator Trippy()
        {
            var time = Time.time;

            _volume.profile = newProfile;
            
            while (Time.time < tripDuration +  time)
            {
                _mixer.redOutRedIn.Override(Mathf.Lerp(_mixer.redOutRedIn.min, _mixer.redOutRedIn.max,
                    Mathf.PingPong(Time.time * 2, 1)));
                _mixer.redOutBlueIn.Override(Mathf.Lerp(_mixer.redOutBlueIn.min, _mixer.redOutBlueIn.max,
                    Mathf.PingPong(Time.time * 2, 1)));
                _mixer.redOutGreenIn.Override(Mathf.Lerp(_mixer.redOutGreenIn.min, _mixer.redOutGreenIn.max,
                    Mathf.PingPong(Time.time * 2, 1)));
                
                yield return null;
            }
            
            _volume.profile = _defaultProfile;
            _coroutine = null;
        }
    }
}
