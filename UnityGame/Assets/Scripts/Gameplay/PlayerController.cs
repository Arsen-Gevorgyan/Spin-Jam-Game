using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float gravity = -9.81f;
    
    [Header("Look Settings")]
    public Transform cameraTransform;
    public float mouseSensitivity = 2f;
    public float upLookLimit = -30f;
    public float downLookLimit = 60f;

    [Header("Head Bobbing (Realistic Walk)")]
    public float bobFrequency = 5f;  
    public float bobHorizontalAmplitude = 0.05f; 
    public float bobVerticalAmplitude = 0.05f;   
    
    private CharacterController controller;
    private float verticalRotation = 0f;
    private Vector3 velocity;
    private float bobTimer = 0f;
    private Vector3 cameraDefaultPosition;

    // canMove теперь отключает и мышь, и клавиатуру!
    [HideInInspector] public bool canMove = true; 

    void Start()
    {
        controller = GetComponent<CharacterController>();
        cameraDefaultPosition = cameraTransform.localPosition;
        
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (!canMove) {
        // Если на игроке есть Rigidbody, полностью изолируем его от физических сил
        if (TryGetComponent<Rigidbody>(out Rigidbody rb))
        {
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
        return; // Полностью выходим из апдейта, запрещая падение
    }
        // Если управление заблокировано кораблем — ничего не делаем вообще!
        if (!canMove) return;

        // 1. Обзор мышью
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        transform.Rotate(Vector3.up * mouseX);

        verticalRotation -= mouseY;
        verticalRotation = Mathf.Clamp(verticalRotation, upLookLimit, downLookLimit); 
        cameraTransform.localRotation = Quaternion.Euler(verticalRotation, 0f, 0f);

        // 2. Движение
        if (controller.isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        Vector3 move = transform.right * moveX + transform.forward * moveZ;
        controller.Move(move * moveSpeed * Time.deltaTime);

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);

        // 3. Покачивание
        if (Mathf.Abs(moveX) > 0.1f || Mathf.Abs(moveZ) > 0.1f)
        {
            bobTimer += Time.deltaTime * bobFrequency;
            float newX = cameraDefaultPosition.x + Mathf.Cos(bobTimer / 2) * bobHorizontalAmplitude;
            float newY = cameraDefaultPosition.y + Mathf.Sin(bobTimer) * bobVerticalAmplitude;
            cameraTransform.localPosition = new Vector3(newX, newY, cameraDefaultPosition.z);
        }
        else
        {
            bobTimer = 0f;
            cameraTransform.localPosition = Vector3.Lerp(cameraTransform.localPosition, cameraDefaultPosition, Time.deltaTime * 5f);
        }
        // Если игрок приземлился на землю острова, сбрасываем накопленную скорость падения
    if (controller.isGrounded && velocity.y < 0)
    {
        velocity.y = -5f;
    }
    }

}