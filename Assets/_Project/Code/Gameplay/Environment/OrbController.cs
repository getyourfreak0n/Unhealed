using System.Collections;
using UnityEngine;

namespace _Project.Code.Gameplay.Environment

{
    public class OrbController : MonoBehaviour
    {
        [SerializeField] Transform[] points;

        int _waypointIndex;

        void Start()
        {
            StartCoroutine(PingPong());
        }

        IEnumerator PingPong()
        {
            WaitForSeconds wait = new WaitForSeconds(0.1f);

            while (true)
            {
                if (Vector3.Distance(transform.position, points[_waypointIndex].position) < 0.1f)
                {
                    _waypointIndex = (_waypointIndex + 1) % points.Length;    
                }
                transform.position = Vector3.MoveTowards(transform.position, 
                    points[_waypointIndex].position, Time.deltaTime * 20f);
                
                yield return wait;
            }
        }
        
        
        
    }
}


