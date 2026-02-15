using UnityEngine;

public class CutterInstance : MonoBehaviour
{
    [SerializeField] private Transform tip;
    [SerializeField] private Animator animator;

    private CableCutterController cutterController;

    public void AsignControll(CableCutterController controller)
    {
        this.cutterController = controller;
    }

    public Transform Tip => tip;
    public Animator Animator => animator;

    public void StartCutting()
    {
        cutterController.StartCut();
    }

    public void CutEnd()
    {
        cutterController.CutEnd();
    }

}
