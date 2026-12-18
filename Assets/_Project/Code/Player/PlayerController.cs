using System.Collections;
using _Project.Code.Audio;
using _Project.Code.Gameplay.Managers;
using _Project.Code.Gameplay.StatePattern;
using _Project.Code.Gameplay.StatePattern.PlayerStates;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace _Project.Code.Player
{
    public class PlayerController : MonoBehaviour
    {
        #region References

        [SerializeField] private TMP_Text _healthText;
        public CharacterController CharacterController {get; private set;}
        LevelManager _level;
        EventManager _event;
        
        // State Machine 
        StateMachine StateMachine;
        DefaultState DefaultState;
        DashState DashState;
        
        #endregion
        
        #region SerializedFields

        [SerializeField] GameObject highGround;
        [field:SerializeField] public bool DashUnlocked {get; private set;}
        [SerializeField] public float tripDuration = 4f;
        [SerializeField] private GameObject painHUD;
        [field:SerializeField] public UniversalRendererData Renderer {get; private set;}
        [SerializeField] private float painTime;
        [field:SerializeField] public float MaxSpeed { get; private set; } = 10f;
        [field:SerializeField] public float Acceleration { get; private set; } = 5f; 
        [field:SerializeField] public float Deceleration { get; private set; } = 5f;
        [field:SerializeField] public float Gravity { get; private set; } = -9.4f;
        [SerializeField] private float dashTime = 1f;
        [SerializeField] private AudioClip dashAudio;
        [field:SerializeField,Range(0f,1f)] public float MouseSensitivity { get; private set; }= 0.2f;
        [field:SerializeField,Range(0f,0.05f)] public float MouseRigidity { get; private set; }= 0.03f;
        [SerializeField] private float dashCooldown = 0.5f;
        [SerializeField] AudioClip tookDamage;
        #endregion

        #region Properties
        
        //movement
        public Vector3 MoveInput { get; private set; }
        public Vector3 CurrentVector {get; set;}
        public Vector3 MoveVector {get; set;}
        public float VerticalVelocity {get; set;}
        public Vector3 LastMoveVector {get; set;}
         

        //Look
        public float LookInputX {get; private set;}
        public Vector3 RotateVector {get; set;}
        
        //Dash
        public float StartTime {get; set;}
        float _lastDashTime;  
        AudioManager _audioManager;
        
        #endregion

        int _health = 5;
        private Coroutine _pain;
        Coroutine _trip;

        void Awake()
        { 
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            
            //machine
            StateMachine = new StateMachine();
            DefaultState = new DefaultState(this);
            DashState = new DashState(this);
            
            CharacterController = GetComponent<CharacterController>();
        }

        void Start()
        {
            _lastDashTime = Time.time;
            
            _level = LevelManager.GetInstance();
            _event = EventManager.GetInstance();
            _audioManager = AudioManager.GetInstance();
            
            StateMachine.InitializeState(DefaultState);

            _event.OnBlinded += OnBlinded;
        }

        void OnDisable()
        {
            _event.OnBlinded -= OnBlinded;
        }

        void Update()
        { 
            StateMachine._currentState?.FrameUpdate();
        }

        void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("HighGround"))
            {
                _event.TriggerHighGroundCheck(true);
                highGround.SetActive(true);
            }
        }

        void OnTriggerExit(Collider other)
        {
            if (other.CompareTag("HighGround"))
            {
                _event.TriggerHighGroundCheck(false);
                highGround.SetActive(false);
            }
        }
        
        public void GetMoveInput(Vector2 moveInput)
        {
            MoveInput = Vector3.ClampMagnitude(new Vector3(moveInput.x, 0, moveInput.y), 1f);
        }

        public void  GetLookInput(Vector2 lookInput)
        {
            LookInputX = lookInput.x;
        }
        
        public IEnumerator Dash()
        {
            _audioManager.PlaySound(new SoundData
            {
                clip = dashAudio,
                volume = 1.1f,
                lowPitch = 0.55f,
                highPitch = 0.8f
            });

            while (Time.time < dashTime + StartTime)
            {
                CharacterController.Move(5f * Time.deltaTime * LastMoveVector );

                yield return null;
            } 
            
            StateMachine.ChangeState(DefaultState);
        }

        void OnBlinded(int chance)
        {
            if (chance == 2)
            {
                _trip ??= StartCoroutine(Trippin());
            }
        }

        IEnumerator Trippin()
        {
            var time =  Time.time;
            
            while (Time.time < time + tripDuration)
            {
                Renderer.rendererFeatures[2].SetActive(true);
                
                yield return null;
            }
            
            Renderer.rendererFeatures[2].SetActive(false);   
            
            _trip = null;
        }

        public void OnDash(bool isDashing)
        {
            if (isDashing)
            { 
                if (Time.time > _lastDashTime + dashCooldown) 
                {
                        _lastDashTime = Time.time;
                        StateMachine.ChangeState(DashState);
                } 
            }    
        }

        public void TakeDamage(int damage)
        {
            _health -= damage;
            _healthText.text = $"5/{_health}";

            _pain ??= StartCoroutine(PainHUD());
            
            _audioManager.PlaySound( new SoundData
            {
                clip = tookDamage,
                volume = 0.9f,
                lowPitch = 0.95f,
                highPitch = 1.05f 
            });
            
            if (_health <= 0)
            {
                _level.ReloadScene();
            }
        }

        IEnumerator PainHUD()
        {
            var shotTime = Time.time;
            
            while (Time.time < shotTime + painTime)
            {
                painHUD.SetActive(true);
                yield return null;
            }
            painHUD.SetActive(false);
            _pain  = null;
        }
    }
}
