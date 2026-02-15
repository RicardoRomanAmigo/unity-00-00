using UnityEngine;
using System;
using System.Collections;

public class GameManager : MonoBehaviour
{
    [SerializeField] private CineCameraController cameraController;
    [SerializeField] private PSplashController splashController;
    [SerializeField] private PMenuController menuController;
    [SerializeField] private POptionsController optionsController;
    [SerializeField] private LevelController levelController;
    [SerializeField] private ClueController clueController;
    [SerializeField] private TimerController timerController;
    [SerializeField] private BombController bombController;
    [SerializeField] private OfficeController officeController;
    [SerializeField] private DrawerInteractable drawerInteractable;
    [SerializeField] private PResolutionController resolutionController;

    
    [SerializeField]
    MonoBehaviour[] vignetteObjs;
    IVignetteController currentVignette;
    int currentLevelIndex;

    LevelData currentlevelData;

    public event Action OnStartSplash;
    public event Action OnStartMenu;
    public event Action<int> OnStartLoadingLevel;
    public event Action OnStartGame;
    public event Action OnDefeated;
    public event Action OnVictory;
    public event Action OnGameOver;
    public event Action OnCleanLevel;
    public event Action OnVictoryEnd;

    private string[] lvlSteps;
    private int currentStepId = 0;

    public IVignetteController CurrentVigneteController => currentVignette;

    private void OnEnable()
    {
        splashController.OnSplashComplete += HandleSplashComplete;
        drawerInteractable.OnFinishMenuToOptions += HandleFinishToOptions;
        optionsController.OnFinishControlsToMenu += HandleOptionsToMenu;
        officeController.OnFinishMenuToPlay += HandleFinishMenuToPlay;
        levelController.OnLevelDataLoaded += HandleLevelDataLoaded;
        
        clueController.OnClueFinised += HandleClueFinished;
        resolutionController.OnResolutionComplete += HandleResolutionComplete;

    }

    private void OnDisable()
    {
        splashController.OnSplashComplete -= HandleSplashComplete;
        drawerInteractable.OnFinishMenuToOptions -= HandleFinishToOptions;
        optionsController.OnFinishControlsToMenu -= HandleOptionsToMenu;
        officeController.OnFinishMenuToPlay -= HandleFinishMenuToPlay;
        levelController.OnLevelDataLoaded -= HandleLevelDataLoaded;
        
        clueController.OnClueFinised -= HandleClueFinished;
        //bombController.OnExplossion -= HandleExplossion;
        bombController.OnDefuseBomb -= HandleDefuseBomb;
        currentVignette.OnStepFinished -= HandleStepFinished;
        currentVignette.OnGameDefeat -= HandleOnGameDefeat;
        currentVignette.OnNextLevelSection -= HandleNextLevel;
        currentVignette.OnNextLevel -= HandleNextLevel;
        currentVignette.OnGameVictory -= HandleGameVictory;
        resolutionController.OnResolutionComplete -= HandleResolutionComplete;
    }

    //--------------Asignacion del vignettecontroller del nivel-----------------//
    void SetLevel(int levelIndex)
    {
        currentLevelIndex = levelIndex;
        currentVignette = vignetteObjs[currentLevelIndex] as IVignetteController;

        if (currentVignette == null) return;

        RegisterLevelCameras();
    }

    void RegisterLevelCameras()
    {
        
        cameraController.RegisterCam("Level", currentVignette.LevelCamera);
        cameraController.RegisterCam("Victory", currentVignette.LevelVictoryCamera);
        cameraController.RegisterCam("Defeat", currentVignette.LevelDefeatCamera);
    }

    //-------------------------------------------------------------------------//

    private void Start()
    {
        OnStartSplash?.Invoke();
        GoToPanel("Splash");
    }

    public void GoToPanel(string id) 
    {         
        cameraController.Focus(id);
    }

    private void HandleSplashComplete()
    {
        
        ManageChargeLevel();
        OnStartMenu?.Invoke();
        GoToPanel("Office");
    }

    private void ManageChargeLevel()
    {
        currentLevelIndex = 0;
        SetLevel(currentLevelIndex);
        OnStartLoadingLevel?.Invoke(currentLevelIndex);
    }

    private void HandleFinishToOptions()
    {
        GoToPanel("Options");
    }
    private void HandleOptionsToMenu()
    {
        GoToPanel("Office");
    }

    private void HandleFinishMenuToPlay()
    {
        RegisterVignetteEvents();
        LaunchNextStep();
        currentVignette.OnGameDefeat += HandleOnGameDefeat;
        currentVignette.OnGameVictory += HandleGameVictory;
        /*currentVignette.OnStepFinished += HandleStepFinished;
        
        currentVignette.OnNextLevelSection += HandleNextLevelSection;
        currentVignette.OnNextLevel += HandleNextLevel;
        
        */
    }

    

