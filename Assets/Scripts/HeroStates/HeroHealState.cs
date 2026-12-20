using UnityEngine;
// this is dodging attacks. You are generally invulnerable in this state.

public class HeroHealState : HeroBaseState
{
    public override void EnterState(HeroStateManager hero, Animator animator)
    {
        Debug.Log("heal");
        animator.Play("Parry");
        hero.trident.SetActive(false);
        hero.bubbleFlask.SetActive(true);
        SoundManager.instance.PlaySound2D("H_Heals");
    }
    public override void UpdateState(HeroStateManager hero, Animator animator)
    {
        if (animator.GetCurrentAnimatorStateInfo(0).length <= animator.GetCurrentAnimatorStateInfo(0).normalizedTime)
        {
            hero.SetCurrentHealth(hero.healing);
            if (hero.healing > 10)
            {
                hero.healing -= 5;
            }
            hero.SwitchState(hero.idleState);
        }
    }
    public override void OnCollisionEnter(HeroStateManager hero, Animator animator)
    {
        hero.SwitchState(hero.damagedState);
    }
}