using Unity.Behavior;
using UnityEngine;

public class BossDummyScript : MonoBehaviour
{
    public HealthSlide healthBar;
    public int hp = 1000;
    public Animator animator;
    public BehaviorGraphAgent bTree;
    public GameObject hitbox;
    bool oneShotJump = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (hp <= 0)
        {
            
        }
        else if (animator.GetInteger("AnimNum") == 0)
        {
            oneShotJump = true;
            animator.Play("Idle");
        }
        else if (animator.GetInteger("AnimNum") == 1)
        {
            oneShotJump = true;
            animator.Play("Walk");
        } 
        else if (animator.GetInteger("AnimNum") == 2)
        {
            oneShotJump = true;
            animator.Play("Punch");
        }
        else if (animator.GetInteger("AnimNum") == 3)
        {
            oneShotJump = true;
            animator.Play("Heavy");
        }
        else if (animator.GetInteger("AnimNum") == 4)
        {
            if (oneShotJump)
            {
                oneShotJump = false;
                SoundManager.instance.PlaySound2D("B_Charge");
            }
            animator.Play("Jump");
        }




        if (animator.GetBool("Hitbox") == false)
        {
            hitbox.SetActive(false);
        } else
        {
            hitbox.SetActive(true);
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "HeroHitbox")
        {
            SetCurrentHealth(-25);
        }
    }
    //set boss current health
    public void SetCurrentHealth(int health)
    {
        hp += health;
        if (hp > 1000)
        {
            hp = 1000;
        }
        healthBar.SetHealth(hp);
        if (hp <= 0)
        {
            bTree.enabled = false;
            animator.Play("Defeat");
            SoundManager.instance.PlaySound2D("B_Defeat");
        }
        else
        {
            SoundManager.instance.PlaySound2D("B_Struck");
        }
    }
}
