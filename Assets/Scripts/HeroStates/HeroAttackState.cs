using UnityEngine;
using static UnityEngine.Rendering.DebugUI;
// this is attacking. 

public class HeroAttackState : HeroBaseState
{
    //public GameObject hitbox;
    public int animationNo = 0;
    public override void EnterState(HeroStateManager hero, Animator animator)
    {
        Debug.Log("attack");
        animator.Play("Stab");
        hero.trident.SetActive(true);
        hero.bubbleFlask.SetActive(false);
        hero.triCollider.enabled = true;
        //hitbox = GameObject.Instantiate(hero.heroHitboxes[0], new Vector3(hero.transform.position.x, hero.transform.position.y +1f, hero.transform.position.z), hero.transform.rotation);
    }
    public override void UpdateState(HeroStateManager hero, Animator animator)
    {
        if (animator.GetCurrentAnimatorStateInfo(0).length <= animator.GetCurrentAnimatorStateInfo(0).normalizedTime)
        {
            //GameObject.Destroy(hitbox);
            hero.triCollider.enabled = false;
            if (Input.GetKey(hero.attackBtn))
            {
                if (animationNo == 0)
                {
                    animationNo = 1;
                    animator.Play("Slash");
                    hero.triCollider.enabled = true;
                }
                else
                {
                    animationNo = 0;
                    animator.Play("Stab");
                    hero.triCollider.enabled = true;
                }
            }
            else
            {
                hero.SwitchState(hero.idleState);
            }
        }
    }
    public override void OnCollisionEnter(HeroStateManager hero, Animator animator)
    {
        hero.triCollider.enabled = false;
        hero.SwitchState(hero.damagedState);
    }
}
