
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem; 

public class OfficeController : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private LevelController levelController;
    [SerializeField] private ConversationController conversationController;
    [SerializeField] private Camera cam;
    [SerializeField] private float rayDistance = 10f;
    [SerializeField] private LayerMask interactableLayer;

    [SerializeField] private GameObject legs;
    private Animator legsAnimator;

    private IHighlightable currentHighlight;
    private IInteractable currentInteractable;

    AudioClip officeMusic;
    
    public bool IsClient { get; private set; }

    public event Action OnFinishMenuToPlay;

    private void Awake()
    {
        if(legs) legsAnimator = legs.GetComponent<Animator>();
    }

    private void OnEnable()
    {
        if(gameManager) gameManager.OnStartMenu += HandleStartMenu;
        if (levelController) levelController.OnLevelDataLoaded += HandleLoadData;
        conversationController.OnDialogueEnd += HandleDialogueEnd;
    }

    private void OnDisable()
    {
        if (gameManager) gameManager.OnStartMenu -= HandleStartMenu;
        if (levelController) levelController.OnLevelDataLoaded -= HandleLoadData;
        conversationController.OnDialogueEnd -= HandleDialogueEnd;
    }

    private void HandleLoadData(LevelData levelData)
    {
        IsClient = levelData.clientInPerson;
        officeMusic = levelData.officeMusic;
    }


    private void HandleStartMenu()
    {
        if(officeMusic) AudioManager.Instance.PlayMusic(officeMusic);
        Legs(true);
    }

    private void Update()
    {
        if (cam == null || Mouse.current == null)
            return;

        Vector2 screenPos = Mouse.current.position.ReadValue();
        Vector3 worldPos = cam.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, 0f));
        
        Vector2 pos2D = worldPos;


        Collider2D hit = Physics2D.OverlapPoint(pos2D, interactableLayer);


        IHighlightable newHighlight = null;
        IInteractable newInteractable = null;

        if (hit != null)
        {
            hit.TryGetComponent(out newHighlight);
            hit.TryGetComponent(out newInteractable);
        }

        // 3) Actualizar borde solo si cambia de objeto
        if (currentHighlight != newHighlight)
        {
            currentHighlight?.SetHighlighted(false);
            currentHighlight = newHighlight;
            currentHighlight?.SetHighlighted(true);
        }

        currentInteractable = newInteractable;

        // 4) CLICK: solo miras el botón, NO vuelves a mirar posición
        if (Mouse.current.leftButton.wasPressedThisFrame && currentInteractable != null)
        {
            currentInteractable.Interact();
        }
    }

    private void HandleDialogueEnd()
    {
        StartCoroutine(StartLevel());
    }

    private IEnumerator StartLevel()
    {
        yield return new WaitForSeconds(3);
        OnFinishMenuToPlay?.Invoke();
    }

    public void Legs(bool state)
    {
        legsAnimator.SetBool("ShowLegs", state);  
    }

}
