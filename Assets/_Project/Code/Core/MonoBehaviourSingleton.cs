/*
Created:    Nov 14 2025
Use:        This is a custom class that monobehaviours can derrive from to instantly create as singletons, that can be called on
            from other scripts with the GetInstance() function. This is good to use for manager scripts.
*/

using UnityEngine;

namespace _Project.Code.Core {
    public class MonoBehaviourSingleton<T> : MonoBehaviour where T : MonoBehaviour {
        private static T Instance;

        /// <summary>
        /// Get single instance of the corresponding MonoBehaviour
        /// </summary>
        /// <returns></returns>
        public static T GetInstance() {
            if (Instance == null) {
                Instance = FindFirstObjectByType<T>();
            } else if (Instance != FindFirstObjectByType<T>()) {
                Destroy(FindFirstObjectByType<T>());
            }
            return Instance;
        }
    }
}