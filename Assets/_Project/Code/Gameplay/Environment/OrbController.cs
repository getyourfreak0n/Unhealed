using _Project.Code.Gameplay.Managers;
using UnityEngine;

namespace _Project.Code.Gameplay.Environment

{
    public class OrbController : MonoBehaviour
    {
        [SerializeField] Transform[] points;
        [SerializeField] float travelSpeed;

        int _waypointIndex;
        EventManager _event;

        void Start()
        {
            _event = EventManager.GetInstance();
            _event.TriggerOrbSpawned(this);
        }
        
        void Update()
        {
            PingPong();
        }

        void OnDestroy()
        {
            _event.TriggerOrbCollected(this);
        }

        void PingPong()
        {
            if (Vector3.Distance(transform.position, points[_waypointIndex].position) < 0.1f)
            {
                _waypointIndex = (_waypointIndex + 1) % points.Length;    
            }

            transform.position = Vector3.MoveTowards(transform.position, 
                points[_waypointIndex].position, Time.deltaTime * travelSpeed);
        }
    }
}


