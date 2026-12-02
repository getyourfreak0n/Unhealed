using UnityEngine;

namespace _Project.Code.Gameplay.Managers
{
    public class DontDestroyManagers : MonoBehaviour
    {
        void Awake()
        {
            DontDestroyOnLoad(gameObject);
        }
    }
}
