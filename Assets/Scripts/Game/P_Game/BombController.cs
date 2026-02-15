using System.Collections.Generic;
using System;
using UnityEngine;
using System.Collections;

public class BombController : MonoBehaviour
{
    [System.Serializable] public struct CableEntry
    {
        public CableColorList color;
        public GameObject cableGameObject;
    }
    [SerializeField] List<CableEntry> cables = new();
    Dictionary<CableColorList, GameObject> map;

    [SerializeField] private int bombLevel;

    [SerializeField] GameManager gameManager;
    [SerializeField] LevelController levelController;
    [SerializeField] TimerController timerController;
    [SerializeField] CableCutterController cableCutterController;
    [SerializeField] AudioClip explosionSound;
    [SerializeField] AudioClip defuseSound;
    [SerializeField] AudioClip rightCut;
    [SerializeField] AudioClip wrongCut;
    [SerializeField] AudioClip lastChance;

    

    //Right cable order for defusing the bomb
    CableColorList[] correctCableSequence;
    int nextIndexToCut = 0;
    public int mistakesMade = 0;
    public int allowedMistakes = 0;

    public event Action OnDefuseBomb;
    public event Action OnMistakeMade;
    public event Action OnExplossion;

    private GameObject currentCable;
    private GameObject currentCuttedCable;
    private GameObject currentCableBorder;
    


    private IVignetteController currentVignetteController;

    void Awake()
    {
        if (gameManager == null)
            gameManager = FindFirstObjectByType<GameManager>();

        if (levelController == null)
            levelController = FindFirstObjectByType<LevelController>();

        if (timerController == null)
            timerController = GetComponentInChildren<TimerController>();

        if (cableCutterController == null)
            cableCutterController = FindAnyObjectByType<CableCutterController>();

        map = new Dictionary<CableColorList, GameObject>(cables.Count);
        foreach (var e in cables)
        {
            if (!map.ContainsKey(e.color))
                map.Add(e.color, e.cableGameObject);
            else
                Debug.LogWarning($"Color duplicado en 'cables': {e.color}", this);
        }
    }

    private void OnEnable()
    {
        levelController.OnLevelDataLoaded += HandleLevelDataLoaded;
        timerController.OnTimerFinished += HandleOnTimerFinished;
        gameManager.OnGameOver += HandleGameOver;
        gameManager.OnCleanLevel += HandleGameOver;
    }
    private void OnDisable()
    {
        levelController.OnLevelDataLoaded -= HandleLevelDataLoaded;    
        timerController.OnTimerFinished -= HandleOnTimerFinished;
        gameManager.OnGameOver -= HandleGameOver;
        gameManager.OnCleanLevel -= HandleGameOver;
    }

    private void HandleOnTimerFinished()
    {
        StartCoroutine(Explossion());
    }


    private void HandleLevelDataLoaded(LevelData levelData)
    {
        if (gameManager.CurrentVigneteController != null) currentVignetteController = gameManager.CurrentVigneteController;
        correctCableSequence = levelData?.cutSequence;
        nextIndexToCut = 0;
        allowedMistakes = levelData != null ? levelData.allowedMistakes : 0;

        //Activo solo los cables necesarios
        foreach (var kv in map)
            if (kv.Value != null) kv.Value.SetActive(false);

        if (correctCableSequence != null)
        {
            foreach(var cableColor in correctCableSequence)
            {
                if(map.TryGetValue(cableColor, out GameObject cableGameObject))
                {
                    cableGameObject.SetActive(true);
                }
            }
        }
    }

    public bool IsCableInSequence(CableColorList color)
    {
        if (correctCableSequence == null) return false;
        for (int i = 0; i < correctCableSequence.Length; i++)
        {
            if (correctCableSequence[i] == color) 
                return true;
        }
        return false;
    }

    public void TryCut(CableColorList chosen, GameObject cableBorder, GameObject cableCut, GameObject cable, Transform onoPos)
    {
        if(cable!= null) currentCable = cable;
        if(cableCut != null) currentCuttedCable = cableCut;
        if(cableBorder != null) currentCableBorder = cableBorder;
        
        if (correctCableSequence == null || nextIndexToCut >= correctCableSequence.Length) return;

        bool correctCut = (chosen == correctCableSequence[nextIndexToCut]);
        if (correctCut)
        {
            currentCableBorder.SetActive(false);
            currentCable.SetActive(false);
            
            if (currentVignetteController != null) StartCoroutine(currentVignetteController.CutOnomatop(onoPos.position));

            currentCuttedCable.SetActive(true);

            SetCableAsCutted();

            nextIndexToCut++;
            if(nextIndexToCut >= correctCableSequence.Length)
            {
                //Defused
                StartCoroutine(DefuseBomb());
                //AudioManager.Instance.PlaySfx(rightCut,1f);
            }
        }
        else
        {
            if(++mistakesMade >= allowedMistakes)
            {
                //Stop cutter 
                if(cableCutterController) cableCutterController.InGame = false;
                //Explode
                StartCoroutine(Explossion());
            }
            else
            {
                //Mistake made
                if (currentVignetteController != null) StartCoroutine(currentVignetteController.MistakeBubble());
                //mistakesMade++;
                if(mistakesMade == allowedMistakes -1 && lastChance != null)
                {
                    AudioManager.Instance.PlaySfx(lastChance, 1f);
                }
                else
                {
                    AudioManager.Instance.PlaySfx(wrongCut, 1f);
                }
                   
                OnMistakeMade?.Invoke();
            }  
        }
    }

    

    private void SetCableAsCutted()
    {
        
        currentCuttedCable.GetComponentInParent<CableController>().IsCutted = true;  
    }

    IEnumerator Explossion()
    {
        Debug.Log("lanzo Explossion en bombcontroller");
        AudioManager.Instance.StopMusic();
        Debug.Log(timerController);
        timerController.IsTimerRunning = false;
        if (wrongCut) AudioManager.Instance.PlaySfx(wrongCut);
        yield return new WaitForSecondsRealtime(3f);
        if (currentVignetteController != null) StartCoroutine(currentVignetteController.ExplossionOn());
        yield return new WaitForSeconds(3f);
        Debug.Log("lanzo OnExplossion en bombcontroller");
        OnExplossion?.Invoke();
    }

    private void HandleGameOver()
    {
        Debug.Log("lanzo HandleGameOver en bombcontroller");
        //Desactivo todos los cables
        foreach (var cableEntry in cables)
        {
            cableEntry.cableGameObject.SetActive(false);
        }

        StartCoroutine(DeleteBomb());
    }

    IEnumerator DeleteBomb()
    {
        Debug.Log("lanzo DeleteBomb en bombcontroller");
        yield return new WaitForSecondsRealtime(3f);
        
        Destroy(this.gameObject);
    }

    IEnumerator DefuseBomb()
    {
        timerController.IsTimerRunning = false;
        AudioManager.Instance.StopMusic();
        if (currentVignetteController != null) StartCoroutine(currentVignetteController.Defussion());

        if (!currentVignetteController.LastLevel)
        {
            yield return new WaitForSecondsRealtime(14f);
            
            OnDefuseBomb?.Invoke();
        }
        
    }
}
