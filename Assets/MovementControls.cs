// VERY RUDIMENTARY SPRINTING FOV SETUP (ESPECIALLY WITH EASING)
// REFINE LATER




using UnityEngine;
using UnityEngine.InputSystem;


public class MovementControls : MonoBehaviour
{


    // VARIABLES


    // OBJECTS
    private CharacterController charControl;
    private Transform cameraObject;
    private Camera cameraComponent;



    // INPUTS
    private InputAction lookAction;
    private InputAction moveAction;
    private InputAction jumpAction;
    private InputAction sprintAction;




    // INPUT CONTAINERS
    private Vector2 deltaMove;
    private Vector3 directionalMovement;

    private Vector2 deltaMouse;
    private Vector3 updatedPlayerRotation;
    private Vector3 updatedCameraRotation;



    // MISC
    private float yVel = 0f;
    private float yAccel = 0f;
    private float normalFOV;
    private float fovX = 0;




    // CUSTOMIZABLE VARIABLES
    private const float cameraSensitivity = 0.2f;
    private const float regularMovementSpeed = 20;
    private const float sprintMultiplier = 3f;
    private float netMovementSpeed;


    private const float sprintFOVMultiplier = 1.3f;
    private float fovDeltaTime = 0.3f;
    private float targetSprintFOV;


    private const float plrGravityForce = 2f;
    private const float plrJumpForce = 1f;





    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        // GETTING OBJECTS
        charControl = GetComponent<CharacterController>();
        cameraObject = transform.Find("Camera");

        cameraComponent = cameraObject.gameObject.GetComponent<Camera>();


        // FINDING NECESSARY ACTIONS
        moveAction = InputSystem.actions.FindAction("Move");
        lookAction = InputSystem.actions.FindAction("Look");
        jumpAction = InputSystem.actions.FindAction("Jump");
        sprintAction = InputSystem.actions.FindAction("Sprint");


        // LOCKING CURSOR TO CENTER
        Cursor.lockState = CursorLockMode.Locked;


        // BINDING JUMPING TO ITS OWN FUNCTION
        jumpAction.performed += OnJump;



        // MISC INITIALIZATIONS
        normalFOV = cameraComponent.fieldOfView;
        targetSprintFOV = cameraComponent.fieldOfView * sprintFOVMultiplier;
        
    }





    // WHEN THE PLAYER JUMPS //

    private void OnJump(InputAction.CallbackContext ctx)
    {
        
        // IMMEDIATE VELOCITY SPIKE BECAUSE OF JUMP
        yVel = plrJumpForce;

    }





    // Update is called once per frame
    void Update()
    {


        // GETTING INPUT VALUES
        deltaMove = moveAction.ReadValue<Vector2>();
        deltaMouse = lookAction.ReadValue<Vector2>();






        // LOOKING WITH MOUSE //

        // CONSTRUCTING NEW VECTOR3 ROTATIONS
        updatedPlayerRotation = new Vector3(0, transform.eulerAngles.y + deltaMouse.x * cameraSensitivity, 0);
        updatedCameraRotation = new Vector3(cameraObject.eulerAngles.x - deltaMouse.y * cameraSensitivity, 0, 0);


        // APPLYING NEW ROTATIONS
        transform.localRotation = Quaternion.Euler(updatedPlayerRotation);
        cameraObject.localRotation = Quaternion.Euler(updatedCameraRotation);






        // PLAYER MOVEMENT //


        // CURATING THE FINAL MOVEMENT DIRECTION USING ORIENTATION AND INPUT DATA
        directionalMovement = transform.forward * deltaMove.y + transform.right * deltaMove.x;



        // IF ON THE GROUND, GRAVITY HAS NO EFFECT, OTHERWISE BUILD IT UP

        if (charControl.isGrounded)
        {

            // DISSIPATING ACCELERATION AND SPEED IF GROUNDED AND GOING DOWN
            
            if (yAccel < 0)
            {
                
                yAccel = 0;

            }
            
            if (yVel < 0)
            {
                
                yVel = 0;

            }

        }

        else
        {
            
            // SETTING THE ACCELERATION IF NOT GROUNDED
            yAccel = -plrGravityForce;

        }



        // CONSOLIDATING A VELOCITY
        yVel += yAccel * Time.deltaTime;



        // INJECT VERTICAL FORCE INFLUENCE TO MOVEMENT
        directionalMovement.y = yVel;



        // SET MOVEMENT ACCORDINGLY IF SPRINTING VS NOT

        if (sprintAction.IsPressed())
        {
            
            // MAKING FASTER
            netMovementSpeed = regularMovementSpeed * sprintMultiplier;
            

            // IF NOT SPRINT FOV YET
            if (cameraComponent.fieldOfView < targetSprintFOV)
            {
                
                // INCREASING FOV GRADUALLY WITH EXPONENTIAL EASING
                cameraComponent.fieldOfView += (targetSprintFOV - normalFOV) / fovDeltaTime * Time.deltaTime * Mathf.Pow(2, fovX);
                fovX += Time.deltaTime;

            }


            else
            {

                // RESETTING THE X
                fovX = 0;

            }


        }



        else
        {
            
            // WALKING SPEED
            netMovementSpeed = regularMovementSpeed;
            

            // IF NOT WALK FOV YET
            if (cameraComponent.fieldOfView > normalFOV)
            {
                
                // INCREASING FOV GRADUALLY WITH EXPONENTIAL EASING
                cameraComponent.fieldOfView -= (targetSprintFOV - normalFOV) / fovDeltaTime * Time.deltaTime * Mathf.Pow(2, fovX);
                fovX += Time.deltaTime;

            }


            else
            {
                
                // RESETTING THE X
                fovX = 0;

            }


        }


        
        // MOVE THE PLAYER IN NECESSARY DIRECTION
        charControl.Move(directionalMovement * Time.deltaTime * netMovementSpeed);
        


    }


    
}