using Unity.Behavior;
using UnityEngine;

public class BossDummyScript : MonoBehaviour
{
    public HealthSlide healthBar;
    public int hp = 1000;
    public Animator animator;
    public BehaviorGraphAgent bTree;
    public GameObject hitbox;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (hp <= 0)
        {
            animator.Play("Defeat");
            bTree.enabled = false;
        }
        else if (animator.GetInteger("AnimNum") == 0)
        {
            animator.Play("Idle");
        }
        else if (animator.GetInteger("AnimNum") == 1)
        {
            animator.Play("Walk");
        } 
        else if (animator.GetInteger("AnimNum") == 2)
        {
            animator.Play("Punch");
        }
        else if (animator.GetInteger("AnimNum") == 3)
        {
            animator.Play("Heavy");
        }
        else if (animator.GetInteger("AnimNum") == 4)
        {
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
            SetCurrentHealth(-50);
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
            //gameObject.SetActive(false);
        }
    }
}
