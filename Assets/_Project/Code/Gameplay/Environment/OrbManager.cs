using System.Collections.Generic;
using _Project.Code.Gameplay.Managers;
using UnityEngine;

namespace _Project.Code.Gameplay.Environment
{
    public class OrbManager : MonoBehaviour
    {
        private readonly List<OrbController> _orbs = new List<OrbController>();
        
        EventManager _event;

        void Awake()
        {
            _event = EventManager.GetInstance();
        }

        void OnEnable()
        {
            _event.OrbSpawned += OnOrbSpawned;
            _event.OrbCollected += OnOrbCollected;
            _event.LevelChange += OnLevelChange;
        }

        void OnDisable()
        {
            _event.OrbSpawned -= OnOrbSpawned;
            _event.OrbCollected -= OnOrbCollected;
            _event.LevelChange -= OnLevelChange;
        }
        
        void OnLevelChange()
        {
            _orbs.Clear();
        }

        void OnOrbSpawned(OrbController orb)
        {
            _orbs.Add(orb);
            //Debug.Log($"Orb spawned. Total orbs: {_orbs.Count}");
        }

        void OnOrbCollected(OrbController orb)
        {
            _orbs.Remove(orb);
            //Debug.Log($"Orb collected. Total orbs: {_orbs.Count}");
            
            if (_orbs.Count == 0)
            {
                _event.TriggerPuzzleCompleted();
                //Debug.Log("All orbs collected!");
            }
        }
    }
}
