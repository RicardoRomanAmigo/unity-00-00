using UnityEngine;

public class DropAnimController : MonoBehaviour
{
    [SerializeField] private Animator dropAnimator;
    
    public void Drops(bool isDropping)
    {
        dropAnimator.SetBool("Dropping", isDropping);
    }

}
