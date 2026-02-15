using System;
using System.Collections;
using TMPro;
using Unity.Cinemachine;
using UnityEngine;

public class VignetteController_Level1_2 : MonoBehaviour, IVignetteController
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

    [SerializeField] GameObject introCharPanel;
    [SerializeField] Animator introCharAnimator;

    [SerializeField] GameObject communicationGO;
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
    public bool LastLevelSection => lastLevelSection;
    public bool LastLevel => lastLevel;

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
        if (levelData.levelName != "LevelData1_2") return;
        Debug.Log("**********LevelData loaded in Level1_2 VignetteController");
        if  (levelData.isLastLevelSection) lastLevelSection = true;
        if (levelData.victorySectionMusic != null) sectionVictoryMusic = levelData.victorySectionMusic;
        if (levelData.isLastLevel) lastLevel = true;

        AddLevelCameras();
    }
    #region STEPS
    public void ExecuteStep(string stepId)
    {
        switch (stepId)
        {
            case "ShowInfoCharGO":
                DropsAnimation(true);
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

    private void DropsAnimation(bool isDropping)
    {
        dropAnimController.Drops(isDropping);
    }

    IEnumerator ShowInfoGO()
    {
        yield return new WaitForSeconds(2f);
        introCharPanel.SetActive(true);
        introCharAnimator.SetBool("InfoIn", true);
        // Esperar a que termine la animación (suponiendo que dura 2 segundos)
        yield return new WaitForSeconds(1f);
        OnStepFinished?.Invoke();
    }

    IEnumerator OpenBubble()
    {
        clueController.StartCoroutine(clueController.ManageBubble(true, bubble));
        yield return new WaitForSeconds(1f); // Simular tiempo de apertura
        OnStepFinished?.Invoke();
    }

    IEnumerator IntroAction()
    {
        clueController.StartCoroutine(clueController.Introducing(communicationGO));
        yield return new WaitForSeconds(17f); // Simular duración de la acción
        OnStepFinished?.Invoke();
    }

    IEnumerator ClueAction()
    {
        clueController.StartCoroutine(clueController.GivetheClue(communicationGO));
        yield return new WaitForSeconds(18f); // Simular duración de la acción
        introCharAnimator.SetBool("InfoIn", false);
        yield return new WaitForSeconds(3f);
        introCharPanel.SetActive(false);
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
        yield return new WaitForSecondsRealtime(1f);
        enemyAnim.SetTrigger("Appear");
        yield return new WaitForSecondsRealtime(1.7f);
        enemyAnim.SetBool("Talking", true);
        
        enemyDialogueController.ManageBubble(true, enemyBubble);
        enemyDialogueController.EnemyTalking();
        yield return new WaitForSecondsRealtime(12f);
        enemyAnim.SetBool("Talking", false);
        enemyDialogueController.ManageBubble(false, enemyBubble);
        yield return new WaitForSecondsRealtime(1f);
        enemyAnim.SetTrigger("Disappear");
        dropAnimController.Drops(false);
        yield return new WaitForSecondsRealtime(2f);

        if (lastLevelSection)
        {
            if (lastLevel)
            {
                OnGameVictory?.Invoke();
            }
            else
            {
                StartCoroutine(HandleLastLevelSection());
            }
        }
        else
        {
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
        Debug.Log("lanzo ExplossiOn en VignettecontrollerLevel1_2");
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
