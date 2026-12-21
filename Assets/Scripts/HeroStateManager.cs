using System.Collections;
using UnityEngine;
// this manages all the states.

public class HeroStateManager : MonoBehaviour
{
    bool dead = false;
    //things
    Collider[] ragdollColliders;
    Rigidbody[] limbsRB;
    Animator animator;
    Rigidbody rb;
    public BoxCollider mainCollider;
    public GameObject heroRig;
    bool floatAway = false;
    public int healing = 60;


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
    public float moveSpeed = 12.5f;
    public float dodgeSpeed = 25f;
    public float launchSpeed = 50.0f;
    [Header("Hitboxes")]
    public GameObject[] heroHitboxes;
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
    [Header("Props")]
    public GameObject trident;
    public BoxCollider triCollider;
    public GameObject bubbleFlask;
    [Header("Transforms")]
    public Transform boss;
    public Transform heroFocus;
    //bounds
    public Vector3 boundsMin = new Vector3(-16f, -50f, -14f);
    public Vector3 boundsMax = new Vector3(14f, 99f, 36f);


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        GetRagdollBits();
        RagdollModeOff();
        bubbleFlask.SetActive(false);
        triCollider = trident.GetComponent<BoxCollider>();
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
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();
        }
        if (hp > 0)
        {
            currentState.UpdateState(this, animator);
            //remove later
            //SetCurrentHealth(0);
            if ((transform.position.x < boundsMin.x) /*|| (transform.position.y < boundsMin.y)*/ || (transform.position.z < boundsMin.z))
            {
                transform.position = new Vector3(0, 2, 0);
            }
            if ((transform.position.x > boundsMax.x) /*|| (transform.position.y > boundsMax.y)*/ || (transform.position.z > boundsMax.z))
            {
                transform.position = new Vector3(0, 2, 0);
            }
        }
        else if (!dead)
        {
            Die();
        } else if (floatAway)
        {
            Vector3 deathVector = new Vector3(0f, 0.5f, 0f);
            limbsRB[3].AddForce(deathVector, ForceMode.Force);
        }
    }

    public void SwitchState(HeroBaseState state)
    {
        currentState = state;
        state.EnterState(this, animator);
    }
    //movement relative to boss
    public void MovePlayer(float left, float right, float forward, float back, float usedSpeed)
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
        Vector3 totalMovement = ((-movementFB) + (-movementLR)).normalized * usedSpeed;//combine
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
    //disable ragdoll, enable collider+rb+animator
    public void RagdollModeOff()
    {
        foreach(Collider col in ragdollColliders)
        {
            col.enabled = false;
        }
        foreach (Rigidbody rigid in limbsRB)
        {
            rigid.isKinematic = true;
        }
        animator.enabled = true;
        mainCollider.enabled = true;
        rb.isKinematic = false;
    }
    //disable collider+rb+animator, enable ragdoll
    public void RagdollModeOn()
    {
        animator.enabled = false;
        foreach (Collider col in ragdollColliders)
        {
            col.enabled = true;
        }
        foreach (Rigidbody rigid in limbsRB)
        {
            rigid.isKinematic = false;
        }
        mainCollider.enabled = false;
        rb.isKinematic = true;
    }
    public void GetRagdollBits()
    {
        ragdollColliders = heroRig.GetComponentsInChildren<Collider>();
        limbsRB = heroRig.GetComponentsInChildren<Rigidbody>();
    }
    //detect collisions
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "BossHitbox")
        {
            currentState.OnCollisionEnter(this, animator);
        }
    }
    public void CollCode()
    {
        RagdollModeOn();
        SetCurrentHealth(-35);
        Vector3 oppositeOfBoss = -(boss.position.normalized) * launchSpeed;
        oppositeOfBoss.y = 3.0f;
        foreach (Rigidbody rigid in limbsRB)
        {
            rigid.AddForce(oppositeOfBoss, ForceMode.Impulse);
        }
    }
    private void Die()
    {
        dead = true;
        MusicManager.instance.PlayMusic("GameOver");
        StartCoroutine(DieCoroutine());
    }
    IEnumerator DieCoroutine()
    {

        // Pause execution for 2.5 seconds
        yield return new WaitForSeconds(2.5f);

        foreach (Rigidbody rigid in limbsRB)
        {
            rigid.useGravity = false;
        }
        floatAway = true;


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
