using System;
using System.Collections;
using TMPro;
using Unity.Cinemachine;
using UnityEngine;

public class VignetteController_Level1_3 : MonoBehaviour, IVignetteController
{
    [SerializeField] GameManager gameManager;
    [SerializeField] LevelController levelController;
    [SerializeField] ClueController clueController;
    [SerializeField] CableCutterController cableCutterController;
    [SerializeField] EnemyDialogueController enemyDialogueController;
    [SerializeField] VignetteController_DefeatLvl1 defeatLvl1Controller;
    [SerializeField] CineCameraController cineCameraController;
    [SerializeField] DropAnimController dropAnimController;

    [SerializeField] CinemachineCamera levelCamera;
    [SerializeField] CinemachineCamera officeCamera;
    [SerializeField] CinemachineCamera levelVictoryCamera;
    [SerializeField] CinemachineCamera levelDefeatCamera;

    [SerializeField] private string officeCameraId = "Office";
    [SerializeField] private string levelCameraId = "Level";
    [SerializeField] private string levelVictoryCameraId = "Victory";
    [SerializeField] private string levelDefeatCameraId = "Defeat";

    [SerializeField] private Transform bombAnchor;
    public Transform BombAnchor => bombAnchor;
    public CinemachineCamera OfficeCamera => officeCamera;
    public CinemachineCamera LevelCamera => levelCamera;
    public CinemachineCamera LevelVictoryCamera => levelVictoryCamera;
    public CinemachineCamera LevelDefeatCamera => levelDefeatCamera;

    [SerializeField] GameObject bubble;
    [SerializeField] TextMeshProUGUI clueTextGO;

    [SerializeField] GameObject enemyBubble;
    [SerializeField] TextMeshProUGUI enemyTextGO;

    public TextMeshProUGUI ClueTextGO => clueTextGO;
    public TextMeshProUGUI EnemyTextGO => enemyTextGO;

    [SerializeField] GameObject mistakeBubble;
    [SerializeField] GameObject cutOnomatop;

    [Header("Cutter")]
    [SerializeField] Transform cutterPos;
    public Transform CutterPos => cutterPos;
    
    [SerializeField] GameObject enemy;
    [SerializeField] Animator enemyAnim;
    [SerializeField] GameObject enemyDefeat;
    [SerializeField] GameObject enemyArrested;

    [SerializeField] GameObject explossionOnom;
    [SerializeField] GameObject explossionBase;
    [SerializeField] Animator explossionAnim;
    [SerializeField] AudioClip explossionSound;
    [SerializeField] AudioClip notificationSound;
    [SerializeField] AudioClip defussionSound;
    [SerializeField] AudioClip victoryMusic;
    [SerializeField] AudioClip enemySpeach;

    [SerializeField] ParticleSystem bigConfetti;
    [SerializeField] ParticleSystem smallConfetti;

    private AudioClip levelMusic;
    private AudioClip levelIntroVoice;
    private AudioClip levelClueVoice;
    private AudioClip sectionVictoryMusic;

    //medio de comunicacion (telefono) en metodo en clueController animacion
    //Bubble en metodo en clueController
    public event Action OnStepFinished;
    public event Action OnReadyToPlay;
    public event Action OnGameDefeat;
    public event Action OnNextLevelSection;
    public event Action OnNextLevel;
    public event Action OnGameVictory;

    private bool lastLevelSection = false;
    private bool lastLevel = false;
    public bool LastLevel => lastLevel;
    public bool LastLevelSection => lastLevelSection;

    private void OnEnable()
    {
        if (levelController != null) levelController.OnLevelDataLoaded += HandleLevelDataLoaded;
        
    }

    private void OnDisable()
    {
        if (levelController != null) levelController.OnLevelDataLoaded -= HandleLevelDataLoaded;
    }

    private void AddLevelCameras()
    {
        cineCameraController.RegisterCam(levelCameraId, levelCamera);
        cineCameraController.RegisterCam(levelVictoryCameraId, levelVictoryCamera);
        cineCameraController.RegisterCam(levelDefeatCameraId, levelDefeatCamera);
    }

    private void HandleLevelDataLoaded(LevelData levelData)
    {
        if (levelData == null) return;
        if (levelData.levelName != "Lvl1_3") return;
        Debug.Log("**********LevelData loaded in Level1_3 VignetteController");
        if  (levelData.isLastLevelSection) lastLevelSection = true;
        if  (levelData.isLastLevel) lastLevel = true;

        if (levelData.victorySectionMusic != null) sectionVictoryMusic = levelData.victorySectionMusic;
        
        AddLevelCameras();
    }
    #region STEPS
    public void ExecuteStep(string stepId)
    {
        switch (stepId)
        {
            case "ShowInfoCharGO":
                StartCoroutine(ShowInfoGO());
                break;
            case "OpenBubble":
                StartCoroutine(OpenBubble());
                break;
            case "IntroAction":
                StartCoroutine(IntroAction());
                break;
            case "ClueAction":
                StartCoroutine(ClueAction());
                break;
            default:
                Debug.LogWarning($"Step '{stepId}' no reconocido en Level");
                OnStepFinished?.Invoke();
                break;
        }
    }
    #endregion

