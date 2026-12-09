using System.Collections;
using UnityEngine;

namespace _GetStartedWithShaderGraph.Code
{
    public class EffectsStuff : MonoBehaviour
    {
        static readonly int LineSpeed = Shader.PropertyToID("_LineSpeed");
        static readonly int LineTile = Shader.PropertyToID("_LineTile");
        static readonly int FresnelColor = Shader.PropertyToID("_FresnelColor");

        SpriteRenderer _spriteRenderer;
        Material _shaderMat;

        void Awake()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
            _shaderMat = _spriteRenderer.material;
        }

        void Start()
        {
            StartCoroutine(FresnelEffect());
        }

        IEnumerator FresnelEffect()
        {
            WaitForSeconds wait = new WaitForSeconds(1f);
            
            while (true)
            {
                float random = Random.value;
                    
                _shaderMat.SetVector(LineSpeed, new Vector2(0, Random.Range(-5,5)));
                _shaderMat.SetVector(LineTile, new Vector2(1, Random.Range(Random.Range(1,10),Random.Range(20,30))));
                _shaderMat.SetColor(FresnelColor, new Color
                    (Random.Range(0,255) * random, Random.Range(0,255) * random, Random.Range(0,255)* random, 255));
                
                yield return wait;
            }
        }
    }
}
