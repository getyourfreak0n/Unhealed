using UnityEngine;

namespace _Project.Code.Shaders
{
    public class AlphaTrans : MonoBehaviour
    {
        [SerializeField] private float transSpeed = 0.2f;
        
        static readonly int Transparency = Shader.PropertyToID("_Transparency");
        Material _material;
        float _transparency;
        float _targetValue;

        void Awake()
        {
            _material = GetComponent<Renderer>().material;
        }

        void Update()
        {
            _transparency = Mathf.PingPong(Time.time * transSpeed, 0.8f) + 0.2f;
            
            _material.SetFloat(Transparency, _transparency);
        }
    }
}
