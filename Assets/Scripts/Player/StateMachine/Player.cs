using UnityEngine;

public class Player : MonoBehaviour
{

    public PlayerControls actions;
    [SerializeField] public Transform locationPoint;

    public Animator AnimBool;
    public Rigidbody2D rb;
    public PlayerStateMachine stateMachine;
    public PlayerIdle IdleState {get; private set;}
    public PlayerRun RunState {get; private set; }
    
    public Vector2 movement;
    
    public void Awake()
    {
        stateMachine = new PlayerStateMachine();
        IdleState = new PlayerIdle(this, stateMachine, "Idle");
        RunState  = new PlayerRun(this, stateMachine, "Run");
        

        AnimBool = GetComponentInChildren<Animator>();
        rb = GetComponent<Rigidbody2D>();

        actions = new PlayerControls();
    }
    public void Start()       
    { 
        stateMachine.Initialize(IdleState); 
    }

    void OnEnable()
    {
        actions.Enable();
    }


    public void Update()
    { 
        PlayerInput();
        stateMachine.Currentstate.LogicUpdate(); 
    }
    public void FixedUpdate() 
    { 
        stateMachine.Currentstate.PhysicsUpdate(); 
    }

    public void Move(Vector2 MoveDirection , float MoveSpeed)
    {
        rb.linearVelocity = MoveDirection.normalized * MoveSpeed;
    }

    public void PlayerInput()
    {
        movement = actions.Movement.Move.ReadValue<Vector2>();
    }

    public void Die()
    {
        Destroy(gameObject);
    }

    
}