    IEnumerator ShowInfoGO()
    {
        yield return new WaitForSeconds(2f);
        enemyAnim.SetBool("IsVisible", true);
        yield return new WaitForSeconds(1f);
        OnStepFinished?.Invoke();
    }

    IEnumerator OpenBubble()
    {
        if(ClueTextGO) ClueTextGO.text = "";
        clueController.StartCoroutine(clueController.ManageBubble(true, bubble));
        yield return new WaitForSeconds(1f); 
        OnStepFinished?.Invoke();
    }

    IEnumerator IntroAction()
    {
        clueController.StartCoroutine(clueController.Introducing(enemy));
        yield return new WaitForSeconds(22f); // Simular duración de la acción
        OnStepFinished?.Invoke();
    }

    IEnumerator ClueAction()
    {
        clueController.StartCoroutine(clueController.GivetheClue(enemy));
        yield return new WaitForSeconds(24f); // Simular duración de la acción
        OnStepFinished?.Invoke();
    }

    public IEnumerator MistakeBubble()
    {
        mistakeBubble.SetActive(true);
        yield return new WaitForSeconds(2);
        mistakeBubble.SetActive(false);
    }

    public IEnumerator CutOnomatop(Vector3 pos)
    {
        Debug.Log("zap" + pos);
        cutOnomatop.transform.position = pos;
        cutOnomatop.SetActive(true);
        yield return new WaitForSeconds(1);
        cutOnomatop.SetActive(false);
    }

    public IEnumerator Defussion()
    {
        bubble.SetActive(false);
        AudioManager.Instance.PlaySfx(notificationSound);
        yield return new WaitForSecondsRealtime(1f);
        AudioManager.Instance.PlaySfx(defussionSound);
        enemyAnim.SetBool("IsVisible", false);
        yield return new WaitForSecondsRealtime(1f);
        enemyDefeat.GetComponent<Animator>().SetBool("IsVisible", true);
        yield return new WaitForSecondsRealtime(3f);
        
        enemyDialogueController.ManageBubble(true, enemyBubble);
        enemyDialogueController.EnemyTalking();
        yield return new WaitForSecondsRealtime(20f);
        
        enemyDialogueController.ManageBubble(false, enemyBubble);
        enemyDefeat.GetComponent<Animator>().SetBool("IsVisible", false);
        yield return new WaitForSecondsRealtime(4f);
        enemyArrested.GetComponent<Animator>().SetBool("IsVisible", true);
        yield return new WaitForSecondsRealtime(7f);

        if (lastLevelSection)
        {
            if (lastLevel)
            {
                Debug.Log("Es la fase final y el nivel final:" + lastLevelSection);
                OnGameVictory?.Invoke();
            }
            else
            {
                Debug.Log("Es la fase final pero no el nivel final:" + lastLevelSection);
                StartCoroutine(HandleLastLevelSection());
            }   
        }
        else
        {
            Debug.Log("No es la fase final ni el nivel final");
            StartCoroutine(HandleNextLevelSection());
        }
    }

    IEnumerator HandleLastLevelSection()
    {
        AudioManager.Instance.PlayMusic(victoryMusic);
        bigConfetti.Play();
        smallConfetti.Play();
        yield return new WaitForSecondsRealtime(10f);
        AudioManager.Instance.StopMusic();

        OnNextLevel?.Invoke();
    }

    IEnumerator HandleNextLevelSection()
    {
        AudioManager.Instance.PlayMusic(sectionVictoryMusic);
        yield return new WaitForSecondsRealtime(5f);
        AudioManager.Instance.StopMusic();

        OnNextLevelSection?.Invoke();
    }

    public IEnumerator ExplossionOn()
    {
        bubble.SetActive(false);
        AudioManager.Instance.PlaySfx(explossionSound);
        explossionBase.SetActive(true);
        explossionOnom.SetActive(true);
        explossionAnim.SetBool("Explossion", true);
        yield return new WaitForSeconds(4f);
        defeatLvl1Controller.Rain(true);
        defeatLvl1Controller.PlayDefeatMusic();
        yield return new WaitForSeconds(2f);
        explossionBase.SetActive(false);
        explossionOnom.SetActive(false);
        explossionAnim.SetBool("Explossion", false);
    }

    public void StartActionGameOver()
    {
        OnGameDefeat?.Invoke();
    }

}
