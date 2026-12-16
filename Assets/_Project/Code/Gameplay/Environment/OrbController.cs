using UnityEngine;

namespace _Project.Code.Gameplay.Environment

{
    public class OrbController : MonoBehaviour
    {
        [SerializeField] Transform[] points;
        [SerializeField] float travelSpeed;

        int _waypointIndex;

        void Update()
        {
            PingPong();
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


