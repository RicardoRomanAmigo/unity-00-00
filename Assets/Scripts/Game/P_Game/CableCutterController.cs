using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;



public class CableCutterController : MonoBehaviour
{
    [SerializeField] GameManager gameManager;
    [SerializeField] BombController bombController;
    [SerializeField] LevelController levelController;
    
    [SerializeField] LayerMask cableLayer;
    
    [SerializeField] float hitRadius = 0.08f;

    [SerializeField] AudioClip cutSfx;
    private GameObject currentCutter;
    private GameObject currentCutterTip;
    private GameObject currentCutterShadow;
    private Transform currentCutterPos;
    private Transform currentCutterShadowPos;
    private Animator currentCutterAnim;

    private LevelData currentLevelData;

    private CableController hoveredCable;

    public bool InGame { get; set; } 
    bool isCutting = false;

    private void OnEnable()
    {
        levelController.OnLevelDataLoaded += HandleLevelDataLoaded;
        gameManager.OnStartGame += HandleStartGame;
        gameManager.OnDefeated += HandleFinishVignette;
        
        gameManager.OnCleanLevel += HandleFinishVignette;
    }
        
    private void OnDisable()
    {
        levelController.OnLevelDataLoaded -= HandleLevelDataLoaded;
        gameManager.OnStartGame -= HandleStartGame;
        gameManager.OnDefeated -= HandleFinishVignette;
        
        gameManager.OnCleanLevel -= HandleFinishVignette;
    }

    private void HandleLevelDataLoaded(LevelData levelData)
    {
        if (levelData == null) return;

        currentLevelData = levelData;

        currentCutterPos = gameManager.CurrentVigneteController.CutterPos;
        currentCutterShadowPos = gameManager.CurrentVigneteController.CutterPos;

       
        LocateCutter(levelData.cutterPref);
        LocateCutterShadow(levelData.cutterShadowPref);
    }

    private void HandleStartGame()
    {
        if (currentLevelData == null)
        {
            
            return;
        }

        Cursor.visible = false;
        InGame = true;
        currentCutter.transform.SetParent(transform, worldPositionStays: true);
        currentCutter.transform.localPosition = Vector3.zero;
        currentCutterShadow.SetActive(false);
    }

    private void Update()
    {
        if (!InGame) return;
        if (Mouse.current == null) return;

        Vector2 screenPos = Mouse.current.position.ReadValue();
        Vector3 world = Camera.main.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, 0f));
        world.z = 0f;
        transform.position = world;

        UpdateCableHoverBorder();

        //Accion de cortar el cable con el input system
        if (Mouse.current.leftButton.wasPressedThisFrame && !PointerOverUI())
        {
            
            TryCutAtTip();
        }
    }

    private void UpdateCableHoverBorder()
    {
        // Si el raton esta sobre ui, no hacer nada
        if (PointerOverUI())
        {
            SetHoveredCable(null);
            return;
        }

        if (currentCutterTip == null)
        {
            SetHoveredCable(null);
            return;
        }

        Collider2D hit = Physics2D.OverlapCircle(currentCutterTip.transform.position, hitRadius, cableLayer);

        CableController cable = null;
        if (hit != null)
            cable = hit.GetComponentInParent<CableController>() ?? hit.GetComponent<CableController>();

        
            SetHoveredCable(cable);
    }

    private void SetHoveredCable(CableController newCable)
    {
        if (hoveredCable == newCable) return; // no ha cambiado, no hagas nada

        if (hoveredCable != null)
            hoveredCable.BorderOn(false);

        hoveredCable = newCable;

        if (hoveredCable != null && hoveredCable.IsCutted == false)
            hoveredCable.BorderOn(true);
    }

    

    public void LocateCutter(GameObject cutter)
    {

        if (cutter == null || currentCutterPos == null)
        {
            
            return;
        }
        currentCutter = Instantiate(cutter, currentCutterPos.transform.position, Quaternion.identity, currentCutterPos);

        var cutterInstance = currentCutter.GetComponent<CutterInstance>(); 

        if (cutterInstance != null)
        {
            cutterInstance.AsignControll(this); //Asigno controlador para puente anim
            currentCutterTip = cutterInstance.Tip.gameObject;
            currentCutterAnim = cutterInstance.Animator;
        }
    }

    public void LocateCutterShadow(GameObject shadow)
    {
        if (shadow == null || currentCutterShadowPos == null)
        {
            
            return;
        }
        currentCutterShadow = Instantiate(shadow, currentCutterPos.transform.position, Quaternion.identity, currentCutterPos);
    }

    public void StartCut()
    {
        isCutting = true;  
    }

    public void CutEnd()
    {    
        isCutting = false;
    }

    bool PointerOverUI()
    {
        return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
    }

    private void TryCutAtTip()
    {
        
        Collider2D hit = Physics2D.OverlapCircle(currentCutterTip.transform.position, hitRadius, cableLayer);
        if (hit == null)
        {
            
            return;
        }
        
        var cableCtrl = hit.GetComponentInParent<CableController>() ?? hit.GetComponent<CableController>();
        if (cableCtrl == null) return;

        if (currentCutterAnim != null && !isCutting)
        {
            if (cutSfx) AudioManager.Instance.PlaySfx(cutSfx);
            currentCutterAnim.SetTrigger("Cut");
        }
        
        cableCtrl.CutCable();
    }

    private void HandleFinishVignette()
    {
        
        if (!isCutting)
        {
            Cursor.visible = true;
            InGame = false;
            currentCutter.transform.position = gameManager.CurrentVigneteController.CutterPos.position;
            currentCutterShadow.SetActive(true);
        }

        StartCoroutine(DestroyCutter());
    }
    private IEnumerator DestroyCutter()
    {
        Debug.Log("lanzo DestroyCutter en cuttercontroller");
        // Capturamos lo que había en ese momento
        var cutterToDestroy = currentCutter;
        var shadowToDestroy = currentCutterShadow;

        yield return new WaitForSeconds(1f);

        if (cutterToDestroy != null)
        {
            Destroy(cutterToDestroy);
            // Solo limpiamos el campo si sigue apuntando al mismo objeto
            if (currentCutter == cutterToDestroy)
                currentCutter = null;
        }

        if (shadowToDestroy != null)
        {
            Destroy(shadowToDestroy);
            if (currentCutterShadow == shadowToDestroy)
                currentCutterShadow = null;
        }

    }
}
