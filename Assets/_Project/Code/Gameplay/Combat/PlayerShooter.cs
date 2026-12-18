using System.Collections;
using _Project.Code.Audio;
using _Project.Code.Gameplay.Combat.WeaponStates;
using _Project.Code.Gameplay.Managers;
using _Project.Code.Gameplay.StatePattern;
using _Project.Code.ScriptableObjects.WeaponsSO;
using Unity.Cinemachine;
using UnityEngine;

namespace _Project.Code.Gameplay.Combat
{
    public enum Level
    {
        LevelOne,
        LevelTwo
    }
    
    public class PlayerShooter : MonoBehaviour
    {
        static readonly int IsShooting = Animator.StringToHash("isShooting");

        [SerializeField] Level _currentLevel;
        
        //serialized fields
        [field:SerializeField] public Transform crosshair {get; private set;}
        [field:SerializeField] public WeaponsSO[] _weaponsSO { get; set; }
        [field:SerializeField] public SpriteRenderer gunRenderer { get; set;}
        [SerializeField] private LayerMask layersToHit; 
        
        //private fields                                                      2
        public LayerMask EnemyLayer { get; private set; }
        public Animator Animator { get; private set; }
        CinemachinePanTilt _tiltAxis;

        //Weapon attributes. Comes from current WeaponSO
        public float LastFireTime { get; set;}
        public float RecoilAmount {get; set;}
        public float RecoilSpeed {get; set;}
        public int CurrentWeapon  {get; set;}
        public float TargetTilt {get; set;}
        public float RecoveryTilt {get; set;}
        public float SpreadAmount  {get; set;}
        public float FireDistance {get; set;}
        public float DamageBonus { get; private set; } = 1f;
        public float EnragedBonus { get; private set; }

        //states
        private static StateMachine StateMachine;
        private static ShotgunState ShotgunState;
        EventManager _event;
        PistolState _pistolState;
        IState _defaultState;
        AudioManager _audioManager;
        
        readonly RaycastHit[] _raycastHits = new RaycastHit[2];
        LayerMask _puzzleLayer;
        
        void Awake()
        {
            StateMachine = new StateMachine();
            _pistolState = new PistolState(this);
            ShotgunState = new ShotgunState(this);
            
            _defaultState = _currentLevel == Level.LevelOne ? _pistolState : ShotgunState;
            
            EnemyLayer = LayerMask.GetMask("Enemy");
            _puzzleLayer =  LayerMask.GetMask("OrbPuzzle");
            Animator = GetComponentInChildren<Animator>();
            _tiltAxis = GetComponentInChildren<CinemachinePanTilt>();
        }
        
        void Start()
        {
            _audioManager = AudioManager.GetInstance();
            _event = EventManager.GetInstance();
            _event.HighGroundCheck += OnHighGroundCheck;
            _event.PuzzleCompleted += OnPuzzleCompleted;
            
            StateMachine.InitializeState(_defaultState);
        }

        void OnDisable()
        {
            _event.HighGroundCheck -= OnHighGroundCheck;
            _event.PuzzleCompleted -= OnPuzzleCompleted;
        }

        void OnPuzzleCompleted()
        {
            EnragedBonus = 10f;
        }
        void OnHighGroundCheck(bool check)
        {
            DamageBonus = check ? 1.3f : 1f;
        }

        void Update()
        {
            StateMachine._currentState.FrameUpdate();
        }
        
        
        public void Shoot()
        {
            if (RateOfFire()) return;

            if (StateMachine._currentState is PistolState pistol)
            {
                pistol.DamageHitscan();
            }
            else if (StateMachine._currentState is ShotgunState shotgun)
            {
                shotgun.DamageHitscan();
            }
            
            PuzzleHitscan();
            EffectsHitscan();
            StartCoroutine(Recoil());
            
            Animator.SetTrigger(IsShooting);
            _audioManager.PlaySound(new SoundData
            {
                clip = _weaponsSO[CurrentWeapon].clip,
                volume = 0.6f,
                lowPitch = 0.85f,
                highPitch = 1.15f
            });
        }
        

        void EffectsHitscan()
        {
            Ray ray = new Ray(crosshair.position, crosshair.forward);

            if (Physics.Raycast(ray,  out var hit, 100f, layersToHit))
            {
                if (hit.collider.TryGetComponent<IDamageable>(out var damageable))
                {
                    damageable.HitVFX(hit.point, hit.normal);
                }   
            }
        }

        void PuzzleHitscan()
        {
            Ray ray = new Ray(crosshair.position, crosshair.forward);

            int hits = Physics.RaycastNonAlloc(ray, _raycastHits, 100f, _puzzleLayer);

            if (hits >= 2)
            {
                foreach (var hit in _raycastHits)
                {
                    Debug.Log("Fuck yeah!");
                
                    Destroy(hit.collider.gameObject);
                }
            }
        }
        
        IEnumerator Recoil()
        {
            float remainingRecoil = RecoilAmount;

            while (remainingRecoil > 0.01f)
            {
                float step = Mathf.Min(RecoilSpeed, remainingRecoil);
                remainingRecoil -= step;

                _tiltAxis.TiltAxis.Value = _tiltAxis.TiltAxis.ClampValue
                    (_tiltAxis.TiltAxis.Value - step);

                yield return null;
            }

            float remainingRecovery = RecoilAmount * 0.3f;

            while (remainingRecovery > 0.01f)
            {
                float step = Mathf.Min(RecoilSpeed * 0.3f, remainingRecovery);
                remainingRecovery -= step;

                _tiltAxis.TiltAxis.Value = _tiltAxis.TiltAxis.ClampValue
                    (_tiltAxis.TiltAxis.Value + step);

                yield return null;
            }
        }

        bool RateOfFire()
        {
            if (Time.time - LastFireTime <= _weaponsSO[CurrentWeapon].nextFireTime)
            {
                return true;
            }

            LastFireTime = Time.time;
            return false;
        }
    }
}
