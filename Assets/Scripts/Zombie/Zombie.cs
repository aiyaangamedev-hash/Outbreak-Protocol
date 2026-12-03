using UnityEngine;

public class Zombie : MonoBehaviour
{
    [SerializeField] public Transform posA;
    [SerializeField] public Transform posB;
    public float turnSpeed = 360f;
    public Player player;
    public ZombieRotation rotator;

    public Animator AnimBool;
    public Rigidbody2D rb;
    public bool playerTarget;
    public bool collision = false;
    public Vector2 lastDirection = Vector2.right;
    public Transform target;

    public ZombieStateMachine stateMachine;
    public ZombieIdle IdleState {get; private set;}
    public ZombieChase ChaseState {get; private set;}
    public ZombieRoam RoamState {get; private set;}

    public void Awake()
    {
        AnimBool = GetComponentInChildren<Animator>();
        rb = GetComponent<Rigidbody2D>();
        rotator = GetComponentInChildren<ZombieRotation>();

        stateMachine = new ZombieStateMachine(); 

        IdleState = new ZombieIdle(this, stateMachine, "Idle");
        RoamState = new ZombieRoam(this, stateMachine, "Roam");
        ChaseState = new ZombieChase(this, stateMachine , "Chase");

        if (rotator == null) Debug.LogError("ZombieRotation not found on a child!", this);
    }

    void Start()
    {
        stateMachine.Initialize(RoamState);                            
    }

    public void Update()
    {
        stateMachine.Currentstate.LogicUpdate();
    }

    public void FixedUpdate()
    {
        stateMachine.Currentstate.PhysicsUpdate();
    }

    public void Move(Vector2 direction, float speed)
    {
        rb.linearVelocity = direction.normalized * speed;
    }

    public void OnCollisionEnter2D(Collision2D other)
    {
        Player player = other.gameObject.GetComponent<Player>();

        if(player!= null)
        {
            
            collision = true;
            
        }
    }

    public void OnCollisionExit2D(Collision2D other)
    {
        Player player = other.gameObject.GetComponent<Player>();

        if(player!= null)
        {
            collision = false;
        }
    }

    

}
