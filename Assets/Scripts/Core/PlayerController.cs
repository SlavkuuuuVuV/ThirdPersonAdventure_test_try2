using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    private CharacterController _characterController;
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private bool canMove = true;
    private float jumpHeight = 3f;
    private float gravity = -9.81f;
    private Vector3 _velocity = Vector3.zero;

    //private Transform groundcheck;
    //private float groundDistance = 0.4f;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    private float turnSmoothTime = 0.5f;
    private float _turnSmoothVelocity;
    private Transform _cameraTransform;
    
    
    void Start()
    {
        _characterController = GetComponent<CharacterController>();
        _cameraTransform = Camera.main.transform;
    }

    // Update is called once per frame
    void Update()
    {
        if (canMove == true)
        {
            Move();
            Jump();
        }
    }

    private void Move()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector3 direction = new Vector3(horizontal, 0, vertical).normalized; 
        //normalize ограничивает до 1, тоесть скорость по диагонали будет такаяже как и
        //по бокам, не быстрее

        if (direction.magnitude >= 0.1f)
        {
            float targetAngle = 
                Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg + _cameraTransform.eulerAngles.y;
            float angle = Mathf.SmoothDampAngle(
                transform.eulerAngles.y, targetAngle, ref _turnSmoothVelocity, turnSmoothTime);
            
            transform.rotation = Quaternion.Euler(0f, angle, 0f);
            
            Vector3 moveDirection = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
            
            _characterController.Move(moveDirection.normalized * moveSpeed * Time.deltaTime);
            

        }
        
        
    }

    private void Jump()
    {
        _velocity.y += gravity * Time.deltaTime;

        if (_characterController.isGrounded && _velocity.y < 0)
        {
            _velocity.y = -2f;
        }
        _characterController.Move(_velocity * Time.deltaTime);

        if (Input.GetButtonDown("Jump") && _characterController.isGrounded);
        {
            _velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
    }
}
