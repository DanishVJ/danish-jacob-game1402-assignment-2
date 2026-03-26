using UnityEngine;
using UnityEngine.InputSystem;

public class Shooter : MonoBehaviour
{
    [SerializeField] private InputAction shootInput;
    [SerializeField] private Transform shootPoint;
    [SerializeField] private Transform aimTrack;
    [SerializeField] private GameObject shootObject;
    [SerializeField] private float shootForce;

    [Header("Crossbow Settings")]
    [SerializeField] private GameObject crossbowModel; 

    private GameObject _arrow;
    private Vector3 _shootDirection;
    private PlayerState _currentState;
    private PlayerController _playerController;

    void Awake()
    {
        _playerController = GetComponent<PlayerController>();
    }

    void Start()
    {
        // Hide weapon at start until Aiming
        if(crossbowModel != null) crossbowModel.SetActive(false);
    }

    void OnEnable()
    {
        shootInput.Enable();
        shootInput.performed += Shoot;
        _playerController.OnStateUpdated += StateUpdate;
    }

    void StateUpdate(PlayerState state)
    {
        _currentState = state;
        
        // The weapon model only appears when we are actually aiming
        if(crossbowModel != null)
        {
            crossbowModel.SetActive(_currentState == PlayerState.AIM);
        }
    }

    void OnDisable()
    {
        shootInput.performed -= Shoot;
        _playerController.OnStateUpdated -= StateUpdate;
    }

    private void Shoot(InputAction.CallbackContext context)
    {
        // Prevent shooting if the game is over or we aren't in aim mode
        if (!GameManager.Instance.IsGameActive) return;
        if (_currentState != PlayerState.AIM) return;

        // Direction is calculated from the bow point towards the aim target tracker
        _shootDirection = aimTrack.position - shootPoint.position;
        _shootDirection.Normalize();
        
        // Spawn arrow and push it forward with physics
        _arrow = Instantiate(shootObject, shootPoint.position, Quaternion.LookRotation(_shootDirection));
        _arrow.GetComponent<Rigidbody>().AddForce(shootForce * _shootDirection, ForceMode.Impulse);
    }
}