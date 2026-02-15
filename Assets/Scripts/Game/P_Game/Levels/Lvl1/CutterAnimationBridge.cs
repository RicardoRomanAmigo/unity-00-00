using UnityEngine;

public class CutterAnimationBridge : MonoBehaviour
{
    [SerializeField] CableCutterController cutterController;

    private void Awake()
    {
        if (cutterController == null) cutterController = GetComponentInParent<CableCutterController>();
    }
    public void StartCutting()
    {
        cutterController.StartCut();
    }

    public void CutEnd()
    {
        cutterController.CutEnd();
    }

}
