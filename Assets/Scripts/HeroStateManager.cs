using UnityEngine;
// this manages all the states.

public class HeroStateManager : MonoBehaviour
{
    //things
    Animator animator;
    Rigidbody rb;

    public int hp = 100;
    [Header("Controls")]
    public string forwardBtn = "w";
    public string leftBtn = "a";
    public string backBtn = "s";
    public string rightBtn = "d";
    public string attackBtn = "i";
    public string dodgeBtn = "o";
    public string parryBtn = "p";
    public string debugFuckYouBtn = "l";
    public string healBtn = "h";
    [Header("Movement")]
    public float moveSpeed = 1.0f;
    [Header("Hitboxes")]

    [Header("States")]
    HeroBaseState currentState;//reference to active state
    public HeroIdleState idleState = new HeroIdleState();
    public HeroSwimState swimState = new HeroSwimState();
    public HeroDodgeState dodgeState = new HeroDodgeState();
    public HeroAttackState attackState = new HeroAttackState();
    public HeroDamagedState damagedState = new HeroDamagedState();
    public HeroParryState parryState = new HeroParryState();
    public HeroGetUpState getUpState = new HeroGetUpState();
    public HeroHealState healState = new HeroHealState();
    [Header("UI")]
    public HealthSlide healthBar;
    [Header("Transforms")]
    public Transform boss;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        //default state
        currentState = idleState;
        currentState.EnterState(this, animator);
        MusicManager.instance.PlayMusic("Boss");
    }
    /*public void IveBeenHit(Collid collid)
    {
        Debug.Log(collid);
        currentState.OnCollisionEnter(this, collid, animator);
    }*/
    // Update is called once per frame
    void Update()
    {
        currentState.UpdateState(this, animator);
        //remove later
        SetCurrentHealth(0);
    }

    public void SwitchState(HeroBaseState state)
    {
        currentState = state;
        state.EnterState(this, animator);
    }
    //movement relative to boss
    public void MovePlayer(float left, float right, float forward, float back)
    {
        //parallel to boss distance
        Vector3 movementFB = boss.position - this.gameObject.transform.position;
        movementFB = movementFB * (forward + back);
        //perpendicular to boss distance
        Vector3 movementLR = boss.position - this.gameObject.transform.position;
        movementLR = movementLR * (left + right);
        movementLR = Quaternion.Euler(0f, 90f, 0f) * movementLR;//rotate vector 90 degrees
        movementFB.y = 0f;//don't go vertical
        movementLR.y = 0f;//don't go vertical
        Vector3 totalMovement = ((-movementFB) + (-movementLR)).normalized * moveSpeed;//combine
        rb.AddForce(totalMovement, ForceMode.Force);
        if (totalMovement.magnitude > 0.0f)
        {
            transform.rotation = Quaternion.LookRotation(totalMovement);//face towards where you are moving
        }
    }
    //add or subtract from current health
    public void SetCurrentHealth(int health)
    {
        hp += health;
        if (hp > 100)
        {
            hp = 100;
        }
        healthBar.SetHealth(hp);
    }
    public void CollisionFunc(int launchPow, int damage)
    {
        /*hp -= damage;
        if (launchPow == 1)
        {
            dir = new Vector3(-0.005f * playerFace, 0.01f, 0.0f);
        }
        else if (launchPow == 2)
        {
            dir = new Vector3(-0.01f * playerFace, 0.005f, 0.0f);
        }
        else if (launchPow == 3)
        {
            dir = new Vector3(-0.02f * playerFace, 0.02f, 0.0f);
        }
        else if (launchPow == 4)
        {
            dir = new Vector3(-0.05f * playerFace, 0.02f, 0.0f);
        }*/
    }
}
