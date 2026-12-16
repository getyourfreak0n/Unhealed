using UnityEngine;
using System.Collections;
using _Project.Code.Gameplay.Managers;

namespace _Project.Code.Gameplay.Combat
{
    public class BlindEffect : MonoBehaviour
    {       
        [SerializeField] GameObject prefab;
        [SerializeField] Transform spawnPoint;
        [SerializeField] float sphereRadius = 1;
        [SerializeField] float blindDuration = 5f;

        private EventManager _eventManager;
        private float _shotTime;

        Coroutine _blinded;

        void Awake()
        {
            _eventManager = EventManager.GetInstance();
        }

        void OnEnable()
        {
            if (_eventManager != null)
            {
                _eventManager.OnBlinded += OnBlinded;
                                
            }
        }

        void OnDisable()
        {
            if (_eventManager != null)
            {
                _eventManager.OnBlinded -= OnBlinded;
            }
        }
        
        void OnBlinded(int chance)
        {
            if (chance == 0)
            {
                _shotTime = Time.time;
                _blinded ??= StartCoroutine(BubbleSpawner()); 
            } 
        }
        
        IEnumerator BubbleSpawner() 
        {
                WaitForSeconds wait = new WaitForSeconds(0.45f);
                
                while (Time.time < _shotTime + blindDuration)
                {
                    Vector3 spawnPos = Random.insideUnitSphere * sphereRadius + spawnPoint.position;
                    spawnPos.z = spawnPoint.position.z + Random.Range(0.5f, 0.8f);
                    var spawnedObj= Instantiate(prefab, spawnPos, Quaternion.identity, transform);
                
                    yield return wait;
                
                    Destroy(spawnedObj, 2.7f); 
                }
                
                _blinded = null;
        }
    }
}
