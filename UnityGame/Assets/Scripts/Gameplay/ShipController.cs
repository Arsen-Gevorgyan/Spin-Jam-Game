using UnityEngine;

public class ShipController : MonoBehaviour
{
    [Header("Ship Movement")]
    public float moveSpeed = 8f;
    public float turnSpeed = 45f;
    public float steeringSmoothTime = 2f; 
    
    [Header("Constant Ocean Waving")]
    public float waveSpeed = 1.5f;       
    public float waveRotationX = 2f;    
    public float waveRotationZ = 3f;    
    public float waveHeightIntensity = 0.15f; 

    [Header("WebGL Optimization")]
    public GameObject[] frontObjects;    

    [Header("References")]
    public Transform wheelMesh;          
    public Transform wheelZoneTransform; 
    public Camera shipCamera;            

    [HideInInspector] public bool playerInZone = false;
    [HideInInspector] public PlayerController activePlayer; 
    [HideInInspector] public bool canExitShip = true; 
    
    private bool isDriving = false;
    private float initialY;
    [HideInInspector] public bool isParked = false; // Блокирует управление при парковке
    private GameObject playerCameraObject;
    private float currentTurnInput = 0f;

    void Start()
    {
        initialY = transform.position.y;
        if (shipCamera != null) shipCamera.gameObject.SetActive(false);
    }

    void Update()
    {
        float waveTime = Time.time * waveSpeed;
        float newY = initialY + Mathf.Sin(waveTime) * waveHeightIntensity;
        float tiltX = Mathf.Sin(waveTime * 0.7f) * waveRotationX;
        float tiltZ = Mathf.Cos(waveTime * 0.8f) * waveRotationZ;
        float turnTilt = isDriving ? -currentTurnInput * 4f : 0f;

        transform.position = new Vector3(transform.position.x, newY, transform.position.z);
        transform.rotation = Quaternion.Euler(tiltX, transform.rotation.eulerAngles.y, tiltZ + turnTilt);

        // Логика нажатия E у штурвала
        if (playerInZone && Input.GetKeyDown(KeyCode.E))
        {
            if (isDriving && !canExitShip)
            {
                // Запрещаем выходить посреди океана
                return;
            }
            ToggleDriving();
        }

        if (isDriving && !isParked)
        {
            float rawMoveInput = Input.GetAxis("Vertical");   
            float rawTurnInput = Input.GetAxis("Horizontal"); 
            float forwardSpeedFactor = Mathf.Max(0f, rawMoveInput);

            transform.Translate(Vector3.back * forwardSpeedFactor * moveSpeed * Time.deltaTime, Space.Self);

            currentTurnInput = Mathf.MoveTowards(currentTurnInput, rawTurnInput, Time.deltaTime * steeringSmoothTime);
            float realTurnSpeed = turnSpeed * forwardSpeedFactor;
            transform.Rotate(Vector3.up * currentTurnInput * realTurnSpeed * Time.deltaTime, Space.World);

            if (wheelMesh != null)
            {
                float wheelTurn = currentTurnInput * 200f * Time.deltaTime;
                wheelMesh.Rotate(Vector3.up * wheelTurn, Space.Self); 
            }
        }
    }

    private void ToggleDriving()
    {
        isDriving = !isDriving;

        if (isDriving)
        {
            canExitShip = false; 
            SetFrontObjectsVisibility(false);
            if (InteractionUI.Instance != null) InteractionUI.Instance.ClearText();

            if (activePlayer != null)
            {
                // КРИТИЧЕСКОЕ ИСПРАВЛЕНИЕ: Полностью выключаем CharacterController,
                // чтобы его автономная физика не сбрасывала игрока с корабля
                if (activePlayer.TryGetComponent<CharacterController>(out CharacterController cc)) 
                {
                    cc.enabled = false; 
                }

                activePlayer.canMove = false; 

                if (activePlayer.cameraTransform != null)
                {
                    playerCameraObject = activePlayer.cameraTransform.gameObject;
                    playerCameraObject.SetActive(false);
                }

                // Привязываем к кораблю
                activePlayer.transform.SetParent(this.transform); 
                
                if (wheelZoneTransform != null)
                {
                    activePlayer.transform.localPosition = wheelZoneTransform.localPosition - wheelZoneTransform.forward * 0.7f;
                    activePlayer.transform.localRotation = Quaternion.identity;
                }
            }
            if (shipCamera != null) shipCamera.gameObject.SetActive(true); 
        }
        else
        {
            SetFrontObjectsVisibility(true);
            if (activePlayer != null)
            {
                // Отвязываем от корабля
                activePlayer.transform.SetParent(null); 

                // ВКЛЮЧАЕМ CharacterController обратно ТОЛЬКО при выходе со штурвала
                if (activePlayer.TryGetComponent<CharacterController>(out CharacterController cc)) 
                {
                    cc.enabled = true; 
                }

                if (playerCameraObject != null) playerCameraObject.SetActive(true);
                activePlayer.canMove = true;           
            }
            if (shipCamera != null) shipCamera.gameObject.SetActive(false); 
        }
    }

    private void SetFrontObjectsVisibility(bool visible)
    {
        if (frontObjects != null)
        {
            for (int i = 0; i < frontObjects.Length; i++)
            {
                if (frontObjects[i] != null) frontObjects[i].SetActive(visible);
            }
        }
    }

    // Показываем текст, когда игрок зашел в зону штурвала
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !isDriving)
        {
            playerInZone = true;
            activePlayer = other.GetComponent<PlayerController>();
            if (InteractionUI.Instance != null) InteractionUI.Instance.ShowText("Press 'E' to drive");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInZone = false;
            if (InteractionUI.Instance != null) InteractionUI.Instance.ClearText();
        }
    }
}