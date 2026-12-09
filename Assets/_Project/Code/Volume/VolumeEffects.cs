using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace _Project.Code.Volume
{
    public class VolumeEffects : MonoBehaviour
    {
        UnityEngine.Rendering.Volume _volume;
        WhiteBalance _wb;
        ChannelMixer _mixer;

        void Awake()
        {
            _volume = GetComponent<UnityEngine.Rendering.Volume>();
            _volume.profile.TryGet(out _mixer);
        }

        void Update()
        {
            _mixer.redOutRedIn.Override(Mathf.Lerp(_mixer.redOutRedIn.min, _mixer.redOutRedIn.max, Mathf.PingPong(Time.time * 2, 1)));
            _mixer.redOutBlueIn.Override(Mathf.Lerp(_mixer.redOutBlueIn.min, _mixer.redOutBlueIn.max, Mathf.PingPong(Time.time * 2, 1)));
            _mixer.redOutGreenIn.Override(Mathf.Lerp(_mixer.redOutGreenIn.min, _mixer.redOutGreenIn.max, Mathf.PingPong(Time.time * 2, 1)));
        }
    }
}
