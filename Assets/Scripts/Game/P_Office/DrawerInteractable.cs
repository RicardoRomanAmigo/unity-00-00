
using System.Collections;
using UnityEngine;
using System;

[RequireComponent(typeof(Collider2D))]
public class DrawerInteractable : MonoBehaviour, IHighlightable, IInteractable
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private DoorInteractable doorInteractable;
    [SerializeField] private TelephoneInteractable telephoneInteractable;
    [SerializeField] private GameObject borderChild;
    [SerializeField] private string Id = string.Empty;
    [SerializeField] private BoxCollider2D boxCollider;
    [SerializeField] private Animator textAnimator;
    [SerializeField] private GameObject openDrawer;
    [SerializeField] private AudioClip openDrawerSfx;
    [SerializeField] private AudioClip closeDrawerSfx;
    [SerializeField] private POptionsController pOptionsController;

    public event Action OnFinishMenuToOptions;
    public event Action OnInteracted;
    

    private void OnEnable()
    {
        if (gameManager) gameManager.OnStartMenu += HandleStartMenu;
        if (pOptionsController) pOptionsController.OnFinishControlsToMenu += HandleBackFromOptions;
        if (doorInteractable) doorInteractable.OnInteracted += HandleOtherInteraction;
        if (telephoneInteractable) telephoneInteractable.OnInteracted += HandleOtherInteraction;
        if (gameManager) gameManager.OnCleanLevel += HandleCleanLevel; 
    }

    private void OnDisable()
    {
        if (gameManager) gameManager.OnStartMenu -= HandleStartMenu;
        if (pOptionsController) pOptionsController.OnFinishControlsToMenu -= HandleBackFromOptions;
        if (doorInteractable) doorInteractable.OnInteracted -= HandleOtherInteraction;
        if (telephoneInteractable) telephoneInteractable.OnInteracted -= HandleOtherInteraction;
        if (gameManager) gameManager.OnCleanLevel -= HandleCleanLevel;
    }

    private void HandleStartMenu()
    {
        boxCollider.enabled = true;
    }

    private void HandleOtherInteraction()
    {
        boxCollider.enabled = false;
    }

    private void HandleCleanLevel()
    {
        Debug.Log("DrawerInteractable: Re-enabling collider on clean level.");
        boxCollider.enabled = true;
    }

    private void HandleBackFromOptions()
    {
        boxCollider.enabled = true;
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

        if (openDrawer.activeSelf == true)
        {
            openDrawer.SetActive(false);
            PlaySound(closeDrawerSfx);
        }
        else
        {
            OnInteracted?.Invoke();
            openDrawer.SetActive(true);
            PlaySound(openDrawerSfx);
            StartCoroutine(GoToOptions());
        }
    }

    private IEnumerator GoToOptions()
    {
        yield return new WaitForSeconds(2f);
        OnFinishMenuToOptions?.Invoke();
    }

    private void PlaySound(AudioClip audio)
    {
        AudioManager.Instance.PlaySfx(audio);
    }
}
