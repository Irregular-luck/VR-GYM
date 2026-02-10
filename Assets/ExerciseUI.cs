using UnityEngine;

public class ExerciseUI : MonoBehaviour
{
    public Animator animator;

    public void PlayCircleCrunch()
    {
        animator.SetTrigger("CircleCrunch");
    }

    public void PlayBoxing()
    {
        animator.SetTrigger("Boxing");
    }

    public void PlayPushUp()
    {
        animator.SetTrigger("PushUp");
    }
    public void PlayBurpee()
    {
        animator.SetTrigger("Burpee");
    }
}
