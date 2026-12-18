using UnityEngine;

namespace _Project.Code.Player
{
    public class fuckinmouse : MonoBehaviour
    {
        void Awake()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}
