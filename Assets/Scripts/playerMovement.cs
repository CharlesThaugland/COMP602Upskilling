using UnityEngine;
using UnityEngine.InputSystem;

public class playerMovement : MonoBehaviour
{
    //istance variables
    [SerializeField] private float moveSpeed = 5f;
    private Rigidbody2D rb;
    private Vector2 moveInput;
    private Animator animator;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //first get the required componemnts that this script is attached too 
        this.rb = GetComponent<Rigidbody2D>();
        this.animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        //update the players position based on input and velocity 
        this.rb.linearVelocity = moveInput * moveSpeed;
    }

    //get the mpove input
    public void Move(InputAction.CallbackContext context)
    {
        //set parameter of walking to true because moving
        this.animator.SetBool("isWalking", true);

        //check if no longer moving and set the last input parameter for animations 
        if (context.canceled)
        {
            this.animator.SetBool("isWalking", false); //no longer walking
            this.animator.SetFloat("LastInputX", this.moveInput.x);
            this.animator.SetFloat("LastInputY", this.moveInput.y);
        }
        
        //get info and set to move input then, set the parameters to the move input values for the animations
        this.moveInput = context.ReadValue<Vector2>();
        this.animator.SetFloat("InputX", this.moveInput.x);
        this.animator.SetFloat("InputY", this.moveInput.y);
    } 
}
