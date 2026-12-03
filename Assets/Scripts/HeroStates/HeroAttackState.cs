using UnityEngine;
using static UnityEngine.Rendering.DebugUI;
// this is attacking. 

public class HeroAttackState : HeroBaseState
{
    public GameObject hitbox;
    public override void EnterState(HeroStateManager hero, Animator animator)
    {
        Debug.Log("attack");
        animator.Play("Stab");
        hitbox = GameObject.Instantiate(hero.heroHitboxes[0], new Vector3(hero.transform.position.x, hero.transform.position.y +1f, hero.transform.position.z), hero.transform.rotation);
    }
    public override void UpdateState(HeroStateManager hero, Animator animator)
    {
        if (animator.GetCurrentAnimatorStateInfo(0).length <= animator.GetCurrentAnimatorStateInfo(0).normalizedTime)
        {
            GameObject.Destroy(hitbox);
            hero.SwitchState(hero.idleState);
        }
    }
    public override void OnCollisionEnter(HeroStateManager hero, Animator animator)
    {

    }
}