    private void HandleNextLevelSection() 
    {
        UnregisterVignetteEvents();
        bombController.OnExplossion -= HandleExplossion;
        OnCleanLevel?.Invoke();
        
        currentLevelIndex++;
        SetLevel(currentLevelIndex);
        Debug.Log("En gameManager proxima seccion: Current level index en next level section: " + currentLevelIndex);
        OnStartLoadingLevel?.Invoke(currentLevelIndex);
        OnStartMenu?.Invoke();
        GoToPanel("Office");
    } 

    private void HandleNextLevel()
    {
        UnregisterVignetteEvents();
        currentLevelIndex++;
        SetLevel(currentLevelIndex);
        OnStartLoadingLevel?.Invoke(currentLevelIndex);
        OnStartMenu?.Invoke();
        GoToPanel("Office");
    }


    private void HandleLevelDataLoaded(LevelData levelData)
    {
        currentStepId = 0;  
        currentlevelData = levelData;
        lvlSteps = levelData.stepIds;

        if (bombController != null)
        {
            bombController.OnExplossion -= HandleExplossion;
            bombController.OnDefuseBomb -= HandleDefuseBomb;
        }

        bombController = FindFirstObjectByType<BombController>();

        if (bombController == null)
        {
            Debug.LogError("No se encontró BombController en escena al cargar LevelData");
            return;
        }

        Debug.Log("Bombcontroller es: " + bombController);
        Debug.Log("me suscribo a OnExplossion en handleleveldataloaded en gamemanager del level: " + levelData);
        bombController.OnExplossion += HandleExplossion;
        bombController.OnDefuseBomb += HandleDefuseBomb;

        
    }

    private void HandleStepFinished()
    {
        LaunchNextStep();
    }


    void LaunchNextStep()
    {
        GoToPanel("Level");
        if (currentStepId >= lvlSteps.Length) return;
        if (lvlSteps[currentStepId] == "StartGame")
        {
            //*****Por si quiero hacer algo especial al empezar el juego*******
        }

        string step = lvlSteps[currentStepId];
        currentStepId++;
#if DEBUG
        Debug.Log(step);
#endif
        currentVignette.ExecuteStep(step);
    }

    

    private void HandleClueFinished()
    {
#if DEBUG
        Debug.Log("GameManager: Introducción finalizada, inicio del juego");
#endif
        OnStartGame?.Invoke();
    }

    private void HandleDefuseBomb()
    {
        if(currentVignette.LastLevelSection == false) return;

        OnVictory?.Invoke();
        OnCleanLevel?.Invoke();
        
        StartCoroutine(WaitForNextLevel());
    }

    //Mejorar este metodo que esta hecho a lo rapido
    IEnumerator WaitForNextLevel()
    {
        yield return new WaitForSeconds(8f);
        HandleNextLevel();
    }

    private void HandleExplossion()
    {
        Debug.Log("GameManager: Bomba explotada. Vamos a camara defeat");
        Debug.Log("me desuscribo de OnExplossion en GameManager");
        //bombController.OnExplossion -= HandleExplossion;
        //bombController = null;
        OnDefeated?.Invoke();
        GoToPanel("Defeat");
    }

    private void HandleOnGameDefeat()
    {
        //currentVignette.OnStepFinished -= HandleStepFinished;
        
        currentVignette.OnGameDefeat -= HandleOnGameDefeat;
        UnregisterVignetteEvents();
        OnGameOver?.Invoke();
        StartCoroutine(RestartAfterCleanup());
    }

    private void RegisterVignetteEvents()
    {
        if (currentVignette == null) return;

        // Evita duplicados: primero limpia
        UnregisterVignetteEvents();

        currentVignette.OnStepFinished += HandleStepFinished;
        //currentVignette.OnGameDefeat += HandleOnGameDefeat;
        currentVignette.OnNextLevelSection += HandleNextLevelSection;
        currentVignette.OnNextLevel += HandleNextLevel;
        currentVignette.OnGameVictory += HandleGameVictory;
    }

    private void UnregisterVignetteEvents()
    {
        if (currentVignette == null) return;

        currentVignette.OnStepFinished -= HandleStepFinished;
        //currentVignette.OnGameDefeat -= HandleOnGameDefeat;
        currentVignette.OnNextLevelSection -= HandleNextLevelSection;
        currentVignette.OnNextLevel -= HandleNextLevel;
        currentVignette.OnGameVictory -= HandleGameVictory;
    }

    private IEnumerator RestartAfterCleanup()
    {
        // Espera a que el BombController viejo se destruya
        yield return new WaitUntil(() => FindFirstObjectByType<BombController>() == null);

        // (Opcional) 1 frame extra para que el load/spawn asiente
        yield return null;

        HandleSplashComplete();
    }

    private void HandleGameVictory()
    {
        OnVictory?.Invoke();
        OnCleanLevel?.Invoke();
        GoToPanel("Resolution");
    }

    private void HandleResolutionComplete()
    {
        OnVictoryEnd?.Invoke();
        GoToPanel("Victory");
    }

    
}
