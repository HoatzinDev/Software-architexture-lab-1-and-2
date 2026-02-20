using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[RequireComponent(typeof(Animator))]
public class AnimatorController : MonoBehaviour
{
    animal track;
    Animator animator;
    private void Awake()
    {
        track = GetComponent<animal>();
        track.EatEvent += Eat;
        track.PoopEvent += Poop;
        //track.KickEvent += Kcik;
        animator = GetComponent<Animator>();
    }
    private void Update()
    {
        if (track.distance > 0.5f) 
        {
            animator.SetFloat("WalkSpeed", track.speed);
            if (track is flyer) if (!track.isSlowed) 
                {
                    animator.SetFloat("WalkSpeed", 0);
                    animator.SetFloat("FlySpeed", track.speed);
                }
            

            else
            animator.SetFloat("WalkSpeed", track.speed);


        }
        else
            animator.SetFloat("WalkSpeed", 0);
        animator.speed = track.speed;
    }
    void Eat() { animator.speed = 1; animator.SetTrigger("Eat"); }
    void Poop() { animator.speed = 1; animator.SetTrigger("Poop"); }
    void Kcik() {  }
}
