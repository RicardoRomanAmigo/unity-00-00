using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class TelephoneInteractable : MonoBehaviour, IHighlightable, IInteractable
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private OfficeController officeController;
    [SerializeField] private POptionsController pOptionsController;
    [SerializeField] private DoorInteractable doorInteractable;
    [SerializeField] private DrawerInteractable drawerInteractable;
    [SerializeField] private ConversationController conversationController;
    [SerializeField] private GameObject borderChild;
    [SerializeField] private string Id = string.Empty;
    [SerializeField] private BoxCollider2D boxCollider;
    [SerializeField] private GameObject speaker;
    [SerializeField] private GameObject cable;
    [SerializeField] private Animator textAnimator;
    [SerializeField] private Animator ringAnimator;
    [SerializeField] private AudioClip ringSfx;
    [SerializeField] private int ringsNum = 4;
    [SerializeField] private float shakeOnTime = 1.5f;
    [SerializeField] private float shakeOffTime = 1.5f;

    [SerializeField] private GameObject[] ringOnoms;

    private Coroutine ringCoroutine;

    private bool ringing = false;

    public event Action OnInteracted;

//Player Bubble
//Texto Player ? y luego OK
//Level NPCText - del Nivel actal
    private void OnEnable()
    {
        if (gameManager) gameManager.OnStartMenu += HandleStartMenu;
        if (doorInteractable) doorInteractable.OnInteracted += HandleOtherInteraction;
        if (drawerInteractable) drawerInteractable.OnInteracted += HandleOtherInteraction;
        if (pOptionsController) pOptionsController.OnFinishControlsToMenu += HandleBackFromOptions;
        if (conversationController) conversationController.OnDialogueEnd += HandleDialogueEnd;
        if (gameManager) gameManager.OnCleanLevel += HandleStartMenu;
    }

    private void OnDisable()
    {
        if (gameManager) gameManager.OnStartMenu -= HandleStartMenu;
        if (doorInteractable) doorInteractable.OnInteracted -= HandleOtherInteraction;
        if (drawerInteractable) drawerInteractable.OnInteracted -= HandleOtherInteraction;
        if (pOptionsController) pOptionsController.OnFinishControlsToMenu -= HandleBackFromOptions;
        if (conversationController) conversationController.OnDialogueEnd -= HandleDialogueEnd;
        if (gameManager) gameManager.OnCleanLevel -= HandleStartMenu;
    }

    private void HandleStartMenu()
    {
        if(boxCollider) boxCollider.enabled = true;
    }

    private void HandleOtherInteraction()
    {
        boxCollider.enabled = false;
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

        if(textAnimator != null) textAnimator.SetBool("LettersIn", value);
    }
    public void Interact()
    {

        OnInteracted?.Invoke();

        SetHighlighted(false);
        boxCollider.enabled = false;
        if (!officeController.IsClient)
        {
            StartCoroutine("StartCall");
            StartCoroutine(conversationController.StartDialogue(false));
        }
        else
        {
            StartCoroutine(conversationController.StartDialogue(true));
        }
        
    }

    IEnumerator StartCall()
    {
        yield return new WaitForSeconds(2f);
        TelephoneRing();
        yield return new WaitForSeconds(9f);
        speaker.SetActive(false);
        cable.SetActive(true);
        //BublePlayer - solo ? y luego OK
        //BucleNPC 
        //Texto + Sonido
        
        //Fin conversacion
        //yield return new WaitForSeconds(10f);
        //cable.SetActive(false);
        //speaker.SetActive(true);
        //Evento Manager carga nuevo nivel.
    }

    private void HandleDialogueEnd()
    {
        StartCoroutine(EndSpeaker());
    }

    IEnumerator EndSpeaker()
    {
        yield return new WaitForSeconds(1f);
        cable.SetActive(false);
        speaker.SetActive(true);
    }

    private void TelephoneRing()
    {

        if (ringCoroutine != null) StopCoroutine(ringCoroutine);

        ringCoroutine = StartCoroutine(TelephoneRingCo());
    }

    private IEnumerator TelephoneRingCo()
    {
        for (int i = 0; i < ringsNum; i++)
        {
            ringAnimator.SetBool("Ringing", true);
            if(ringSfx != null) AudioManager.Instance.PlaySfx(ringSfx);

            var currentOnom = ringOnoms[UnityEngine.Random.Range(0, ringOnoms.Length)];
            if (currentOnom != null) currentOnom.SetActive(true);

            yield return new WaitForSeconds(shakeOnTime);

            ringAnimator.SetBool("Ringing", false);
            currentOnom.SetActive(false);

            if(i < ringsNum -1) yield return new WaitForSeconds(shakeOffTime);
        }

        ringCoroutine = null;
    }

}
