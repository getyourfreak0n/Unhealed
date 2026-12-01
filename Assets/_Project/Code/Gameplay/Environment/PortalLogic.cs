using _Project.Code.Gameplay.Managers;
using UnityEngine;

namespace _Project.Code.Gameplay.Environment
{
    public class PortalLogic : MonoBehaviour
    {
        private void OnCollisionEnter(Collision other)
        {
            if (other.gameObject.CompareTag("Player"))
            {
                LevelManager.Instance.NextLevel();
            }
        }
    }
}
