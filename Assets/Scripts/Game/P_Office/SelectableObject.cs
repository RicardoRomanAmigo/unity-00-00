
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class SelectableObject : MonoBehaviour, IHighlightable
{
    [SerializeField] private GameObject borderChild;
    [SerializeField] private string Id = string.Empty;

    public void SetHighlighted(bool value)
    {
        if (borderChild != null)
        {
            borderChild.SetActive(value);
        }
    }
}
