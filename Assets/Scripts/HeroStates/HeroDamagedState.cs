using UnityEngine;
// this is taking damage. Maybe a state where you ragdoll and fall on the floor.

public class HeroDamagedState : HeroBaseState
{
    public override void EnterState(HeroStateManager hero, Animator animator)
    {
        hero.CollCode();
        SoundManager.instance.PlaySound2D("P_Hit");
    }
    public override void UpdateState(HeroStateManager hero, Animator animator)
    {
        if (Input.GetKey(hero.debugFuckYouBtn))
        {
            hero.SwitchState(hero.idleState);
        }
    }
    public override void OnCollisionEnter(HeroStateManager hero, Animator animator)
    {
    }
}
