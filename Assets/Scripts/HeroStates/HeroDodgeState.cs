using UnityEngine;
// this is dodging attacks. You are generally invulnerable in this state.

public class HeroDodgeState : HeroBaseState
{
    float left = 0.0f;
    float right = 0.0f;
    float forward = 0.0f;
    float back = 0.0f;
    public override void EnterState(HeroStateManager hero, Animator animator)
    {
        Debug.Log("dodge");
        animator.Play("Dodge");
        left = 0.0f;
        right = 0.0f;
        forward = 0.0f;
        back = 0.0f;
        if (Input.GetKey(hero.leftBtn))
        {
            left = 1.0f;
        }
        if (Input.GetKey(hero.rightBtn))
        {
            right = -1.0f;
        }
        if (Input.GetKey(hero.backBtn))
        {
            back = 1.0f;
        }
        if (Input.GetKey(hero.forwardBtn))
        {
            forward = -1.0f;
        }
        SoundManager.instance.PlaySound2D("H_Swim");
    }
    public override void UpdateState(HeroStateManager hero, Animator animator)
    {
        hero.MovePlayer(left, right, forward, back, hero.dodgeSpeed);
        if (animator.GetCurrentAnimatorStateInfo(0).length <= animator.GetCurrentAnimatorStateInfo(0).normalizedTime)
        {
            hero.SwitchState(hero.idleState);
        }
    }
    public override void OnCollisionEnter(HeroStateManager hero, Animator animator)
    {

    }
}
