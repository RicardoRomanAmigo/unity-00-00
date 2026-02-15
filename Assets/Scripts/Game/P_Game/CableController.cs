using Unity.VisualScripting;
using UnityEngine;

public class CableController : MonoBehaviour
{
    public CableColorList cableColor;
    [SerializeField] BombController bombController;

    [SerializeField] GameObject cableUncutted;
    [SerializeField] GameObject cableCutted;
    [SerializeField] GameObject cableBorder;
    [SerializeField] Transform onomatopPos;

    [field: SerializeField]public bool IsCutted { get; set; } = false;

    private void Awake()
    {
        if (bombController == null)
            bombController = FindFirstObjectByType<BombController>();
    }

    public void BorderOn(bool isOn)
    {
        if (cableBorder == null && IsCutted == true) return;
        if( bombController.IsCableInSequence(cableColor))
            cableBorder.SetActive(isOn);
    }

    public void CutCable()
    {
        if (IsCutted) return;

        bombController.TryCut(cableColor, cableBorder, cableCutted, cableUncutted, onomatopPos);
    }

    public void ResetCable()
    {
        IsCutted = false;
        if (cableUncutted != null) cableUncutted.SetActive(true);
        if (cableCutted != null) cableCutted.SetActive(false);
    }
}
