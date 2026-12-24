using UnityEngine;
public class PlayerMovement : MonoBehaviour
{
    public CharacterController controller;
    public float speed = 5f;
    public float sprintSpeed = 8f;
    public float jumpHeight = 2f;
    public float gravity = -9.81f;
    private Vector3 velocity;
    public float mouseSensitivity = 200f;
    public Transform playerCamera;
    private bool cursorLocked = true;
    private float xRotation = 0f;
void Start()
{
Cursor.lockState = CursorLockMode.Locked;
Cursor.visible = false;
}
void Update()
{
if(Input.GetKeyDown(KeyCode.Escape))
{
cursorLocked = !cursorLocked;
Cursor.lockState = cursorLocked ? CursorLockMode.Locked : CursorLockMode.None;
Cursor.visible = !cursorLocked;
}
if(!cursorLocked)return;
float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
 float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;
 xRotation -= mouseY;
xRotation = Mathf.Clamp(xRotation, -90f, 90f);
playerCamera.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
transform.Rotate(Vector3.up * mouseX);
 if (controller.isGrounded && velocity.y <0)
velocity.y = -2f;
 float x = Input.GetAxis("Horizontal");
 float z = Input.GetAxis("Vertical");
 Vector3 move = transform.right * x + transform.forward * z;
  float currentSpeed = Input.GetKey(KeyCode.LeftShift) ? sprintSpeed : speed;
  controller.Move(move * currentSpeed * Time.deltaTime);
  if (Input.GetKeyDown(KeyCode.Space) && controller.isGrounded)
  velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
  velocity.y += gravity * Time.deltaTime;
 controller.Move(velocity * Time.deltaTime);
}
}