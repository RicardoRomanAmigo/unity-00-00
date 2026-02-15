using UnityEngine;
using System.Collections;
using System;

[RequireComponent(typeof(Collider2D))]
public class DoorInteractable : MonoBehaviour, IHighlightable, IInteractable
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private POptionsController pOptionsController;
    [SerializeField] private DrawerInteractable drawerInteractable;
    [SerializeField] private TelephoneInteractable telephoneInteractable;
    [SerializeField] private GameObject borderChild;
    [SerializeField] private string Id = string.Empty;
    [SerializeField] private BoxCollider2D boxCollider;
    [SerializeField] private Animator textAnimator;
    [SerializeField] private AudioClip clickSfx;

    public event Action OnInteracted;
    
    private void OnEnable()
    {
        if (gameManager) gameManager.OnStartMenu += HandleStartMenu;
        if (drawerInteractable) drawerInteractable.OnInteracted += HandleOtherInteraction;
        if (telephoneInteractable) telephoneInteractable.OnInteracted += HandleOtherInteraction;
        if (pOptionsController) pOptionsController.OnFinishControlsToMenu += HandleBackFromOptions;
        if (gameManager) gameManager.OnCleanLevel += HandleCleanLevel;

    }

    private void OnDisable()
    {
        if (gameManager) gameManager.OnStartMenu -= HandleStartMenu;
        if (drawerInteractable) drawerInteractable.OnInteracted -= HandleOtherInteraction;
        if (telephoneInteractable) telephoneInteractable.OnInteracted -= HandleOtherInteraction;
        if (pOptionsController) pOptionsController.OnFinishControlsToMenu -= HandleBackFromOptions;
        if (gameManager) gameManager.OnCleanLevel -= HandleCleanLevel;
    }

    private void HandleStartMenu()
    {
        boxCollider.enabled = true;
    }

    private void HandleBackFromOptions()
    {
        boxCollider.enabled = true;
    }

    private void HandleCleanLevel()
    {
        Debug.Log("DoorInteractable: Re-enabling collider on clean level.");
        boxCollider.enabled = true;
    }

    private void HandleOtherInteraction()
    {
        boxCollider.enabled = false;
    }

    public void SetHighlighted(bool value)
    {
        if (borderChild != null)
        {
            borderChild.SetActive(value);
        }

        if (textAnimator != null) textAnimator.SetBool("LettersIn", value);
    }

    public void Interact()
    {
        OnInteracted?.Invoke();
        StartCoroutine(QuitGame());
    }

    private IEnumerator QuitGame()
    {
        AudioManager.Instance.PlaySfx(clickSfx);
        yield return new WaitForSeconds(2f);
        Application.Quit();
    }
}
